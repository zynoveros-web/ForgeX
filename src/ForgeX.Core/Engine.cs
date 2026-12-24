using System.Globalization;
using System.Text;
namespace ForgeX.Core;
public sealed class ForgeXException(string message,int line):Exception($"Line {line}: {message}") { public int Line {get;}=line; }
public sealed record DebugStep(int Line,string Description,IReadOnlyDictionary<string,object?> Variables);
public sealed class ForgeXEngine
{
 enum K { Eof,NewLine,Id,Number,String,Let,Var,Fn,If,Else,True,False,Null,Print,Println,Return,Plus,Minus,Star,Slash,Percent,Equal,EqEq,BangEq,Less,LessEq,Greater,GreaterEq,Bang,LParen,RParen,LBrace,RBrace,Colon,Comma }
 sealed record Tok(K Kind,string Text,int Line);
 abstract record E(int Line); sealed record Lit(object? Value,int At):E(At); sealed record Name(string Value,int At):E(At); sealed record Unary(K Op,E Right,int At):E(At); sealed record Binary(E Left,K Op,E Right,int At):E(At); sealed record Assign(string Name,E Value,int At):E(At); sealed record Call(string Name,IReadOnlyList<E> Args,int At):E(At);
 abstract record S(int Line); sealed record VarDecl(string Name,string? Type,E Value,bool Mutable,int At):S(At); sealed record ExprStmt(E Value,int At):S(At); sealed record Block(IReadOnlyList<S> Items,int At):S(At); sealed record IfStmt(E Condition,S Then,S? Else,int At):S(At); sealed record Function(string Name,Block Body,int At):S(At); sealed record ReturnStmt(E? Value,int At):S(At);
 sealed class Lexer(string src)
 {
  readonly List<Tok> ts=[]; int i,line=1; char Peek(int n=0)=>i+n<src.Length?src[i+n]:'\0'; char Next()=>src[i++];
  void Add(K k,string s)=>ts.Add(new Tok(k,s,line));
  public List<Tok> Scan(){while(i<src.Length){char c=Next();switch(c){
   case ' ':case '\t':case '\r':break; case '\n':Add(K.NewLine,"newline");line++;break;
   case '/':if(Peek()=='/'){while(i<src.Length&&Peek()!='\n')Next();}else Add(K.Slash,"/");break;
   case '+':Add(K.Plus,"+");break;case '-':Add(K.Minus,"-");break;case '*':Add(K.Star,"*");break;case '%':Add(K.Percent,"%");break;
   case '(':Add(K.LParen,"(");break;case ')':Add(K.RParen,")");break;case '{':Add(K.LBrace,"{");break;case '}':Add(K.RBrace,"}");break;case ':':Add(K.Colon,":");break;case ',':Add(K.Comma,",");break;
   case '=':Add(Match('=')?K.EqEq:K.Equal,"=");break;case '!':Add(Match('=')?K.BangEq:K.Bang,"!");break;case '<':Add(Match('=')?K.LessEq:K.Less,"<");break;case '>':Add(Match('=')?K.GreaterEq:K.Greater,">");break;
   case '"':ReadString();break;default:if(char.IsDigit(c))ReadNumber(c);else if(char.IsLetter(c)||c=='_')ReadId(c);else throw new ForgeXException($"Unexpected character '{c}'.",line);break;
  }}Add(K.Eof,"end of file");return ts;}
  bool Match(char c){if(Peek()!=c)return false;Next();return true;}
  void ReadString(){var b=new StringBuilder();while(i<src.Length&&Peek()!='"'){char c=Next();if(c=='\n')line++;if(c=='\\'&&i<src.Length){char e=Next();b.Append(e switch{'n'=>'\n','r'=>'\r','t'=>'\t','"'=>'"','\\'=>'\\',_=>e});}else b.Append(c);}if(i>=src.Length)throw new ForgeXException("Unterminated string.",line);Next();Add(K.String,b.ToString());}
  void ReadNumber(char first){var b=new StringBuilder().Append(first);while(char.IsDigit(Peek()))b.Append(Next());if(Peek()=='.'&&char.IsDigit(Peek(1))){b.Append(Next());while(char.IsDigit(Peek()))b.Append(Next());}Add(K.Number,b.ToString());}
  void ReadId(char first){var b=new StringBuilder().Append(first);while(char.IsLetterOrDigit(Peek())||Peek()=='_')b.Append(Next());string w=b.ToString();Add(w switch{"let"=>K.Let,"var"=>K.Var,"fn"=>K.Fn,"if"=>K.If,"else"=>K.Else,"true"=>K.True,"false"=>K.False,"null"=>K.Null,"print"=>K.Print,"println"=>K.Println,"return"=>K.Return,_=>K.Id},w);}
 }
 sealed class Parser(List<Tok> ts)
 {
  int p;Tok C=>ts[Math.Min(p,ts.Count-1)];Tok Take()=>ts[p++];bool Match(params K[] ks){if(!ks.Contains(C.Kind))return false;Take();return true;}Tok Need(K k,string m){if(C.Kind!=k)throw new ForgeXException(m,C.Line);return Take();}void Sep(){while(Match(K.NewLine)){}}
  public (List<S>,Dictionary<string,Function>) Parse(){var ss=new List<S>();var fs=new Dictionary<string,Function>();Sep();while(C.Kind!=K.Eof){if(Match(K.Fn)){var f=Fn(ts[p-1].Line);if(!fs.TryAdd(f.Name,f))throw new ForgeXException($"Function '{f.Name}' already exists.",f.Line);}else ss.Add(Statement());Sep();}return(ss,fs);}
  Function Fn(int at){string n=Need(K.Id,"Expected function name.").Text;Need(K.LParen,"Expected '('.");Need(K.RParen,"Preview functions take no parameters.");return new Function(n,ParseBlock(),at);}
  S Statement(){if(Match(K.Let,K.Var)){var t=ts[p-1];string n=Need(K.Id,"Expected variable name.").Text;string? ty=null;if(Match(K.Colon))ty=Need(K.Id,"Expected type name.").Text;Need(K.Equal,"Expected '='.");return new VarDecl(n,ty,Expression(),t.Kind==K.Var,t.Line);}
   if(Match(K.If)){var t=ts[p-1];var c=Expression();var yes=ParseBlock();Sep();S? no=Match(K.Else)?ParseBlock():null;return new IfStmt(c,yes,no,t.Line);}
   if(Match(K.Return)){var t=ts[p-1];return new ReturnStmt(C.Kind is K.NewLine or K.RBrace or K.Eof?null:Expression(),t.Line);}
   if(C.Kind==K.LBrace)return ParseBlock();var e=Expression();return new ExprStmt(e,e.Line);}
  Block ParseBlock(){var t=Need(K.LBrace,"Expected '{'.");var ss=new List<S>();Sep();while(C.Kind is not(K.RBrace or K.Eof)){ss.Add(Statement());Sep();}Need(K.RBrace,"Expected '}'.");return new Block(ss,t.Line);}
  E Expression()=>Assignment();E Assignment(){var e=Equality();if(Match(K.Equal)){var t=ts[p-1];var v=Assignment();if(e is Name n)return new Assign(n.Value,v,t.Line);throw new ForgeXException("Invalid assignment target.",t.Line);}return e;}
  E Equality(){var e=Compare();while(Match(K.EqEq,K.BangEq)){var t=ts[p-1];e=new Binary(e,t.Kind,Compare(),t.Line);}return e;}
  E Compare(){var e=Term();while(Match(K.Less,K.LessEq,K.Greater,K.GreaterEq)){var t=ts[p-1];e=new Binary(e,t.Kind,Term(),t.Line);}return e;}
  E Term(){var e=Factor();while(Match(K.Plus,K.Minus)){var t=ts[p-1];e=new Binary(e,t.Kind,Factor(),t.Line);}return e;}
  E Factor(){var e=UnaryExpr();while(Match(K.Star,K.Slash,K.Percent)){var t=ts[p-1];e=new Binary(e,t.Kind,UnaryExpr(),t.Line);}return e;}
  E UnaryExpr(){if(Match(K.Bang,K.Minus)){var t=ts[p-1];return new Unary(t.Kind,UnaryExpr(),t.Line);}return Primary();}
  E Primary(){var t=Take();switch(t.Kind){case K.Number:return new Lit(double.Parse(t.Text,CultureInfo.InvariantCulture),t.Line);case K.String:return new Lit(t.Text,t.Line);case K.True:return new Lit(true,t.Line);case K.False:return new Lit(false,t.Line);case K.Null:return new Lit(null,t.Line);
   case K.Id:case K.Print:case K.Println:if(Match(K.LParen)){var a=new List<E>();if(C.Kind!=K.RParen){do{a.Add(Expression());}while(Match(K.Comma));}Need(K.RParen,"Expected ')'");return new Call(t.Text,a,t.Line);}return new Name(t.Text,t.Line);
   case K.LParen:var e=Expression();Need(K.RParen,"Expected ')'");return e;default:throw new ForgeXException($"Expected expression, found '{t.Text}'.",t.Line);}}
 }
 sealed record Slot(object? Value,bool Mutable,string? Type);
 sealed class ReturnSignal(object? v):Exception{public object? Value{get;}=v;}
 readonly Dictionary<string,Slot> vars=new(StringComparer.Ordinal);readonly TextWriter output;Action<DebugStep>? trace;int steps;
 public ForgeXEngine(TextWriter? writer=null)=>output=writer??Console.Out;
 public void Check(string source){_ = new Parser(new Lexer(source).Scan()).Parse();}
 public void Run(string source,Action<DebugStep>? debugger=null){vars.Clear();steps=0;trace=debugger;var(ss,fs)=new Parser(new Lexer(source).Scan()).Parse();foreach(var s in ss)Exec(s);if(fs.TryGetValue("main",out var main)){try{Exec(main.Body);}catch(ReturnSignal){}}else if(fs.Count>0)throw new ForgeXException("No fn main() entry point was found.",fs.Values.First().Line);}
 void Exec(S s){steps++;trace?.Invoke(new DebugStep(s.Line,s.GetType().Name,new Dictionary<string,object?>(vars.ToDictionary(x=>x.Key,x=>x.Value.Value))));
  switch(s){case VarDecl v:if(vars.ContainsKey(v.Name))throw new ForgeXException($"'{v.Name}' already declared.",v.Line);var value=Eval(v.Value);string actual=TypeOf(value);if(v.Type!=null&&!Compatible(v.Type,actual))throw new ForgeXException($"Cannot assign {actual} to {v.Type}.",v.Line);vars[v.Name]=new Slot(value,v.Mutable,v.Type??actual);break;
   case ExprStmt e:_=Eval(e.Value);break;case Block b:foreach(var x in b.Items)Exec(x);break;
   case IfStmt i:if(Eval(i.Condition)is not bool condition)throw new ForgeXException("if condition must be Bool.",i.Line);if(condition)Exec(i.Then);else if(i.Else!=null)Exec(i.Else);break;
   case ReturnStmt r:throw new ReturnSignal(r.Value==null?null:Eval(r.Value));default:throw new ForgeXException("Unsupported statement.",s.Line);}}
 object? Eval(E e){switch(e){case Lit l:return l.Value;case Name n:return vars.TryGetValue(n.Value,out var s)?s.Value:throw new ForgeXException($"Unknown variable '{n.Value}'.",n.Line);
  case Assign a:if(!vars.TryGetValue(a.Name,out var old))throw new ForgeXException($"Unknown variable '{a.Name}'.",a.Line);if(!old.Mutable)throw new ForgeXException($"'{a.Name}' is immutable.",a.Line);var val=Eval(a.Value);if(old.Type!=null&&!Compatible(old.Type,TypeOf(val)))throw new ForgeXException($"Cannot assign {TypeOf(val)} to {old.Type}.",a.Line);vars[a.Name]=old with{Value=val};return val;
  case Unary u:var r=Eval(u.Right);return u.Op==K.Bang&&r is bool bb?!bb:u.Op==K.Minus&&r is double dd?-dd:throw new ForgeXException("Invalid unary operation.",u.Line);
  case Call c:if(c.Name is not("print" or "println"))throw new ForgeXException($"Unknown function '{c.Name}'.",c.Line);if(c.Args.Count!=1)throw new ForgeXException($"{c.Name} expects one argument.",c.Line);output.Write(Format(Eval(c.Args[0])));if(c.Name=="println")output.WriteLine();return null;
  case Binary b:var left=Eval(b.Left);var right=Eval(b.Right);if(b.Op==K.Plus&&(left is string||right is string))return Format(left)+Format(right);if(b.Op is K.EqEq or K.BangEq){bool eq=Equals(left,right);return b.Op==K.EqEq?eq:!eq;}if(left is double x&&right is double y)return b.Op switch{K.Plus=>x+y,K.Minus=>x-y,K.Star=>x*y,K.Slash when y!=0=>x/y,K.Slash=>throw new ForgeXException("Division by zero.",b.Line),K.Percent when y!=0=>x%y,K.Percent=>throw new ForgeXException("Division by zero.",b.Line),K.Less=>x<y,K.LessEq=>x<=y,K.Greater=>x>y,K.GreaterEq=>x>=y,_=>throw new ForgeXException("Unsupported numeric operator.",b.Line)};throw new ForgeXException("Operator cannot be used with these types.",b.Line);
  default:throw new ForgeXException("Invalid expression.",e.Line);}}
 static string TypeOf(object? v)=>v switch{null=>"Null",bool=>"Bool",double=>"Float64",string=>"String",_=>"Unknown"};
 static bool Compatible(string expected,string actual)=>expected switch{"Int" or "Float32" or "Float64"=>actual=="Float64","String"=>actual=="String","Bool"=>actual=="Bool","Null"=>actual=="Null",_=>expected==actual};
 static string Format(object? v)=>v switch{null=>"null",bool b=>b?"true":"false",double d when d%1==0=>d.ToString("0",CultureInfo.InvariantCulture),double d=>d.ToString(CultureInfo.InvariantCulture),_=>v.ToString()??""};
}

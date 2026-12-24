using ForgeX.Core;
using System.Diagnostics;
const string version="0.2.0-preview.1";
var a=args.ToList();
if(a.Count==0||a[0] is "studio" or "ide"){
 var studio=Path.Combine(AppContext.BaseDirectory,"ForgeX.Studio.exe");
 if(!OperatingSystem.IsWindows()){Console.Error.WriteLine("ForgeX Studio is currently available on Windows only.");Environment.ExitCode=2;return;}
 if(!File.Exists(studio)){Console.Error.WriteLine("ForgeX Studio is not installed. Build or reinstall ForgeX Studio.");Environment.ExitCode=2;return;}
 Process.Start(new ProcessStartInfo(studio){UseShellExecute=true});return;
}
string cmd=a[0].ToLowerInvariant();
try{
 switch(cmd){
 case "version":case "--version":Console.WriteLine($"ForgeX {version}");break;
 case "help":case "--help":Help();break;
 case "doctor":Console.WriteLine($"ForgeX {version}\nOS: {Environment.OSVersion}\n.NET: {Environment.Version}\nCLI: ready\nInterpreter: ready\nStudio: not included in this preview");break;
 case "new":if(a.Count<2)throw new ArgumentException("Usage: fgx new <project-name>");NewProject(a[1]);break;
 case "run":case "check":case "debug":
  if(a.Count<2)throw new ArgumentException($"Usage: fgx {cmd} <file.fgx>");
  string file=Path.GetFullPath(a[1]);if(!File.Exists(file))throw new FileNotFoundException("ForgeX source file not found.",file);
  string source=File.ReadAllText(file);var engine=new ForgeXEngine();
  if(cmd=="check"){engine.Check(source);Console.WriteLine($"OK: {Path.GetFileName(file)} parsed successfully.");}
  else if(cmd=="debug"){Console.WriteLine("ForgeX step debugger — press Enter to step, q to stop.");engine.Run(source,s=>{Console.Write($"[line {s.Line}] {s.Description}");if(s.Variables.Count>0)Console.Write(" | "+string.Join(", ",s.Variables.Select(x=>$"{x.Key}={x.Value}")));Console.WriteLine();if(Console.ReadLine()?.Trim().Equals("q",StringComparison.OrdinalIgnoreCase)==true)throw new OperationCanceledException();});}
  else engine.Run(source);break;
 default:throw new ArgumentException($"Unknown command '{cmd}'. Run 'fgx help'.");
 }
}catch(OperationCanceledException){Console.WriteLine("Debug session stopped.");}
catch(Exception e) when(e is ForgeXException or IOException or UnauthorizedAccessException or ArgumentException){Console.Error.WriteLine($"ForgeX: {e.Message}");Environment.ExitCode=1;}
static void Help()=>Console.WriteLine("""
ForgeX 0.1 preview
  fgx new <name>       Create a starter project
  fgx run <file.fgx>   Execute a source file
  fgx check <file.fgx> Parse and validate source
  fgx debug <file.fgx> Step through statements
  fgx doctor           Inspect installation
  fgx version          Print version
  fgx help             Show commands

Supported preview syntax: main(), let/var, if/else, print/println,
strings, booleans, numeric expressions, and assignments.
""");
static void NewProject(string name){string safe=new(name.Where(c=>char.IsLetterOrDigit(c)||c is '-' or '_').ToArray());if(string.IsNullOrWhiteSpace(safe))throw new ArgumentException("Project name must contain letters or numbers.");if(Directory.Exists(safe)||File.Exists(safe))throw new IOException($"'{safe}' already exists.");Directory.CreateDirectory(safe);File.WriteAllText(Path.Combine(safe,"main.fgx"),"fn main() {\n    let message: String = \"Hello from ForgeX!\"\n    println(message)\n}\n");File.WriteAllText(Path.Combine(safe,"README.md"),$"# {safe}\n\nA ForgeX project.\n");Console.WriteLine($"Created {Path.GetFullPath(safe)}");Console.WriteLine($"Next: cd {safe} ; fgx run main.fgx");}

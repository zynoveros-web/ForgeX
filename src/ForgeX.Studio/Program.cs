using ForgeX.Core;
using System.Drawing;
using System.Text;

ApplicationConfiguration.Initialize();
var startupFile = Environment.GetCommandLineArgs().Skip(1).FirstOrDefault();
Application.Run(new StudioWindow(startupFile));

sealed class StudioWindow : Form
{
    private readonly RichTextBox editor = new()
    {
        Dock = DockStyle.Fill, Font = new Font("Consolas", 11),
        BackColor = Color.FromArgb(18, 22, 32), ForeColor = Color.Gainsboro,
        BorderStyle = BorderStyle.None, AcceptsTab = true, WordWrap = false
    };
    private readonly RichTextBox output = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, Font = new Font("Consolas", 9),
        BackColor = Color.FromArgb(12, 15, 23), ForeColor = Color.LightGreen,
        BorderStyle = BorderStyle.None
    };

    public StudioWindow(string? startupFile)
    {
        Text = "ForgeX Studio";
        Width = 1150; Height = 760; MinimumSize = new Size(800, 500);
        BackColor = Color.FromArgb(25, 30, 43);
        StartPosition = FormStartPosition.CenterScreen;

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top, Height = 46, Padding = new Padding(7),
            BackColor = Color.FromArgb(32, 40, 58)
        };
        AddButton(toolbar, "New", NewFile);
        AddButton(toolbar, "Open", OpenFile);
        AddButton(toolbar, "Save", SaveFile);
        AddButton(toolbar, "▶ Run", RunCode);
        AddButton(toolbar, "Debug trace", DebugCode);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill, Size = new Size(1100, 680),
            Orientation = Orientation.Horizontal, SplitterDistance = 490
        };
        split.Panel1.Controls.Add(editor);
        split.Panel2.Controls.Add(output);
        Controls.Add(split);
        Controls.Add(toolbar);

        editor.Text = "fn main() {\r\n    let message: String = \"Hello from ForgeX Studio!\"\r\n    println(message)\r\n}\r\n";
        output.Text = "ForgeX Studio preview is ready. Open or create a .fgx file, then press Run.";
        if (!string.IsNullOrWhiteSpace(startupFile) && File.Exists(startupFile))
            LoadFile(startupFile);

        AllowDrop = true;
        DragEnter += (_, e) =>
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
                e.Effect = DragDropEffects.Copy;
        };
        DragDrop += (_, e) =>
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
                LoadFile(files[0]);
        };
    }

    private static void AddButton(Control parent, string label, Action action)
    {
        var button = new Button
        {
            Text = label, AutoSize = true, Height = 30,
            FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
            BackColor = Color.FromArgb(55, 75, 110)
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        parent.Controls.Add(button);
    }

    private void NewFile()
    {
        editor.Clear();
        Text = "Untitled.fgx — ForgeX Studio";
    }

    private void OpenFile()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "ForgeX files (*.fgx)|*.fgx|All files (*.*)|*.*"
        };
        if (dialog.ShowDialog() == DialogResult.OK)
            LoadFile(dialog.FileName);
    }

    private void LoadFile(string path)
    {
        try
        {
            editor.Text = File.ReadAllText(path);
            Text = Path.GetFileName(path) + " — ForgeX Studio";
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "Open failed");
        }
    }

    private void SaveFile()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "ForgeX files (*.fgx)|*.fgx",
            DefaultExt = "fgx",
            FileName = "main.fgx"
        };
        if (dialog.ShowDialog() != DialogResult.OK)
            return;
        try
        {
            File.WriteAllText(dialog.FileName, editor.Text);
            Text = Path.GetFileName(dialog.FileName) + " — ForgeX Studio";
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "Save failed");
        }
    }

    private void RunCode()
    {
        var writer = new StringWriter();
        try
        {
            new ForgeXEngine(writer).Run(editor.Text);
            output.ForeColor = Color.LightGreen;
            output.Text = writer + "\r\n[ForgeX] Program completed.";
        }
        catch (Exception error)
        {
            output.ForeColor = Color.Salmon;
            output.Text = writer + "\r\n[ForgeX error] " + error.Message;
        }
    }

    private void DebugCode()
    {
        var writer = new StringWriter();
        var trace = new StringBuilder();
        try
        {
            new ForgeXEngine(writer).Run(editor.Text, step =>
                trace.AppendLine($"Line {step.Line}: {step.Description} | " +
                    string.Join(", ", step.Variables.Select(v => $"{v.Key}={v.Value}"))));
            output.ForeColor = Color.Khaki;
            output.Text = "DEBUG TRACE\r\n" + trace + "\r\nPROGRAM OUTPUT\r\n" + writer;
        }
        catch (Exception error)
        {
            output.ForeColor = Color.Salmon;
            output.Text = trace + "\r\n" + writer + "\r\n" + error.Message;
        }
    }
}
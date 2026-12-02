using CookiesCakesCroissants;

namespace OliveBranchBakes.Forms;
// Shared presentation only. No order processing or persistence.
public class DalyBakeryForm : Form
{
    protected static readonly Color Cream = ColorTranslator.FromHtml("#FFF8EB");
    protected static readonly Color Olive = ColorTranslator.FromHtml("#4F6038");
    protected static readonly Color Brown = ColorTranslator.FromHtml("#513B2C");
    protected static readonly Color Honey = ColorTranslator.FromHtml("#D7AB50");
    protected static readonly Color Seasonal = ColorTranslator.FromHtml("#934F40");
    protected readonly FlowLayoutPanel Body = new();

    protected DalyBakeryForm(string title, string subtitle)
    {
        Text = "Olive Branch Bakes | " + title;
        Font = new Font("Segoe UI", 12F);
        BackColor = Cream; ForeColor = Brown;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 760); MinimumSize = new Size(760, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Body.Dock = DockStyle.Fill; Body.FlowDirection = FlowDirection.TopDown;
        Body.WrapContents = false; Body.AutoScroll = true; Body.Padding = new Padding(28);
        Controls.Add(Body);
        ControlBox = false;
        Heading("OLIVE BRANCH BAKES", 13, Olive);
        Heading(title, 25, Brown);
        Note(subtitle);
    }
    protected void Heading(string text, float size, Color color)
    {
        Body.Controls.Add(new Label
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", size, FontStyle.Bold),
            ForeColor = color,
            Margin = new Padding(0, 6, 0, 10),
            TabStop = false
        });
    }
    protected void Note(string text, Color? color = null)
    {
        Body.Controls.Add(new Label
        {
            Text = text,
            AutoSize = true,
            MaximumSize = new Size(660, 0),
            ForeColor = color ?? Brown,
            Margin = new Padding(0, 3, 0, 14),
            TabStop = false
        });
    }
    protected T Field<T>(string caption, T control) where T : Control
    {
        var label = new Label { Text = caption, AutoSize = true, Margin = new Padding(0, 8, 0, 4) };
        Body.Controls.Add(label);
        control.AccessibleName = caption; control.Width = 620;
        control.MinimumSize = new Size(0, 44); control.Margin = new Padding(0, 0, 0, 8);
        control.TabIndex = Body.Controls.Count;
        Body.Controls.Add(control); return control;
    }
    protected void ActionButton(string text, Action action, bool secondary = false)
    {
        var button = new Button
        {
            Text = text,
            Width = 620,
            Height = 52,
            BackColor = secondary ? Honey : Olive,
            ForeColor = secondary ? Brown : Color.White,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 8, 0, 4),
            TabIndex = Body.Controls.Count,
            AccessibleName = text
        };
        button.Click += (_, _) => action(); Body.Controls.Add(button);
    }
    protected void Visit(Func<Form> create)
    {
        // Modal ownership makes Back and the window close button return safely.
        using var next = create(); Hide();
        try { next.ShowDialog(this); } finally { Show(); Activate(); }
    }
    protected void Back() => ActionButton("Back", Close, true);

    private void InitializeComponent()
    {

    }

    protected void Placeholder(string feature) => MessageBox.Show(this,
            feature + " is planned for a later phase. No data has been saved.",
            "Prototype only", MessageBoxButtons.OK, MessageBoxIcon.Information);
}

namespace Ares;

internal sealed class HelpForm : Form
{
    public HelpForm(IReadOnlyList<CommandInfo> commands)
    {
        Theme theme = Theme.Current;

        SuspendLayout();

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(860, 500);
        Icon = new Icon(AppPaths.LogoFile);
        Text = "Ares - help";
        theme.Apply(this);

        DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            ColumnCount = 2,
        };
        grid.Columns[0].Name = "Param";
        grid.Columns[0].Width = 200;
        grid.Columns[1].Name = "Descriptions";
        grid.Columns[1].Width = 600;

        foreach (CommandInfo command in commands)
        {
            grid.Rows.Add(string.Join(", ", command.Aliases), command.Description);
        }

        Controls.Add(grid);

        ResumeLayout(false);
    }
}

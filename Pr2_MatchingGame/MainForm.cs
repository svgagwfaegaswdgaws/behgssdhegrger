using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Pr2_MatchingGame;

public sealed class MainForm : Form
{
    private readonly TableLayoutPanel tableLayoutPanel1 = new();
    private readonly System.Windows.Forms.Timer timer1 = new();
    private readonly Random random = new();
    private readonly List<string> icons =
    [
        "★", "♥", "♣", "♦", "☀", "☂", "♫", "☯",
        "★", "♥", "♣", "♦", "☀", "☂", "♫", "☯"
    ];
    private Label? firstClicked;
    private Label? secondClicked;

    public MainForm()
    {
        Text = "Matching Game";
        ClientSize = new Size(550, 550);
        StartPosition = FormStartPosition.CenterScreen;

        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.Dock = DockStyle.Fill;
        tableLayoutPanel1.BackColor = Color.CornflowerBlue;
        tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;
        for (int i = 0; i < 4; i++)
        {
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
        }
        tableLayoutPanel1.ColumnCount = 4;
        tableLayoutPanel1.RowCount = 4;
        Controls.Add(tableLayoutPanel1);

        AssignIconsToSquares();

        timer1.Interval = 750;
        timer1.Tick += HideUnmatchedIcons;
    }

    private void AssignIconsToSquares()
    {
        for (int i = icons.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (icons[i], icons[j]) = (icons[j], icons[i]);
        }

        for (int i = 0; i < icons.Count; i++)
        {
            var iconLabel = new Label
            {
                Name = $"label{i + 1}",
                Text = icons[i],
                BackColor = Color.CornflowerBlue,
                ForeColor = Color.CornflowerBlue,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Symbol", 32, FontStyle.Bold)
            };
            iconLabel.Click += Label_Click;
            tableLayoutPanel1.Controls.Add(iconLabel, i % 4, i / 4);
        }
    }

    private void Label_Click(object? sender, EventArgs e)
    {
        if (timer1.Enabled || sender is not Label clickedLabel ||
            clickedLabel.ForeColor == Color.Black)
            return;

        clickedLabel.ForeColor = Color.Black;
        if (firstClicked is null)
        {
            firstClicked = clickedLabel;
            return;
        }

        secondClicked = clickedLabel;
        if (firstClicked.Text == secondClicked.Text)
        {
            firstClicked = null;
            secondClicked = null;
            CheckForWinner();
            return;
        }

        timer1.Start();
    }

    private void HideUnmatchedIcons(object? sender, EventArgs e)
    {
        timer1.Stop();
        if (firstClicked is not null)
            firstClicked.ForeColor = firstClicked.BackColor;
        if (secondClicked is not null)
            secondClicked.ForeColor = secondClicked.BackColor;

        firstClicked = null;
        secondClicked = null;
    }

    private void CheckForWinner()
    {
        foreach (Control control in tableLayoutPanel1.Controls)
        {
            if (control is Label label && label.ForeColor != Color.Black)
                return;
        }

        MessageBox.Show("Вы нашли все пары!", "Победа");
        Close();
    }
}

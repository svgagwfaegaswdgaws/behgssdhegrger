using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Pr1_RaceGame;

public sealed class MainForm : Form
{
    private readonly Panel panel1 = new();
    private readonly PictureBox pictureBox1 = new();
    private readonly PictureBox pictureBox2 = new();
    private readonly Button startButton = new();
    private readonly Button resetButton = new();
    private readonly System.Windows.Forms.Timer timer1 = new();
    private readonly Random random = new();
    private int flag1;
    private int x1 = 10;
    private int x2 = 10;
    private bool finished;

    public MainForm()
    {
        Text = "Тараканьи бега";
        ClientSize = new Size(700, 280);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        panel1.Name = "panel1";
        panel1.BackColor = Color.White;
        panel1.Location = new Point(20, 20);
        panel1.Size = new Size(660, 170);
        panel1.Paint += DrawFinishLine;
        Controls.Add(panel1);

        pictureBox1.Name = "pictureBox1";
        pictureBox1.Image = LoadImage("red_bug.png");
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox1.Size = new Size(70, 35);
        pictureBox1.Location = new Point(x1, 30);

        pictureBox2.Name = "pictureBox2";
        pictureBox2.Image = LoadImage("blue_bug.png");
        pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox2.Size = new Size(70, 35);
        pictureBox2.Location = new Point(x2, 105);
        panel1.Controls.Add(pictureBox1);
        panel1.Controls.Add(pictureBox2);

        startButton.Text = "СТАРТ";
        startButton.Location = new Point(250, 215);
        startButton.Size = new Size(90, 32);
        startButton.Click += StartRace;
        Controls.Add(startButton);

        resetButton.Text = "Сброс";
        resetButton.Location = new Point(360, 215);
        resetButton.Size = new Size(90, 32);
        resetButton.Click += ResetRace;
        Controls.Add(resetButton);

        timer1.Interval = 100;
        timer1.Tick += MoveBugs;
    }

    private static Image LoadImage(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", fileName);
        using Image source = Image.FromFile(path);
        return new Bitmap(source);
    }

    private void DrawFinishLine(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(Color.Red, 3);
        e.Graphics.DrawLine(pen, panel1.ClientSize.Width - 18, 0,
            panel1.ClientSize.Width - 18, panel1.ClientSize.Height);
    }

    private void StartRace(object? sender, EventArgs e)
    {
        if (finished)
            return;

        flag1 = 1;
        timer1.Start();
    }

    private void ResetRace(object? sender, EventArgs e)
    {
        timer1.Stop();
        flag1 = 0;
        finished = false;
        x1 = 10;
        x2 = 10;
        pictureBox1.Left = x1;
        pictureBox2.Left = x2;
    }

    private void MoveBugs(object? sender, EventArgs e)
    {
        if (flag1 == 0)
            return;

        x1 += random.Next(2, 13);
        x2 += random.Next(2, 13);
        pictureBox1.Left = x1;
        pictureBox2.Left = x2;

        int finishX = panel1.ClientSize.Width - pictureBox1.Width - 18;
        bool firstWon = x1 >= finishX;
        bool secondWon = x2 >= finishX;
        if (!firstWon && !secondWon)
            return;

        timer1.Stop();
        flag1 = 0;
        finished = true;
        string result = firstWon && secondWon
            ? "Ничья!"
            : firstWon ? "Первый жучок победил!" : "Второй жучок победил!";
        MessageBox.Show(result, "Финиш");
    }
}

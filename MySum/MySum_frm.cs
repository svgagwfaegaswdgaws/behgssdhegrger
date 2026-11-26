using System;
using System.Drawing;
using System.Windows.Forms;

namespace MySum;

public sealed class MySum_frm : Form
{
    private readonly TextBox one_txt = new();
    private readonly TextBox two_txt = new();
    private readonly Button ok_btn = new();
    private readonly Label otv_lbl = new();

    public MySum_frm()
    {
        Name = "MySum_frm";
        Text = "Сложение двух чисел";
        ClientSize = new Size(320, 240);
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(new Label
        {
            Text = "Первое число",
            AutoSize = true,
            Location = new Point(25, 28)
        });
        one_txt.Name = "one_txt";
        one_txt.Location = new Point(155, 24);
        one_txt.Width = 130;
        Controls.Add(one_txt);

        Controls.Add(new Label
        {
            Text = "Второе число",
            AutoSize = true,
            Location = new Point(25, 68)
        });
        two_txt.Name = "two_txt";
        two_txt.Location = new Point(155, 64);
        two_txt.Width = 130;
        Controls.Add(two_txt);

        ok_btn.Name = "ok_btn";
        ok_btn.Text = "Рассчитать";
        ok_btn.Location = new Point(105, 108);
        ok_btn.Size = new Size(110, 32);
        ok_btn.Click += Calculate;
        Controls.Add(ok_btn);

        otv_lbl.Name = "otv_lbl";
        otv_lbl.AutoSize = true;
        otv_lbl.Location = new Point(25, 165);
        Controls.Add(otv_lbl);
    }

    public int Sum_two(int x, int y)
    {
        return x + y;
    }

    private void Calculate(object? sender, EventArgs e)
    {
        if (!int.TryParse(one_txt.Text, out int x) ||
            !int.TryParse(two_txt.Text, out int y))
        {
            MessageBox.Show("Введите два целых числа.", "Ошибка");
            return;
        }

        otv_lbl.Text = $"Сумма равна: {Sum_two(x, y)}";
    }
}

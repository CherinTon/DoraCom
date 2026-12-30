namespace DoraCom.IT;

// Màn hình tạm cho các mục chưa làm
public class ucPlaceholder : UserControl
{
    public ucPlaceholder(string title, string description, string phase)
    {
        BackColor = Color.White;
        Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            Location = new Point(30, 30),
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(31, 58, 95)
        });
        Controls.Add(new Label
        {
            Text = description,
            AutoSize = false,
            Size = new Size(720, 70),
            Location = new Point(32, 82),
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.FromArgb(70, 80, 95)
        });
        Controls.Add(new Label
        {
            Text = $"Đang phát triển ({phase})",
            AutoSize = true,
            Location = new Point(32, 160),
            Font = new Font("Segoe UI", 10, FontStyle.Italic),
            ForeColor = Color.FromArgb(240, 150, 30)
        });
    }
}
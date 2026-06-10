using System;
using System.Drawing;
using System.Windows.Forms;

namespace TotpAuthenticator
{
    /// <summary>
    /// "Cartão" de uma conta: mostra nome, código atual, tempo restante e botões.
    /// </summary>
    public class AccountRow : UserControl
    {
        public Account Account { get; }
        public event EventHandler RemoveRequested;

        private readonly Label _nameLabel;
        private readonly Label _codeLabel;
        private readonly Label _timeLabel;
        private readonly ProgressBar _progress;
        private readonly Button _copyBtn;
        private readonly Button _removeBtn;

        private string _currentCode = "";

        public AccountRow(Account account)
        {
            Account = account;

            Height = 96;
            Margin = new Padding(0, 0, 0, 8);
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;

            _nameLabel = new Label
            {
                Text = account.DisplayName,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(90, 90, 90),
                AutoSize = false,
                AutoEllipsis = true,
                Location = new Point(12, 10),
                Size = new Size(260, 20)
            };

            _codeLabel = new Label
            {
                Text = "------",
                Font = new Font("Consolas", 20f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                AutoSize = false,
                Location = new Point(10, 32),
                Size = new Size(220, 36)
            };

            _timeLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(120, 120, 120),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(12, 68),
                Size = new Size(240, 18)
            };

            _progress = new ProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 100,
                Style = ProgressBarStyle.Continuous,
                Height = 6
            };

            _copyBtn = new Button
            {
                Text = "Copiar",
                Size = new Size(74, 28),
                FlatStyle = FlatStyle.System
            };
            _copyBtn.Click += (s, e) => CopyCode();

            _removeBtn = new Button
            {
                Text = "Remover",
                Size = new Size(74, 28),
                FlatStyle = FlatStyle.System
            };
            _removeBtn.Click += (s, e) => RemoveRequested?.Invoke(this, EventArgs.Empty);

            Controls.Add(_nameLabel);
            Controls.Add(_codeLabel);
            Controls.Add(_timeLabel);
            Controls.Add(_progress);
            Controls.Add(_copyBtn);
            Controls.Add(_removeBtn);

            DoubleClick += (s, e) => CopyCode();
            _codeLabel.DoubleClick += (s, e) => CopyCode();

            Resize += (s, e) => LayoutChildren();
            LayoutChildren();
        }

        private void LayoutChildren()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            _copyBtn.Location = new Point(w - 12 - _copyBtn.Width, 12);
            _removeBtn.Location = new Point(w - 12 - _removeBtn.Width, 12 + _copyBtn.Height + 6);

            int textWidth = Math.Max(120, w - 24 - _copyBtn.Width - 12);
            _nameLabel.Width = textWidth;
            _codeLabel.Width = textWidth;
            _timeLabel.Width = textWidth;

            _progress.Location = new Point(0, h - _progress.Height);
            _progress.Width = w;
        }

        public void UpdateCode(long unixTime)
        {
            try
            {
                string code = Totp.Generate(Account.Secret, unixTime, Account.Digits, Account.Period, Account.Algorithm);
                _currentCode = code;
                _codeLabel.Text = FormatCode(code);

                int remaining = Totp.SecondsRemaining(unixTime, Account.Period);
                _timeLabel.Text = "expira em " + remaining + "s";

                int pct = (int)Math.Round(100.0 * remaining / Account.Period);
                _progress.Value = Math.Max(0, Math.Min(100, pct));
            }
            catch (Exception)
            {
                _currentCode = "";
                _codeLabel.Text = "ERRO";
                _timeLabel.Text = "secret inválido";
            }
        }

        private static string FormatCode(string code)
        {
            if (code.Length == 6) return code.Substring(0, 3) + " " + code.Substring(3);
            if (code.Length == 8) return code.Substring(0, 4) + " " + code.Substring(4);
            return code;
        }

        private void CopyCode()
        {
            if (string.IsNullOrEmpty(_currentCode))
                return;

            try
            {
                Clipboard.SetText(_currentCode);
                _timeLabel.Text = "copiado!";
            }
            catch
            {
                // ignora falhas de clipboard
            }
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace TotpAuthenticator
{
    public class AddAccountForm : Form
    {
        public Account Result { get; private set; }

        private readonly TextBox _secret;
        private readonly TextBox _issuer;
        private readonly TextBox _name;
        private readonly NumericUpDown _digits;
        private readonly NumericUpDown _period;
        private readonly ComboBox _algo;

        public AddAccountForm()
        {
            Text = "Adicionar conta";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(430, 372);
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.White;

            int x = 18;
            int w = ClientSize.Width - 36;
            int y = 14;

            Controls.Add(MakeLabel(
                "Cole um URI otpauth:// (lido do QR code) OU preencha os campos manualmente:",
                x, y, w, 32));
            y += 38;

            Controls.Add(MakeLabel("Secret (Base32) ou URI otpauth://", x, y, w, 18));
            y += 20;
            _secret = new TextBox
            {
                Location = new Point(x, y),
                Width = w,
                Multiline = true,
                Height = 54,
                ScrollBars = ScrollBars.Vertical
            };
            Controls.Add(_secret);
            y += 64;

            Controls.Add(MakeLabel("Emissor (ex.: Google, GitHub) — opcional", x, y, w, 18));
            y += 20;
            _issuer = new TextBox { Location = new Point(x, y), Width = w };
            Controls.Add(_issuer);
            y += 30;

            Controls.Add(MakeLabel("Conta (ex.: voce@email.com) — opcional", x, y, w, 18));
            y += 20;
            _name = new TextBox { Location = new Point(x, y), Width = w };
            Controls.Add(_name);
            y += 34;

            Controls.Add(MakeLabel("Dígitos", x, y, 80, 18));
            Controls.Add(MakeLabel("Período (s)", x + 105, y, 90, 18));
            Controls.Add(MakeLabel("Algoritmo", x + 220, y, 100, 18));
            y += 20;

            _digits = new NumericUpDown { Location = new Point(x, y), Width = 85, Minimum = 6, Maximum = 8, Value = 6 };
            _period = new NumericUpDown { Location = new Point(x + 105, y), Width = 90, Minimum = 10, Maximum = 120, Value = 30 };
            _algo = new ComboBox { Location = new Point(x + 220, y), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            _algo.Items.AddRange(new object[] { "SHA1", "SHA256", "SHA512" });
            _algo.SelectedIndex = 0;
            Controls.Add(_digits);
            Controls.Add(_period);
            Controls.Add(_algo);
            y += 42;

            var ok = new Button
            {
                Text = "Adicionar",
                Size = new Size(100, 32),
                Location = new Point(ClientSize.Width - 18 - 100, y)
            };
            ok.Click += (s, e) => OnOk();

            var cancel = new Button
            {
                Text = "Cancelar",
                DialogResult = DialogResult.Cancel,
                Size = new Size(100, 32),
                Location = new Point(ClientSize.Width - 18 - 210, y)
            };

            Controls.Add(ok);
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
        }

        private static Label MakeLabel(string text, int x, int y, int w, int h)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                ForeColor = Color.FromArgb(70, 70, 70)
            };
        }

        private void OnOk()
        {
            string input = (_secret.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show(this, "Informe o secret (Base32) ou um URI otpauth://.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Account acc;

                if (input.StartsWith("otpauth://", StringComparison.OrdinalIgnoreCase))
                {
                    acc = OtpAuthUri.Parse(input);
                }
                else
                {
                    string secret = input.Replace(" ", "").Replace("-", "");
                    byte[] decoded = Base32.Decode(secret); // lança exceção se inválido
                    if (decoded.Length == 0)
                        throw new FormatException("Secret vazio após a decodificação.");

                    acc = new Account
                    {
                        Issuer = (_issuer.Text ?? "").Trim(),
                        Name = (_name.Text ?? "").Trim(),
                        Secret = secret,
                        Digits = (int)_digits.Value,
                        Period = (int)_period.Value,
                        Algorithm = _algo.SelectedItem != null ? _algo.SelectedItem.ToString() : "SHA1"
                    };
                }

                // valida gerando um código de teste
                Totp.Generate(acc.Secret, DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    acc.Digits, acc.Period, acc.Algorithm);

                Result = acc;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Não foi possível adicionar a conta:\r\n\r\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

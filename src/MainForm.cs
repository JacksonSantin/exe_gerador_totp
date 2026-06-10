using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TotpAuthenticator
{
    public class MainForm : Form
    {
        private readonly List<Account> _accounts;
        private readonly FlowLayoutPanel _panel;
        private readonly System.Windows.Forms.Timer _timer;

        public MainForm()
        {
            Text = "TOTP Authenticator";
            Size = new Size(440, 620);
            MinimumSize = new Size(380, 320);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 246, 248);
            Font = new Font("Segoe UI", 9f);

            // ---- barra superior ----
            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(33, 41, 54)
            };

            var title = new Label
            {
                Text = "TOTP Authenticator",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(14, 14)
            };

            var addBtn = new Button
            {
                Text = "+ Adicionar",
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Size = new Size(110, 32),
                Location = new Point(topBar.Width - 122, 10),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(52, 120, 246)
            };
            addBtn.FlatAppearance.BorderSize = 0;
            addBtn.Click += (s, e) => OnAdd();

            topBar.Controls.Add(title);
            topBar.Controls.Add(addBtn);

            // ---- área de contas ----
            _panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(12),
                BackColor = Color.FromArgb(245, 246, 248)
            };
            _panel.Resize += (s, e) => ResizeRows();

            // ordem importa: o controle Fill é adicionado primeiro, depois o Top
            Controls.Add(_panel);
            Controls.Add(topBar);

            _accounts = AccountStore.Load();
            RebuildRows();

            _timer = new System.Windows.Forms.Timer { Interval = 1000 };
            _timer.Tick += (s, e) => Tick();
            _timer.Start();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ResizeRows();
            Tick();
        }

        private int RowWidth()
        {
            int w = _panel.ClientSize.Width - _panel.Padding.Left - _panel.Padding.Right
                    - SystemInformation.VerticalScrollBarWidth;
            return Math.Max(220, w);
        }

        private void ResizeRows()
        {
            int w = RowWidth();
            foreach (Control c in _panel.Controls)
                c.Width = w;
        }

        private void RebuildRows()
        {
            _panel.SuspendLayout();
            _panel.Controls.Clear();

            if (_accounts.Count == 0)
            {
                var empty = new Label
                {
                    Text = "Nenhuma conta ainda.\r\n\r\n" +
                           "Clique em \"+ Adicionar\" para incluir uma chave\r\n" +
                           "(secret em Base32 ou um URI otpauth:// de QR code).",
                    AutoSize = false,
                    Size = new Size(RowWidth(), 130),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.FromArgb(120, 120, 120),
                    Font = new Font("Segoe UI", 10f),
                    Margin = new Padding(0, 40, 0, 0)
                };
                _panel.Controls.Add(empty);
            }
            else
            {
                foreach (var acc in _accounts)
                {
                    var row = new AccountRow(acc) { Width = RowWidth() };
                    row.RemoveRequested += (s, e) => OnRemove((AccountRow)s);
                    _panel.Controls.Add(row);
                }
            }

            _panel.ResumeLayout();
            ResizeRows();
        }

        private void Tick()
        {
            long unix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            foreach (Control c in _panel.Controls)
            {
                if (c is AccountRow row)
                    row.UpdateCode(unix);
            }
        }

        private void OnAdd()
        {
            using (var dlg = new AddAccountForm())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Result != null)
                {
                    _accounts.Add(dlg.Result);
                    AccountStore.Save(_accounts);
                    RebuildRows();
                    Tick();
                }
            }
        }

        private void OnRemove(AccountRow row)
        {
            var answer = MessageBox.Show(
                this,
                "Remover \"" + row.Account.DisplayName + "\"?\r\n\r\nEssa ação não pode ser desfeita.",
                "Confirmar remoção",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                _accounts.Remove(row.Account);
                AccountStore.Save(_accounts);
                RebuildRows();
                Tick();
            }
        }
    }
}

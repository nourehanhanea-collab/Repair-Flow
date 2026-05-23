
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using FontAwesome.Sharp;
using Guna.UI2.WinForms;
using RepairFlow.Models;

namespace RepairFlow.UI.Forms
{
    

    
        public partial class LoginForm : Form
        {
        private readonly Action<string> _openMainForm; // Added for navigation after login (passes username)

        // Controls
        private Guna2Panel pnlCard;
            private Guna2Panel pnlLeft;
            private Panel pnlRight;
            private Label lblTitle, lblSubtitle;

            private Label lblUsername;
            private Guna2TextBox txtUsername;
            private Label errUsername;

            private Label lblPassword;
            private Guna2TextBox txtPassword;
            private Label errPassword;
            private IconButton togPassword;

            private Guna2CheckBox chkRemember;
            private LinkLabel lnkForgot;

            private Guna2Button btnLogin;
            private LinkLabel lnkCreateAccount;

            // Colors — sourced from UiTheme so the whole app stays consistent
            private static readonly Color CardBg = UiTheme.CardBg;
            private static readonly Color PrimaryBlue = UiTheme.PrimaryBlue;
            private static readonly Color DeepBlue = UiTheme.DeepBlue;
            private static readonly Color InputFill = UiTheme.InputFill;
            private static readonly Color BorderDefault = UiTheme.BorderDefault;
            private static readonly Color BorderValid = UiTheme.BorderValid;
            private static readonly Color BorderInvalid = UiTheme.BorderInvalid;
            private static readonly Color DarkText = UiTheme.TextDark;
            private static readonly Color MutedText = UiTheme.TextMuted;
            private static readonly Color LinkBlue = UiTheme.PrimaryBlue;
            private static readonly Color ErrorRed = UiTheme.ErrorRed;
            private static readonly Color DisabledGray = UiTheme.DisabledGray;

            // Dimensions — split-panel card (blue brand | white form)
            private const int CardW = 820;
            private const int CardH = 520;
            private const int LeftW = 320;
            private const int RightW = 500;

            public LoginForm(Action<string> openMainForm)
            {
                _openMainForm = openMainForm;
                DatabaseHelper.InitializeDatabase();
                InitializeComponent();
                BuildUI();
            }

            private void InitializeComponent()
            {
                SuspendLayout();
                AutoScaleDimensions = new SizeF(7F, 15F);
                AutoScaleMode = AutoScaleMode.Font;
                ClientSize = new Size(CardW, CardH);
                MinimumSize = new Size(CardW, CardH);
                MaximumSize = new Size(CardW, CardH);
                Name = "LoginForm";
                Text = "Sign In";
                StartPosition = FormStartPosition.CenterScreen;
                Font = new Font("Segoe UI", 9F);
                BackColor = CardBg;
                FormBorderStyle = FormBorderStyle.FixedSingle;
                MaximizeBox = false;
                ResumeLayout(false);
            }

            private void BuildUI()
            {
                pnlCard = new Guna2Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = CardBg,
                    BorderRadius = 20,
                    BorderThickness = 0
                };
                Controls.Add(pnlCard);

                BuildLeftPanel();

                pnlRight = new Panel
                {
                    Size = new Size(RightW, CardH),
                    Location = new Point(LeftW, 0),
                    BackColor = CardBg
                };
                pnlCard.Controls.Add(pnlRight);

                BuildRightPanel();

                WireEvents();
            }

            // ─── Left branding panel (blue) ───────────────────────────────────────
            private void BuildLeftPanel()
            {
                pnlLeft = new Guna2Panel
                {
                    Size            = new Size(LeftW + 20, CardH),
                    Location        = new Point(0, 0),
                    BackColor       = PrimaryBlue,
                    BorderRadius    = 20,
                    BorderThickness = 0
                };
                pnlCard.Controls.Add(pnlLeft);

                pnlLeft.Controls.Add(new IconPictureBox
                {
                    IconChar  = IconChar.ScrewdriverWrench,
                    IconColor = Color.White,
                    IconSize  = 40,
                    BackColor = Color.Transparent,
                    SizeMode  = PictureBoxSizeMode.CenterImage,
                    Size      = new Size(48, 48),
                    Location  = new Point(32, 56)
                });
                pnlLeft.Controls.Add(new Label
                {
                    Text = "RepairFlow", Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                    ForeColor = Color.White, AutoSize = false, Size = new Size(260, 40),
                    Location = new Point(30, 112), TextAlign = ContentAlignment.MiddleLeft
                });
                pnlLeft.Controls.Add(new Label
                {
                    Text = "Welcome back to your\nrepair workspace.",
                    Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(190, 224, 255),
                    AutoSize = false, Size = new Size(260, 48), Location = new Point(32, 160),
                    TextAlign = ContentAlignment.TopLeft
                });

                string[] features =
                {
                    "✦  Live repair status tracking",
                    "✦  Spare-parts inventory",
                    "✦  Instant WhatsApp updates"
                };
                int fy = 256;
                foreach (string f in features)
                {
                    pnlLeft.Controls.Add(new Label
                    {
                        Text = f, Font = new Font("Segoe UI", 9.5F),
                        ForeColor = Color.FromArgb(219, 234, 254), AutoSize = false,
                        Size = new Size(260, 26), Location = new Point(32, fy),
                        TextAlign = ContentAlignment.MiddleLeft
                    });
                    fy += 34;
                }

                AddDecorativeCircle(LeftW - 80,  CardH - 120, 170, 30);
                AddDecorativeCircle(LeftW - 120, CardH - 180, 100, 20);
            }

            // ─── Right form panel (white) ─────────────────────────────────────────
            private void BuildRightPanel()
            {
                int x  = 44;
                int cw = RightW - 88;   // 412 px usable
                int y  = 56;

                lblTitle = new Label
                {
                    Text = "Welcome Back",
                    Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                    ForeColor = DarkText,
                    AutoSize = false,
                    Size = new Size(cw, 44),
                    Location = new Point(x, y),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                pnlRight.Controls.Add(lblTitle);
                y += 44;

                lblSubtitle = new Label
                {
                    Text = "Enter your credentials to sign in.",
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = MutedText,
                    AutoSize = false,
                    Size = new Size(cw, 20),
                    Location = new Point(x, y + 2),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                pnlRight.Controls.Add(lblSubtitle);
                y += 38;

                lblUsername = MakeLabel("Username", x, y);
                pnlRight.Controls.Add(lblUsername);
                y += 22;

                txtUsername = MakeTextBox(x, y, cw, "Enter your username", false);
                pnlRight.Controls.Add(txtUsername);
                y += 46;

                errUsername = MakeErrLabel(x, y, cw);
                pnlRight.Controls.Add(errUsername);
                y += 18;

                lblPassword = MakeLabel("Password", x, y);
                pnlRight.Controls.Add(lblPassword);
                y += 22;

                txtPassword = MakeTextBox(x, y, cw, "Enter your password", true);
                pnlRight.Controls.Add(txtPassword);

                togPassword = MakeEyeToggle(x + cw - 36, y + 8);
                togPassword.Click += (s, e) => ToggleVisibility(txtPassword, togPassword);
                pnlRight.Controls.Add(togPassword);
                togPassword.BringToFront();
                y += 46;

                errPassword = MakeErrLabel(x, y, cw);
                pnlRight.Controls.Add(errPassword);
                y += 22;

                chkRemember = new Guna2CheckBox
                {
                    Text = "Remember for 30 days",
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = DarkText,
                    AutoSize = false,
                    Size = new Size(200, 24),
                    Location = new Point(x, y + 2)
                };
                pnlRight.Controls.Add(chkRemember);

                lnkForgot = new LinkLabel
                {
                    Text = "Forgot Password?",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    LinkColor = LinkBlue,
                    ActiveLinkColor = PrimaryBlue,
                    VisitedLinkColor = LinkBlue,
                    AutoSize = true,
                    Location = new Point(x + cw - 108, y + 4)
                };
                lnkForgot.LinkClicked += (s, e) =>
                    Notify.Info("Password reset flow is not implemented yet.", "Forgot Password");
                pnlRight.Controls.Add(lnkForgot);
                y += 42;

                btnLogin = new Guna2Button
                {
                    Text = "Log In",
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = Color.White,
                    FillColor = DisabledGray,
                    BorderRadius = 10,
                    Size = new Size(cw, 46),
                    Location = new Point(x, y),
                    Animated = true,
                    Enabled = false
                };
                btnLogin.HoverState.FillColor = DisabledGray;
                btnLogin.Click += BtnLogin_Click;
                pnlRight.Controls.Add(btnLogin);
                y += 56;

                lnkCreateAccount = new LinkLabel
                {
                    Text = "New to the platform? Create an account",
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = MutedText,
                    LinkColor = LinkBlue,
                    ActiveLinkColor = PrimaryBlue,
                    AutoSize = false,
                    Size = new Size(cw, 22),
                    Location = new Point(x, y),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                lnkCreateAccount.LinkArea = new LinkArea(22, 16);
                lnkCreateAccount.LinkClicked += (s, e) => OpenRegister();
                pnlRight.Controls.Add(lnkCreateAccount);
            }

            private void AddDecorativeCircle(int cx, int cy, int size, int alpha)
            {
                var p = new Panel
                {
                    Size = new Size(size, size),
                    Location = new Point(cx, cy),
                    BackColor = Color.Transparent
                };
                p.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using var b = new SolidBrush(Color.FromArgb(alpha, 255, 255, 255));
                    e.Graphics.FillEllipse(b, 0, 0, size, size);
                };
                pnlLeft.Controls.Add(p);
                p.BringToFront();
            }

            private void WireEvents()
            {
                txtUsername.TextChanged += (s, e) => ValidateUsername();
                txtUsername.Leave += (s, e) => ValidateUsername();

                txtPassword.TextChanged += (s, e) => ValidatePassword();
                txtPassword.Leave += (s, e) => ValidatePassword();
            }

            private bool ValidateUsername()
            {
                string v = txtUsername.Text.Trim();

                if (string.IsNullOrEmpty(v))
                    return Fail(txtUsername, errUsername, "Username is required.");

                if (!Regex.IsMatch(v, @"^[a-zA-Z0-9_]+$"))
                    return Fail(txtUsername, errUsername, "Only letters, numbers, and underscores allowed.");

                return Pass(txtUsername, errUsername);
            }

            private bool ValidatePassword()
            {
                string p = txtPassword.Text;

                if (string.IsNullOrEmpty(p))
                    return Fail(txtPassword, errPassword, "Password is required.");

                return Pass(txtPassword, errPassword);
            }

            private bool Fail(Guna2TextBox tb, Label err, string message)
            {
                tb.BorderColor = BorderInvalid;
                tb.BorderThickness = 2;
                err.Text = message;
                err.ForeColor = ErrorRed;
                err.Visible = true;
                UpdateButtonState();
                return false;
            }

            private bool Pass(Guna2TextBox tb, Label err)
            {
                tb.BorderColor = BorderValid;
                tb.BorderThickness = 1;
                err.Text = "";
                err.Visible = false;
                UpdateButtonState();
                return true;
            }

            private void UpdateButtonState()
            {
                bool ok = IsGreen(txtUsername) && IsGreen(txtPassword);
                btnLogin.Enabled = ok;
                btnLogin.FillColor = ok ? PrimaryBlue : DisabledGray;
                btnLogin.HoverState.FillColor = ok ? DeepBlue : DisabledGray;
            }

            private static bool IsGreen(Guna2TextBox tb)
                => tb.BorderColor == BorderValid;

            private static void ToggleVisibility(Guna2TextBox tb, IconButton toggle)
            {
                tb.UseSystemPasswordChar = !tb.UseSystemPasswordChar;
                toggle.IconChar = tb.UseSystemPasswordChar ? IconChar.Eye : IconChar.EyeSlash;
            }

            private void BtnLogin_Click(object sender, EventArgs e)
            {
                bool ok = ValidateUsername() & ValidatePassword();
                if (!ok) return;

                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                try
                {
                    btnLogin.Enabled = false;
                    btnLogin.Text = "Signing in...";

                AppUser? user = DatabaseHelper.AuthenticateUser(username, password);

                    if (user == null)
                    {
                        Fail(txtUsername, errUsername, "");
                        Fail(txtPassword, errPassword, "Incorrect username or password.");
                        ShakeCard();
                    }
                    else
                    {
                        Notify.Success(
                            $"Welcome, {user.FirstName} {user.LastName}!\nYou are now signed in as @{user.Username}.",
                            "Login Successful");

                    // Hide this login form and notify Program with the logged-in username
                    Hide();
                    _openMainForm.Invoke(user.Username);
                    }
                }
                catch (Exception ex)
                {
                    Notify.Error($"Login error:\n{ex.Message}");
                }
                finally
                {
                    btnLogin.Enabled = true;
                    btnLogin.Text = "Log In";
                }
            }

            private async void ShakeCard()
            {
                int origX = pnlCard.Left;
                int[] offsets = { -8, 8, -6, 6, -4, 4, 0 };

                foreach (int offset in offsets)
                {
                    pnlCard.Left = origX + offset;
                    await System.Threading.Tasks.Task.Delay(30);
                }

                pnlCard.Left = origX;
            }

            private Label MakeLabel(string text, int x, int y) => new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9F),
                ForeColor = DarkText,
                AutoSize = true,
                Location = new Point(x, y)
            };

            private Label MakeErrLabel(int x, int y, int width) => new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = ErrorRed,
                AutoSize = false,
                Size = new Size(width, 16),
                Location = new Point(x, y),
                Visible = false
            };

            private Guna2TextBox MakeTextBox(int x, int y, int width, string placeholder, bool isPassword)
                => new Guna2TextBox
                {
                    Size = new Size(width, 44),
                    Location = new Point(x, y),
                    PlaceholderText = placeholder,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = DarkText,
                    PlaceholderForeColor = Color.FromArgb(156, 163, 175),
                    FillColor = InputFill,
                    BorderColor = BorderDefault,
                    BorderRadius = 8,
                    BorderThickness = 1,
                    UseSystemPasswordChar = isPassword,
                    Padding = new Padding(10, 0, isPassword ? 38 : 10, 0)
                };

            private IconButton MakeEyeToggle(int x, int y) => new IconButton
            {
                IconChar = IconChar.Eye,
                IconColor = MutedText,
                IconSize = 18,
                Size = new Size(30, 30),
                Location = new Point(x, y),
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                Text = "",
                TabStop = false,
                FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.Transparent, MouseDownBackColor = Color.Transparent }
            };

            private void OpenRegister()
            {
                var registerForm = new RegisterForm(_openMainForm);
                registerForm.Show();
                Hide();
            }
        }
    
}















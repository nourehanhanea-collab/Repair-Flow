using finalProject;
using FontAwesome.Sharp;
using RepairFlow.BLL.Services;
using RepairFlow.BLL.Services.Interfaces;
using RepairFlow.DAL;
using RepairFlow.DAL.Repositories;
using RepairFlow.Models;
using System.IO;

namespace RepairFlow.UI.Forms
{
    public partial class MainForm : Form
    {
        private static readonly Color BgNew       = UiTheme.StatusNewBg;
        private static readonly Color BgInspect   = UiTheme.StatusInspectBg;
        private static readonly Color BgRepair    = UiTheme.StatusRepairBg;
        private static readonly Color BgReady     = UiTheme.StatusReadyBg;
        private static readonly Color BgDelivered = UiTheme.StatusDeliveredBg;

        private static readonly Color FgNew       = UiTheme.StatusNewFg;
        private static readonly Color FgInspect   = UiTheme.StatusInspectFg;
        private static readonly Color FgRepair    = UiTheme.StatusRepairFg;
        private static readonly Color FgReady     = UiTheme.StatusReadyFg;
        private static readonly Color FgDelivered = UiTheme.StatusDeliveredFg;

        private Panel?  _activeFilterPanel;
        private Button? _activeFilterBtn;
        private Button? _btnLogin;
        private Inventory _inventoryView;
        private Control? _currentView;

        // Edit
        private bool _isEditing;
        private bool _isLoadingData;
        private int  _editingIndex = -1;
        private TextBox? _txtClient, _txtPhone, _txtDevice, _txtModel, _txtFault, _txtAcc, _txtCost;

        private string _receiptSavePath = @"C:\RepairFlow_Receipts";
        private Label? _lblSavePath;

        // Pagination State
        private int _currentPage         = 1;
        private int _pageSize            = 35;
        private string _currentStatusFilter = "الكل";
        private List<Device> _filteredDevices = new();

        // BLL Services
        private readonly IDeviceService    _deviceService;
        private readonly IWhatsAppService  _waService;
        private readonly IPrintService     _printService;
        private readonly IBackupService    _backupService;
        private readonly ISparePartService _partService;
        private readonly IDashboardService _dashboardService;
        // current user is displayed in the sidebar button; username set via SetLoggedInUser

        private List<Device>    _devices     = new();
        private List<SparePart> _dbInventory = new();
        private decimal _selectedPartUnitPrice;

        // ── Constructor (Full DI — used by Program.cs) ────────────────────────
        private readonly Form _loginForm;

        public MainForm(
            IDeviceService    deviceService,
            ISparePartService partService,
            IDashboardService dashboardService,
            IWhatsAppService  waService,
            IPrintService     printService,
            IBackupService    backupService,
            Form     loginForm)
        {
            InitializeComponent();
            ApplyVisualPolish();

            _deviceService    = deviceService;
            _partService      = partService;
            _dashboardService = dashboardService;
            _waService        = waService;
            _printService     = printService;
            _backupService    = backupService;
            _loginForm        = loginForm;

            _currentView = pnlOrdersView;
            BuildSidebar();
            LoadData();
            LoadPartsCombo();
            InitializeEditControls();
            ShowDetail(0);
            WireEvents();
        }

        private Control _previousView;

        // Visible polish applied on top of the Designer-generated layout.
        private void ApplyVisualPolish()
        {
            // Toolbar primary button
            UiPolish.RoundCorners(btnNew, 6);

            // Search box pill
            UiPolish.RoundCorners(pnlSearch, 12);

            // Replace 🔍 / 🔧 emoji labels with real FontAwesome glyphs
            ReplaceEmojiWithIcon(lblSearchIcon, IconChar.MagnifyingGlass, 14, UiTheme.TextMuted);
            ReplaceEmojiWithIcon(lblLogoIcon,   IconChar.ScrewdriverWrench, 22, UiTheme.Navy);

            // Orders grid — modern flat table
            dgvOrders.CellBorderStyle           = DataGridViewCellBorderStyle.None;
            dgvOrders.ColumnHeadersBorderStyle  = DataGridViewHeaderBorderStyle.None;
            dgvOrders.RowTemplate.Height        = 44;
            dgvOrders.ColumnHeadersHeight       = 42;
            dgvOrders.Font                      = new Font("Segoe UI", 9.5f);

            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor          = Color.White;
            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor          = UiTheme.Navy;
            dgvOrders.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dgvOrders.ColumnHeadersDefaultCellStyle.SelectionForeColor = UiTheme.Navy;
            dgvOrders.ColumnHeadersDefaultCellStyle.Font               = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvOrders.ColumnHeadersDefaultCellStyle.Padding            = new Padding(10, 0, 10, 0);

            dgvOrders.DefaultCellStyle.SelectionBackColor = UiTheme.SidebarItemActiveBg;
            dgvOrders.DefaultCellStyle.SelectionForeColor = UiTheme.Navy;
            dgvOrders.DefaultCellStyle.Padding            = new Padding(10, 0, 10, 0);
            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 251);

            // Pill-shaped status badges
            dgvOrders.CellPainting += DgvOrders_StatusCellPaint;
        }

        private static void ReplaceEmojiWithIcon(Label host, IconChar icon, int size, Color color)
        {
            var parent = host.Parent;
            if (parent == null) return;

            var box = new IconPictureBox
            {
                IconChar    = icon,
                IconColor   = color,
                IconSize    = size,
                BackColor   = host.BackColor,
                Dock        = host.Dock,
                Anchor      = host.Anchor,
                Location    = host.Location,
                Size        = host.Size,
                Margin      = host.Margin,
                SizeMode    = PictureBoxSizeMode.CenterImage
            };
            host.Visible = false;
            parent.Controls.Add(box);
            box.BringToFront();
        }

        public void SwitchView(Form newForm)
        {
           
            if (_currentView != null)
            {
                _previousView = _currentView;
                _currentView.Hide();
            }

            newForm.TopLevel = false;
            newForm.FormBorderStyle = FormBorderStyle.None;
            newForm.Dock = DockStyle.Fill;

            if (!pnlMainContent.Controls.Contains(newForm))
                pnlMainContent.Controls.Add(newForm);

            _currentView = newForm;

            newForm.Show();
            newForm.BringToFront();
        }

        private void InitializeEditControls()
        {
            _txtClient = CreateEditTextBox(valClient);
            _txtPhone  = CreateEditTextBox(valPhone);
            _txtDevice = CreateEditTextBox(valDevice);
            _txtModel  = CreateEditTextBox(valModel);
            _txtFault  = CreateEditTextBox(valFault);
            _txtAcc    = CreateEditTextBox(valAccessories);
            _txtCost   = CreateEditTextBox(valCost);
        }

        private TextBox CreateEditTextBox(Label target)
        {
            var txt = new TextBox
            {
                Bounds      = target.Bounds,
                Font        = target.Font,
                Visible     = false,
                RightToLeft = RightToLeft.Yes
            };
            target.Parent?.Controls.Add(txt);
            return txt;
        }

        // ── SIDEBAR ───────────────────────────────────────────────────────────
        private void BuildSidebar()
        {
            var counts = _deviceService.GetStatusCounts();

            AddSidebarLabel("الحالات", 8.5f, UiTheme.TextFaint,
                            new Padding(0, 10, 0, 6), 222, 20);

            AddFilter(IconChar.Bars, "الكل", UiTheme.Navy, counts.GetValueOrDefault("الكل", "0"), true);
            AddFilter(IconChar.Download, "وارد جديد", FgNew, counts.GetValueOrDefault("وارد جديد", "0"), false);
            AddFilter(IconChar.MagnifyingGlass, "قيد الفحص", FgInspect, counts.GetValueOrDefault("قيد الفحص", "0"), false);
            AddFilter(IconChar.Wrench, "تحت الإصلاح", FgRepair, counts.GetValueOrDefault("تحت الإصلاح", "0"), false);
            AddFilter(IconChar.Check, "جاهز", FgReady, counts.GetValueOrDefault("جاهز", "0"), false);
            AddFilter(IconChar.Truck, "تم التسليم", FgDelivered, counts.GetValueOrDefault("تم التسليم", "0"), false);

            AddSeparator(16, 10);

            AddSidebarLabel("المخزون", 7.5f,
                            UiTheme.TextFaint, new Padding(4, 0, 4, 4), 214, 18);

            var btnInventory = MakeSidebarBtn("  فتح المخزون", UiTheme.Navy, Color.White, icon: IconChar.BoxOpen);
            btnInventory.Margin = new Padding(4, 0, 4, 4);
            flpFilters.Controls.Add(btnInventory);
            btnInventory.Click += (s, e) =>
            {
                var inventoryForm = new Inventory(_partService, _currentView);
                SwitchView(inventoryForm);
            };

            // ── Dashboard Button (integrates your Form1 dashboard) ────────────
            var btnDash = MakeSidebarBtn("  Dashboard", Color.FromArgb(52, 73, 94), Color.White, icon: IconChar.ChartBar);
            btnDash.Margin = new Padding(4, 0, 4, 6);
            btnDash.Click += (s, e) => ShowDashboardView();
            flpFilters.Controls.Add(btnDash);

            AddSeparator(10, 10);

            AddSidebarLabel("النسخ الاحتياطي", 7.5f,
                            UiTheme.TextFaint, new Padding(4, 0, 4, 4), 214, 18);

            var btnBackup = MakeSidebarBtn("  Backup", UiTheme.Navy, Color.White, icon: IconChar.CloudArrowDown);
            btnBackup.Click += (s, e) => DoBackup();
            flpFilters.Controls.Add(btnBackup);

            var btnRestore = MakeSidebarBtn("  Restore", Color.FromArgb(52, 152, 219), Color.White, icon: IconChar.RotateLeft);
            btnRestore.Click += (s, e) => DoRestore();
            flpFilters.Controls.Add(btnRestore);

            AddSeparator(10, 8);

            AddSidebarLabel("مكان حفظ الإيصالات", 7.5f,
                            UiTheme.TextFaint, new Padding(4, 4, 4, 2), 214, 18);

            _lblSavePath = new Label
            {
                Text = _receiptSavePath,
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = UiTheme.TextBody,
                Size = new Size(214, 18),
                Margin = new Padding(4, 0, 4, 4),
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true,
            };
            flpFilters.Controls.Add(_lblSavePath);

            var btnOpen = MakeSidebarBtn("  فتح المجلد", Color.White, UiTheme.Navy, true, icon: IconChar.FolderOpen);
            btnOpen.Click += (s, e) => OpenReceiptsFolder();
            flpFilters.Controls.Add(btnOpen);

            var btnChange = MakeSidebarBtn("  تغيير المكان", UiTheme.Navy, Color.White, icon: IconChar.LocationDot);
            btnChange.Click += (s, e) => ChangeReceiptsFolder();
            flpFilters.Controls.Add(btnChange);

            AddSeparator(16, 12);

            // User display button (updated after successful login)
            _btnLogin = MakeSidebarBtn("  اسم المستخدم", Color.FromArgb(46, 204, 113), Color.White, icon: IconChar.SignInAlt);
            _btnLogin.Text = "  اسم المستخدم";
            flpFilters.Controls.Add(_btnLogin);

            // Logout button — show the original login form and close this main form
            var btnLogout = MakeSidebarBtn("  تسجيل الخروج", UiTheme.Danger, Color.White, icon: IconChar.SignOutAlt);
            btnLogout.Click += (s, e) =>
            {
                try
                {
                    _loginForm?.Show();
                    _loginForm?.BringToFront();
                }
                catch { }
                Close();
            };
            flpFilters.Controls.Add(btnLogout);
        }

        private void AddSidebarLabel(string text, float fontSize, Color fg,
                                     Padding margin, int width, int height)
        {
            flpFilters.Controls.Add(new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", fontSize),
                ForeColor = fg,
                Size      = new Size(width, height),
                Margin    = margin,
                TextAlign = ContentAlignment.MiddleRight
            });
        }

        private void AddSeparator(int topMargin, int bottomMargin)
        {
            flpFilters.Controls.Add(new Label
            {
                Size      = new Size(214, 1),
                Margin    = new Padding(4, topMargin, 4, bottomMargin),
                BackColor = UiTheme.Border
            });
        }

        private Button MakeSidebarBtn(string text, Color bg, Color fg,
                                      bool bordered = false, IconChar icon = IconChar.None)
        {
            var b = new IconButton
            {
                Text                = text,
                IconChar            = icon,
                IconColor           = fg,
                IconSize            = 18,
                TextImageRelation   = TextImageRelation.TextBeforeImage,
                Size                = new Size(214, 32),
                Margin              = new Padding(4, 0, 4, 5),
                BackColor           = bg,
                ForeColor           = fg,
                FlatStyle           = FlatStyle.Flat,
                Font                = new Font("Segoe UI", 8.5f),
                Cursor              = Cursors.Hand,
                TextAlign           = ContentAlignment.MiddleRight
            };
            b.FlatAppearance.BorderSize = bordered ? 1 : 0;
            if (bordered) b.FlatAppearance.BorderColor = UiTheme.Navy;
            b.UseVisualStyleBackColor = false;
            UiPolish.RoundCorners(b, 6);
            return b;
        }

        private void AddFilter(IconChar icon, string label, Color badgeColor,
                               string count, bool active)
        {
            var pnl = new Panel
            {
                Size      = new Size(214, 38),
                Margin    = new Padding(4, 0, 4, 4),
                BackColor = active ? UiTheme.SidebarItemActiveBg : UiTheme.SidebarBg,
                Cursor    = Cursors.Hand
            };
            UiPolish.RoundCorners(pnl, 8);

            var badge = new Label
            {
                Text      = count,
                Size      = new Size(30, 20),
                Location  = new Point(6, 9),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = badgeColor,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 8f, FontStyle.Bold)
            };
            UiPolish.RoundCorners(badge, 10);

            var btn = new IconButton
            {
                Text              = label,
                IconChar          = icon,
                IconColor         = active ? UiTheme.Navy : UiTheme.TextBody,
                IconSize          = 18,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                ImageAlign        = ContentAlignment.MiddleLeft,
                TextAlign         = ContentAlignment.MiddleLeft,
                RightToLeft       = RightToLeft.Yes,
                Location          = new Point(40, 0),
                Size              = new Size(174, 38),
                FlatStyle         = FlatStyle.Flat,
                BackColor         = Color.Transparent,
                ForeColor         = active ? UiTheme.Navy : UiTheme.TextBody,
                Font              = new Font("Segoe UI", 9.5f, active ? FontStyle.Bold : FontStyle.Regular),
                Cursor            = Cursors.Hand,
                TabStop           = false,
            };
            btn.FlatAppearance.BorderSize = 0;

            pnl.Controls.Add(btn);
            pnl.Controls.Add(badge);
            badge.BringToFront();

            if (active) { _activeFilterPanel = pnl; _activeFilterBtn = btn; }

            string f = label;
            btn.Click   += (s, e) => ApplyFilter(f, pnl, btn);
            pnl.Click   += (s, e) => ApplyFilter(f, pnl, btn);
            badge.Click += (s, e) => ApplyFilter(f, pnl, btn);

            flpFilters.Controls.Add(pnl);
        }

        private void ApplyFilter(string filter, Panel pnl, Button btn)
        {
            if (_activeFilterPanel != null)
            {
                _activeFilterPanel.BackColor = UiTheme.SidebarBg;
                if (_activeFilterBtn is IconButton oldBtn)
                {
                    oldBtn.ForeColor = UiTheme.TextBody;
                    oldBtn.IconColor = UiTheme.TextBody;
                    oldBtn.Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                }
            }

            pnl.BackColor = UiTheme.SidebarItemActiveBg;
            if (btn is IconButton newBtn)
            {
                newBtn.ForeColor = UiTheme.Navy;
                newBtn.IconColor = UiTheme.Navy;
                newBtn.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
            _activeFilterPanel = pnl;
            _activeFilterBtn   = btn;

            _currentPage = 1;
            LoadData(filter);

            // Switch back to orders view when a status filter is clicked
            if (_currentView != pnlOrdersView)
                SwitchView(pnlOrdersView);
        }

        private void LoadData(string statusFilter = "الكل")
        {
            if (_isLoadingData) return;
            _isLoadingData = true;
            _currentStatusFilter = statusFilter;

            try
            {
                dgvOrders.SelectionChanged -= DgvOrders_SelectionChanged;
                dgvOrders.Rows.Clear();

                var all = _deviceService.GetAllDevices();

                _filteredDevices = all.Where(d => {
                    string sAr = MapStatusToArabic(d.Status);
                    return statusFilter == "الكل" || sAr == statusFilter;
                }).ToList();

                int totalCount = _filteredDevices.Count;
                int totalPages = (int)Math.Ceiling(totalCount / (double)_pageSize);
                if (totalPages == 0) totalPages = 1;
                if (_currentPage > totalPages) _currentPage = totalPages;
                if (_currentPage < 1)          _currentPage = 1;

                var pageData = _filteredDevices
                    .Skip((_currentPage - 1) * _pageSize)
                    .Take(_pageSize)
                    .ToList();

                foreach (var d in pageData)
                {
                    string statusAr  = MapStatusToArabic(d.Status);
                    string deviceName = $"{(d.DeviceName ?? "-")} • {(d.Model ?? "-")}";
                    int idx = dgvOrders.Rows.Add(
                        d.ReceiptNumber,
                        d.Customer?.Name ?? "-",
                        deviceName,
                        d.Customer?.Phone ?? "-",
                        d.ReceivedAt.ToString("yyyy/MM/dd"),
                        statusAr);

                    var (bg, fg) = StatusColors(statusAr);
                    var cell = dgvOrders.Rows[idx].Cells["colStatus"];
                    cell.Style.BackColor = bg;
                    cell.Style.ForeColor = fg;
                    cell.Style.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                    cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                lblPagInfo.Text         = $"صفحة {_currentPage} من {totalPages}  |  المجموع: {totalCount}";
                btnPrevPage.Enabled     = _currentPage > 1;
                btnNextPage.Enabled     = _currentPage < totalPages;
                btnPrevPage.IconColor   = btnPrevPage.Enabled ? UiTheme.Navy : Color.Silver;
                btnNextPage.IconColor   = btnNextPage.Enabled ? UiTheme.Navy : Color.Silver;

                if (dgvOrders.Rows.Count > 0)
                    dgvOrders.Rows[0].Selected = true;
            }
            finally
            {
                dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;
                _isLoadingData = false;
            }
        }

        private void DgvOrders_SelectionChanged(object? s, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
                ShowDetail(dgvOrders.SelectedRows[0].Index);
        }

        private void ShowDetail(int gridRowIndex)
        {
            if (gridRowIndex < 0 || gridRowIndex >= dgvOrders.Rows.Count) return;
            _editingIndex = gridRowIndex;

            string receipt = dgvOrders.Rows[gridRowIndex].Cells[0].Value?.ToString() ?? "";
            var d = _filteredDevices.FirstOrDefault(x => x.ReceiptNumber == receipt);
            if (d == null) return;

            valReceipt.Text     = d.ReceiptNumber;
            valClient.Text      = d.Customer?.Name ?? "-";
            valPhone.Text       = d.Customer?.Phone ?? "-";
            valDevice.Text      = d.DeviceName ?? "-";
            valModel.Text       = d.Model ?? "-";
            valFault.Text       = string.IsNullOrEmpty(d.Fault) ? "—" : d.Fault;
            valAccessories.Text = string.IsNullOrEmpty(d.Accessories) ? "—" : d.Accessories;

            _txtClient!.Text = d.Customer?.Name;
            _txtPhone!.Text  = d.Customer?.Phone;
            _txtDevice!.Text = d.DeviceName;
            _txtModel!.Text  = d.Model;
            _txtFault!.Text  = d.Fault;
            _txtAcc!.Text    = d.Accessories;
            _txtCost!.Text   = d.RepairCost?.ToString("0");

            valDateIn.Text  = d.ReceivedAt.ToString("yyyy/MM/dd hh:mm tt");
            valDateOut.Text = d.DeliveredAt?.ToString("yyyy/MM/dd hh:mm tt") ?? "لم يتم التسليم";
            valCost.Text    = d.RepairCost == null ? "—" : $"{d.RepairCost:0} ج";

            pnlWarranty.Visible = d.WarrantyMonths > 0;
            if (d.WarrantyMonths > 0)
                valWarranty.Text = $"{d.WarrantyMonths} شهور";

            string statusAr = MapStatusToArabic(d.Status);
            int si = cmbStatus.Items.IndexOf(statusAr);
            if (si >= 0) cmbStatus.SelectedIndex = si;
            var (cbBg, cbFg) = StatusColors(statusAr);
            cmbStatus.BackColor = cbBg;
            cmbStatus.ForeColor = cbFg;

            dgvParts.Rows.Clear();
            foreach (var sp in d.DeviceSpareParts)
            {
                int rIdx = dgvParts.Rows.Add(sp.SparePart?.Name, sp.QuantityUsed, sp.UnitPrice);
                dgvParts.Rows[rIdx].Tag = sp.Id;
            }
            ResizeParts();
            RecalcParts();

            pnlQR.Invalidate();
        }

        private void WireEvents()
        {
            pnlTitleBar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Fill(e.Graphics, Color.FromArgb(255, 95,  87),  8, 9, 12);
                Fill(e.Graphics, Color.FromArgb(255, 189, 46), 26, 9, 12);
                Fill(e.Graphics, Color.FromArgb(39,  201, 63), 44, 9, 12);
            };

            pnlToolbar.Paint += (s, e) =>
            {
                using var p = new Pen(UiTheme.Border);
                e.Graphics.DrawLine(p, 0, pnlToolbar.Height - 1, pnlToolbar.Width, pnlToolbar.Height - 1);
            };

            pnlSearch.Paint += (s, e) =>
            {
                using var p = new Pen(UiTheme.BorderDefault);
                e.Graphics.DrawRectangle(p, 0, 0, pnlSearch.Width - 1, pnlSearch.Height - 1);
            };

            pnlSidebar.Paint += (s, e) =>
            {
                using var p = new Pen(UiTheme.Border);
                e.Graphics.DrawLine(p, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
            };

            btnNextPage.Click += (s, e) => { _currentPage++; LoadData(_currentStatusFilter); };
            btnPrevPage.Click += (s, e) => { _currentPage--; LoadData(_currentStatusFilter); };

            pnlDetail.Paint += (s, e) =>
            {
                using var p = new Pen(UiTheme.Border);
                e.Graphics.DrawLine(p, 0, 0, 0, pnlDetail.Height);
            };

            pnlDtlHeader.Paint += (s, e) =>
            {
                using var p = new Pen(UiTheme.Border);
                e.Graphics.DrawLine(p, 0, pnlDtlHeader.Height - 1, dgvOrders.Width, pnlDtlHeader.Height - 1);
            };

            boxIn.Paint      += PanelBorder;
            boxOut.Paint     += PanelBorder;
            pnlCost.Paint    += PanelBorder;
            pnlWarranty.Paint += PanelBorder;
            pnlSt.Paint      += PanelBorder;
            pnlParts.Paint   += PanelBorder;
            pnlQR.Paint      += QrPaint;

            dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;

            btnNew.Click += (s, e) =>
            {
                string nextReceipt = _deviceService.GenerateReceiptNumber();
                var form = new ReciptForm(this, nextReceipt, _deviceService);
                form.ShowDialog(this);
            };

            txtSearch.TextChanged += (s, e) =>
            {
                string q = txtSearch.Text.Trim().ToLower();
                foreach (DataGridViewRow row in dgvOrders.Rows)
                {
                    if (string.IsNullOrEmpty(q)) { row.Visible = true; continue; }
                    bool hit = false;
                    foreach (DataGridViewCell cell in row.Cells)
                        if (cell.Value?.ToString()?.ToLower().Contains(q) == true)
                        { hit = true; break; }
                    row.Visible = hit;
                }
            };

            cmbPartSearch.TextChanged += (s, e) =>
            {
                string typed = cmbPartSearch.Text.Trim();
                var found = _dbInventory.FirstOrDefault(i => i.Name.Equals(typed, StringComparison.OrdinalIgnoreCase));
                if (found != null)
                {
                    _selectedPartUnitPrice = found.SellingPrice;
                    numPartPrice.Value = _selectedPartUnitPrice * numPartQty.Value;
                }
            };

            numPartQty.ValueChanged += (s, e) =>
            {
                numPartPrice.Value = _selectedPartUnitPrice * numPartQty.Value;
            };

            cmbPartSearch.SelectedIndexChanged += CmbPartSearch_SelectedIndexChanged;
            btnAddPart.Click   += BtnAddPart_Click;
            dgvParts.CellClick += DgvParts_CellClick;

            cmbStatus.SelectedIndexChanged += (s, e) =>
            {
                if (dgvOrders.SelectedRows.Count == 0) return;
                int idx     = dgvOrders.SelectedRows[0].Index;
                string receipt = dgvOrders.Rows[idx].Cells[0].Value?.ToString() ?? "";
                string selAr   = cmbStatus.SelectedItem?.ToString() ?? "";

                var (bg, fg) = StatusColors(selAr);
                cmbStatus.BackColor = bg;
                cmbStatus.ForeColor = fg;

                _deviceService.UpdateStatus(receipt, selAr);

                var updated = _deviceService.GetDeviceByReceipt(receipt);
                if (updated != null)
                {
                    dgvOrders.Rows[idx].Cells["colStatus"].Value           = selAr;
                    dgvOrders.Rows[idx].Cells["colStatus"].Style.BackColor = bg;
                    dgvOrders.Rows[idx].Cells["colStatus"].Style.ForeColor = fg;
                    valDateOut.Text = updated.DeliveredAt?.ToString("yyyy/MM/dd hh:mm tt") ?? "لم يتم التسليم";

                    int masterIdx = _devices.FindIndex(x => x.ReceiptNumber == receipt);
                    if (masterIdx >= 0) _devices[masterIdx] = updated;

                    int filterIdx = _filteredDevices.FindIndex(x => x.ReceiptNumber == receipt);
                    if (filterIdx >= 0) _filteredDevices[filterIdx] = updated;
                }
                RefreshSidebarCounts();
            };

            btnWA.Click += (s, e) =>
            {
                if (dgvOrders.SelectedRows.Count == 0 || _isLoadingData) return;
                int idx     = dgvOrders.SelectedRows[0].Index;
                string receipt = dgvOrders.Rows[idx].Cells[0].Value?.ToString() ?? "";
                var d = _filteredDevices.FirstOrDefault(x => x.ReceiptNumber == receipt);
                if (d == null) return;
                string url = _waService.GenerateWhatsAppUrl(d);
                if (!string.IsNullOrEmpty(url))
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true });
            };

            btnPr.Click += (s, e) =>
            {
                if (dgvOrders.SelectedRows.Count == 0 || _isLoadingData) return;
                int idx     = dgvOrders.SelectedRows[0].Index;
                string receipt = dgvOrders.Rows[idx].Cells[0].Value?.ToString() ?? "";
                var d = _filteredDevices.FirstOrDefault(x => x.ReceiptNumber == receipt);
                if (d == null) return;
                _printService.PreviewReceipt(d, _receiptSavePath);
            };

            btnEditReceipt.Click += btnEdit_Click;

            Resize += (s, e) =>
            {
                int right = pnlToolbar.Width - 8;
                lblLogoIcon.Location = new Point(right - 32, lblLogoIcon.Location.Y);
                lblLogo.Location     = new Point(right - 32 - lblLogo.Width - 6, lblLogo.Location.Y);
            };
        }

        private void btnEdit_Click(object? sender, EventArgs e) => ToggleEditMode();

        // ── Dashboard Integration ─────────────────────────────────────────────
        /// <summary>
        /// Shows the Dashboard panel (Form1 logic) inside the main content area.
        /// Called when the user clicks "Dashboard" in the sidebar.
        /// </summary>
        private void ShowDashboardView()
        {
            var dashForm = new Form1(_dashboardService);
            var dashPanel = dashForm.BuildDashboardPanel(onGoHome: () => SwitchView(pnlOrdersView));
            SwitchView(dashPanel);
        }

        /// <summary>
        /// Swaps the visible content panel in the main area.
        /// </summary>
        private void SwitchView(Control newView)
        {
            // Hide previous view instead of removing/disposing it so child
            // views (Forms hosted here) can return to the same instance when
            // they call their back logic.
            if (_currentView != null)
            {
                _previousView = _currentView;
                _currentView.Hide();
            }

            newView.Dock = DockStyle.Fill;
            if (!pnlMainContent.Controls.Contains(newView))
                pnlMainContent.Controls.Add(newView);

            _currentView = newView;
            newView.Show();
            newView.BringToFront();
        }

        // ── Parts ─────────────────────────────────────────────────────────────
        private void CmbPartSearch_SelectedIndexChanged(object? s, EventArgs e)
        {
            string selected = cmbPartSearch.Text.Trim();
            var found = _dbInventory.FirstOrDefault(i => i.Name == selected);
            if (found != null)
            {
                _selectedPartUnitPrice = found.SellingPrice;
                numPartPrice.Value     = _selectedPartUnitPrice * numPartQty.Value;
            }
        }

        private void BtnAddPart_Click(object? s, EventArgs e)
        {
            string name  = cmbPartSearch.Text.Trim();
            int    qty   = (int)numPartQty.Value;
            decimal price = numPartPrice.Value;

            if (string.IsNullOrEmpty(name))
            {
                cmbPartSearch.BackColor = Color.FromArgb(255, 235, 235);
                cmbPartSearch.Focus();
                return;
            }
            cmbPartSearch.BackColor = Color.White;

            decimal unitPrice = (qty > 0) ? price / qty : price;
            _deviceService.AddSparePart(valReceipt.Text, name, qty, unitPrice);

            cmbPartSearch.Text  = "";
            numPartQty.Value    = 1;
            numPartPrice.Value  = 0;

            if (dgvOrders.SelectedRows.Count > 0)
                ShowDetail(dgvOrders.SelectedRows[0].Index);

            cmbPartSearch.Focus();
        }

        private void DgvParts_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != dgvParts.Columns["colPartDel"]!.Index) return;
            if (e.RowIndex < 0) return;

            if (dgvParts.Rows[e.RowIndex].Tag is int dpId)
            {
                _deviceService.RemoveSparePart(valReceipt.Text, dpId);
                if (dgvOrders.SelectedRows.Count > 0)
                    ShowDetail(dgvOrders.SelectedRows[0].Index);
            }
        }

        private void RecalcParts()
        {
            decimal subtotal = 0m;
            foreach (DataGridViewRow row in dgvParts.Rows)
            {
                if (row.IsNewRow) continue;
                decimal.TryParse(row.Cells[2].Value?.ToString(), out decimal qty);
                decimal.TryParse(row.Cells[3].Value?.ToString(), out decimal price);
                subtotal += qty * price;
            }

            if (subtotal > 0)
            {
                lblPartsSubtotal.Text    = $"إجمالي تكلفة القطع (داخلي): {subtotal:0} ج";
                lblPartsSubtotal.Visible = true;
            }
            else
            {
                lblPartsSubtotal.Visible = false;
            }
        }

        private void ResizeParts()
        {
            int headerH  = dgvParts.ColumnHeadersHeight;
            int rowH     = dgvParts.RowTemplate.Height;
            int rowCount = dgvParts.Rows.Count;
            int gridH    = headerH + (rowCount * rowH);
            dgvParts.Size    = new Size(dgvParts.Width, gridH);
            pnlParts.Size    = new Size(pnlParts.Width, gridH + pnlPartsFooter.Height + 2);
            ShiftControlsBelow(pnlParts);
        }

        private void ShiftControlsBelow(Control targetCtrl)
        {
            var below = pnlDetailScroll.Controls
                .Cast<Control>()
                .Where(c => c != targetCtrl && c.Top >= targetCtrl.Top + 1)
                .OrderBy(c => c.Top)
                .ToList();

            int nextY = targetCtrl.Bottom + 10;
            foreach (var ctrl in below)
            {
                ctrl.Top = nextY;
                nextY   += ctrl.Height + 10;
            }
        }

        // ── Called by ReciptForm after saving a new device ────────────────────
        public void AddNewDevice(Device device)
        {
            LoadData(_currentStatusFilter);
            RefreshSidebarCounts();
            if (dgvOrders.Rows.Count > 0)
                dgvOrders.Rows[0].Selected = true;
        }

        // ── Backup & Restore ──────────────────────────────────────────────────
        private void DoBackup()
        {
            using var save = new SaveFileDialog { Filter = "Backup File (*.json)|*.json", Title = "حفظ نسخة احتياطية" };
            if (save.ShowDialog() == DialogResult.OK)
            {
                try   { _backupService.Backup(save.FileName, _devices); Notify.Success("تم حفظ النسخة الاحتياطية."); }
                catch (Exception ex) { Notify.Error(ex.Message); }
            }
        }

        private void DoRestore()
        {
            using var open = new OpenFileDialog { Filter = "Backup File (*.json)|*.json", Title = "استرجاع نسخة احتياطية" };
            if (open.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var restored = _backupService.Restore(open.FileName);
                    if (restored != null)
                    {
                        foreach (var d in restored) _deviceService.UpdateDeviceDetails(d);
                        LoadData();
                        Notify.Success("تم استرجاع البيانات.");
                    }
                }
                catch (Exception ex) { Notify.Error(ex.Message); }
            }
        }

        // ── Receipts Folder ───────────────────────────────────────────────────
        private void OpenReceiptsFolder()
        {
            try
            {
                if (!Directory.Exists(_receiptSavePath)) Directory.CreateDirectory(_receiptSavePath);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    { FileName = _receiptSavePath, UseShellExecute = true });
            }
            catch (Exception ex) { Notify.Error("تعذر فتح المجلد:\n" + ex.Message); }
        }

        private void ChangeReceiptsFolder()
        {
            using var dlg = new FolderBrowserDialog { SelectedPath = _receiptSavePath };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _receiptSavePath = dlg.SelectedPath;
                if (_lblSavePath != null) _lblSavePath.Text = _receiptSavePath;
            }
        }

        // ── Edit Mode ─────────────────────────────────────────────────────────
        private void ToggleEditMode()
        {
            _isEditing = !_isEditing;
            btnEditReceipt.Text      = _isEditing ? "حفظ التغييرات" : "تعديل البيانات";
            btnEditReceipt.BackColor = _isEditing ? UiTheme.Success : UiTheme.Navy;
            btnEditReceipt.ForeColor = Color.White;

            ToggleControlPair(valClient,      _txtClient!);
            ToggleControlPair(valPhone,       _txtPhone!);
            ToggleControlPair(valDevice,      _txtDevice!);
            ToggleControlPair(valModel,       _txtModel!);
            ToggleControlPair(valFault,       _txtFault!);
            ToggleControlPair(valAccessories, _txtAcc!);
            ToggleControlPair(valCost,        _txtCost!, true);

            if (!_isEditing && _editingIndex >= 0)
            {
                SaveCurrentEdits();
                Notify.Success("تم حفظ التعديلات.");
            }
        }

        private void ToggleControlPair(Label lbl, TextBox txt, bool cleanCost = false)
        {
            lbl.Visible = !_isEditing;
            txt.Visible =  _isEditing;
            if (_isEditing) 
            {
                string t = lbl.Text == "—" ? "" : lbl.Text;
                if (cleanCost) t = t.Replace(" ج", "").Trim();
                txt.Text = t;
            }
        }

        private void SaveCurrentEdits()
        {
            if (_editingIndex < 0 || _editingIndex >= dgvOrders.Rows.Count) return;
            string receipt = dgvOrders.Rows[_editingIndex].Cells[0].Value?.ToString() ?? "";
            
            var d = _deviceService.GetDeviceByReceipt(receipt);
            if (d == null) return;

            if (d.Customer != null)
            {
                d.Customer.Name  = _txtClient!.Text;
                d.Customer.Phone = _txtPhone!.Text;
            }
            d.DeviceName  = _txtDevice!.Text;
            d.Model       = _txtModel!.Text;
            d.Fault       = _txtFault!.Text;
            d.Accessories = _txtAcc!.Text;

            if (decimal.TryParse(_txtCost!.Text, out decimal rc))
                d.RepairCost = rc;
            else if (string.IsNullOrWhiteSpace(_txtCost!.Text))
                d.RepairCost = null;

            _deviceService.UpdateDeviceDetails(d);
            
            ShowDetail(_editingIndex);
            LoadData(_currentStatusFilter);
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private static void Fill(Graphics g, Color c, int x, int y, int d)
        {
            using var b = new SolidBrush(c);
            g.FillEllipse(b, x, y, d, d);
        }

        private void DgvOrders_StatusCellPaint(object? s, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex != dgvOrders.Columns["colStatus"]!.Index) return;

            string statusAr = e.Value?.ToString() ?? "";
            var (badgeBg, badgeFg) = StatusColors(statusAr);

            // Wipe cell background — respect selection
            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            using (var bg = new SolidBrush(selected ? UiTheme.SidebarItemActiveBg : Color.White))
                e.Graphics.FillRectangle(bg, e.CellBounds);

            // Inner pill geometry
            var cell = e.CellBounds;
            int padX = 12, padY = 9;
            var pill = new Rectangle(
                cell.X + padX,
                cell.Y + padY,
                cell.Width - padX * 2,
                cell.Height - padY * 2);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path  = UiPolish.RoundedRect(pill, pill.Height / 2))
            using (var brush = new SolidBrush(badgeBg))
                e.Graphics.FillPath(brush, path);

            TextRenderer.DrawText(
                e.Graphics, statusAr,
                new Font("Segoe UI", 9f, FontStyle.Bold),
                pill, badgeFg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            e.Handled = true;
        }

        private static void PanelBorder(object? s, PaintEventArgs e)
        {
            if (s is not Panel p) return;
            using var pen = new Pen(UiTheme.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        }

        private void QrPaint(object? s, PaintEventArgs e)
        {
            if (s is not Panel p) return;
            using var border = new Pen(UiTheme.Border);
            e.Graphics.DrawRectangle(border, 0, 0, p.Width - 1, p.Height - 1);

            using var brush = new SolidBrush(Color.Black);
            int seed = valReceipt.Text.GetHashCode();
            var rng  = new Random(seed);
            int cs = 5, m = 4;
            int cols = (p.Width  - m * 2) / cs;
            int rows = (p.Height - m * 2) / cs;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    bool corner = (r < 4 && c < 4) || (r < 4 && c >= cols - 4) || (r >= rows - 4 && c < 4);
                    if (corner || rng.Next(4) == 0)
                        e.Graphics.FillRectangle(brush, m + c*cs, m + r*cs, cs-1, cs-1);
                }
        }

        private static (Color bg, Color fg) StatusColors(string s) => s switch
        {
            "وارد جديد"    => (BgNew,       FgNew),
            "قيد الفحص"    => (BgInspect,   FgInspect),
            "تحت الإصلاح" => (BgRepair,    FgRepair),
            "جاهز"         => (BgReady,     FgReady),
            "تم التسليم"   => (BgDelivered, FgDelivered),
            _              => (Color.White, Color.Black)
        };

        private string MapStatusToArabic(RepairStatus s) => s switch
        {
            RepairStatus.NewArrival       => "وارد جديد",
            RepairStatus.UnderInspection  => "قيد الفحص",
            RepairStatus.UnderRepair      => "تحت الإصلاح",
            RepairStatus.Ready            => "جاهز",
            RepairStatus.Delivered        => "تم التسليم",
            _                             => "وارد جديد"
        };

        private void RefreshSidebarCounts()
        {
            var counts = _deviceService.GetStatusCounts();
            foreach (Control c in flpFilters.Controls)
            {
                if (c is Panel p)
                {
                    var lblCount = p.Controls.OfType<Label>().FirstOrDefault(l => l.Location.X == 4);
                    var btn      = p.Controls.OfType<IconButton>().FirstOrDefault();
                    if (lblCount != null && btn != null)
                        lblCount.Text = counts.GetValueOrDefault(btn.Text, "0");
                }
            }
        }

        private void LoadPartsCombo()
        {
            cmbPartSearch.Items.Clear();
            _dbInventory = _partService.GetInventory();
            foreach (var item in _dbInventory)
                cmbPartSearch.Items.Add(item.Name);
        }

        // Set the logged-in username to display in the sidebar button
        public void SetLoggedInUser(string username)
        {
            if (_btnLogin != null)
            {
                _btnLogin.Text = $"  {username}";
            }
        }
    }
}

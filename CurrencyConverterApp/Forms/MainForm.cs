using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly string _username;
        private readonly IRateRepository _rateRepository;
        private readonly IConversionService _conversionService;
        private readonly IFavoriteService _favoriteService;

        private ComboBox _cmbFrom;
        private ComboBox _cmbTo;
        private TextBox _txtAmount;
        private DateTimePicker _dtpConvertDate;
        private CheckBox _chkUseSpecificDate;
        private Button _btnConvert;
        private Label _lblResult;
        private Label _lblUnitRate;

        private ListBox _lstFavorites;
        private ComboBox _cmbFavoriteCurrency;
        private Button _btnAddFavorite;
        private Button _btnRemoveFavorite;
        private Button _btnUseFavoriteAsTarget;

        private ComboBox _cmbHistoryCurrency;
        private DateTimePicker _dtpStartDate;
        private DateTimePicker _dtpEndDate;
        private Button _btnAnalyze;
        private DataGridView _dgvHistory;
        private Label _lblStatsSummary;

        public MainForm(
            string username,
            IRateRepository rateRepository,
            IConversionService conversionService,
            IFavoriteService favoriteService)
        {
            _username = string.IsNullOrWhiteSpace(username) ? "guest" : username.Trim();
            _rateRepository = rateRepository ?? throw new ArgumentNullException(nameof(rateRepository));
            _conversionService = conversionService ?? throw new ArgumentNullException(nameof(conversionService));
            _favoriteService = favoriteService ?? throw new ArgumentNullException(nameof(favoriteService));

            BuildMainUi();
            LoadInitialData();
        }

        private void BuildMainUi()
        {
            this.Text = $"Currency Converter - المستخدم: {_username}";
            this.Size = new Size(1060, 680);
            this.MinimumSize = new Size(980, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(24, 26, 32);
            this.ForeColor = Color.White;

            var lblHeader = new Label
            {
                Text = $"محول العملات والتحليل التاريخي  |  المستخدم: {_username}",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 14),
                Size = new Size(980, 30)
            };
            this.Controls.Add(lblHeader);

        
            var grpConvert = new GroupBox
            {
                Text = "تحويل العملات",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 52),
                Size = new Size(640, 235)
            };

            var lblAmount = new Label { Text = "المبلغ:", Location = new Point(18, 34), Size = new Size(80, 22), Font = new Font("Segoe UI", 9.5F) };
            _txtAmount = new TextBox { Text = "100", Location = new Point(105, 31), Size = new Size(140, 26), Font = new Font("Segoe UI", 10F) };

            var lblFrom = new Label { Text = "من عملة:", Location = new Point(265, 34), Size = new Size(75, 22), Font = new Font("Segoe UI", 9.5F) };
            _cmbFrom = new ComboBox { Location = new Point(345, 31), Size = new Size(105, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };

            var lblTo = new Label { Text = "إلى عملة:", Location = new Point(465, 34), Size = new Size(75, 22), Font = new Font("Segoe UI", 9.5F) };
            _cmbTo = new ComboBox { Location = new Point(540, 31), Size = new Size(80, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };

            _chkUseSpecificDate = new CheckBox
            {
                Text = "تحديد تاريخ محدد:",
                Location = new Point(18, 72),
                Size = new Size(145, 24),
                Font = new Font("Segoe UI", 9.5F)
            };
            _chkUseSpecificDate.CheckedChanged += (s, e) => _dtpConvertDate.Enabled = _chkUseSpecificDate.Checked;

            _dtpConvertDate = new DateTimePicker
            {
                Location = new Point(170, 70),
                Size = new Size(155, 26),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd",
                Enabled = false
            };

            _btnConvert = new Button
            {
                Text = "تحويل الآن",
                Location = new Point(345, 68),
                Size = new Size(150, 32),
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnConvert.FlatAppearance.BorderSize = 0;
            _btnConvert.Click += BtnConvert_Click;

            _lblResult = new Label
            {
                Text = "النتيجة: —",
                Location = new Point(18, 118),
                Size = new Size(600, 38),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(74, 222, 128)
            };

            _lblUnitRate = new Label
            {
                Text = "سعر الصرف والتاريخ: —",
                Location = new Point(18, 162),
                Size = new Size(600, 26),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.LightGray
            };

            grpConvert.Controls.AddRange(new Control[]
            {
                lblAmount, _txtAmount, lblFrom, _cmbFrom, lblTo, _cmbTo,
                _chkUseSpecificDate, _dtpConvertDate, _btnConvert, _lblResult, _lblUnitRate
            });
            this.Controls.Add(grpConvert);

            var grpFavorites = new GroupBox
            {
                Text = "العملات المفضلة",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(675, 52),
                Size = new Size(350, 235)
            };

            _cmbFavoriteCurrency = new ComboBox
            {
                Location = new Point(16, 32),
                Size = new Size(110, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };

            _btnAddFavorite = new Button
            {
                Text = "إضافة",
                Location = new Point(134, 31),
                Size = new Size(92, 28),
                BackColor = Color.FromArgb(34, 197, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnAddFavorite.FlatAppearance.BorderSize = 0;
            _btnAddFavorite.Click += BtnAddFavorite_Click;

            _btnRemoveFavorite = new Button
            {
                Text = "حذف",
                Location = new Point(234, 31),
                Size = new Size(98, 28),
                BackColor = Color.FromArgb(239, 68, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnRemoveFavorite.FlatAppearance.BorderSize = 0;
            _btnRemoveFavorite.Click += BtnRemoveFavorite_Click;

            _lstFavorites = new ListBox
            {
                Location = new Point(16, 70),
                Size = new Size(316, 112),
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(36, 39, 48),
                ForeColor = Color.White
            };

            _btnUseFavoriteAsTarget = new Button
            {
                Text = "تعيين المحددة كعملة هدف للتحويل",
                Location = new Point(16, 190),
                Size = new Size(316, 30),
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnUseFavoriteAsTarget.FlatAppearance.BorderSize = 0;
            _btnUseFavoriteAsTarget.Click += BtnUseFavoriteAsTarget_Click;

            grpFavorites.Controls.AddRange(new Control[]
            {
                _cmbFavoriteCurrency, _btnAddFavorite, _btnRemoveFavorite, _lstFavorites, _btnUseFavoriteAsTarget
            });
            this.Controls.Add(grpFavorites);

            var grpHistory = new GroupBox
            {
                Text = "التحليل التاريخي للعملة",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 300),
                Size = new Size(1005, 325)
            };

            var lblHistCurr = new Label { Text = "العملة:", Location = new Point(18, 34), Size = new Size(55, 22), Font = new Font("Segoe UI", 9.5F) };
            _cmbHistoryCurrency = new ComboBox { Location = new Point(78, 31), Size = new Size(105, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };

            var lblFromDate = new Label { Text = "من تاريخ:", Location = new Point(200, 34), Size = new Size(65, 22), Font = new Font("Segoe UI", 9.5F) };
            _dtpStartDate = new DateTimePicker { Location = new Point(270, 31), Size = new Size(135, 26), Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd" };

            var lblToDate = new Label { Text = "إلى تاريخ:", Location = new Point(420, 34), Size = new Size(65, 22), Font = new Font("Segoe UI", 9.5F) };
            _dtpEndDate = new DateTimePicker { Location = new Point(490, 31), Size = new Size(135, 26), Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd" };

            _btnAnalyze = new Button
            {
                Text = "تحليل البيانات",
                Location = new Point(645, 29),
                Size = new Size(140, 30),
                BackColor = Color.FromArgb(14, 165, 233),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnAnalyze.FlatAppearance.BorderSize = 0;
            _btnAnalyze.Click += BtnAnalyze_Click;

            _lblStatsSummary = new Label
            {
                Text = "أقل سعر: —  |  أعلى سعر: —  |  المتوسط: —  |  عدد الأيام: —",
                Location = new Point(18, 70),
                Size = new Size(965, 28),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(250, 204, 21)
            };

            _dgvHistory = new DataGridView
            {
                Location = new Point(18, 104),
                Size = new Size(968, 202),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(36, 39, 48),
                ForeColor = Color.Black,
                RowHeadersVisible = false
            };

            grpHistory.Controls.AddRange(new Control[]
            {
                lblHistCurr, _cmbHistoryCurrency, lblFromDate, _dtpStartDate,
                lblToDate, _dtpEndDate, _btnAnalyze, _lblStatsSummary, _dgvHistory
            });
            this.Controls.Add(grpHistory);
        }

        private void LoadInitialData()
        {
            var currencies = _rateRepository.GetAvailableCurrencies()?.ToList() ?? new List<string>();
            if (currencies.Count == 0)
            {
                currencies = new List<string> { "USD", "EUR", "GBP", "SAR", "AED" };
            }

            _cmbFrom.DataSource = new List<string>(currencies);
            _cmbTo.DataSource = new List<string>(currencies);
            _cmbFavoriteCurrency.DataSource = new List<string>(currencies);
            _cmbHistoryCurrency.DataSource = new List<string>(currencies);

            if (currencies.Contains("USD")) _cmbFrom.SelectedItem = "USD";
            if (currencies.Contains("SAR")) _cmbTo.SelectedItem = "SAR";
            else if (currencies.Count > 1) _cmbTo.SelectedIndex = 1;

            if (currencies.Contains("SAR")) _cmbHistoryCurrency.SelectedItem = "SAR";

            var allRecords = _rateRepository.GetAllRecords();
            if (allRecords != null && allRecords.Count > 0)
            {
                DateTime minDate = allRecords.Min(r => r.Date);
                DateTime maxDate = allRecords.Max(r => r.Date);

                if (minDate != DateTime.MinValue && maxDate != DateTime.MinValue)
                {
                    _dtpStartDate.Value = minDate;
                    _dtpEndDate.Value = maxDate;
                    _dtpConvertDate.Value = maxDate;
                }
            }

            RefreshFavoritesList();
            RunHistoryAnalysis();
        }

        private void RefreshFavoritesList()
        {
            var favs = _favoriteService.GetFavorites(_username);
            _lstFavorites.DataSource = null;
            _lstFavorites.DataSource = favs.ToList();
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(_txtAmount.Text?.Trim(), out decimal amount) || amount < 0m)
                {
                    MessageBox.Show("يرجى إدخال مبلغ رقمي صحيح أكبر من أو يساوي صفر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string fromCurr = _cmbFrom.SelectedItem?.ToString();
                string toCurr = _cmbTo.SelectedItem?.ToString();
                DateTime? targetDate = _chkUseSpecificDate.Checked ? _dtpConvertDate.Value.Date : (DateTime?)null;

                var result = _conversionService.Convert(fromCurr, toCurr, amount, targetDate);

                _lblResult.Text = $"النتيجة: {result.Amount:N2} {result.FromCurrency} = {result.ConvertedAmount:N4} {result.ToCurrency}";
                _lblUnitRate.Text = $"سعر الوحدة: 1 {result.FromCurrency} = {result.UnitRate:N6} {result.ToCurrency}  |  تاريخ السعر: {result.LatestDateFormatted}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر إتمام التحويل: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddFavorite_Click(object sender, EventArgs e)
        {
            string selected = _cmbFavoriteCurrency.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selected))
                return;

            if (_favoriteService.AddFavorite(_username, selected))
            {
                RefreshFavoritesList();
            }
            else
            {
                MessageBox.Show($"العملة {selected} موجودة مسبقاً في المفضلة.", "معلومة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRemoveFavorite_Click(object sender, EventArgs e)
        {
            string selected = _lstFavorites.SelectedItem?.ToString() ?? _cmbFavoriteCurrency.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selected))
                return;

            if (_favoriteService.RemoveFavorite(_username, selected))
            {
                RefreshFavoritesList();
            }
        }

        private void BtnUseFavoriteAsTarget_Click(object sender, EventArgs e)
        {
            string selected = _lstFavorites.SelectedItem?.ToString();
            if (!string.IsNullOrWhiteSpace(selected) && _cmbTo.Items.Contains(selected))
            {
                _cmbTo.SelectedItem = selected;
            }
        }

        private void BtnAnalyze_Click(object sender, EventArgs e)
        {
            RunHistoryAnalysis();
        }

        private void RunHistoryAnalysis()
        {
            try
            {
                string currency = _cmbHistoryCurrency.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(currency))
                    return;

                DateTime start = _dtpStartDate.Value.Date;
                DateTime end = _dtpEndDate.Value.Date;

                if (end < start)
                {
                    MessageBox.Show("تاريخ النهاية يجب أن يكون أكبر من أو يساوي تاريخ البداية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                HistoricalStats stats = _conversionService.GetHistoricalStats(currency, start, end);

                var rows = stats.Points.Select(p => new
                {
                    Date = p.Date.ToString("yyyy-MM-dd"),
                    Currency = stats.CurrencyCode,
                    Rate = p.Rate
                }).ToList();

                _dgvHistory.DataSource = rows;

                if (stats.DaysCount > 0)
                {
                    _lblStatsSummary.Text =
                        $"أقل سعر: {stats.MinRate:N6}  |  أعلى سعر: {stats.MaxRate:N6}  |  المتوسط: {stats.AverageRate:N6}  |  عدد الأيام: {stats.DaysCount}";
                }
                else
                {
                    _lblStatsSummary.Text = "لا توجد بيانات ضمن الفترة المحددة.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر إجراء التحليل التاريخي: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
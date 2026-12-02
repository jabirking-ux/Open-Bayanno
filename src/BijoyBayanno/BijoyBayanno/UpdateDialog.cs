using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace BijoyBayanno;

/// <summary>
/// Flat, theme-aware "What's new" dialog. Shows the current and latest versions,
/// the published date and the release notes, and opens the release page on demand.
/// When GitHub cannot be reached it can fall back to the cached last check.
/// </summary>
internal sealed class UpdateDialog : Form, IThemeAwareForm
{
    private readonly bool _useCacheOnFailure;
    private ReleaseInfo _info;
    private bool _statusIsWarning;

    private Panel _header;
    private Panel _accent;
    private Panel _infoCard;
    private Panel _footer;
    private Label _title;
    private Label _subtitle;
    private Label _current;
    private Label _latest;
    private Label _published;
    private Label _status;
    private TextBox _notes;
    private ProgressBar _progress;
    private Button _refresh;
    private Button _download;
    private Button _close;
    private CancellationTokenSource _cts;

    private UpdateDialog(bool useCacheOnFailure)
    {
        _useCacheOnFailure = useCacheOnFailure;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        Text = "What's new in Bijoy Bayanno";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = false;
        ClientSize = new Size(560, 430);
        KeyPreview = true;
        Load += UpdateDialog_Load;
        KeyDown += UpdateDialog_KeyDown;
        BuildUi();
    }

    internal static void Show(Form owner, bool useCacheOnFailure)
    {
        using (UpdateDialog dialog = new UpdateDialog(useCacheOnFailure))
        {
            dialog.LoadInfo();
            dialog.ShowDialog(owner);
        }
    }

    private void UpdateDialog_Load(object sender, EventArgs e)
    {
        UiTheme.Round(this, 12);
        Paint += UiTheme.DrawFormBorder;
        Theme.Apply(this);
        ApplyVisualTheme();
    }

    private static Label NewLabel(string text, int x, int y, int width, int height, Font font, bool muted)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = font,
            BackColor = Color.Transparent,
            ForeColor = muted ? UiTheme.Muted : UiTheme.Text
        };
    }

    private void BuildUi()
    {
        _header = new Panel { Location = new Point(0, 0), Size = new Size(560, 62) };
        UiTheme.EnableDrag(_header, this);
        _title = NewLabel("What's new in Bijoy Bayanno", 26, 12, 500, 26, UiTheme.TitleFont, false);
        _subtitle = NewLabel("Release notes from GitHub", 27, 39, 500, 18, UiTheme.BodyFont, true);
        _header.Controls.Add(_title);
        _header.Controls.Add(_subtitle);
        UiTheme.EnableDrag(_title, this);
        UiTheme.EnableDrag(_subtitle, this);
        _accent = new Panel { Location = new Point(0, 62), Size = new Size(560, 3) };

        _infoCard = new Panel { Location = new Point(24, 76), Size = new Size(512, 90) };
        _infoCard.Paint += UiTheme.DrawBorder;
        _infoCard.Controls.Add(NewLabel("Current version", 14, 9, 130, 18, UiTheme.BodyFont, true));
        _infoCard.Controls.Add(NewLabel("Latest version", 14, 35, 130, 18, UiTheme.BodyFont, true));
        _infoCard.Controls.Add(NewLabel("Published", 14, 61, 130, 18, UiTheme.BodyFont, true));
        _current = NewLabel("...", 150, 9, 330, 18, UiTheme.BodyFont, false);
        _latest = NewLabel("...", 150, 35, 330, 18, UiTheme.BodyFont, false);
        _published = NewLabel("...", 150, 61, 330, 18, UiTheme.BodyFont, false);
        _infoCard.Controls.Add(_current);
        _infoCard.Controls.Add(_latest);
        _infoCard.Controls.Add(_published);

        _status = NewLabel("", 24, 174, 512, 22, UiTheme.SmallFont, true);

        _notes = new TextBox
        {
            Location = new Point(24, 204),
            Size = new Size(512, 170),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.None,
            WordWrap = true,
            Font = UiTheme.BodyFont,
            Text = ""
        };

        _progress = new ProgressBar
        {
            Location = new Point(24, 378),
            Size = new Size(512, 6),
            Minimum = 0,
            Maximum = 100,
            Visible = false
        };

        _footer = new Panel { Location = new Point(0, 388), Size = new Size(560, 42) };
        _refresh = new Button { Location = new Point(24, 7), Size = new Size(100, 28), Text = "Refresh" };
        _download = new Button { Location = new Point(312, 7), Size = new Size(148, 28), Text = "View release page" };
        _close = new Button { Location = new Point(468, 7), Size = new Size(68, 28), Text = "Close" };
        _refresh.Click += (s, e) => LoadInfo();
        _download.Click += Download_Click;
        _close.Click += (s, e) => Close();
        FormClosing += (s, e) => { if (_cts != null) _cts.Cancel(); };
        _footer.Controls.Add(_refresh);
        _footer.Controls.Add(_download);
        _footer.Controls.Add(_close);

        Controls.Add(_header);
        Controls.Add(_accent);
        Controls.Add(_infoCard);
        Controls.Add(_status);
        Controls.Add(_notes);
        Controls.Add(_progress);
        Controls.Add(_footer);
    }

    private void LoadInfo()
    {
        Cursor previous = Cursor.Current;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
            ReleaseInfo found = Updater.FetchLatest();
            bool cached = false;
            if (found == null && _useCacheOnFailure)
            {
                found = Updater.GetCached();
                cached = found != null;
            }
            _info = found;

            _current.Text = Updater.CurrentVersion;
            _latest.Text = found == null ? "unknown" : found.Tag;
            _published.Text = found == null || string.IsNullOrEmpty(found.Published) ? "unknown" : found.Published;
            bool newer = found != null && !cached && Updater.IsNewer(found);
            _download.Text = newer ? "Download update" : "View release page";
            _download.Enabled = found != null;

            _statusIsWarning = found == null || cached;
            if (found == null)
            {
                _status.Text = "Couldn't reach GitHub. Check your connection and try again.";
                _notes.Text = "Release notes are unavailable while offline. Use Refresh once you are back online.";
            }
            else
            {
                _notes.Text = string.IsNullOrWhiteSpace(found.Notes)
                    ? "No release notes were provided for this version."
                    : found.Notes;
                if (cached)
                    _status.Text = "Couldn't reach GitHub - showing cached details from your last check.";
                else
                    _status.Text = Updater.IsNewer(found)
                        ? "A newer version is available."
                        : "You are up to date with the latest release.";
            }
            ApplyVisualTheme();
        }
        finally
        {
            Cursor.Current = previous;
        }
    }

    private async void Download_Click(object sender, EventArgs e)
    {
        if (_info == null) return;
        if (!Updater.IsNewer(_info) || string.IsNullOrEmpty(_info.DownloadUrl))
        {
            Updater.OpenRelease(_info);
            return;
        }
        _refresh.Enabled = false;
        _download.Enabled = false;
        _progress.Value = 0;
        _progress.Visible = true;
        _statusIsWarning = false;
        _status.Text = "Downloading update...";
        _status.ForeColor = UiTheme.Muted;
        _cts = new CancellationTokenSource();
        try
        {
            bool ok = await Updater.DownloadAndInstallAsync(_info, pct =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                BeginInvoke((Action)(() =>
                {
                    if (IsDisposed) return;
                    _progress.Value = Math.Max(0, Math.Min(100, pct));
                    _status.Text = "Downloading update... " + pct + "%";
                }));
            }, _cts.Token);
            if (ok)
            {
                Application.Exit();
                return;
            }
            Updater.OpenRelease(_info);
        }
        catch (OperationCanceledException)
        {
            _status.Text = "Download cancelled.";
        }
        catch (Exception)
        {
            _statusIsWarning = true;
            _status.Text = "Download failed. Opening release page...";
            _status.ForeColor = Theme.IsDark ? Color.FromArgb(240, 180, 110) : Color.FromArgb(155, 92, 25);
            Updater.OpenRelease(_info);
        }
        finally
        {
            if (!IsDisposed)
            {
                _progress.Visible = false;
                _refresh.Enabled = true;
                _download.Enabled = _info != null;
            }
        }
    }

    private void UpdateDialog_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            Close();
        }
    }

    public void ApplyVisualTheme()
    {
        if (_header == null) return;
        BackColor = UiTheme.Back;
        ForeColor = UiTheme.Text;
        _header.BackColor = UiTheme.Surface;
        _accent.BackColor = UiTheme.Accent;
        _infoCard.BackColor = UiTheme.Surface;
        _footer.BackColor = UiTheme.Surface;
        _title.ForeColor = UiTheme.Text;
        _subtitle.ForeColor = UiTheme.Muted;
        _current.ForeColor = UiTheme.Text;
        _latest.ForeColor = UiTheme.Text;
        _published.ForeColor = UiTheme.Text;
        _status.ForeColor = _statusIsWarning
            ? (Theme.IsDark ? Color.FromArgb(240, 180, 110) : Color.FromArgb(155, 92, 25))
            : UiTheme.Muted;
        _notes.BackColor = UiTheme.SurfaceAlt;
        _notes.ForeColor = UiTheme.Text;
        UiTheme.FlatButton(_refresh, false);
        UiTheme.FlatButton(_download, true);
        UiTheme.FlatButton(_close, false);
        _download.Enabled = _info != null;
        Invalidate(true);
    }
}
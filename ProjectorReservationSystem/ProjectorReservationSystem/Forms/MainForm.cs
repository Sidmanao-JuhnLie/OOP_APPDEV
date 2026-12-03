using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ProjectorReservationSystem.Controls;
using ProjectorReservationSystem.Helpers;
using ProjectorReservationSystem.Pages;
using ProjectorReservationSystem.DataAccess;
using ProjectorReservationSystem.Models;

namespace ProjectorReservationSystem.Forms
{
    public partial class MainForm : Form
    {
        private readonly RoundedButton[] _navButtons;
        private readonly Dictionary<Type, UserControl> _pages = new Dictionary<Type, UserControl>();

        /// <summary>
        /// Raised when the user clicks "Log out". Subscribe to it from wherever the LoginForm is created
        /// (e.g. show a new LoginForm). If nobody subscribes, the main window simply closes.
        /// </summary>
        public event EventHandler? LogoutRequested;

        /// <summary>
        /// Raised when the bell is clicked, before the notification popup is shown. A subscriber fills the popup
        /// with real notifications via popup.AddNotification(...). If nobody subscribes, sample notifications
        /// from the mockup are shown instead (TODO: remove AddSampleNotifications when real data exists).
        /// </summary>
        public event EventHandler<NotificationPopup>? NotificationsOpening;

        private NotificationPopup? _popup;
        private Label? _lblNoDecisions;
        private long _popupClosedTick;

        public MainForm()
        {
            InitializeComponent();
            NotificationsOpening += OnNotificationsOpening;      // the bell now uses real data

            AppEvents.DataChanged += UpdateBellBadge;            // badge updates after every change
            FormClosed += (s, e) => AppEvents.DataChanged -= UpdateBellBadge;
            //LoadRecentDecisions();
            _navButtons = new[] { btnNavDashboard, btnNavReservations, btnNavEquipment, btnNavHistory };
            AppEvents.DataChanged += LoadRecentDecisions;
            UpdateBellBadge();
            FormClosed += (s, e) => AppEvents.DataChanged -= LoadRecentDecisions;
            
        }
        public void UpdateBellBadge()
        {
            User? user = Session.CurrentUser;
            if (user == null) return;

            List<Reservation> all = new ReservationRepository().GetAll(user.IsAdmin() ? null : user.Id);

            int count = user.IsAdmin()
                ? all.Count(r => r.Status == "Pending")          // admin: requests waiting for a decision
                : all.Count(r => r.IsUnread);                    // user: decisions not seen yet

            SetUnreadNotifications(count);                       // existing method of MainForm
        }

        // runs when the bell is clicked, fills the popup before it is shown
        private void OnNotificationsOpening(object? sender, NotificationPopup popup)
        {
            User? user = Session.CurrentUser;
            if (user == null) return;

            var repo = new ReservationRepository();

            if (user.IsAdmin())
            {
                List<Reservation> pending = repo.GetAll().Where(r => r.Status == "Pending").Take(8).ToList();
                foreach (Reservation r in pending)
                {
                    popup.AddNotification(ActivityKind.Returned,
                        r.BorrowerName + " requested " + r.ProjectorCode, TimeAgo(r.UpdatedAt), true);
                }
            }
            else
            {
                List<Reservation> decisions = repo.GetAll(user.Id)
                    .Where(r => r.Status != "Pending")
                    .OrderByDescending(r => r.UpdatedAt)
                    .Take(8)
                    .ToList();

                foreach (Reservation r in decisions)
                {
                    popup.AddNotification(StatusToKind(r.Status),
                        r.ProjectorCode + " request " + r.Status.ToLower(), TimeAgo(r.UpdatedAt), r.IsUnread);
                }

                repo.MarkAllSeen(user.Id);        // they are being shown now, so they count as read
                SetUnreadNotifications(0);
            }

            if (popup.Count == 0)
            {
                popup.AddNotification(ActivityKind.Returned, "No notifications yet", "", false);
            }
        }

        // ---------------------------------------------------------------------
        // Public API used by the rest of the application to fill the right panel.
        // The Designer shows sample values from the mockup ("Alex Rivera", counts, decisions);
        // replace them by calling these once the real data / logged-in user is available.
        // ---------------------------------------------------------------------

        public void SetCurrentUser(string fullName, string role)
        {
            lblUserName.Text = fullName;
            lblUserRole.Text = role;
            badgeAvatar.Text = GetInitials(fullName);
        }

        public void SetMyRequests(int pending, int approved)
        {
            lblMyPendingVal.Text = pending.ToString();
            lblMyApprovedVal.Text = approved.ToString();
        }

        public void SetUnreadNotifications(int count)
        {
            badgeNotif.Text = count > 9 ? "9+" : count.ToString();               // no number, just a red dot
            badgeNotif.Visible = count > 0;     // the dot shows only when there is something new
        }

        private static string GetInitials(string name)
        {
            var parts = (name ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "?";
            if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpperInvariant();
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        // ---------------------------------------------------------------------
        // Navigation
        // ---------------------------------------------------------------------

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowPage<DashBoardPage>(btnNavDashboard, "Overview");
            LoadRecentDecisions();       // replaces the template rows and counts with real data
            UpdateBellBadge();           // shows the red badge if there is something new (replaces SetUnreadNotifications(0))
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            ShowPage<DashBoardPage>(btnNavDashboard, "Overview");
        }

        private void btnNavReservations_Click(object sender, EventArgs e)
        {
            ShowPage<ReservationsPage>(btnNavReservations, "Reservations");
        }

        private void btnNavEquipment_Click(object sender, EventArgs e)
        {
            ShowPage<EquipmentPage>(btnNavEquipment, "Equipment");
        }

        private void btnNavHistory_Click(object sender, EventArgs e)
        {
            ShowPage<HistoryPage>(btnNavHistory, "History");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var handler = LogoutRequested;
            if (handler == null)
            {
                Close();
            }
            else
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void btnCloseApp_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ---------------------------------------------------------------------
        // Notifications popup (mockup page 5)
        // ---------------------------------------------------------------------

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            // Clicking the bell while the popup is open: the popup already closed itself when it lost focus
            // (mouse-down), so ignore the click that follows, which makes the bell behave like a toggle.
            if (_popup != null && !_popup.IsDisposed)
            {
                _popup.Close();
                return;
            }
            if (Environment.TickCount64 - _popupClosedTick < 300)
            {
                return;
            }

            var popup = new NotificationPopup();
            var handler = NotificationsOpening;
            if (handler != null)
            {
                handler(this, popup);
            }
            else
            {

            }

            popup.FormClosed += (s, args) =>
            {
                _popupClosedTick = Environment.TickCount64;
                _popup = null;
            };
            _popup = popup;
            popup.ShowBelow(this, btnNotifications);
        }



        /// <summary>Shows a page inside the center canvas (each page is created once and reused).</summary>
        private void ShowPage<T>(RoundedButton activeNav, string title) where T : UserControl, new()
        {
            if (!_pages.TryGetValue(typeof(T), out var page))
            {
                page = new T { Dock = DockStyle.Fill, BackColor = Theme.Canvas };
                _pages[typeof(T)] = page;
            }

            pnlPageHost.SuspendLayout();
            pnlPageHost.Controls.Clear();   // pages are cached, so Clear() does not lose them
            pnlPageHost.Controls.Add(page);
            pnlPageHost.ResumeLayout(true);

            lblPageTitle.Text = title;
            SetActiveNav(activeNav);
        }

        private void SetActiveNav(RoundedButton active)
        {
            foreach (var button in _navButtons)
            {
                bool isActive = button == active;
                button.BackColor = isActive ? Theme.BrandSoft : Theme.Surface;
                button.HoverColor = isActive ? Theme.BrandSoft : Theme.Canvas;
                button.ForeColor = isActive ? Theme.Brand : Theme.InkMuted;
                button.Font = isActive ? Theme.BodyBold : Theme.Body;
            }
        }

        private void btnMore_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNewReservation_Click(object sender, EventArgs e)
        {
            using var form = new ReserveForm();
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();      // show the new row
            }
        }

        // TODO (not wired yet, because no matching screens/logic exist in the project):
        //   btnNewReservation  -> open the "new reservation" flow
        //   btnSettings, btnMore, txtSearch -> settings / more menu / search

        public void LoadRecentDecisions()
        {
            User? user = Session.CurrentUser;
            if (user == null) return;

            List<Reservation> all = new ReservationRepository().GetAll(user.IsAdmin() ? null : user.Id);

            int myPending = all.Count(r => r.UserId == user.Id && r.Status == "Pending");
            int myApproved = all.Count(r => r.UserId == user.Id && r.Status == "Approved");
            SetMyRequests(myPending, myApproved);

            List<Reservation> decisions = all
                .Where(r => r.Status != "Pending")
                .OrderByDescending(r => r.UpdatedAt)
                .Take(3)
                .ToList();

            lblToday.Text = "Latest";
            lblYesterday.Visible = false;
            pnlDivider.Visible = false;
            rowReturned.Top = rowRejected.Bottom + (rowRejected.Top - rowApproved.Bottom);

            ActivityRow[] rows = { rowApproved, rowRejected, rowReturned };
            for (int i = 0; i < rows.Length; i++)
            {
                bool has = i < decisions.Count;
                rows[i].Visible = has;
                if (!has)
                {
                    // wipe any leftover text so old/template values can never show again
                    rows[i].Title = rows[i].Subtitle = rows[i].TimeText = "";
                    continue;
                }

                Reservation r = decisions[i];
                rows[i].Kind = StatusToKind(r.Status);
                rows[i].Title = r.ProjectorCode + " request";
                rows[i].Subtitle = r.Status;
                rows[i].TimeText = TimeAgo(r.UpdatedAt);
            }

            // empty state
            if (_lblNoDecisions == null)
            {
                _lblNoDecisions = new Label
                {
                    Text = "No decisions yet",
                    AutoSize = true,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(107, 107, 138),
                    Font = new Font("Segoe UI", 9F),
                    Location = new Point(rowApproved.Left, rowApproved.Top + 8)
                };
                pnlRight.Controls.Add(_lblNoDecisions);
            }
            _lblNoDecisions.Visible = decisions.Count == 0;
            _lblNoDecisions.BringToFront();
        }

        private static ActivityKind StatusToKind(string status)
        {
            if (status == "Rejected") return ActivityKind.Rejected;
            if (status == "Returned") return ActivityKind.Returned;
            return ActivityKind.Approved;                    // Approved and In Use
        }

        private static string TimeAgo(DateTime when)
        {
            TimeSpan span = DateTime.Now - when;
            if (span.TotalMinutes < 1) return "Just now";
            if (span.TotalHours < 1) return (int)span.TotalMinutes + " min ago";
            if (span.TotalDays < 1) return (int)span.TotalHours + " hr ago";
            if (span.TotalDays < 2) return "Yesterday";
            return when.ToString("MMM d");
        }

        private void pnlRight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlTopBar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

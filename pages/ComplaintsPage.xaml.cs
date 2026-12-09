using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GameCatalogue_KP.pages
{
    public partial class ComplaintsPage : Page
    {
        public ComplaintsPage()
        {
            InitializeComponent();
            LoadComplaints();
        }

        private void LoadComplaints()
        {
            // Все жалобы (можно фильтровать по статусу)
            var complaints = Core.Context.Complaints
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            ComplaintsList.ItemsSource = complaints.Select(c => new
            {
                c.ID,
                c.Reason,
                c.CreatedAt,
                StatusId = c.StatusID,
                StatusName = GetStatusName(c.StatusID),
                GameName = GetGameName(c.GameID),
                UserName = GetUserName(c.UserID)
            }).ToList();
        }

        private string GetStatusName(int statusId)
        {
            switch (statusId)
            {
                case 1: return "Новая";
                case 2: return "Рассмотрена";
                case 3: return "Отклонена";
                default: return "—";
            }
        }

        private string GetGameName(int? gameId)
        {
            if (!gameId.HasValue) return "—";
            var game = Core.Context.Games.FirstOrDefault(g => g.ID == gameId.Value);
            return game?.Name ?? "—";
        }

        private string GetUserName(int userId)
        {
            var user = Core.Context.Users.FirstOrDefault(u => u.ID == userId);
            return user?.Name ?? "—";
        }

        private void ResolveComplaint_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int complaintId)
            {
                var complaint = Core.Context.Complaints.FirstOrDefault(c => c.ID == complaintId);
                if (complaint != null)
                {
                    complaint.StatusID = 2; // Рассмотрена
                    Core.Context.SaveChanges();
                    MessageBox.Show("Жалоба рассмотрена");
                    LoadComplaints();
                }
            }
        }

        private void RejectComplaint_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int complaintId)
            {
                var result = MessageBox.Show(
                    "Отклонить жалобу?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var complaint = Core.Context.Complaints.FirstOrDefault(c => c.ID == complaintId);
                    if (complaint != null)
                    {
                        complaint.StatusID = 3; // Отклонена
                        Core.Context.SaveChanges();
                        MessageBox.Show("Жалоба отклонена");
                        LoadComplaints();
                    }
                }
            }
        }
    }
}
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GameCatalogue_KP.pages
{
    public partial class ModerationPage : Page
    {
        public ModerationPage()
        {
            InitializeComponent();
            LoadGames();
            LoadReviews();
        }

        private void LoadGames()
        {
            // Игры на модерации (статус 2)
            var games = Core.Context.Games
                .Where(g => g.PublicationStatusID == 2)
                .ToList();

            GamesList.ItemsSource = games.Select(g => new
            {
                g.ID,
                g.Name,
                g.Description,
                PublisherName = GetPublisherName(g.PublisherID)
            }).ToList();
        }

        private void LoadReviews()
        {
            // Отзывы, ожидающие модерации (IsApproved == false)
            var reviews = Core.Context.Reviews
                .Where(r => r.IsApproved == false)
                .ToList();

            ReviewsList.ItemsSource = reviews.Select(r => new
            {
                r.ID,
                r.Rating,
                r.Comment,
                GameName = GetGameName(r.GameID),
                UserName = GetUserName(r.UserID)
            }).ToList();
        }

        private string GetPublisherName(int? publisherId)
        {
            if (!publisherId.HasValue) return "—";
            var pub = Core.Context.Publishers.FirstOrDefault(p => p.ID == publisherId.Value);
            return pub?.Name ?? "—";
        }

        private string GetGameName(int gameId)
        {
            var game = Core.Context.Games.FirstOrDefault(g => g.ID == gameId);
            return game?.Name ?? "—";
        }

        private string GetUserName(int userId)
        {
            var user = Core.Context.Users.FirstOrDefault(u => u.ID == userId);
            return user?.Name ?? "—";
        }

        private void ApproveGame_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int gameId)
            {
                var game = Core.Context.Games.FirstOrDefault(g => g.ID == gameId);
                if (game != null)
                {
                    game.PublicationStatusID = 3; // Опубликована
                    Core.Context.SaveChanges();
                    MessageBox.Show("Игра одобрена и опубликована");
                    LoadGames();
                }
            }
        }

        private void RejectGame_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int gameId)
            {
                var result = MessageBox.Show(
                    "Отклонить игру? Издатель сможет её отредактировать и отправить снова.",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var game = Core.Context.Games.FirstOrDefault(g => g.ID == gameId);
                    if (game != null)
                    {
                        game.PublicationStatusID = 4; // Отклонена
                        Core.Context.SaveChanges();
                        MessageBox.Show("Игра отклонена");
                        LoadGames();
                    }
                }
            }
        }

        private void ApproveReview_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int reviewId)
            {
                var review = Core.Context.Reviews.FirstOrDefault(r => r.ID == reviewId);
                if (review != null)
                {
                    review.IsApproved = true;
                    Core.Context.SaveChanges();
                    MessageBox.Show("Отзыв одобрен");
                    LoadReviews();
                }
            }
        }

        private void RejectReview_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int reviewId)
            {
                var result = MessageBox.Show(
                    "Отклонить отзыв? Он будет удалён из публичного доступа.",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    var review = Core.Context.Reviews.FirstOrDefault(r => r.ID == reviewId);
                    if (review != null)
                    {
                        review.IsApproved = false;
                        Core.Context.SaveChanges();
                        MessageBox.Show("Отзыв отклонён");
                        LoadReviews();
                    }
                }
            }
        }
    }
}
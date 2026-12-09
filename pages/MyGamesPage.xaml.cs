using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GameCatalogue_KP.pages
{
    public partial class MyGamesPage : Page
    {
        public MyGamesPage()
        {
            InitializeComponent();
            LoadGames();
        }

        private void LoadGames()
        {
            if (Lists.currentUser == null) return;

            int publisherId = Lists.currentUser.ID;

            // Опубликованные (статус 3)
            var published = Core.Context.Games
                .Where(g => g.PublisherID == publisherId && g.PublicationStatusID == 3)
                .ToList();

            PublishedList.ItemsSource = published.Select(g => new
            {
                g.ID,
                g.Name,
                DevStatus = GetDevStatus(g.DevStatusID),
                g.ReleaseDate
            }).ToList();

            // Неопубликованные: на модерации (2) и отклонённые (4)
            var unpublished = Core.Context.Games
                .Where(g => g.PublisherID == publisherId &&
                            (g.PublicationStatusID == 2 || g.PublicationStatusID == 4))
                .ToList();

            UnpublishedList.ItemsSource = unpublished.Select(g => new
            {
                g.ID,
                g.Name,
                StatusId = g.PublicationStatusID,
                StatusName = GetStatusName(g.PublicationStatusID),
                DevStatus = GetDevStatus(g.DevStatusID)
            }).ToList();
        }

        private string GetDevStatus(int? devStatusId)
        {
            if (!devStatusId.HasValue) return "—";
            var status = Core.Context.DevelopmentStatuses
                .FirstOrDefault(s => s.ID == devStatusId.Value);
            return status?.Name ?? "—";
        }

        private string GetStatusName(int statusId)
        {
            var status = Core.Context.PublicationStatuses
                .FirstOrDefault(s => s.ID == statusId);
            return status?.Name ?? "—";
        }

        private void AddGame_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddGamePage());
        }

        private void EditGame_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int gameId)
            {
                NavigationService?.Navigate(new AddGamePage(gameId));
            }
        }

        private void DeleteGame_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int gameId)
            {
                var result = MessageBox.Show(
                    "Удалить игру? Это действие нельзя отменить.",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    // Удаляем связи с тегами
                    var gameTags = Core.Context.GameTags
                        .Where(gt => gt.GameID == gameId)
                        .ToList();
                    Core.Context.GameTags.RemoveRange(gameTags);

                    // Удаляем связи с коллекциями
                    var collectionGames = Core.Context.CollectionGames
                        .Where(cg => cg.GameID == gameId)
                        .ToList();
                    Core.Context.CollectionGames.RemoveRange(collectionGames);

                    // Удаляем отзывы
                    var reviews = Core.Context.Reviews
                        .Where(r => r.GameID == gameId)
                        .ToList();
                    Core.Context.Reviews.RemoveRange(reviews);

                    // Удаляем жалобы
                    var complaints = Core.Context.Complaints
                        .Where(c => c.GameID == gameId)
                        .ToList();
                    Core.Context.Complaints.RemoveRange(complaints);

                    // Удаляем игру
                    var game = Core.Context.Games.FirstOrDefault(g => g.ID == gameId);
                    if (game != null)
                    {
                        Core.Context.Games.Remove(game);
                        Core.Context.SaveChanges();
                        LoadGames();
                    }
                }
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GameCatalogue_KP.pages
{
    public partial class CataloguePage : Page
    {
        private List<GameViewModel> _allGames = new List<GameViewModel>();

        public CataloguePage()
        {
            InitializeComponent();
            SortCombo.SelectedIndex = 0;
            LoadTags();
            LoadGames();
        }

        private void LoadTags()
        {
            var tags = Core.Context.Tags.ToList();
            TagFilter.ItemsSource = tags.Select(t => t.Name).ToList();
            TagFilter.Items.Insert(0, "Все жанры");
            TagFilter.SelectedIndex = 0;
        }

        private void LoadGames()
        {
            // Только опубликованные (PublicationStatusID = 3)
            var games = Core.Context.Games
                .Where(g => g.PublicationStatusID == 3)
                .ToList();

            _allGames = games.Select(g => new GameViewModel
            {
                Id = g.ID,
                Name = g.Name,
                Tags = GetGameTags(g.ID),
                PublisherName = GetPublisherName(g.PublisherID),
                Rating = GetGameRating(g.ID),
                ReleaseDate = g.ReleaseDate
            }).ToList();

            ApplySortAndFilter();
        }

        private string GetGameTags(int gameId)
        {
            var tags = Core.Context.GameTags
                .Where(gt => gt.GameID == gameId)
                .Join(Core.Context.Tags, gt => gt.TagID, t => t.ID, (gt, t) => t.Name)
                .ToList();
            return string.Join(", ", tags);
        }

        private string GetPublisherName(int? publisherId)
        {
            if (!publisherId.HasValue) return "—";
            var pub = Core.Context.Publishers.FirstOrDefault(p => p.ID == publisherId.Value);
            return pub?.Name ?? "—";
        }

        private double GetGameRating(int gameId)
        {
            var reviews = Core.Context.Reviews
                .Where(r => r.GameID == gameId && r.IsApproved == true)
                .ToList();

            if (reviews.Count == 0) return 0;
            return reviews.Average(r => r.Rating);
        }

        private void ApplySortAndFilter()
        {
            IEnumerable<GameViewModel> filtered = _allGames;

            // Поиск
            string search = SearchBox.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                filtered = filtered.Where(g =>
                    g.Name.ToLower().Contains(search) ||
                    g.Tags.ToLower().Contains(search) ||
                    g.PublisherName.ToLower().Contains(search));
            }

            // Фильтр по тегу
            if (TagFilter.SelectedIndex > 0)
            {
                string selectedTag = TagFilter.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedTag))
                {
                    filtered = filtered.Where(g =>
                        g.Tags.Split(',').Select(t => t.Trim()).Contains(selectedTag));
                }
            }

            // Сортировка
            var list = filtered.ToList();
            switch (SortCombo.SelectedIndex)
            {
                case 0:
                    list = list.OrderByDescending(g => g.Rating).ToList();
                    break;
                case 1:
                    list = list.OrderBy(g => g.Rating).ToList();
                    break;
                case 2:
                    list = list.OrderBy(g => g.Name).ToList();
                    break;
                case 3:
                    list = list.OrderByDescending(g => g.ReleaseDate).ToList();
                    break;
            }

            GamesList.ItemsSource = list;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplySortAndFilter();
        }

        private void SortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplySortAndFilter();
        }

        private void TagFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplySortAndFilter();
        }

        private void GamesList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (GamesList.SelectedItem is GameViewModel game)
            {
                NavigationService?.Navigate(new GamePage(game.Id));
            }
        }
    }

    public class GameViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Tags { get; set; }
        public string PublisherName { get; set; }
        public double Rating { get; set; }
        public DateTime? ReleaseDate { get; set; }
    }
}
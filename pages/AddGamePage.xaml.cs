using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GameCatalogue_KP.pages
{
    public partial class AddGamePage : Page
    {
        private int? _editGameId = null;

        public AddGamePage()
        {
            InitializeComponent();
            LoadForm();
        }

        public AddGamePage(int gameId)
        {
            InitializeComponent();
            _editGameId = gameId;
            LoadForm();
            LoadGameForEdit(gameId);
        }

        private void LoadForm()
        {
            PageTitleText.Text = _editGameId.HasValue ? "Редактирование игры" : "Новая игра";

            // Статусы разработки
            var devStatuses = Core.Context.DevelopmentStatuses.ToList();
            DevStatusCombo.ItemsSource = devStatuses;
            DevStatusCombo.DisplayMemberPath = "Name";
            DevStatusCombo.SelectedValuePath = "ID";

            // Жанры
            var tags = Core.Context.Tags
                .Select(t => new TagViewModel { ID = t.ID, Name = t.Name, IsSelected = false })
                .ToList();
            TagsList.ItemsSource = tags;
        }

        private void LoadGameForEdit(int gameId)
        {
            var game = Core.Context.Games.FirstOrDefault(g => g.ID == gameId);
            if (game == null) return;

            NameBox.Text = game.Name;
            DescBox.Text = game.Description ?? "";
            ReleasePicker.SelectedDate = game.ReleaseDate; // DateTime → DateTime? (явное)
            CoverBox.Text = game.Cover ?? "";

            // DevStatusID — int (не nullable), обращаемся напрямую
            DevStatusCombo.SelectedValue = game.DevStatusID;

            // Отмечаем выбранные жанры
            var selectedTagIds = Core.Context.GameTags
                .Where(gt => gt.GameID == gameId)
                .Select(gt => gt.TagID)
                .ToList();

            var items = TagsList.ItemsSource as List<TagViewModel>;
            if (items != null)
            {
                foreach (var tag in items)
                {
                    tag.IsSelected = selectedTagIds.Contains(tag.ID);
                }
                TagsList.Items.Refresh();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название игры");
                return;
            }

            if (name.Length < 2)
            {
                MessageBox.Show("Название должно содержать минимум 2 символа");
                return;
            }

            // SelectedValue — object, приводим явно к int
            int devStatusId = 0;
            if (DevStatusCombo.SelectedValue != null)
            {
                devStatusId = Convert.ToInt32(DevStatusCombo.SelectedValue);
            }

            // SelectedDate — DateTime?, берём значение или DateTime.Now
            DateTime releaseDate = ReleasePicker.SelectedDate ?? DateTime.Now;

            string cover = CoverBox.Text.Trim();
            string description = DescBox.Text.Trim();

            // Собираем выбранные жанры
            var items = TagsList.ItemsSource as List<TagViewModel>;
            var selectedTags = items?.Where(t => t.IsSelected).Select(t => t.ID).ToList()
                               ?? new List<int>();

            if (_editGameId.HasValue)
            {
                // Редактирование
                var game = Core.Context.Games.FirstOrDefault(g => g.ID == _editGameId.Value);
                if (game == null) return;

                game.Name = name;
                game.Description = description;
                game.ReleaseDate = releaseDate;
                game.DevStatusID = devStatusId;
                game.Cover = cover;

                // Обновляем жанры
                var oldTags = Core.Context.GameTags
                    .Where(gt => gt.GameID == _editGameId.Value)
                    .ToList();
                Core.Context.GameTags.RemoveRange(oldTags);

                foreach (int tagId in selectedTags)
                {
                    Core.Context.GameTags.Add(new GameTags
                    {
                        GameID = _editGameId.Value,
                        TagID = tagId
                    });
                }

                // Если игра была отклонена — снова на модерацию
                if (game.PublicationStatusID == 4)
                {
                    game.PublicationStatusID = 2;
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Игра обновлена");
            }
            else
            {
                // Новая игра — статус "На модерации"
                var newGame = new Games
                {
                    Name = name,
                    Description = description,
                    ReleaseDate = releaseDate,
                    DevStatusID = devStatusId,
                    PublisherID = Lists.currentUser.ID,
                    PublicationStatusID = 2,
                    Cover = cover
                };

                Core.Context.Games.Add(newGame);
                Core.Context.SaveChanges();

                foreach (int tagId in selectedTags)
                {
                    Core.Context.GameTags.Add(new GameTags
                    {
                        GameID = newGame.ID,
                        TagID = tagId
                    });
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Игра отправлена на модерацию");
            }

            NavigationService?.GoBack();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }

    public class TagViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public bool IsSelected { get; set; }
    }
}
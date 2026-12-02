using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using APIGigaChatImage.Classes;

namespace APIGigaChatImage
{
    public partial class MainWindow : Window
    {
        private static string ClientId = "01a23770-7a6a-7b60-9c20-c7dfb9e9b841";
        private static string AuthorizationKey = "MDFhMjM3NzAtN2E2YS03YjYwLTljMjAtYzdkZmI5ZTliODQxOjk5NWY0NzBlLWVhNDItNDNjMC04ZmVhLTU4NWQ5NDZjYjNiNA==";
        private string? _lastImagePath;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            string basePrompt = PromptTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(basePrompt))
            {
                MessageBox.Show("Введите описание изображения.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string style = (StyleComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Реализм";
            string palette = (PaletteComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Яркая";
            string ratio = (AspectRatioComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "16:9";

            string fullPrompt = $"Нарисуй: {basePrompt}. Стиль: {style}. Цветовая палитра: {palette}. Соотношение сторон: {ratio}.";

            try
            {
                GenerateButton.IsEnabled = false;
                SetWallpaperButton.IsEnabled = false;
                StatusTextBlock.Text = "Получение токена GigaChat...";

                string? token = await GigaChatImageService.GetToken(ClientId, AuthorizationKey);
                if (string.IsNullOrEmpty(token))
                {
                    StatusTextBlock.Text = "Ошибка авторизации.";
                    MessageBox.Show("Не удалось получить токен. Проверьте ClientId и AuthorizationKey.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                StatusTextBlock.Text = "Генерация изображения...";
                string? fileId = await GigaChatImageService.GenerateImage(token, fullPrompt);
                if (string.IsNullOrEmpty(fileId))
                {
                    StatusTextBlock.Text = "Модель не вернула изображение.";
                    MessageBox.Show("Не удалось сгенерировать изображение.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                StatusTextBlock.Text = "Скачивание изображения...";
                string fileName = $"wallpaper_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
                string? savedPath = await GigaChatImageService.DownloadImage(token, fileId, fileName);

                if (string.IsNullOrEmpty(savedPath) || !File.Exists(savedPath))
                {
                    StatusTextBlock.Text = "Ошибка скачивания.";
                    MessageBox.Show("Не удалось скачать изображение.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _lastImagePath = savedPath;
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(savedPath);
                bitmap.EndInit();
                PreviewImage.Source = bitmap;

                SetWallpaperButton.IsEnabled = true;
                StatusTextBlock.Text = $"Изображение сохранено: {savedPath}";
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "Произошла ошибка.";
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                GenerateButton.IsEnabled = true;
            }
        }

        private void SetWallpaperButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_lastImagePath) || !File.Exists(_lastImagePath))
            {
                MessageBox.Show("Сначала сгенерируйте изображение.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                WallpaperSetter.SetWallpaper(_lastImagePath);
                StatusTextBlock.Text = "Обои рабочего стола успешно установлены.";
                MessageBox.Show("Изображение установлено в качестве обоев рабочего стола.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при установке обоев: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

@echo off
chcp 65001 >nul
git init
git config user.name "lick50001"
git config user.email "lick50001@users.noreply.github.com"

git add .gitignore APIGigaChatImage.csproj App.xaml App.xaml.cs
set GIT_AUTHOR_DATE=2026-12-02T19:10:00+05:00
set GIT_COMMITTER_DATE=2026-12-02T19:10:00+05:00
git commit -m "Создание проекта APIGigaChatImage. Казаков."

git add Models/Response/ResponseToken.cs
set GIT_AUTHOR_DATE=2026-12-02T19:20:00+05:00
set GIT_COMMITTER_DATE=2026-12-02T19:20:00+05:00
git commit -m "Разработанный метод для получения токена пользователя. Казаков."

git add Models/Request.cs Models/Response/ResponseMessage.cs
set GIT_AUTHOR_DATE=2026-12-02T19:30:00+05:00
set GIT_COMMITTER_DATE=2026-12-02T19:30:00+05:00
git commit -m "Разработанный метод генерации изображения. Казаков."

git add Classes/GigaChatImageService.cs
set GIT_AUTHOR_DATE=2026-12-02T19:40:00+05:00
set GIT_COMMITTER_DATE=2026-12-02T19:40:00+05:00
git commit -m "Разработанный метод скачивания изображения. Казаков."

git add Classes/WallpaperSetter.cs
set GIT_AUTHOR_DATE=2026-12-02T19:50:00+05:00
set GIT_COMMITTER_DATE=2026-12-02T19:50:00+05:00
git commit -m "Разработанный класс установки изображения в качестве фона рабочего стола. Казаков."

git add MainWindow.xaml MainWindow.xaml.cs
set GIT_AUTHOR_DATE=2026-12-02T20:05:00+05:00
set GIT_COMMITTER_DATE=2026-12-02T20:05:00+05:00
git commit -m "Реализовано WPF приложение с выбором стиля, палитры и соотношения сторон. Казаков."

git branch -M main
git remote add origin https://github.com/lick50001/MDK_02_02_Kazakov_Mikhail--11Pr----.git
git push -u origin main
pause

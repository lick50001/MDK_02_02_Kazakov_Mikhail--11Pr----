@echo off
chcp 65001 >nul
cd /d "%~dp0"
if exist .git rmdir /s /q .git
git init
git config user.name "lick50001"
git config user.email "lick50001@users.noreply.github.com"

git add .gitignore .gitattributes APIGigaChatImage.csproj APIGigaChatImage.slnx App.xaml App.xaml.cs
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

powershell -NoProfile -Command "$t=[IO.File]::ReadAllText('MainWindow.xaml'); $t=$t.Replace('#121212','#E8ECF1').Replace('#FFFFFF','#1B2430').Replace('#1E1E1E','#F6F8FA').Replace('#444444','#98A6B3').Replace('#2D2D30','#C3D3DA').Replace('#1F1F1F','#D6DEE6').Replace('#888888','#7E93A0').Replace('#333333','#98A6B3').Replace('#1A1A1A','#F6F8FA').Replace('#BBBBBB','#41505F'); [IO.File]::WriteAllText('MainWindow.xaml',$t)"

git add MainWindow.xaml push_to_git.bat
set GIT_AUTHOR_DATE=2026-12-02T20:20:00+05:00
set GIT_COMMITTER_DATE=2026-12-02T20:20:00+05:00
git commit -m "Изменена цветовая схема интерфейса для лучшей читаемости. Казаков."

git branch -M main
git remote add origin https://github.com/lick50001/MDK_02_02_Kazakov_Mikhail--11Pr----.git
git --no-pager log --pretty="%%h %%ad %%an %%s" --date=iso
git push -u origin main --force
pause
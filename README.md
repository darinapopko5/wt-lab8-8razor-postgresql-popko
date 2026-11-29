# WT-Lab8 · SoundShelf Razor Pages + PostgreSQL

## Важно: используется база данных из WT-7
Лабораторная работа WT-8 подключается к той же PostgreSQL database `music_library`, которая создана WT-7. Не создавайте вторую базу `wt_lab8`, иначе нарушится требование о единой БД.

## Подключение
Задайте ту же строку подключения, что использовалась в WT-7:
```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=music_library;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

## Миграции и запуск
```powershell
dotnet restore
dotnet ef migrations list
dotnet ef database update
dotnet run
```

В папке `Migrations` сохранены миграции WT-7 `InitialCreate` и `AddTrackBitrate`, а также новая миграция WT-8 `AddTrackDescription`. При подключении к существующей БД EF Core пропускает уже применённые миграции и добавляет только `Description`.

## Проверка данных
В PostgreSQL проверьте таблицы `Artists`, `Albums`, `Tracks`, `Playlists`, `PlaylistTracks`, а также `__EFMigrationsHistory`. В `Tracks` после WT-8 должно присутствовать поле `Description`.

## Render
Используйте тот же ресурс PostgreSQL на Render, что был настроен в WT-7, и задайте Web Service переменную `DATABASE_URL` тем же Internal Database URL. При старте приложение применяет ожидающую миграцию. Секреты не помещать в Git.
# wt-lab8-8razor-postgresql-popko

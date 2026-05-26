# MusicApi

REST API для управления музыкальной библиотекой на ASP.NET Core + Entity Framework Core + SQLite.

## Стек

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core + SQLite
- Swagger (Swashbuckle)

## Запуск

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Swagger UI: `http://localhost:5260/swagger`

## Структура БД

| Сущность | Описание |
|----------|----------|
| Artist | Исполнитель |
| Album | Альбом (принадлежит исполнителю) |
| Song | Трек (принадлежит альбому) |
| Playlist | Плейлист |
| PlaylistSong | Связь трек ↔ плейлист (many-to-many) |

## Эндпоинты

### Artists
| Метод | Маршрут | Описание |
|-------|---------|----------|
| GET | `/api/artists` | Все исполнители |
| GET | `/api/artists/{id}` | Исполнитель по ID |
| GET | `/api/artists/{id}/albums` | Альбомы исполнителя |
| POST | `/api/artists` | Создать исполнителя |
| PUT | `/api/artists/{id}` | Обновить исполнителя |
| DELETE | `/api/artists/{id}` | Удалить исполнителя |

### Albums
| Метод | Маршрут | Описание |
|-------|---------|----------|
| GET | `/api/albums` | Все альбомы |
| GET | `/api/albums/{id}` | Альбом по ID |
| GET | `/api/albums/{id}/songs` | Треки альбома |
| POST | `/api/albums` | Создать альбом |
| PUT | `/api/albums/{id}` | Обновить альбом |
| DELETE | `/api/albums/{id}` | Удалить альбом |

### Songs
| Метод | Маршрут | Описание |
|-------|---------|----------|
| GET | `/api/songs` | Все треки |
| GET | `/api/songs/{id}` | Трек по ID |
| POST | `/api/songs` | Создать трек |
| PUT | `/api/songs/{id}` | Обновить трек |
| DELETE | `/api/songs/{id}` | Удалить трек |

### Playlists
| Метод | Маршрут | Описание |
|-------|---------|----------|
| GET | `/api/playlists` | Все плейлисты |
| GET | `/api/playlists/{id}` | Плейлист по ID |
| GET | `/api/playlists/{id}/songs` | Треки плейлиста |
| POST | `/api/playlists` | Создать плейлист |
| PUT | `/api/playlists/{id}` | Обновить плейлист |
| DELETE | `/api/playlists/{id}` | Удалить плейлист |
| POST | `/api/playlists/{playlistId}/songs/{songId}` | Добавить трек в плейлист |
| DELETE | `/api/playlists/{playlistId}/songs/{songId}` | Убрать трек из плейлиста |

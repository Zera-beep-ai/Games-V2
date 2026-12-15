
CREATE TABLE IF NOT EXISTS table_games (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    title TEXT NOT NULL UNIQUE,
    genre TEXT NOT NULL,
    release_year INTEGER NOT NULL,
    developer TEXT NOT NULL
);


CREATE TABLE IF NOT EXISTS users (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    username TEXT NOT NULL UNIQUE
);


CREATE TABLE IF NOT EXISTS user_games (
    user_id INTEGER NOT NULL,
    game_id INTEGER NOT NULL,
    PRIMARY KEY (user_id, game_id),
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (game_id) REFERENCES table_games(id) ON DELETE RESTRICT
);


INSERT INTO table_games (title, genre, release_year, developer) VALUES
    ('The Witcher 3: Wild Hunt', 'Action RPG', 2015, 'CD Projekt Red'),
    ('Cyberpunk 2077', 'Action RPG', 2020, 'CD Projekt Red'),
    ('Counter-Strike 2', 'Tactical Shooter', 2023, 'Valve'),
    ('Dota 2', 'MOBA', 2013, 'Valve'),
    ('Minecraft', 'Sandbox', 2011, 'Mojang Studios')
ON CONFLICT (title) DO NOTHING;
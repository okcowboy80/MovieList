# MovieList

A C# console app for keeping track of movies. You can add, list, search, and remove movies, mark them as watched, and everything is saved to a JSON file so it's still there the next time you run it.

I built this as the first in a series of small practice apps to strengthen my C# fundamentals. I wrote the code myself, one class at a time, with step-by-step guidance and code reviews along the way.

## Features

- Add a movie with a title, year, and optional genre
- List all movies, sorted by title, with a count of how many you've watched
- Search by title (partial matches, not case sensitive)
- Remove a movie, with a confirmation prompt
- Mark a movie as watched
- Input validation: the app asks again instead of crashing on bad input
- Saves after every change and loads on startup
- If the save file is damaged, the app stops with a clear message instead of overwriting your data

## Example

```
=== Movie List ===
1. Add a movie
2. List all movies
3. Search by title
4. Remove a movie
5. Mark a movie as watched
6. Exit
Choose an option (1-6): 1
Title: Jaws
Year (1888-2031): 1975
Genre (optional, press Enter to skip): Thriller
Added #1 Jaws (1975) - Thriller
```

## Running it

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
git clone https://github.com/okcowboy80/MovieList.git
cd MovieList
dotnet run --project MovieList
```

## Where data is saved

Movies are saved to `movies.json` in your local app data folder. On Windows, that's:

```
C:\Users\<you>\AppData\Local\MovieList\movies.json
```

Keeping the file there keeps personal data out of the repo.

## Project structure

| File | What it does |
|---|---|
| `Movie.cs` | One movie and its rules. The constructor validates the title and year. |
| `MovieCollection.cs` | The list of movies: add, search, remove, and mark watched, using LINQ. |
| `MovieStorage.cs` | Saving to and loading from the JSON file. |
| `ConsoleMenu.cs` | Everything the user sees and types, including input validation. |
| `Program.cs` | Startup, and handling a save file that can't be loaded. |

## What I practiced

- Classes, constructors, and encapsulation (private setters, read-only lists)
- Validating data with guard clauses and exceptions
- Nullable reference types
- LINQ: `OrderBy`, `ThenBy`, `Where`, `Any`, `All`, `Count`, `Max`, `FirstOrDefault`
- Saving and loading data with `System.Text.Json`
- Reading console input safely with `int.TryParse` and retry loops
- Handling exceptions in one place instead of in every method
- Git: small commits, one feature at a time

## Ideas for later

- Edit a movie's details
- Add a rating
- Swap JSON storage for SQLite
- Unit tests for `MovieCollection`
namespace MovieList;

public class ConsoleMenu
{
    private readonly MovieCollection _collection;
    private readonly MovieStorage _storage;

    public ConsoleMenu(MovieCollection movieCollection, MovieStorage movieStorage)
    {
        ArgumentNullException.ThrowIfNull(movieCollection);
        ArgumentNullException.ThrowIfNull(movieStorage);

        _collection = movieCollection;
        _storage = movieStorage;
    }

    public void Run()
    {
        while (true)
        {
            ShowMenu();
            int input = ReadInt("Choose an option (1-6): ", 1, 6);

            try
            {
                switch (input)
                {
                    case 1:
                        AddMovie();
                        break;
                    case 2:
                        ListMovies();
                        break;
                    case 3:
                        SearchMovies();
                        break;
                    case 4:
                        RemoveMovie();
                        break;
                    case 5:
                        MarkMovieWatched();
                        break;
                    case 6:
                        Console.WriteLine("Goodbye!");
                        return;
                }

            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}" );
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        
    }

    private void AddMovie()
    {
        int maxYear = DateTime.Now.Year + 5;
        string title = ReadRequiredText("Title: ");
        int year = ReadInt($"Year (1888-{maxYear}): ", 1888, maxYear);
        string? genre = ReadOptionalText("Genre (optional, press Enter to skip): ");
        Movie addedMovie = _collection.Add(title, year, genre);
        _storage.Save(_collection.GetAll());
        Console.WriteLine($"Added {addedMovie}");
    }

    private void ListMovies()
    {
        IReadOnlyList<Movie> allMovies = _collection.GetAll();
        if(!allMovies.Any())
        {
            Console.WriteLine("No movies yet. Choose 1 to add one.");
            return;
        }
        int moviesCount = allMovies.Count;
        int moviesWatchedCount = allMovies.Count(m => m.IsWatched);
        Console.WriteLine($"Your movies ({moviesCount} total, {moviesWatchedCount} watched):");
        foreach(var movie in allMovies)
        {
            Console.WriteLine(movie);
        }
    }

    private void SearchMovies()
    {
        string searchTerm = ReadRequiredText("Search for: ");
        IReadOnlyList<Movie> allMovies = _collection.GetAll();

        if (!allMovies.Any())
        {
            Console.WriteLine("No movies yet. Choose 1 to add one.");
            return;
        }
     
        IReadOnlyList<Movie> result = _collection.Search(searchTerm);
        
        if (result.Count == 0)
        {
            Console.WriteLine($"No movies found matching \"{searchTerm}\".");
            return;
        }
        
        Console.WriteLine($"Found {result.Count} movie(s):");
        foreach(var movie in result)
        {
            Console.WriteLine(movie);
        }
    }

    private void RemoveMovie()
    {
        if(_collection.GetAll().Count == 0)
        {
            Console.WriteLine("No movies to remove.");
            return;
        }
        ListMovies();
        int id = ReadInt("Enter the ID to remove: ", 1, int.MaxValue);
        string answer = ReadRequiredText($"Are you sure you want to remove movie #{id}? (y/n): ");
        if(!(answer.Equals("Y", StringComparison.OrdinalIgnoreCase) || answer.Equals("Yes", StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("Cancelled.");
            return;
        }
       
        Movie removedMovie = _collection.Remove(id);
        _storage.Save(_collection.GetAll());
        Console.WriteLine($"Removed {removedMovie}");

    }

    private void MarkMovieWatched()
    {
        IReadOnlyList<Movie> movies = _collection.GetAll();
        if (movies.Count == 0)
        {
            Console.WriteLine("No movies to mark.");
            return;
        }

        bool allWatched = movies.All(m => m.IsWatched);
        if (allWatched)
        {
            Console.WriteLine("All your movies are already watched.");
            return;
        }

        ListMovies();
        int id = ReadInt("Enter the ID to mark as watched: ", 1, int.MaxValue);
        Movie markedMovie = _collection.MarkAsWatched(id);
        _storage.Save(_collection.GetAll());
        Console.WriteLine($"Marked as watched: {markedMovie}");
        
    }

    private string ReadRequiredText(string prompt)
    {
        while(true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (input == null)
            {
                throw new InvalidOperationException("No more input.");
            }
            
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("This can't be blank. Please try again.");
                continue;
            }

            return input.Trim();
            
        }
    }

    private string? ReadOptionalText(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (input == null)
        {
            throw new InvalidOperationException("No more input.");
        }

        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        return input.Trim();
    }

    private int ReadInt(string prompt, int min, int max)
    {
        if(min > max)
        {
            throw new ArgumentException("min cannot be greater than max.", nameof(max));
        }
        
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input == null)
            {
                throw new InvalidOperationException("No more input.");
            }
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("This can't be blank. Please try again.");
                continue;
            }

            if (int.TryParse(input, out int number))
            {
                if (number < min)
                {
                    Console.WriteLine($"Number cannot be less than {min}.");
                    continue;
                } else if (number > max)
                {
                    Console.WriteLine($"Number cannot be greater than {max}.");
                    continue;
                }
                return number;
            }
            else
            {
                Console.WriteLine("Please enter a whole number.");
            }
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== Movie List ===");
        Console.WriteLine("1. Add a movie");
        Console.WriteLine("2. List all movies");
        Console.WriteLine("3. Search by title");
        Console.WriteLine("4. Remove a movie");
        Console.WriteLine("5. Mark a movie as watched");
        Console.WriteLine("6. Exit");
    }
}

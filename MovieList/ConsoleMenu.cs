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
                    case 2:
                    case 3:
                    case 4:
                    case 5:
                        Console.WriteLine("Coming soon.");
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

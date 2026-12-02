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
}

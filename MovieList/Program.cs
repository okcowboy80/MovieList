using System.Text.Json;

namespace MovieList;

class Program
{
    static void Main(string[] args)
    {
        string path = MovieStorage.GetDefaultFilePath();
        MovieStorage storage = new MovieStorage(path);
        MovieCollection collection;
        
        
        try
        {
            collection = new MovieCollection(storage.Load());
        } 
        catch(JsonException ex)
        {
            Console.WriteLine($"Couldn't load your movies from {path}: {ex.Message}");
            return;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Couldn't load your movies from {path}: {ex.Message}");
            return;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Couldn't load your movies from {path}: {ex.Message}");
            return;
        }

        ConsoleMenu menu = new ConsoleMenu(collection, storage);
        try
        {
            menu.Run();
        } catch(InvalidOperationException)
        {
            Console.WriteLine("Input ended. Goodbye.");
        }
    }
}

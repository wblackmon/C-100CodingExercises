namespace Coding.Exercise;

public partial class Exercise
{
    private readonly IFileSystem _fileSystem;
    private readonly ILogger _logger;

    public Exercise(IFileSystem fileSystem, ILogger logger)
    {
        _fileSystem = fileSystem;
        _logger = logger;
    }

    public string TryReadFile(string fileName)
    {
        string message = "";
        //your code goes here
        try
        {
            return _fileSystem.ReadFile(fileName);
        }
        catch (FileNotFoundException fnfe)
        {
            message = $"Error: {fnfe.Message}";
            _logger.Log(message);
            throw;
        }
        finally
        {
            _logger.Log($"Attempted to read file: {fileName}");
        }
    }
}
public interface IFileSystem
{
    string ReadFile(string fileName);
}

public interface ILogger
{
    void Log(string message);
}

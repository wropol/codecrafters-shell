namespace Codecrafters.Shell.Singleton;

internal interface IPathService
{
    /// <summary>
    /// Returns full path to a file or null if not found
    /// </summary>
    /// <param name="fileName">Name of the file</param>
    /// <returns>Full path to the file</returns>
    string? Find(string fileName);
    IEnumerable<string> Filter(string startsFrom);
}
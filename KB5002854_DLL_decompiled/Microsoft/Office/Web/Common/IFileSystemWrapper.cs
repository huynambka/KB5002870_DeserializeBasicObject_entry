using System.IO;

namespace Microsoft.Office.Web.Common;

public interface IFileSystemWrapper
{
	bool TryGetHashOfFile(string fullPath, out byte[] hash);

	bool FileExists(string fullPath);

	string ReadAllText(string path);

	string ReadAllText(string path, FileShare fileShare);

	string[] GetFilesUnderDirectory(string path, string searchPattern);

	bool DirectoryExists(string path);
}

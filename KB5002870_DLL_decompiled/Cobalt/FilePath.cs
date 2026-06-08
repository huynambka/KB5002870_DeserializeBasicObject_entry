using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Cobalt;

public class FilePath
{
	private readonly string _root;

	private readonly RelativePath _rootRelativePath;

	private static readonly char[] ReservedWindowsFilenameCharacters = new char[9] { '<', '>', ':', '"', '\\', '/', '|', '?', '*' };

	public bool IsFolderPath => _rootRelativePath.IsFolderPath;

	public bool IsFilePath => !_rootRelativePath.IsFolderPath;

	public string Filename
	{
		get
		{
			if (!IsFilePath)
			{
				throw new InvalidOperationException("Not a filepath");
			}
			return _rootRelativePath.FileName;
		}
	}

	public static FilePath TempDirectory => GetFolder(Path.GetTempPath());

	public static FilePath CurrentDirectory => GetFolder(Directory.GetCurrentDirectory());

	public FilePath(string path)
	{
		if (!Path.IsPathRooted(path))
		{
			throw new ArgumentException("Path must be rooted");
		}
		string pathRoot = Path.GetPathRoot(path);
		if (string.IsNullOrEmpty(pathRoot))
		{
			throw new ArgumentException("Path must be rooted");
		}
		if (!path.StartsWith(pathRoot))
		{
			throw new InvalidOperationException("Unable to remove path root");
		}
		_rootRelativePath = RelativePath.Create(path.Substring(pathRoot.Length, checked(path.Length - pathRoot.Length)));
		pathRoot = pathRoot.TrimEnd('/', '\\');
		_root = pathRoot;
	}

	public FilePath(FilePath path, RelativePath append)
	{
		if (path == null || append == null)
		{
			throw new ArgumentNullException();
		}
		_root = path._root;
		_rootRelativePath = RelativePath.Create(path._rootRelativePath, append);
	}

	public static FilePath GetFolder(string folderPath)
	{
		if (!folderPath.EndsWith("\\"))
		{
			folderPath += "\\";
		}
		return new FilePath(folderPath);
	}

	public FilePath GetChildFile(string filename)
	{
		if (!IsValidFilename(filename))
		{
			throw new ArgumentException("Invalid filename");
		}
		if (!IsFolderPath)
		{
			throw new InvalidOperationException("Not a folder path");
		}
		return new FilePath(Path.Combine(this, filename));
	}

	public FilePath GetChildFolder(string filename)
	{
		if (!IsValidFilename(filename))
		{
			throw new ArgumentException("Invalid filename");
		}
		if (!IsFolderPath)
		{
			throw new InvalidOperationException("Not a folder path");
		}
		return GetFolder(Path.Combine(this, filename));
	}

	public FilePath ChangeFilename(string newFilename)
	{
		return new FilePath(_root, _rootRelativePath.ChangeFilename(newFilename));
	}

	public RelativePath GetRelativePath(FilePath filePath, bool? isFolder = null)
	{
		if (!_root.Equals(filePath._root, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("FilePaths must share the same root");
		}
		int count = filePath._rootRelativePath.Components.Count;
		if (count > _rootRelativePath.Components.Count)
		{
			throw new ArgumentException("Filepaths are not relative");
		}
		for (int i = 0; i < count; i = checked(i + 1))
		{
			if (!_rootRelativePath.Components[i].Equals(filePath._rootRelativePath.Components[i], StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException("Filepaths are not relative");
			}
		}
		return RelativePath.Create(_rootRelativePath.Components.Skip(count).ToArray(), isFolder ?? _rootRelativePath.IsFolderPath);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_root);
		stringBuilder.Append(_rootRelativePath.PathNoTrailingSlash2);
		return stringBuilder.ToString();
	}

	public static implicit operator string(FilePath filePath)
	{
		return filePath?.ToString();
	}

	public static FilePath GetTempFile(string extension)
	{
		if (extension != null && !extension.StartsWith("."))
		{
			throw new ArgumentException("Extension must start with a '.'");
		}
		if (extension == null)
		{
			return new FilePath(Path.GetTempFileName());
		}
		FilePath filePath = new FilePath(TempDirectory, RelativePath.Create(Guid.NewGuid().ToString() + extension, isFolder: false));
		using (File.Create(filePath))
		{
			return filePath;
		}
	}

	public static bool IsValidFilename(string filename)
	{
		return filename.IndexOfAny(ReservedWindowsFilenameCharacters) < 0;
	}

	private FilePath(string root, RelativePath rootRelativePath)
	{
		_root = root;
		_rootRelativePath = rootRelativePath;
	}
}

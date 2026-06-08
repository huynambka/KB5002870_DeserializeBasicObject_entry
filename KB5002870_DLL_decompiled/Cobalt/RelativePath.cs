using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cobalt.Base.Collections;

namespace Cobalt;

public class RelativePath : IEquatable<RelativePath>, IComparable<RelativePath>
{
	public static readonly RelativePath Root = Create("/", isFolder: true);

	private readonly string[] _components;

	private readonly bool _isFolder;

	public IList<string> Components => _components;

	public bool IsFolderPath => _isFolder;

	public bool IsFilePath => !IsFolderPath;

	public bool IsRootFolder => _components.Length == 0;

	public RelativePath Parent
	{
		get
		{
			if (IsRootFolder)
			{
				return null;
			}
			if (_components.Length <= 1)
			{
				return Root;
			}
			return Create(_components.Take(checked(_components.Length - 1)).ToArray(), isFolder: true);
		}
	}

	public string Path
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("/");
			stringBuilder.Append(string.Join("/", Components));
			if (IsFolderPath && !stringBuilder.ToString().EndsWith("/"))
			{
				stringBuilder.Append("/");
			}
			return stringBuilder.ToString();
		}
	}

	public string PathNoTrailingSlash
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("/");
			stringBuilder.Append(string.Join("/", Components));
			return stringBuilder.ToString();
		}
	}

	public string PathNoLeadingSlash
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Join("/", Components));
			return stringBuilder.ToString();
		}
	}

	public string PathNoTrailingSlash2
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\\");
			stringBuilder.Append(string.Join("\\", Components));
			return stringBuilder.ToString();
		}
	}

	public string FileName
	{
		get
		{
			if (_components.Length > 0)
			{
				return _components[checked(_components.Length - 1)];
			}
			return "";
		}
	}

	public static RelativePath Create(string path)
	{
		bool isFolder = path.EndsWith("/") || path.EndsWith("\\");
		return Create(path, isFolder);
	}

	public static RelativePath Create(string path, bool isFolder)
	{
		if (!isFolder)
		{
			return new RelativePath(path, isFolder: false);
		}
		return new RelativePath(path, isFolder: true);
	}

	public static RelativePath Create(RelativePath path, bool isFolder)
	{
		return new RelativePath(path.Components.ToArray(), isFolder: true);
	}

	public static RelativePath Create(string[] components, bool isFolder)
	{
		return new RelativePath(components, isFolder);
	}

	public static RelativePath Create(Uri uri, bool isFolder)
	{
		return new RelativePath((from x in uri.Segments
			select x.Replace("/", "") into x
			where !string.IsNullOrEmpty(x)
			select x).ToArray(), isFolder);
	}

	public static RelativePath Create(RelativePath parent, string name, bool isFolder)
	{
		if (name.Contains("/") || name.Contains("\\"))
		{
			throw new ArgumentException();
		}
		return new RelativePath(parent.Components.Concat(name.AsEnumerable()).ToArray(), isFolder);
	}

	public static RelativePath Create(RelativePath parent, RelativePath child)
	{
		return new RelativePath(parent.Components.Concat(child.Components).ToArray(), child.IsFolderPath);
	}

	private RelativePath(string path, bool isFolder)
		: this(path.Split(new string[2] { "/", "\\" }, StringSplitOptions.RemoveEmptyEntries), isFolder)
	{
	}

	private RelativePath(string[] components, bool isFolder)
	{
		if (components.Any((string x) => x.Contains("/") || x.Contains("\\")))
		{
			throw new ArgumentException();
		}
		_components = components;
		_isFolder = isFolder;
	}

	public Uri GetAbsolute(Uri baseUri)
	{
		if (!baseUri.OriginalString.EndsWith("/"))
		{
			baseUri = new Uri(baseUri.OriginalString + "/");
		}
		return new Uri(baseUri, PathNoLeadingSlash);
	}

	public RelativePath ChangeFilename(string nameFilename)
	{
		if (_components.Length == 0)
		{
			return new RelativePath(new string[1] { nameFilename }, _isFolder);
		}
		return new RelativePath(_components.Take(checked(_components.Length - 1)).Concat(nameFilename.AsEnumerable()).ToArray(), _isFolder);
	}

	public override string ToString()
	{
		return Path;
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		return Equals((RelativePath)right);
	}

	public override int GetHashCode()
	{
		return Path.GetHashCode();
	}

	public static bool operator ==(RelativePath compare1, RelativePath compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if (object.ReferenceEquals(compare1, null))
		{
			return false;
		}
		return compare1.Equals(compare2);
	}

	public static bool operator !=(RelativePath compare1, RelativePath compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if (compare1 == null)
		{
			return true;
		}
		return !compare1.Equals(compare2);
	}

	public bool Equals(RelativePath other)
	{
		if (other != null)
		{
			return string.Equals(Path, other.Path, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public int CompareTo(RelativePath other)
	{
		return string.Compare(Path, other.Path, StringComparison.OrdinalIgnoreCase);
	}
}

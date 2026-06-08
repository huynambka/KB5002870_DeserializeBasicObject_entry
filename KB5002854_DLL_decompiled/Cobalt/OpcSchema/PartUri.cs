using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.OpcSchema;

public class PartUri : IEquatable<PartUri>
{
	private const char ForwardSlashChar = '/';

	private const char DotChar = '.';

	private const string ParentDirectory = "..";

	private readonly string _partUri;

	private readonly string _partUriUppercase;

	public string FileExtension
	{
		get
		{
			int num = _partUri.LastIndexOf('.');
			if (num < 0)
			{
				return string.Empty;
			}
			return _partUri.Substring(checked(num + 1));
		}
	}

	public static PartUri Create(string partUri)
	{
		if (partUri == null)
		{
			throw new ArgumentNullException("partUri");
		}
		return new PartUri(partUri);
	}

	public static PartUri CreateFromZipItemName(string zipItemFileName)
	{
		if (zipItemFileName == null)
		{
			throw new ArgumentNullException("zipItemFileName");
		}
		return new PartUri('/' + zipItemFileName);
	}

	public static PartUri CreateFromPathSegments(IEnumerable<string> pathSegments)
	{
		if (pathSegments == null)
		{
			throw new ArgumentNullException("pathSegments");
		}
		return Create(pathSegments.Aggregate(string.Empty, (string workingString, string next) => workingString + '/' + next));
	}

	public static PartUri CreateFromRelativePath(PartUri baseUri, string relativePath)
	{
		if (baseUri == null)
		{
			throw new ArgumentNullException("baseUri");
		}
		if (string.IsNullOrEmpty(relativePath))
		{
			throw new ArgumentNullException("relativePath");
		}
		if (relativePath[0] == '/')
		{
			throw new ArgumentException("A relative path cannot start with a slash.", "relativePath");
		}
		List<string> list = baseUri.SplitIntoPathSegments();
		string[] array = relativePath.Split('/');
		checked
		{
			list.RemoveAt(list.Count - 1);
			int i;
			for (i = 0; i < array.Length && array[i] == ".."; i++)
			{
				if (list.Count == 0)
				{
					throw new ArgumentException("The relative path navigates beyond the root of the base URI.", "relativePath");
				}
				list.RemoveAt(list.Count - 1);
			}
			for (int j = i; j < array.Length; j++)
			{
				list.Add(array[j]);
			}
			return CreateFromPathSegments(list);
		}
	}

	public static PartUri CreateFromPathRelativeToPackageRoot(string relativePath)
	{
		if (string.IsNullOrEmpty(relativePath))
		{
			throw new ArgumentNullException("relativePath", "Parameter cannot be null or empty.");
		}
		return Create('/' + relativePath);
	}

	private PartUri(string partUri)
	{
		_partUri = partUri;
		_partUriUppercase = partUri.ToUpper();
		if (!IsValid())
		{
			throw new ErrorExceptionTag(23660385u, ErrorValue.FdaSchemaInvalid);
		}
	}

	public List<string> SplitIntoPathSegments()
	{
		return _partUri.Substring(1).Split('/').ToList();
	}

	public string MakeZipItemName()
	{
		return _partUri.Substring(1);
	}

	public string MakeRelativePath(PartUri baseUri)
	{
		if (baseUri == null)
		{
			throw new ArgumentNullException("baseUri");
		}
		List<string> list = baseUri.SplitIntoPathSegments();
		List<string> list2 = SplitIntoPathSegments();
		checked
		{
			int num = list.Count - 1;
			int num2 = list2.Count - 1;
			List<string> list3 = ((num2 < num) ? list2 : list);
			int num3 = 0;
			for (int i = 0; i < list3.Count - 1 && string.Equals(list[i], list2[i], StringComparison.OrdinalIgnoreCase); i++)
			{
				num3++;
			}
			list2.RemoveRange(0, num3);
			int num4 = num - num3;
			for (int j = 1; j <= num4; j++)
			{
				list2.Insert(0, "..");
			}
			return list2.Aggregate((string workingString, string next) => workingString + '/' + next);
		}
	}

	public string MakePathRelativeToPackageRoot()
	{
		return _partUri.Substring(1);
	}

	public override string ToString()
	{
		return _partUri;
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
		PartUri partUri = right as PartUri;
		if (partUri == null)
		{
			return false;
		}
		return Equals(partUri);
	}

	public override int GetHashCode()
	{
		return _partUriUppercase.GetHashCode();
	}

	public bool Equals(PartUri other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return _partUriUppercase == other._partUriUppercase;
	}

	public static bool operator ==(PartUri left, PartUri right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(PartUri left, PartUri right)
	{
		return !object.Equals(left, right);
	}

	private bool IsValid()
	{
		if (_partUri == string.Empty)
		{
			return false;
		}
		int index = checked(_partUri.Length - 1);
		if (_partUri.Contains("//"))
		{
			return false;
		}
		if (_partUri[0] != '/')
		{
			return false;
		}
		if (_partUri[index] == '/')
		{
			return false;
		}
		if (_partUriUppercase.Contains("%2F") || _partUriUppercase.Contains("%5C"))
		{
			return false;
		}
		if (_partUri.Contains("./") || _partUri[index] == '.')
		{
			return false;
		}
		return true;
	}
}

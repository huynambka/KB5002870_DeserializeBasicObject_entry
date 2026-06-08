using System.Text;

namespace Microsoft.AnalysisServices.Common;

public sealed class ObjectPathImpactItem
{
	private ObjectPath path;

	private ObjectPath previousPath;

	private ImpactType type;

	public ObjectPath Path => path;

	public ObjectPath PreviousPath => previousPath;

	public ImpactType Type => type;

	public string MatchStart(ImpactType expectedType, params string[] elements)
	{
		if (type != expectedType)
		{
			return null;
		}
		if (type == ImpactType.Created)
		{
			return path.QuickMatch(elements);
		}
		return previousPath.QuickMatch(elements);
	}

	public bool Match(ImpactType expectedType, string[] pattern, out string[] matchedElements)
	{
		if (type != expectedType)
		{
			matchedElements = null;
			return false;
		}
		if (type == ImpactType.Created)
		{
			return path.Match(pattern, out matchedElements);
		}
		return previousPath.Match(pattern, out matchedElements);
	}

	public bool Match(ImpactType expectedType, string[] pattern)
	{
		if (type != expectedType)
		{
			return false;
		}
		string[] matchedElements;
		if (type == ImpactType.Created)
		{
			return path.Match(pattern, out matchedElements);
		}
		return previousPath.Match(pattern, out matchedElements);
	}

	public bool Match(ImpactType expectedType, string[] pattern, out string matched0)
	{
		if (type != expectedType)
		{
			matched0 = null;
			return false;
		}
		if (type == ImpactType.Created)
		{
			return path.Match(pattern, out matched0);
		}
		return previousPath.Match(pattern, out matched0);
	}

	public bool Match(ImpactType expectedType, string[] pattern, out string matched0, out string matched1)
	{
		if (type != expectedType)
		{
			matched0 = null;
			matched1 = null;
			return false;
		}
		if (type == ImpactType.Created)
		{
			return path.Match(pattern, out matched0, out matched1);
		}
		return previousPath.Match(pattern, out matched0, out matched1);
	}

	public bool IsPathMatchStart(string[] elements)
	{
		string[] matchedElements;
		switch (Type)
		{
		case ImpactType.Created:
			return Path.MatchStart(elements, out matchedElements);
		case ImpactType.Moved:
			if (Path.MatchStart(elements, out matchedElements))
			{
				return PreviousPath.MatchStart(elements, out matchedElements);
			}
			return false;
		case ImpactType.Deleted:
		case ImpactType.Updated:
			return PreviousPath.MatchStart(elements, out matchedElements);
		default:
			return false;
		}
	}

	public bool IsPathMatch(string[] elements)
	{
		switch (Type)
		{
		case ImpactType.Created:
			return Path.Match(elements);
		case ImpactType.Moved:
			if (Path.Match(elements))
			{
				return PreviousPath.Match(elements);
			}
			return false;
		case ImpactType.Deleted:
		case ImpactType.Updated:
			return PreviousPath.Match(elements);
		default:
			return false;
		}
	}

	public ObjectPathImpactItem ImpactWithSubPath(uint startIndex)
	{
		if (Path != null && startIndex >= Path.Length)
		{
			return null;
		}
		if (PreviousPath != null && startIndex >= PreviousPath.Length)
		{
			return null;
		}
		ObjectPath objectPath = ((Path == null) ? null : Path.SubPath(startIndex));
		ObjectPath objectPath2 = ((PreviousPath == null) ? null : PreviousPath.SubPath(startIndex));
		return new ObjectPathImpactItem(Type, objectPath, objectPath2);
	}

	public static ObjectPathImpactItem CreateImpactCreated(ObjectPath path)
	{
		return new ObjectPathImpactItem(ImpactType.Created, path, null);
	}

	public static ObjectPathImpactItem CreateImpactDeleted(ObjectPath path)
	{
		return new ObjectPathImpactItem(ImpactType.Deleted, null, path);
	}

	public static ObjectPathImpactItem CreateImpactUpdated(ObjectPath path)
	{
		return new ObjectPathImpactItem(ImpactType.Updated, null, path);
	}

	public static ObjectPathImpactItem CreateImpactMoved(ObjectPath previousPath, ObjectPath path)
	{
		return new ObjectPathImpactItem(ImpactType.Moved, path, previousPath);
	}

	public static ObjectPathImpactItem CreateRequireSinglePathImpact(ImpactType impactType, ObjectPath objectPath)
	{
		return impactType switch
		{
			ImpactType.Created => CreateImpactCreated(objectPath), 
			ImpactType.Deleted => CreateImpactDeleted(objectPath), 
			ImpactType.Updated => CreateImpactUpdated(objectPath), 
			ImpactType.Moved => null, 
			_ => null, 
		};
	}

	public static ObjectPathImpactItem CreateRequireSinglePathImpactWithSubPath(ImpactType impactType, ObjectPath objectPath, uint startIndex)
	{
		return CreateRequireSinglePathImpact(impactType, objectPath.SubPath(startIndex));
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("ObjectPathImpactItem");
		if (previousPath != null)
		{
			stringBuilder.AppendLine(previousPath.ToString());
		}
		if (path != null)
		{
			stringBuilder.AppendLine(path.ToString());
		}
		stringBuilder.AppendLine(type.ToString());
		return stringBuilder.ToString();
	}

	public ObjectPathImpactItem(ImpactType _type, ObjectPath _path, ObjectPath _previousPath)
	{
		type = _type;
		path = _path;
		previousPath = _previousPath;
	}
}

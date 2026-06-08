using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Common;

public sealed class ObjectPath
{
	public const string TABLES = "Tables";

	public const string SKELETON = "Skeleton";

	public const string PERSPECTIVES = "Perspectives";

	public const string OBSOLETE_DIMENSION_UPDATE_TIME_CHANGED = "Obsolete_DimensionUpdateTimeChanged";

	public const string HIERARCHIES = "Hierarchies";

	public const string HIERARCHY_LEVEL = "HierarchyLevel";

	public const string MEASURES = "Measures";

	public const string COLUMNS = "Columns";

	public const string DESCRIPTION = "Description";

	public const string PRIVATE_STATE = "PrivateState";

	public const string DATEMARK = "DateMark";

	public const string FORMAT = "Format";

	public const string SORTORDER = "SortOrder";

	public const string FORMULA = "Formula";

	public const string DEFAULT_AGGREGATION = "DefaultAggregation";

	public const string DISPLAY_KEY = "DisplayKey";

	public const string TABLE_DETAILS = "TableDetails";

	public const string IMAGE_URL = "ImageUrl";

	public const string DEFAULT_IMAGE = "DefaultImage";

	public const string CHARACTER_WIDTH = "CharacterWidth";

	public const string TABLE_ID = "TableId";

	public const string GROUPING = "Grouping";

	public const string DATATYPE = "Datatype";

	public const string ROLES = "Roles";

	public const string PARTITIONS = "Partitions";

	public const string GOAL_DESCRIPTION = "GoalDescription";

	public const string STATUS_DESCRIPTION = "StatusDescription";

	public const string VALUE_DESCRIPTION = "ValueDescription";

	public const string TREND_DESCRIPTION = "TrendDescription";

	public const string GOAL = "Goal";

	public const string STATUS = "Status";

	public const string TREND = "Trend";

	public const string STATUS_GRAPHICS = "StatusGraphics";

	public const string TREND_GRAPHICS = "TrendGraphics";

	public const string KPI = "KPI";

	public const string RELATIONSHIPS = "Relationships";

	public const string FROM_TABLE = "FromTable";

	public const string FROM_COLUMN = "FromColumn";

	public const string TO_TABLE = "ToTable";

	public const string TO_COLUMN = "ToColumn";

	public const string RELATIONSHIP_ACTIVE_STATE = "RelationshipActiveState";

	public const string CALCULATED_DATA = "CalculatedData";

	public const string REALTIME_MODE = "RealTimeMode";

	public const string CATEGORY = "Category";

	public const string EXCEL_IGNORABLE = "ExcelIgnorable";

	public const string MODELING_COMPLETED = "ModelingCompleted";

	public static readonly ObjectPath Root = new ObjectPath();

	private string[] path;

	public string this[int index]
	{
		get
		{
			if (index < 0 || index >= path.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return path[index];
		}
	}

	public string[] ObjectPathArray => path;

	public int Length => path.Length;

	public ObjectPath(IEnumerable<string> elements)
	{
		if (elements == null)
		{
			throw new ArgumentNullException("elements");
		}
		path = elements.ToArray();
	}

	public ObjectPath(params string[] elements)
		: this((IEnumerable<string>)elements)
	{
	}

	public string QuickMatch(params string[] elements)
	{
		if (elements == null)
		{
			throw new ArgumentNullException("elements");
		}
		string[] array = new string[elements.Length + 1];
		elements.CopyTo(array, 0);
		array[elements.Length] = null;
		if (Match(array, out string[] matchedElements))
		{
			return matchedElements[0];
		}
		return null;
	}

	public bool Match(string[] pattern, out string[] matchedElements)
	{
		if (pattern == null)
		{
			throw new ArgumentNullException("pattern");
		}
		if (pattern.Length != path.Length)
		{
			matchedElements = null;
			return false;
		}
		return MatchStart(pattern, out matchedElements);
	}

	public bool MatchStart(string[] pattern, out string[] matchedElements)
	{
		if (pattern.Length > path.Length)
		{
			matchedElements = null;
			return false;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < pattern.Length; i++)
		{
			if (string.IsNullOrEmpty(pattern[i]))
			{
				list.Add(path[i]);
			}
			else if (string.CompareOrdinal(path[i], pattern[i]) != 0)
			{
				matchedElements = null;
				return false;
			}
		}
		matchedElements = list.ToArray();
		return true;
	}

	public bool Match(string[] pattern)
	{
		string[] matchedElements;
		return Match(pattern, out matchedElements);
	}

	public bool Match(string[] pattern, out string matched0)
	{
		if (Match(pattern, out string[] matchedElements))
		{
			matched0 = matchedElements[0];
			return true;
		}
		matched0 = null;
		return false;
	}

	public bool Match(string[] pattern, out string matched0, out string matched1)
	{
		if (Match(pattern, out string[] matchedElements))
		{
			matched0 = matchedElements[0];
			matched1 = matchedElements[1];
			return true;
		}
		matched0 = null;
		matched1 = null;
		return false;
	}

	public override string ToString()
	{
		return path.Aggregate("\\", (string subpath, string el) => subpath + "\\" + el);
	}

	public override bool Equals(object obj)
	{
		ObjectPath other = obj as ObjectPath;
		return Equals(other);
	}

	public bool Equals(ObjectPath other)
	{
		if (other == null)
		{
			return false;
		}
		if (other.path.Length != path.Length)
		{
			return false;
		}
		for (int i = 0; i < path.Length; i++)
		{
			if (string.CompareOrdinal(other.path[i], path[i]) != 0)
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return path.GetHashCode();
	}

	public static ObjectPath Concatenate(params ObjectPath[] paths)
	{
		List<string> list = new List<string>();
		foreach (ObjectPath objectPath in paths)
		{
			list.AddRange(objectPath.path);
		}
		return new ObjectPath(list);
	}

	public static ObjectPath Concatenate(ObjectPath path, params string[] elements)
	{
		List<string> list = new List<string>();
		list.AddRange(path.path);
		foreach (string item in elements)
		{
			list.Add(item);
		}
		return new ObjectPath(list);
	}

	public ObjectPath SubPath(uint startIndex)
	{
		if (startIndex >= Length)
		{
			return new ObjectPath();
		}
		List<string> list = new List<string>();
		for (uint num = startIndex; num < Length; num++)
		{
			list.Add(path[num]);
		}
		return new ObjectPath(list);
	}

	public static bool operator ==(ObjectPath a, ObjectPath b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Equals(b);
	}

	public static bool operator !=(ObjectPath a, ObjectPath b)
	{
		return !(a == b);
	}
}

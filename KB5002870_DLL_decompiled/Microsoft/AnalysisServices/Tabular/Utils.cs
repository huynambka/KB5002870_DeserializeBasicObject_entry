using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

namespace Microsoft.AnalysisServices.Tabular;

public static class Utils
{
	private static readonly string[] tableReservedNames = new string[1] { "Measures" };

	public static string GetSyntacticallyValidName(string baseName, ObjectType type)
	{
		if (!IsNamedObject(type))
		{
			throw new ArgumentOutOfRangeException("type", TomSR.Exception_ObjectDoesNotHaveName(type.ToString()));
		}
		string text = baseName;
		if (text == null)
		{
			return GetDefaultNameForObjectType(type);
		}
		if (text.Any((char c) => !IsXmlChar(c)))
		{
			char[] value = text.Where((char ch) => IsXmlChar(ch)).ToArray();
			text = new string(value);
		}
		int maxNameLengthForObjectType = GetMaxNameLengthForObjectType(type);
		if (text.Length > maxNameLengthForObjectType)
		{
			text = text.Substring(0, maxNameLengthForObjectType);
		}
		if (string.IsNullOrEmpty(text))
		{
			return GetDefaultNameForObjectType(type);
		}
		if (IsReservedName(text, type))
		{
			return TomSR.ValidNameForReservedStringPattern(text);
		}
		return text;
	}

	public static bool IsSyntacticallyValidName(string name, ObjectType type, out string error)
	{
		error = null;
		if (string.IsNullOrEmpty(name))
		{
			error = TomSR.Error_NameIsRequired;
			return false;
		}
		foreach (char c in name)
		{
			if (!IsXmlChar(c))
			{
				error = TomSR.Error_NameHasInvalidXmlCharacter($"U+{Convert.ToUInt16(c):X4}");
				return false;
			}
		}
		int maxNameLengthForObjectType = GetMaxNameLengthForObjectType(type);
		if (name.Length > maxNameLengthForObjectType)
		{
			error = TomSR.Error_NameIsTooLong(name, GetUserFriendlyNameOfObjectType(type), name.Length.ToString(), maxNameLengthForObjectType.ToString());
			return false;
		}
		if (IsReservedName(name, type))
		{
			error = TomSR.Error_NameCannotBeReservedString(GetUserFriendlyNameOfObjectType(type), name);
			return false;
		}
		return true;
	}

	public static bool CanRefreshWithOverrides(RefreshType type)
	{
		if (type != RefreshType.DataOnly && type != RefreshType.Full && type != RefreshType.Add)
		{
			return type == RefreshType.Automatic;
		}
		return true;
	}

	private static bool IsReservedName(string name, ObjectType type)
	{
		if (type == ObjectType.Table)
		{
			return tableReservedNames.Any((string rn) => string.Equals(name, rn, StringComparison.OrdinalIgnoreCase));
		}
		return false;
	}

	private static bool IsXmlChar(char c)
	{
		if ((' ' <= c && c <= '\ud7ff') || c == '\t' || c == '\n' || c == '\r' || ('\ue000' <= c && c <= '\ufffd'))
		{
			return true;
		}
		return false;
	}

	internal static string GetNamePropertyForObjectType(ObjectType type)
	{
		return type switch
		{
			ObjectType.Model => "Name", 
			ObjectType.DataSource => "Name", 
			ObjectType.Table => "Name", 
			ObjectType.Column => "ExplicitName", 
			ObjectType.Partition => "Name", 
			ObjectType.Relationship => "Name", 
			ObjectType.Measure => "Name", 
			ObjectType.Hierarchy => "Name", 
			ObjectType.Level => "Name", 
			ObjectType.Annotation => "Name", 
			ObjectType.Culture => "Name", 
			ObjectType.Perspective => "Name", 
			ObjectType.Role => "Name", 
			_ => "", 
		};
	}

	internal static bool IsNamedObject(ObjectType type)
	{
		switch (type)
		{
		case ObjectType.Model:
		case ObjectType.DataSource:
		case ObjectType.Table:
		case ObjectType.Column:
		case ObjectType.Partition:
		case ObjectType.Relationship:
		case ObjectType.Measure:
		case ObjectType.Hierarchy:
		case ObjectType.Level:
		case ObjectType.Annotation:
		case ObjectType.Culture:
		case ObjectType.Perspective:
		case ObjectType.PerspectiveTable:
		case ObjectType.PerspectiveColumn:
		case ObjectType.PerspectiveHierarchy:
		case ObjectType.PerspectiveMeasure:
		case ObjectType.Role:
		case ObjectType.RoleMembership:
		case ObjectType.TablePermission:
			return true;
		default:
			return false;
		}
	}

	internal static int GetMaxNameLengthForObjectType(ObjectType type)
	{
		return type switch
		{
			ObjectType.Model => 512, 
			ObjectType.DataSource => 512, 
			ObjectType.Table => 512, 
			ObjectType.Column => 512, 
			ObjectType.Partition => 512, 
			ObjectType.Relationship => 512, 
			ObjectType.Measure => 512, 
			ObjectType.Hierarchy => 512, 
			ObjectType.Level => 512, 
			ObjectType.Annotation => 512, 
			ObjectType.Culture => 512, 
			ObjectType.Perspective => 512, 
			ObjectType.PerspectiveTable => 512, 
			ObjectType.PerspectiveColumn => 512, 
			ObjectType.PerspectiveHierarchy => 512, 
			ObjectType.PerspectiveMeasure => 512, 
			ObjectType.Role => 512, 
			ObjectType.RoleMembership => 512, 
			ObjectType.TablePermission => 512, 
			_ => throw new ArgumentOutOfRangeException("type"), 
		};
	}

	internal static string GetUserFriendlyNameOfObjectType(ObjectType type)
	{
		return type switch
		{
			ObjectType.Database => TomSR.ObjectType_Database, 
			ObjectType.Model => TomSR.ObjectType_Model, 
			ObjectType.DataSource => TomSR.ObjectType_DataSource, 
			ObjectType.Table => TomSR.ObjectType_Table, 
			ObjectType.Column => TomSR.ObjectType_Column, 
			ObjectType.AttributeHierarchy => TomSR.ObjectType_AttributeHierarchy, 
			ObjectType.Partition => TomSR.ObjectType_Partition, 
			ObjectType.Relationship => TomSR.ObjectType_Relationship, 
			ObjectType.Measure => TomSR.ObjectType_Measure, 
			ObjectType.Hierarchy => TomSR.ObjectType_Hierarchy, 
			ObjectType.Level => TomSR.ObjectType_Level, 
			ObjectType.Annotation => TomSR.ObjectType_Annotation, 
			ObjectType.KPI => TomSR.ObjectType_KPI, 
			ObjectType.Culture => TomSR.ObjectType_Culture, 
			ObjectType.ObjectTranslation => TomSR.ObjectType_ObjectTranslation, 
			ObjectType.LinguisticMetadata => TomSR.ObjectType_LinguisticMetadata, 
			ObjectType.Perspective => TomSR.ObjectType_Perspective, 
			ObjectType.PerspectiveTable => TomSR.ObjectType_PerspectiveTable, 
			ObjectType.PerspectiveColumn => TomSR.ObjectType_PerspectiveColumn, 
			ObjectType.PerspectiveHierarchy => TomSR.ObjectType_PerspectiveHierarchy, 
			ObjectType.PerspectiveMeasure => TomSR.ObjectType_PerspectiveMeasure, 
			ObjectType.Role => TomSR.ObjectType_ModelRole, 
			ObjectType.RoleMembership => TomSR.ObjectType_ModelRoleMember, 
			ObjectType.TablePermission => TomSR.ObjectType_TablePermission, 
			_ => throw new ArgumentOutOfRangeException("type"), 
		};
	}

	internal static string GetDefaultNameForObjectType(ObjectType type)
	{
		return type switch
		{
			ObjectType.Model => TomSR.DefaultNameForObject_Model, 
			ObjectType.DataSource => TomSR.DefaultNameForObject_DataSource, 
			ObjectType.Table => TomSR.DefaultNameForObject_Table, 
			ObjectType.Column => TomSR.DefaultNameForObject_Column, 
			ObjectType.Partition => TomSR.DefaultNameForObject_Partition, 
			ObjectType.Relationship => TomSR.DefaultNameForObject_Relationship, 
			ObjectType.Measure => TomSR.DefaultNameForObject_Measure, 
			ObjectType.Hierarchy => TomSR.DefaultNameForObject_Hierarchy, 
			ObjectType.Level => TomSR.DefaultNameForObject_Level, 
			ObjectType.Annotation => TomSR.DefaultNameForObject_Annotation, 
			ObjectType.Culture => TomSR.DefaultNameForObject_Culture, 
			ObjectType.Perspective => TomSR.DefaultNameForObject_Perspective, 
			ObjectType.PerspectiveTable => TomSR.DefaultNameForObject_PerspectiveTable, 
			ObjectType.PerspectiveColumn => TomSR.DefaultNameForObject_PerspectiveColumn, 
			ObjectType.PerspectiveHierarchy => TomSR.DefaultNameForObject_PerspectiveHierarchy, 
			ObjectType.PerspectiveMeasure => TomSR.DefaultNameForObject_PerspectiveMeasure, 
			ObjectType.Role => TomSR.DefaultNameForObject_ModelRole, 
			ObjectType.RoleMembership => TomSR.DefaultNameForObject_ModelRoleMember, 
			ObjectType.TablePermission => TomSR.DefaultNameForObject_TablePermission, 
			_ => throw new ArgumentOutOfRangeException("type"), 
		};
	}

	internal static bool TryGetObjectTypeByType(Type type, out ObjectType objectType)
	{
		if (type == typeof(Model))
		{
			objectType = ObjectType.Model;
			return true;
		}
		if (type == typeof(DataSource))
		{
			objectType = ObjectType.DataSource;
			return true;
		}
		if (type == typeof(ProviderDataSource))
		{
			objectType = ObjectType.DataSource;
			return true;
		}
		if (type == typeof(Table))
		{
			objectType = ObjectType.Table;
			return true;
		}
		if (type == typeof(Column))
		{
			objectType = ObjectType.Column;
			return true;
		}
		if (type == typeof(DataColumn))
		{
			objectType = ObjectType.Column;
			return true;
		}
		if (type == typeof(RowNumberColumn))
		{
			objectType = ObjectType.Column;
			return true;
		}
		if (type == typeof(CalculatedTableColumn))
		{
			objectType = ObjectType.Column;
			return true;
		}
		if (type == typeof(CalculatedColumn))
		{
			objectType = ObjectType.Column;
			return true;
		}
		if (type == typeof(AttributeHierarchy))
		{
			objectType = ObjectType.AttributeHierarchy;
			return true;
		}
		if (type == typeof(Partition))
		{
			objectType = ObjectType.Partition;
			return true;
		}
		if (type == typeof(Relationship))
		{
			objectType = ObjectType.Relationship;
			return true;
		}
		if (type == typeof(SingleColumnRelationship))
		{
			objectType = ObjectType.Relationship;
			return true;
		}
		if (type == typeof(Measure))
		{
			objectType = ObjectType.Measure;
			return true;
		}
		if (type == typeof(Hierarchy))
		{
			objectType = ObjectType.Hierarchy;
			return true;
		}
		if (type == typeof(Level))
		{
			objectType = ObjectType.Level;
			return true;
		}
		if (type == typeof(Annotation))
		{
			objectType = ObjectType.Annotation;
			return true;
		}
		if (type == typeof(KPI))
		{
			objectType = ObjectType.KPI;
			return true;
		}
		if (type == typeof(Culture))
		{
			objectType = ObjectType.Culture;
			return true;
		}
		if (type == typeof(ObjectTranslation))
		{
			objectType = ObjectType.ObjectTranslation;
			return true;
		}
		if (type == typeof(LinguisticMetadata))
		{
			objectType = ObjectType.LinguisticMetadata;
			return true;
		}
		if (type == typeof(Perspective))
		{
			objectType = ObjectType.Perspective;
			return true;
		}
		if (type == typeof(PerspectiveTable))
		{
			objectType = ObjectType.PerspectiveTable;
			return true;
		}
		if (type == typeof(PerspectiveColumn))
		{
			objectType = ObjectType.PerspectiveColumn;
			return true;
		}
		if (type == typeof(PerspectiveHierarchy))
		{
			objectType = ObjectType.PerspectiveHierarchy;
			return true;
		}
		if (type == typeof(PerspectiveMeasure))
		{
			objectType = ObjectType.PerspectiveMeasure;
			return true;
		}
		if (type == typeof(ModelRole))
		{
			objectType = ObjectType.Role;
			return true;
		}
		if (type == typeof(ModelRoleMember))
		{
			objectType = ObjectType.RoleMembership;
			return true;
		}
		if (type == typeof(WindowsModelRoleMember))
		{
			objectType = ObjectType.RoleMembership;
			return true;
		}
		if (type == typeof(ExternalModelRoleMember))
		{
			objectType = ObjectType.RoleMembership;
			return true;
		}
		if (type == typeof(TablePermission))
		{
			objectType = ObjectType.TablePermission;
			return true;
		}
		objectType = ObjectType.Null;
		return false;
	}

	internal static bool HasVirtualName(ObjectType type)
	{
		switch (type)
		{
		case ObjectType.Column:
		case ObjectType.PerspectiveTable:
		case ObjectType.PerspectiveColumn:
		case ObjectType.PerspectiveHierarchy:
		case ObjectType.PerspectiveMeasure:
		case ObjectType.RoleMembership:
		case ObjectType.TablePermission:
			return true;
		case ObjectType.Model:
		case ObjectType.DataSource:
		case ObjectType.Table:
		case ObjectType.Partition:
		case ObjectType.Relationship:
		case ObjectType.Measure:
		case ObjectType.Hierarchy:
		case ObjectType.Level:
		case ObjectType.Annotation:
		case ObjectType.Culture:
		case ObjectType.Perspective:
		case ObjectType.Role:
			return false;
		default:
			throw new ArgumentOutOfRangeException("type");
		}
	}

	internal static RefreshTypeMask ConvertRefreshTypeToMask(RefreshType refreshType)
	{
		return refreshType switch
		{
			RefreshType.Full => RefreshTypeMask.Full, 
			RefreshType.ClearValues => RefreshTypeMask.ClearValues, 
			RefreshType.Calculate => RefreshTypeMask.Calculate, 
			RefreshType.DataOnly => RefreshTypeMask.DataOnly, 
			RefreshType.Automatic => RefreshTypeMask.Automatic, 
			RefreshType.Add => RefreshTypeMask.Add, 
			RefreshType.Defragment => RefreshTypeMask.Defragment, 
			_ => throw new ArgumentOutOfRangeException("refreshType"), 
		};
	}

	internal static IEnumerable<RefreshType> ConvertRefreshMaskToType(RefreshTypeMask mask)
	{
		if ((mask & RefreshTypeMask.Full) != RefreshTypeMask.None)
		{
			yield return RefreshType.Full;
			mask ^= RefreshTypeMask.Full;
			if (mask == RefreshTypeMask.None)
			{
				yield break;
			}
		}
		if ((mask & RefreshTypeMask.ClearValues) != RefreshTypeMask.None)
		{
			yield return RefreshType.ClearValues;
			mask ^= RefreshTypeMask.ClearValues;
			if (mask == RefreshTypeMask.None)
			{
				yield break;
			}
		}
		if ((mask & RefreshTypeMask.Calculate) != RefreshTypeMask.None)
		{
			yield return RefreshType.Calculate;
			mask ^= RefreshTypeMask.Calculate;
			if (mask == RefreshTypeMask.None)
			{
				yield break;
			}
		}
		if ((mask & RefreshTypeMask.DataOnly) != RefreshTypeMask.None)
		{
			yield return RefreshType.DataOnly;
			mask ^= RefreshTypeMask.DataOnly;
			if (mask == RefreshTypeMask.None)
			{
				yield break;
			}
		}
		if ((mask & RefreshTypeMask.Automatic) != RefreshTypeMask.None)
		{
			yield return RefreshType.Automatic;
			mask ^= RefreshTypeMask.Automatic;
			if (mask == RefreshTypeMask.None)
			{
				yield break;
			}
		}
		if ((mask & RefreshTypeMask.Add) != RefreshTypeMask.None)
		{
			yield return RefreshType.Add;
			mask ^= RefreshTypeMask.Add;
			if (mask == RefreshTypeMask.None)
			{
				yield break;
			}
		}
		if ((mask & RefreshTypeMask.Defragment) != RefreshTypeMask.None)
		{
			yield return RefreshType.Defragment;
			mask ^= RefreshTypeMask.Defragment;
			_ = mask;
		}
	}

	internal static Exception CreateOopsException()
	{
		return CreateOopsException(string.Empty);
	}

	internal static Exception CreateOopsException(string debugMessage)
	{
		return (Exception)(object)new TomInternalException(debugMessage);
	}

	internal static Exception CreateOopsException(string format, params object[] args)
	{
		return CreateOopsException(string.Format(format, args));
	}

	internal static void Verify(bool condition)
	{
		if (!condition)
		{
			throw CreateOopsException();
		}
	}

	internal static void Verify(bool condition, string message)
	{
		if (!condition)
		{
			throw CreateOopsException(message);
		}
	}

	internal static void Verify(bool condition, string format, params object[] args)
	{
		if (!condition)
		{
			throw CreateOopsException(format, args);
		}
	}

	internal static bool IsSafeException(Exception e)
	{
		if (!(e is StackOverflowException) && !(e is OutOfMemoryException) && !(e is ThreadAbortException) && !(e is AccessViolationException) && !(e is SEHException))
		{
			return !typeof(SecurityException).IsAssignableFrom(e.GetType());
		}
		return false;
	}

	internal static bool EnumTryParse<TEnum>(string strType, out TEnum result, bool ignoreCase = true) where TEnum : struct
	{
		try
		{
			result = (TEnum)Enum.Parse(typeof(TEnum), strType, ignoreCase);
			return true;
		}
		catch (ArgumentException)
		{
			result = default(TEnum);
			return false;
		}
		catch (OverflowException)
		{
			result = default(TEnum);
			return false;
		}
	}

	internal static void CompareCollections<T>(IEnumerable<T> original, IEnumerable<T> current, bool isCurrentIncremental, IEqualityComparer<T> comparer, Action<T> invokeOnRemoved, Action<T> invokeOnAdded, Action<T, T> invokeOnMatching)
	{
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer");
		}
		invokeOnAdded = invokeOnAdded ?? ((Action<T>)delegate
		{
		});
		invokeOnRemoved = invokeOnRemoved ?? ((Action<T>)delegate
		{
		});
		invokeOnMatching = invokeOnMatching ?? ((Action<T, T>)delegate
		{
		});
		HashSet<T> hashSet = new HashSet<T>(comparer);
		Dictionary<T, T> dictionary = new Dictionary<T, T>(comparer);
		foreach (T item in current)
		{
			hashSet.Add(item);
		}
		foreach (T item2 in original)
		{
			Verify(!dictionary.ContainsKey(item2), "Original (as well as Current) sequence is not supposed to contain a pair of elements equal according to IEqualityComparer");
			dictionary[item2] = item2;
		}
		if (!isCurrentIncremental)
		{
			List<T> list = new List<T>();
			foreach (T item3 in original)
			{
				if (!hashSet.Contains(item3))
				{
					list.Add(item3);
				}
			}
			foreach (T item4 in list)
			{
				invokeOnRemoved(item4);
			}
		}
		foreach (T item5 in current)
		{
			if (dictionary.TryGetValue(item5, out var value))
			{
				invokeOnMatching(value, item5);
			}
			else
			{
				invokeOnAdded(item5);
			}
		}
	}
}

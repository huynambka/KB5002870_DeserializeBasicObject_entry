using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server;

internal static class PermissionMetadata
{
	public enum PermissionType
	{
		Global,
		ProjectCategory,
		ResourceCategory
	}

	private static Dictionary<Guid, string> _permissionGuidToNameMap = InitializeGuidToNameMap();

	private static Dictionary<PermissionType, ConcurrentDictionary<Guid, int>> _permissionGuidToIndexMap = new Dictionary<PermissionType, ConcurrentDictionary<Guid, int>>
	{
		{
			PermissionType.Global,
			new ConcurrentDictionary<Guid, int>()
		},
		{
			PermissionType.ProjectCategory,
			new ConcurrentDictionary<Guid, int>()
		},
		{
			PermissionType.ResourceCategory,
			new ConcurrentDictionary<Guid, int>()
		}
	};

	private static Dictionary<PermissionType, ConcurrentDictionary<int, Guid>> _permissionIndexToGuidMap = new Dictionary<PermissionType, ConcurrentDictionary<int, Guid>>
	{
		{
			PermissionType.Global,
			new ConcurrentDictionary<int, Guid>()
		},
		{
			PermissionType.ProjectCategory,
			new ConcurrentDictionary<int, Guid>()
		},
		{
			PermissionType.ResourceCategory,
			new ConcurrentDictionary<int, Guid>()
		}
	};

	private static readonly object _updateLockObject = new object();

	private static Dictionary<Guid, string> InitializeGuidToNameMap()
	{
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		object[] array = new object[2]
		{
			default(PSSecurityGlobalPermission),
			default(PSSecurityCategoryPermission)
		};
		foreach (object obj in array)
		{
			FieldInfo[] array2 = (from f in obj.GetType().GetFields(BindingFlags.Static | BindingFlags.Public)
				where f.FieldType == typeof(Guid)
				where !f.GetCustomAttributes(typeof(ObsoleteAttribute), inherit: false).Any()
				select f).ToArray();
			FieldInfo[] array3 = array2;
			foreach (FieldInfo fieldInfo in array3)
			{
				Guid key = (Guid)fieldInfo.GetValue(obj);
				dictionary[key] = fieldInfo.Name;
			}
		}
		return dictionary;
	}

	public static Guid GetPermissionUidFromBitIndex(int bitIndex, PermissionType permType)
	{
		try
		{
			return _permissionIndexToGuidMap[permType][bitIndex];
		}
		catch (Exception innerException)
		{
			throw new ArgumentOutOfRangeException("bitIndex=" + bitIndex, innerException);
		}
	}

	public static int GetPermissionBitIndex(Guid permissionUid, PermissionType permType)
	{
		if (!_permissionGuidToIndexMap[permType].TryGetValue(permissionUid, out var value))
		{
			lock (_updateLockObject)
			{
				return _permissionGuidToIndexMap[permType].GetOrAdd(permissionUid, delegate
				{
					int count = _permissionGuidToIndexMap[permType].Values.Count;
					_permissionIndexToGuidMap[permType][count] = permissionUid;
					return count;
				});
			}
		}
		return value;
	}

	public static string GetPermissionName(Guid permissionUid)
	{
		if (!_permissionGuidToNameMap.TryGetValue(permissionUid, out var value))
		{
			return permissionUid.ToString(null, CultureInfo.InvariantCulture);
		}
		return value;
	}

	public static string GetPermissionNames(IEnumerable<Guid> permissionUids)
	{
		return string.Join(", ", permissionUids.Select((Guid p) => GetPermissionName(p)));
	}
}

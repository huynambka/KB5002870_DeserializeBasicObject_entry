using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class MetadataRegistry
{
	private const int ExtensionTypeBaseId = 5000;

	private static readonly object coreLock = new object();

	private static readonly List<MetaType> coreTypes = new List<MetaType>();

	private static readonly Dictionary<Type, MetaType> typeTable = new Dictionary<Type, MetaType>();

	[ThreadStatic]
	private static MetadataRegistry currentRegistry;

	private Dictionary<int, MetaType> extendedTypes;

	private List<MetaType> extensionTypes;

	internal static MetadataRegistry Current
	{
		get
		{
			return currentRegistry;
		}
		set
		{
			currentRegistry = value;
		}
	}

	internal MetadataRegistry()
	{
		extendedTypes = new Dictionary<int, MetaType>();
		extensionTypes = new List<MetaType>();
	}

	public static MetaType RegisterType(Type systemType, int baseTypeId = -1)
	{
		if (systemType == null)
		{
			throw new ArgumentNullException("systemType");
		}
		if (baseTypeId == -1)
		{
			if (!typeof(IMetaObject).IsAssignableFrom(systemType))
			{
				throw new ArgumentException(null, "systemType");
			}
		}
		else
		{
			MetaType coreMetaType = GetCoreMetaType(baseTypeId);
			if (coreMetaType.BaseTypeId != -1)
			{
				throw new ArgumentException(null, "baseTypeId");
			}
			if (!coreMetaType.SystemType.IsAssignableFrom(systemType))
			{
				throw new ArgumentException(null, "baseTypeId");
			}
		}
		lock (coreLock)
		{
			if (!typeTable.TryGetValue(systemType, out var value))
			{
				int count = coreTypes.Count;
				value = new MetaType(count, baseTypeId, systemType);
				coreTypes.Add(value);
				typeTable.Add(systemType, value);
				RuntimeHelpers.RunClassConstructor(systemType.TypeHandle);
				return value;
			}
		}
		throw new ArgumentException(null, "systemType");
	}

	public static MetaType RegisterTypeEx(Type systemType)
	{
		if (currentRegistry != null)
		{
			return currentRegistry.InternalRegisterTypeEx(systemType);
		}
		throw new InvalidOperationException();
	}

	public static MetaType GetCoreMetaType(Type systemType)
	{
		return typeTable[systemType];
	}

	public static MetaType GetCoreMetaType(int typeID)
	{
		return coreTypes[typeID];
	}

	public static MetaType GetMetaType(int typeId)
	{
		if (currentRegistry != null)
		{
			return currentRegistry.InternalGetMetaType(typeId);
		}
		return GetCoreMetaType(typeId);
	}

	internal MetaType InternalRegisterTypeEx(Type systemType = null)
	{
		MetaType value;
		if (systemType != null)
		{
			if (!typeTable.TryGetValue(systemType, out value))
			{
				throw new ArgumentException(null, "systemType");
			}
		}
		else
		{
			value = null;
		}
		return InternalRegisterTypeEx(value);
	}

	private MetaType InternalRegisterTypeEx(MetaType metaType)
	{
		if (metaType != null)
		{
			if (!extendedTypes.TryGetValue(metaType.TypeId, out var value))
			{
				value = new MetaType(metaType);
				extendedTypes.Add(metaType.TypeId, value);
			}
			return value;
		}
		int typeId = checked(5000 + extensionTypes.Count);
		MetaType metaType2 = new MetaType(typeId, -1, null);
		extensionTypes.Add(metaType2);
		return metaType2;
	}

	private MetaType InternalGetMetaType(int typeId)
	{
		if (typeId < 0)
		{
			return null;
		}
		if (typeId < 5000)
		{
			if (extendedTypes.TryGetValue(typeId, out var value))
			{
				return value;
			}
			if (typeId < coreTypes.Count)
			{
				return coreTypes[typeId];
			}
			return null;
		}
		typeId = checked(typeId - 5000);
		if (typeId < extensionTypes.Count)
		{
			return extensionTypes[typeId];
		}
		return null;
	}
}

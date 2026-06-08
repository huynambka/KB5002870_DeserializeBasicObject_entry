using System;
using System.Collections;
using System.Reflection;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal class Schema
{
	private struct PropertyNameInfoMap
	{
		public PropertyInfo[] Info;

		public Hashtable Names;

		public PropertyNameInfoMap(PropertyInfo[] info, Hashtable names)
		{
			Info = info;
			Names = names;
		}
	}

	private static Hashtable m_propertyTables;

	private static NodeConsistencyDataTypes[] s_types = new NodeConsistencyDataTypes[5]
	{
		NodeConsistencyDataTypes.Assignment,
		NodeConsistencyDataTypes.Calendar,
		NodeConsistencyDataTypes.Project,
		NodeConsistencyDataTypes.Resource,
		NodeConsistencyDataTypes.Task
	};

	public int NodeConsistencyTypeCount => s_types.Length;

	public Schema()
	{
		if (m_propertyTables == null)
		{
			m_propertyTables = new Hashtable(NodeConsistencyTypeCount);
			InitPropertyCache();
		}
	}

	public NodeConsistencyDataTypes NodeConsistencyType(int index)
	{
		if (index < 0 || index >= s_types.Length)
		{
			throw new ArgumentException("Index must be non-negative and less than NodeConsistencyTypeCount.");
		}
		return s_types[index];
	}

	private void InitPropertyCache()
	{
		InitPropertyCache(NodeConsistencyDataTypes.Assignment, typeof(IAssignmentNodeConsistency));
		InitPropertyCache(NodeConsistencyDataTypes.Calendar, typeof(ICalendarNodeConsistency));
		InitPropertyCache(NodeConsistencyDataTypes.Project, typeof(IProjectNodeConsistency));
		InitPropertyCache(NodeConsistencyDataTypes.Resource, typeof(IResourceNodeConsistency));
		InitPropertyCache(NodeConsistencyDataTypes.Task, typeof(ITaskNodeConsistency));
	}

	private int GetPropertyInfoCount(NodeConsistencyDataTypes nodeConsistencyType)
	{
		int num = -1;
		if (nodeConsistencyType <= NodeConsistencyDataTypes.Resource)
		{
			if (nodeConsistencyType < NodeConsistencyDataTypes.Project)
			{
				goto IL_004b;
			}
			switch (nodeConsistencyType - 1)
			{
			case (NodeConsistencyDataTypes)0L:
				return 10;
			case NodeConsistencyDataTypes.Project | NodeConsistencyDataTypes.Task:
				return 7;
			case NodeConsistencyDataTypes.Project:
				return 16;
			case NodeConsistencyDataTypes.Task:
				goto IL_004b;
			}
		}
		switch (nodeConsistencyType)
		{
		case NodeConsistencyDataTypes.Assignment:
			return 6;
		case NodeConsistencyDataTypes.Calendar:
			return 3;
		}
		goto IL_004b;
		IL_004b:
		throw new ArgumentException("Unrecognized node consistency data type.");
	}

	public PropertyInfo Property(NodeConsistencyDataTypes type, string propertyName)
	{
		PropertyNameInfoMap propertyTable = GetPropertyTable(type);
		if (propertyTable.Names.ContainsKey(propertyName))
		{
			return propertyTable.Info[(int)propertyTable.Names[propertyName]];
		}
		return null;
	}

	public PropertyInfo Property(NodeConsistencyDataTypes type, int ordinal)
	{
		PropertyNameInfoMap propertyTable = GetPropertyTable(type);
		if (ordinal >= 0 && ordinal < GetPropertyInfoCount(type))
		{
			return propertyTable.Info[ordinal];
		}
		return null;
	}

	public NodeConsistencyDataAttribute Attribute(NodeConsistencyDataTypes type, int ordinal)
	{
		PropertyNameInfoMap propertyTable = GetPropertyTable(type);
		NodeConsistencyDataAttribute result = null;
		if (ordinal >= 0 && ordinal < GetPropertyInfoCount(type))
		{
			object[] customAttributes = propertyTable.Info[ordinal].GetCustomAttributes(typeof(NodeConsistencyDataAttribute), inherit: false);
			if (customAttributes != null && customAttributes.Length == 1)
			{
				result = customAttributes[0] as NodeConsistencyDataAttribute;
			}
		}
		return result;
	}

	private PropertyNameInfoMap GetPropertyTable(NodeConsistencyDataTypes type)
	{
		return (PropertyNameInfoMap)m_propertyTables[type];
	}

	private void InitPropertyCache(NodeConsistencyDataTypes nodeConsistencyType, Type type)
	{
		NodeConsistencyDataAttribute nodeConsistencyDataAttribute = null;
		PropertyInfo[] properties = type.GetProperties();
		PropertyInfo[] array = new PropertyInfo[GetPropertyInfoCount(nodeConsistencyType)];
		Hashtable hashtable = new Hashtable(properties.Length);
		for (int i = 0; i < properties.Length; i++)
		{
			object[] customAttributes = properties[i].GetCustomAttributes(typeof(NodeConsistencyDataAttribute), inherit: false);
			if (customAttributes != null && customAttributes.Length == 1 && customAttributes[0] is NodeConsistencyDataAttribute nodeConsistencyDataAttribute2)
			{
				hashtable[nodeConsistencyDataAttribute2.Name] = nodeConsistencyDataAttribute2.Ordinal;
				array[nodeConsistencyDataAttribute2.Ordinal] = properties[i];
			}
		}
		m_propertyTables[nodeConsistencyType] = new PropertyNameInfoMap(array, hashtable);
	}
}

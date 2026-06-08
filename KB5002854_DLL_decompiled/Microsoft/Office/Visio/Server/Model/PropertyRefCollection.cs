using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PropertyRefCollection
{
	private List<PropertyRefGroup> groups;

	public int GroupCount => groups.Count;

	public PropertyRefCollection(PropertyRef propertyRef)
	{
		groups = new List<PropertyRefGroup>();
		groups.Add(new PropertyRefGroup(propertyRef));
	}

	private PropertyRefCollection(int capacity)
	{
		groups = new List<PropertyRefGroup>(capacity);
	}

	public PropertyRefGroup GetGroup(int index)
	{
		return groups[index];
	}

	public bool Contains(PropertyRef propertyRef)
	{
		PropertyRefGroup item = PropertyRefGroup.CreateSearchTarget(propertyRef.TreeRef);
		int num = groups.BinarySearch(item, PropertyRefGroup.DefaultComparer);
		if (num >= 0)
		{
			return groups[num].Contains(propertyRef);
		}
		return false;
	}

	public bool Insert(PropertyRef propertyRef)
	{
		PropertyRefGroup item = PropertyRefGroup.CreateSearchTarget(propertyRef.TreeRef);
		int num = groups.BinarySearch(item, PropertyRefGroup.DefaultComparer);
		if (num >= 0)
		{
			return groups[num].Insert(propertyRef);
		}
		groups.Insert(~num, new PropertyRefGroup(propertyRef));
		return true;
	}

	public bool Remove(PropertyRef propertyRef)
	{
		PropertyRefGroup item = PropertyRefGroup.CreateSearchTarget(propertyRef.TreeRef);
		int num = groups.BinarySearch(item, PropertyRefGroup.DefaultComparer);
		if (num >= 0)
		{
			return groups[num].Remove(propertyRef);
		}
		groups.RemoveAt(~num);
		return true;
	}

	public PropertyRefCollection Clone()
	{
		PropertyRefCollection propertyRefCollection = new PropertyRefCollection(groups.Capacity);
		for (int i = 0; i < groups.Count; i = checked(i + 1))
		{
			propertyRefCollection.groups.Add(groups[i].Clone());
		}
		return propertyRefCollection;
	}

	public void UpdateTreeRef(int groupIndex, TreeRef treeRef)
	{
		PropertyRefGroup value = groups[groupIndex];
		value.UpdateTreeRef(treeRef);
		groups[groupIndex] = value;
	}

	public void Iterate(Action<PropertyRef> action)
	{
		checked
		{
			for (int i = 0; i < GroupCount; i++)
			{
				PropertyRefGroup propertyRefGroup = GetGroup(i);
				for (int j = 0; j < propertyRefGroup.TreePathCount; j++)
				{
					action(new PropertyRef(propertyRefGroup.TreeRef, propertyRefGroup.GetTreePath(j)));
				}
			}
		}
	}
}

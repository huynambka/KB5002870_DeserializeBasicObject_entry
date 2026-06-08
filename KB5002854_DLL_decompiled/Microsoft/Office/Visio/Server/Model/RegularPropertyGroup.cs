using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class RegularPropertyGroup : MetaPropertyGroup
{
	private readonly MetaProperty firstProperty;

	private readonly List<MetaProperty> properties;

	private readonly int firstIndex;

	public override MetaProperty FirstProperty => firstProperty;

	public override int FirstIndex => firstIndex;

	public override int LastIndex => properties[checked(properties.Count - 1)].Index;

	public override int MinCapacity => properties.Count;

	public override int MaxCapacity => properties.Count;

	internal RegularPropertyGroup(MetaProperty property)
		: base(property)
	{
		if (property.IsIndexer)
		{
			throw new ArgumentException(null, "property");
		}
		properties = new List<MetaProperty>();
		firstIndex = property.Index;
		checked
		{
			if (property.Position.Index != 65535)
			{
				for (int i = 0; i < property.Position.Index; i++)
				{
					properties.Add(null);
					firstIndex--;
				}
			}
			properties.Add(property);
			firstProperty = property;
		}
	}

	private RegularPropertyGroup(RegularPropertyGroup source)
		: base(source.firstProperty)
	{
		firstProperty = source.firstProperty;
		properties = new List<MetaProperty>(source.properties);
		firstIndex = source.firstIndex;
	}

	public override MetaProperty GetPropertyAtIndex(int index)
	{
		return properties[index];
	}

	public override MetaProperty TryGetPropertyAtIndex(int index)
	{
		if (index >= 0 && index < properties.Count)
		{
			return properties[index];
		}
		return null;
	}

	public override void IterateProperties(Action<MetaProperty> action)
	{
		int count = properties.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			MetaProperty metaProperty = properties[i];
			if (metaProperty != null)
			{
				action(metaProperty);
			}
		}
	}

	internal override bool TryAdd(MetaProperty property)
	{
		if (property.IsIndexer)
		{
			return false;
		}
		checked
		{
			int num = property.Index - FirstIndex;
			int count = properties.Count;
			if (num < count)
			{
				throw new ArgumentException(null, "property");
			}
			for (int i = count; i < num; i++)
			{
				properties.Add(null);
			}
			properties.Add(property);
			return true;
		}
	}

	internal override MetaPropertyGroup Clone()
	{
		return new RegularPropertyGroup(this);
	}
}

using System;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class MetaPropertyGroup
{
	public abstract MetaProperty FirstProperty { get; }

	public abstract int FirstIndex { get; }

	public abstract int LastIndex { get; }

	public abstract int MinCapacity { get; }

	public abstract int MaxCapacity { get; }

	internal MetaPropertyGroup(MetaProperty property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
	}

	public abstract MetaProperty GetPropertyAtIndex(int index);

	public abstract MetaProperty TryGetPropertyAtIndex(int index);

	public abstract void IterateProperties(Action<MetaProperty> action);

	internal static MetaPropertyGroup Create(MetaProperty property)
	{
		if (property.IsIndexer)
		{
			return new IndexerPropertyGroup(property);
		}
		return new RegularPropertyGroup(property);
	}

	internal abstract bool TryAdd(MetaProperty property);

	internal abstract MetaPropertyGroup Clone();
}

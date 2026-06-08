using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class IndexerPropertyGroup : MetaPropertyGroup
{
	private readonly MetaProperty indexer;

	public override MetaProperty FirstProperty => indexer;

	public override int FirstIndex => indexer.Index;

	public override int LastIndex => checked(indexer.Index + indexer.MaxCount - 1);

	public override int MinCapacity => 0;

	public override int MaxCapacity => indexer.MaxCount;

	internal IndexerPropertyGroup(MetaProperty property)
		: base(property)
	{
		if (!property.IsIndexer)
		{
			throw new ArgumentException(null, "property");
		}
		indexer = property;
	}

	public override MetaProperty GetPropertyAtIndex(int index)
	{
		return indexer;
	}

	public override MetaProperty TryGetPropertyAtIndex(int index)
	{
		if (index >= 0 && index <= MaxCapacity)
		{
			return indexer;
		}
		return null;
	}

	public override void IterateProperties(Action<MetaProperty> action)
	{
		action(indexer);
	}

	internal override bool TryAdd(MetaProperty property)
	{
		return false;
	}

	internal override MetaPropertyGroup Clone()
	{
		return new IndexerPropertyGroup(indexer);
	}
}

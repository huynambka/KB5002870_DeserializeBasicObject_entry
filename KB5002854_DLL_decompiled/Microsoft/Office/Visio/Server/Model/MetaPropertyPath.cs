using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class MetaPropertyPath
{
	public static readonly MetaPropertyPath Empty = new MetaPropertyPath();

	private readonly MetaProperty property0;

	private readonly MetaProperty property1;

	private readonly MetaProperty property2;

	private readonly byte propertyCount;

	private readonly byte indexerCount;

	public int PropertyCount => propertyCount;

	public int IndexerCount => indexerCount;

	public PositionTreePath ValuePath
	{
		get
		{
			if (indexerCount != 0)
			{
				throw new InvalidOperationException();
			}
			return propertyCount switch
			{
				1 => new PositionTreePath(property0.Position), 
				2 => new PositionTreePath(property0.Position, property1.Position), 
				3 => new PositionTreePath(property0.Position, property1.Position, property2.Position), 
				_ => throw new InvalidOperationException(), 
			};
		}
	}

	private MetaPropertyPath()
	{
	}

	public MetaPropertyPath(MetaProperty property0)
	{
		this.property0 = property0;
		checked
		{
			if (this.property0.IsIndexer)
			{
				indexerCount = (byte)unchecked((int)checked(unchecked((uint)indexerCount) + 1u));
			}
			propertyCount = 1;
		}
	}

	public MetaPropertyPath(MetaProperty property0, MetaProperty property1)
	{
		this.property0 = property0;
		checked
		{
			if (this.property0.IsIndexer)
			{
				indexerCount = (byte)unchecked((int)checked(unchecked((uint)indexerCount) + 1u));
			}
			this.property1 = property1;
			if (this.property1.IsIndexer)
			{
				indexerCount = (byte)unchecked((int)checked(unchecked((uint)indexerCount) + 1u));
			}
			propertyCount = 2;
		}
	}

	public MetaPropertyPath(MetaProperty property0, MetaProperty property1, MetaProperty property2)
	{
		this.property0 = property0;
		checked
		{
			if (this.property0.IsIndexer)
			{
				indexerCount = (byte)unchecked((int)checked(unchecked((uint)indexerCount) + 1u));
			}
			this.property1 = property1;
			if (this.property1.IsIndexer)
			{
				indexerCount = (byte)unchecked((int)checked(unchecked((uint)indexerCount) + 1u));
			}
			this.property2 = property2;
			if (this.property2.IsIndexer)
			{
				indexerCount = (byte)unchecked((int)checked(unchecked((uint)indexerCount) + 1u));
			}
			propertyCount = 3;
		}
	}

	public MetaPropertyPath Append(MetaProperty property)
	{
		return propertyCount switch
		{
			0 => new MetaPropertyPath(property), 
			1 => new MetaPropertyPath(property0, property), 
			2 => new MetaPropertyPath(property0, property1, property), 
			_ => throw new InvalidOperationException(), 
		};
	}
}

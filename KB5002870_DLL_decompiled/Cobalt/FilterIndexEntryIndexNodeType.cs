using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterIndexEntryIndexNodeType;

namespace Cobalt;

[AutoRandomUsingConstructor]
[FilterImp(typeof(FilterImpIndexEntryKeyType))]
public class FilterIndexEntryIndexNodeType : Filter, IEquatable<FilterIndexEntryIndexNodeType>
{
	public readonly IndexNodeType IndexNodeType;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterIndexEntryIndexNodeType(IndexNodeType indexNodeType, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		IndexNodeType = indexNodeType;
	}

	public override string ToString()
	{
		return $"FilterIndexEntryIndexNodeType({IndexNodeType})";
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals((FilterIndexEntryIndexNodeType)right);
	}

	public bool Equals(FilterIndexEntryIndexNodeType other)
	{
		if (other == null)
		{
			return false;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return IndexNodeType == other.IndexNodeType;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterIndexEntryIndexNodeType(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			IndexNodeType = argumentsElement.IndexNodeType;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				IndexNodeType = IndexNodeType
			});
		}
	}
}

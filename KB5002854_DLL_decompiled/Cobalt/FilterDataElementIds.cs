using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterDataElementIds;

namespace Cobalt;

[AutoRandomUsingConstructor]
[FilterImp(typeof(FilterImpDataElementIds))]
public class FilterDataElementIds : Filter, IEquatable<FilterDataElementIds>
{
	public readonly ImmutableList<DataElementId> DataElementIds;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterDataElementIds(ImmutableList<DataElementId> dataElementIds, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		DataElementIds = dataElementIds;
	}

	public FilterDataElementIds(DataElementId dataElementId)
	{
		DataElementIds = ImmutableList.Create<DataElementId>(dataElementId);
	}

	public override string ToString()
	{
		return string.Format("FilterImpDataElementIds({0})", string.Join(",", (IEnumerable<DataElementId>)DataElementIds));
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
		return Equals((FilterDataElementIds)right);
	}

	public bool Equals(FilterDataElementIds other)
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
		return ((IEnumerable<DataElementId>)DataElementIds).OrderBy((DataElementId x) => x).SequenceEqual(((IEnumerable<DataElementId>)other.DataElementIds).OrderBy((DataElementId x) => x));
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterDataElementIds(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			DataElementIds = argumentsElement.DataElementIds;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				DataElementIds = DataElementIds
			});
		}
	}
}

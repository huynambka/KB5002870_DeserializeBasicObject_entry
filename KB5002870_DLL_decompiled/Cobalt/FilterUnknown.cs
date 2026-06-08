using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class FilterUnknown : Filter, IEquatable<FilterUnknown>
{
	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterUnknown()
	{
	}

	public override string ToString()
	{
		return "FilterUnknown";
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
		return Equals((FilterUnknown)right);
	}

	public bool Equals(FilterUnknown other)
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
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterUnknown(RootElement rootElement)
		: base(rootElement)
	{
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;

namespace Cobalt;

[AutoRandomUsingConstructor]
[FilterImp(typeof(FilterImpAll))]
public class FilterAll : Filter, IEquatable<FilterAll>
{
	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterAll(UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
	}

	public override string ToString()
	{
		return "FilterAll";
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
		return Equals((FilterAll)right);
	}

	public bool Equals(FilterAll other)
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
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterAll(RootElement rootElement)
		: base(rootElement)
	{
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
	}
}

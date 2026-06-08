using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterStoreSize;

namespace Cobalt;

[AutoRandomUsingConstructor]
[FilterImp(typeof(FilterImpStoreSize))]
public class FilterStoreSize : Filter, IEquatable<FilterStoreSize>
{
	public readonly ulong SizeToCompare;

	public readonly bool MatchAllIfStoreSizeGreater;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterStoreSize(ulong sizeToCompare, bool matchAllIfStoreSizeGreater, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		SizeToCompare = sizeToCompare;
		MatchAllIfStoreSizeGreater = matchAllIfStoreSizeGreater;
	}

	public override string ToString()
	{
		if (MatchAllIfStoreSizeGreater)
		{
			return string.Format(CultureInfo.InvariantCulture, "Match all if store size > {0}", new object[1] { SizeToCompare });
		}
		return string.Format(CultureInfo.InvariantCulture, "Match all if store size < {0}", new object[1] { SizeToCompare });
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
		return Equals((FilterStoreSize)right);
	}

	public bool Equals(FilterStoreSize other)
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
		return SizeToCompare == other.SizeToCompare;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterStoreSize(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			SizeToCompare = argumentsElement.SizeToCompare;
			MatchAllIfStoreSizeGreater = argumentsElement.MatchAllIfStoreSizeGreater;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				SizeToCompare = SizeToCompare,
				MatchAllIfStoreSizeGreater = MatchAllIfStoreSizeGreater
			});
		}
	}
}

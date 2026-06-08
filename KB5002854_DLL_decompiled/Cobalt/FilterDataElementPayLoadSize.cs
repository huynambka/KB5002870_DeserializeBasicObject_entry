using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterDataElementPayLoadSize;

namespace Cobalt;

[AutoRandomUsingConstructor]
[FilterImp(typeof(FilterImpDataElementPayloadSize))]
public class FilterDataElementPayLoadSize : Filter, IEquatable<FilterDataElementPayLoadSize>
{
	[AutoRandomEnum]
	public enum ComparisonType : uint
	{
		EqualTo,
		GreaterThan,
		LessThan,
		GreaterThanOrEqualTo,
		LessThanOrEqualTo
	}

	public readonly ulong PayloadSize;

	public readonly ComparisonType TheComparisonType;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterDataElementPayLoadSize(ulong payloadSize, ComparisonType comparisonType, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		PayloadSize = payloadSize;
		TheComparisonType = comparisonType;
	}

	public bool MatchesDataElementWithPayLoadSize(ulong payloadSize)
	{
		return TheComparisonType switch
		{
			ComparisonType.EqualTo => payloadSize == PayloadSize, 
			ComparisonType.GreaterThan => payloadSize > PayloadSize, 
			ComparisonType.LessThan => payloadSize < PayloadSize, 
			ComparisonType.GreaterThanOrEqualTo => payloadSize >= PayloadSize, 
			ComparisonType.LessThanOrEqualTo => payloadSize <= PayloadSize, 
			_ => throw new ErrorExceptionTag(23659847u, ErrorValue.UnableToApplyFilter), 
		};
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "FilterDataElementPayLoadSize({0},{1})", new object[2] { PayloadSize, TheComparisonType });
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
		return Equals((FilterDataElementPayLoadSize)right);
	}

	public bool Equals(FilterDataElementPayLoadSize other)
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
		if (PayloadSize == other.PayloadSize)
		{
			return TheComparisonType == other.TheComparisonType;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterDataElementPayLoadSize(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			PayloadSize = argumentsElement.PayloadSize;
			TheComparisonType = argumentsElement.ComparisonType;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				PayloadSize = PayloadSize,
				ComparisonType = TheComparisonType
			});
		}
	}
}

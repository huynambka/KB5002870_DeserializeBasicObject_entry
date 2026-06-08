using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterDataElementType;

namespace Cobalt;

[AutoRandomUsingConstructor]
[FilterImp(typeof(FilterImpDataElementType))]
public class FilterDataElementType : Filter, IEquatable<FilterDataElementType>
{
	public readonly DataElementType DataElementType;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterDataElementType(DataElementType dataElementType, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		DataElementType = dataElementType;
	}

	public override string ToString()
	{
		return $"FilterDataElementType({DataElementType})";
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
		return Equals((FilterDataElementType)right);
	}

	public bool Equals(FilterDataElementType other)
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
		return DataElementType == other.DataElementType;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterDataElementType(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			DataElementType = argumentsElement.DataElementType;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				DataElementType = DataElementType
			});
		}
	}
}

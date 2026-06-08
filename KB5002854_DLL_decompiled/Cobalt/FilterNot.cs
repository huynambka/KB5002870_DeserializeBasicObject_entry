using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterNot;

namespace Cobalt;

[FilterImp(typeof(FilterImpNot))]
public class FilterNot : Filter, IEquatable<FilterNot>
{
	public readonly Filter NotArg;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public override IEnumerable<Filter> Children => NotArg.AsEnumerable();

	[AutoRandomConstructor]
	public FilterNot(Filter notArg, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		NotArg = notArg;
	}

	public override string ToString()
	{
		return $"FilterNot({NotArg})";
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
		return Equals((FilterNot)right);
	}

	public bool Equals(FilterNot other)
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
		return NotArg.Equals(other.NotArg);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterNot(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			NotArg = argumentsElement.NotArg;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				NotArg = NotArg
			});
		}
	}
}

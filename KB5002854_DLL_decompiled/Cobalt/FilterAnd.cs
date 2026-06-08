using System;
using System.Collections.Generic;
using System.Globalization;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterAnd;

namespace Cobalt;

[FilterImp(typeof(FilterImpAnd))]
public class FilterAnd : Filter, IEquatable<FilterAnd>
{
	public readonly Filter AndArg1;

	public readonly Filter AndArg2;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public override IEnumerable<Filter> Children => new Filter[2] { AndArg1, AndArg2 };

	[AutoRandomConstructor]
	public FilterAnd(Filter andArg1, Filter andArg2, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		AndArg1 = andArg1;
		AndArg2 = andArg2;
	}

	public FilterAnd(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			AndArg1 = argumentsElement.AndArg1;
			AndArg2 = argumentsElement.AndArg2;
		}
	}

	public static Filter Create(params Filter[] andArgs)
	{
		if (andArgs == null)
		{
			return null;
		}
		Filter filter = null;
		checked
		{
			for (int num = andArgs.Length - 1; num >= 0; num--)
			{
				if (andArgs[num] != null)
				{
					filter = ((filter != null) ? new FilterAnd(andArgs[num], filter) : andArgs[num]);
				}
			}
			return filter;
		}
	}

	public bool GetArgsAs<TFilter1, TFilter2>(out TFilter1 filter1, out TFilter2 filter2) where TFilter1 : Filter where TFilter2 : Filter
	{
		if (AndArg1 is TFilter1 && AndArg2 is TFilter2)
		{
			filter1 = (TFilter1)AndArg1;
			filter2 = (TFilter2)AndArg2;
			return true;
		}
		if (AndArg1 is TFilter2 && AndArg2 is TFilter1)
		{
			filter1 = (TFilter1)AndArg2;
			filter2 = (TFilter2)AndArg1;
			return true;
		}
		filter1 = null;
		filter2 = null;
		return false;
	}

	public List<Filter> GetAndChain()
	{
		List<Filter> list = new List<Filter>();
		BuildAndChain(list);
		return list;
	}

	private void BuildAndChain(ICollection<Filter> list)
	{
		if (AndArg1 is FilterAnd && !(AndArg2 is FilterAnd))
		{
			list.Add(AndArg2);
			((FilterAnd)AndArg1).BuildAndChain(list);
		}
		else if (AndArg2 is FilterAnd && !(AndArg1 is FilterAnd))
		{
			list.Add(AndArg1);
			((FilterAnd)AndArg2).BuildAndChain(list);
		}
		else
		{
			list.Add(AndArg1);
			list.Add(AndArg2);
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "FilterAnd({0}, {1})", new object[2] { AndArg1, AndArg2 });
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
		return Equals((FilterAnd)right);
	}

	public bool Equals(FilterAnd other)
	{
		if (other == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (AndArg1.Equals(other.AndArg1) && AndArg2.Equals(other.AndArg2))
		{
			return true;
		}
		if (AndArg1.Equals(other.AndArg2) && AndArg2.Equals(other.AndArg1))
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				AndArg1 = AndArg1,
				AndArg2 = AndArg2
			});
		}
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterOr;

namespace Cobalt;

[FilterImp(typeof(FilterImpOr))]
public class FilterOr : Filter, IEquatable<FilterOr>
{
	public readonly Filter OrArg1;

	public readonly Filter OrArg2;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public override IEnumerable<Filter> Children => new Filter[2] { OrArg1, OrArg2 };

	[AutoRandomConstructor]
	public FilterOr(Filter orArg1, Filter orArg2, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		OrArg1 = orArg1;
		OrArg2 = orArg2;
	}

	public static Filter Create(params Filter[] orArgs)
	{
		if (orArgs == null)
		{
			return null;
		}
		Filter filter = null;
		checked
		{
			for (int num = orArgs.Length - 1; num >= 0; num--)
			{
				if (orArgs[num] != null)
				{
					filter = ((filter != null) ? new FilterOr(orArgs[num], filter) : orArgs[num]);
				}
			}
			return filter;
		}
	}

	public bool GetArgsAs<TFilter1, TFilter2>(out TFilter1 filter1, out TFilter2 filter2) where TFilter1 : Filter where TFilter2 : Filter
	{
		if (OrArg1 is TFilter1 && OrArg2 is TFilter2)
		{
			filter1 = (TFilter1)OrArg1;
			filter2 = (TFilter2)OrArg2;
			return true;
		}
		if (OrArg1 is TFilter2 && OrArg2 is TFilter1)
		{
			filter1 = (TFilter1)OrArg2;
			filter2 = (TFilter2)OrArg1;
			return true;
		}
		filter1 = null;
		filter2 = null;
		return false;
	}

	public List<Filter> GetOrChain()
	{
		List<Filter> list = new List<Filter>();
		BuildOrChain(list);
		return list;
	}

	private void BuildOrChain(ICollection<Filter> list)
	{
		if (OrArg1 is FilterOr && !(OrArg2 is FilterOr))
		{
			list.Add(OrArg2);
			((FilterOr)OrArg1).BuildOrChain(list);
		}
		else if (OrArg2 is FilterOr && !(OrArg1 is FilterOr))
		{
			list.Add(OrArg1);
			((FilterOr)OrArg2).BuildOrChain(list);
		}
		else
		{
			list.Add(OrArg1);
			list.Add(OrArg2);
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "FilterOr({0}, {1})", new object[2] { OrArg1, OrArg2 });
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
		return Equals((FilterOr)right);
	}

	public bool Equals(FilterOr other)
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
		if (OrArg1.Equals(other.OrArg1) && OrArg2.Equals(other.OrArg2))
		{
			return true;
		}
		if (OrArg1.Equals(other.OrArg2) && OrArg2.Equals(other.OrArg1))
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterOr(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			OrArg1 = argumentsElement.OrArg1;
			OrArg2 = argumentsElement.OrArg2;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				OrArg1 = OrArg1,
				OrArg2 = OrArg2
			});
		}
	}
}

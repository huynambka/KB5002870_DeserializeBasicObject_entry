using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterCellHierarchy;

namespace Cobalt;

[AutoRandomUsingConstructor]
[FilterImp(typeof(FilterImpCellHierarchy))]
public class FilterCellHierarchy : Filter, IEquatable<FilterCellHierarchy>
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public RootId RootCellToStartAt { get; private set; }

	public bool MatchRootCell { get; private set; }

	public int IndexOfChildCell { get; private set; }

	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterCellHierarchy(RootId rootCellToStartAt, bool matchRootCell, int indexOfChildCell, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		RootCellToStartAt = rootCellToStartAt;
		MatchRootCell = matchRootCell;
		IndexOfChildCell = indexOfChildCell;
	}

	public override string ToString()
	{
		return $"FilterCellHierarchy({RootCellToStartAt},{MatchRootCell},{IndexOfChildCell})";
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
		return Equals((FilterCellHierarchy)right);
	}

	public bool Equals(FilterCellHierarchy other)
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

	public FilterCellHierarchy(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			RootCellToStartAt = argumentsElement.RootCellToStartAt;
			MatchRootCell = argumentsElement.MatchRootCell;
			IndexOfChildCell = checked((int)argumentsElement.IndexOfChildCell);
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				RootCellToStartAt = RootCellToStartAt,
				MatchRootCell = MatchRootCell,
				IndexOfChildCell = checked((ulong)IndexOfChildCell)
			});
		}
	}
}

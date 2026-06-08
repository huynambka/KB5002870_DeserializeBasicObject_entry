using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Filter;
using Cobalt.SerializationElements.FilterIndexHierarchy;

namespace Cobalt;

[AutoRandomUsingConstructor]
[FilterImp(typeof(FilterImpIndexHierarchy))]
public class FilterIndexHierarchy : Filter, IEquatable<FilterIndexHierarchy>
{
	[AutoRandomEnum]
	[Flags]
	public enum Depth : uint
	{
		[ExcludeFromRandom]
		TraverseNone = 0u,
		[ExcludeFromRandom]
		TraverseFirstEdge = 1u,
		[ExcludeFromRandom]
		TraverseRevisionEdges = 2u,
		[ExcludeFromRandom]
		TraverseCellEdges = 4u,
		[ExcludeFromRandom]
		TraverseDataElementEdges = 8u,
		[ExcludeFromRandom]
		TraverseFirstCellEdge = 0x10u,
		[ExcludeFromRandom]
		OnlyTopLevelKeyTopologies = 0x20u,
		IndexOnly = 0u,
		FirstDataElement = 1u,
		SingleLevel = 0xBu,
		Deep = 0xFu,
		SingleCell = 0xBu,
		[ExcludeFromRandom]
		RootCellManifests = 0xDu
	}

	public readonly IndexNodeId HierarchyRoot;

	public readonly Depth TheDepth;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ArgumentsElement),
		1
	} };

	public bool HierarchyRootContainsWildcards
	{
		get
		{
			if (HierarchyRoot.IndexNodeType == IndexNodeType.CellId)
			{
				CellId cellId = HierarchyRoot.AsCellId();
				if (!cellId.Context.IsNil)
				{
					return cellId.Value.IsNil;
				}
				return true;
			}
			return false;
		}
	}

	public override IEnumerable<Filter> Children => Enumerable.Empty<Filter>();

	[AutoRandomConstructor]
	public FilterIndexHierarchy(IndexNodeId key, Depth depth, UnsupportedBehavior unsupportedBehavior = UnsupportedBehavior.Fail)
		: base(unsupportedBehavior)
	{
		HierarchyRoot = key;
		TheDepth = depth;
	}

	public bool HierarchyRootMatchesKey(IndexNodeId key)
	{
		if (HierarchyRoot.IndexNodeType == IndexNodeType.CellId)
		{
			if (key.IndexNodeType != IndexNodeType.CellId)
			{
				return false;
			}
			CellId cellId = HierarchyRoot.AsCellId();
			CellId cellId2 = key.AsCellId();
			if (cellId.Context.IsNil || cellId.Context == cellId2.Context)
			{
				if (!cellId.Value.IsNil)
				{
					return cellId.Value == cellId2.Value;
				}
				return true;
			}
			return false;
		}
		return HierarchyRoot == key;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "FilterIndexHierarchy({0},{1})", new object[2] { HierarchyRoot, TheDepth });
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
		return Equals((FilterIndexHierarchy)right);
	}

	public bool Equals(FilterIndexHierarchy other)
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
		if (HierarchyRoot == other.HierarchyRoot)
		{
			return TheDepth == other.TheDepth;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public FilterIndexHierarchy(RootElement rootElement)
		: base(rootElement)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ArgumentsElement argumentsElement = rootElement.FindChild<ArgumentsElement>();
			HierarchyRoot = argumentsElement.HierarchyRoot;
			TheDepth = argumentsElement.TheDepth;
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			writer.Write(new ArgumentsElement
			{
				HierarchyRoot = HierarchyRoot,
				TheDepth = TheDepth
			});
		}
	}
}

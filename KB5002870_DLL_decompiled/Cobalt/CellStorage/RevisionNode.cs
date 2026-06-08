using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class RevisionNode : SingleChildIndexNode<RevisionNode, RevisionManifestNode>
{
	private int _cellRefCount;

	public RevisionId RevisionId => Id.AsIndexNodeId.AsRevisionId();

	public RevisionId BaseRevisionId
	{
		get
		{
			if (RevisionManifestNode.BaseRevisionNode == null)
			{
				return RevisionId.Nil;
			}
			return RevisionManifestNode.BaseRevisionNode.RevisionId;
		}
	}

	public int CellRefCount
	{
		get
		{
			return _cellRefCount;
		}
		set
		{
			MarkDirty(DirtyReason.NodeContent);
			_cellRefCount = value;
		}
	}

	public bool IsPinnedRevision => CellRefCount > 0;

	public RevisionManifestNode RevisionManifestNode
	{
		get
		{
			return base.ChildDataElement;
		}
		set
		{
			base.ChildDataElement = value;
		}
	}

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 12u);

	public override string FriendlyId => $"RID:{Id.AsIndexNodeId.AsRevisionId()}";

	public override string FriendlyName => "Revision";

	public override string DiagnosticNodeString
	{
		get
		{
			ExtendedGuid value = Id.AsIndexNodeId.AsRevisionId().Value;
			return string.Format(CultureInfo.InvariantCulture, "Revision\r\n{{{0},{1}}}", new object[2]
			{
				value.Guid.ToString().Substring(0, 3),
				(value.Integer >= 100) ? "---" : value.Integer.ToString(CultureInfo.InvariantCulture)
			});
		}
	}

	public RevisionNode(RevisionId revisionId)
		: base(new DataElementGraphNodeId(revisionId))
	{
		if (revisionId.IsNil)
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	public RevisionNode()
		: this(RevisionId.New())
	{
	}

	public RevisionNode(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount, int cellRefCount)
		: base(id, edges, refCount)
	{
		if (id.IndexNodeType != IndexNodeType.RevisionId)
		{
			throw new ArgumentException("Key must be of type CellId");
		}
		_cellRefCount = cellRefCount;
	}

	public IEnumerable<RevisionNode> GetRevisionChain()
	{
		HashSet<DataElementGraphNode> cycleDetectionSet = new HashSet<DataElementGraphNode>();
		RevisionNode next = this;
		while (next != null)
		{
			RevisionNode current = next;
			next = next.RevisionManifestNode.BaseRevisionNode ?? null;
			if (cycleDetectionSet.Contains(current))
			{
				throw new ErrorExceptionTag(23659746u, ErrorValue.RevisionDependencyCycle);
			}
			cycleDetectionSet.Add(current);
			yield return current;
		}
	}

	public bool SameStateAs(RevisionNode other)
	{
		RevisionObjectGraph revisionObjectGraph = new RevisionObjectGraph(this);
		RevisionObjectGraph revisionObjectGraph2 = new RevisionObjectGraph(other);
		return revisionObjectGraph.GetGraphDepthFirstTraverser().SequenceEqual(revisionObjectGraph2.GetGraphDepthFirstTraverser());
	}

	public RevisionNode WithRevisionManifest(RevisionManifestNode revisionManifestNode)
	{
		DefaultChild = revisionManifestNode;
		return this;
	}

	public override string ToString()
	{
		return string.Format("Rid: {0}, Base: {1}", RevisionId, BaseRevisionId.IsNil ? "None" : BaseRevisionId.ToString());
	}

	protected override void OnAfterConnect(NodeParent nodeParent)
	{
		base.OnAfterConnect(nodeParent);
		checked
		{
			if (nodeParent.TheKind == NodeParent.Kind.Node && nodeParent.Node is CellManifestNode)
			{
				CellRefCount++;
			}
		}
	}

	protected override void OnAfterDisconnect(NodeParent nodeParent)
	{
		base.OnAfterDisconnect(nodeParent);
		checked
		{
			if (nodeParent.TheKind == NodeParent.Kind.Node && nodeParent.Node is CellManifestNode)
			{
				CellRefCount--;
			}
		}
	}

	internal override void ValidateForCommit()
	{
		if (DefaultChild == null)
		{
			throw new ErrorExceptionTag(23659747u, ErrorValue.InvalidRevisionIdIndexUpdate);
		}
	}
}

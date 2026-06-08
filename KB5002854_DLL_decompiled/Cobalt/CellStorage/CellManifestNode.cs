using System;
using Cobalt.Base;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class CellManifestNode : SingleIndexChildDataElementNode<RevisionNode>
{
	public RevisionNode Revision
	{
		get
		{
			return base.Child;
		}
		set
		{
			base.Child = value;
		}
	}

	public RevisionManifestNode RevisionManifest
	{
		get
		{
			if (base.Child == null)
			{
				return null;
			}
			return base.Child.ChildDataElement;
		}
	}

	public RevisionId RevisionId
	{
		get
		{
			if (Revision == null)
			{
				return RevisionId.Nil;
			}
			return Revision.RevisionId;
		}
	}

	public override ChildEdgeEqualityType ChildEdgeEqualityType => ChildEdgeEqualityType.Unordered;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 13u);

	public override ulong SerializedSize
	{
		get
		{
			checked
			{
				ulong num = 10 + RevisionId.StandardSerializedSize;
				return base.SerializedSize + num;
			}
		}
	}

	public CellManifestNode(NewArgs newArgs = null)
		: base(newArgs)
	{
	}

	public CellManifestNode(CellManifest cellManifest, int refCount)
		: base((DataElement)cellManifest, refCount)
	{
	}

	public void SetRevisionManifest(RevisionId revisionId, RevisionManifestNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException();
		}
		if (base.Child == null || base.Child.RevisionId != revisionId)
		{
			base.Child = new RevisionNode(revisionId);
		}
		base.Child.ChildDataElement = node;
	}

	public CellManifestNode WithRevision(RevisionNode revisionNode)
	{
		Revision = revisionNode;
		return this;
	}

	public CellManifestNode WithRevision(RevisionManifestNode revisionManifestNode)
	{
		return WithRevision(RevisionId.New(), revisionManifestNode);
	}

	public CellManifestNode WithRevision(RevisionId revisionId, RevisionManifestNode revisionManifestNode)
	{
		return WithRevision(new RevisionNode(revisionId).WithRevisionManifest(revisionManifestNode));
	}

	public override int GetContentHash()
	{
		return 0;
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	protected override DataElement OnGetDataElement()
	{
		CellManifest.Builder builder = new CellManifest.Builder(Id, base.SerialNumber);
		builder.CurrrentRevisionId = ((base.Child != null) ? base.Child.RevisionId : RevisionId.Nil);
		CellManifest.Builder builder2 = builder;
		return builder2.FinishBuild();
	}
}

using System;
using System.Globalization;
using Cobalt.Base;

namespace Cobalt.CellStorage;

public class CellNodeX : SingleChildIndexNode<CellNodeX, CellManifestNode>
{
	public CellId CellId => Id.AsIndexNodeId.AsCellId();

	public RevisionNode RevisionNode => base.ChildDataElement?.Revision;

	public RevisionManifestNode RevisionManifestNode => base.ChildDataElement?.RevisionManifest;

	public CellManifestNode CellManifest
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

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 11u);

	public override string FriendlyId => $"CID:{Id.AsIndexNodeId.AsCellId()}";

	public override string FriendlyName => "Cell";

	public override string DiagnosticNodeString
	{
		get
		{
			ExtendedGuid context = Id.AsIndexNodeId.AsCellId().Context;
			ExtendedGuid value = Id.AsIndexNodeId.AsCellId().Value;
			return string.Format(CultureInfo.InvariantCulture, "Cell\r\n{{{0},{1}}}\r\n{{{2},{3}}}", context.Guid.ToString().Substring(0, 3), context.Integer, value.Guid.ToString().Substring(0, 3), value.Integer);
		}
	}

	public RevisionId PreviousCellRevisionIdNotPersisted { get; private set; }

	public CellNodeX(CellId cellId)
		: base(new DataElementGraphNodeId(cellId))
	{
		if (cellId.IsNil)
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	public CellNodeX()
		: this(CellId.New())
	{
	}

	public CellNodeX(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount)
		: base(id, edges, refCount)
	{
		if (id.IndexNodeType != IndexNodeType.CellId)
		{
			throw new ArgumentException("Key must be of type CellId");
		}
	}

	public CellNodeX WithCellManifest(CellManifestNode cellManifestNode)
	{
		base.ChildDataElement = cellManifestNode;
		return this;
	}

	protected override void OnChildChanged(CellManifestNode before, CellManifestNode after)
	{
		PreviousCellRevisionIdNotPersisted = ((before != null && before.Revision != null) ? before.Revision.RevisionId : RevisionId.Nil);
		base.OnChildChanged(before, after);
	}
}

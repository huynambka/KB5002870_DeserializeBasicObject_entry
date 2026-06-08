using System.Diagnostics;

namespace AngleSharp.Dom;

[DebuggerStepThrough]
internal sealed class Notation : Node
{
	public string PublicId { get; set; }

	public string SystemId { get; set; }

	internal Notation(Document owner)
		: base(owner, "#notation", NodeType.Notation)
	{
	}

	public override INode Clone(bool deep = true)
	{
		Notation notation = new Notation(base.Owner)
		{
			PublicId = PublicId,
			SystemId = SystemId
		};
		CloneNode(notation, deep);
		return notation;
	}
}

using System.Diagnostics;

namespace AngleSharp.Dom;

[DebuggerStepThrough]
internal sealed class EntityReference : Node
{
	internal EntityReference(Document owner)
		: this(owner, string.Empty)
	{
	}

	internal EntityReference(Document owner, string name)
		: base(owner, name, NodeType.EntityReference)
	{
	}

	public override INode Clone(bool deep = true)
	{
		EntityReference entityReference = new EntityReference(base.Owner, base.NodeName);
		CloneNode(entityReference, deep);
		return entityReference;
	}
}

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class NamedValueNode : GenericValueNode, INameProvider
{
	private string name;

	public override string NodeName => name;

	string INameProvider.Name => name;

	internal NamedValueNode(MetaType metaType, MetaProperty metaProperty, string name)
		: base(metaType, metaProperty)
	{
		this.name = name;
	}

	private NamedValueNode(NamedValueNode source)
		: base(source)
	{
		name = source.name;
	}

	protected internal override ValueNode Clone()
	{
		return new NamedValueNode(this);
	}

	internal override void Merge(ValueNode source)
	{
		NamedValueNode namedValueNode = (NamedValueNode)source;
		base.Merge((ValueNode)namedValueNode);
		name = namedValueNode.name;
	}
}

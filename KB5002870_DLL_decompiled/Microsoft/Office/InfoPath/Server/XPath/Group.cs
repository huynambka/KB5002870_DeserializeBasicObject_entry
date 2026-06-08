using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class Group : AstNode
{
	private AstNode groupNode;

	public override AstType Type => AstType.Group;

	public override XPathResultType ReturnType => XPathResultType.NodeSet;

	public AstNode GroupNode => groupNode;

	public Group(AstNode groupNode)
	{
		this.groupNode = groupNode;
	}

	internal override AstNode Clone()
	{
		return new Group(GroupNode.Clone());
	}
}

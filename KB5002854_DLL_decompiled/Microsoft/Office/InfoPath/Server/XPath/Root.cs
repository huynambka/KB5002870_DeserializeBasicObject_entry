using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class Root : AstNode
{
	public override AstType Type => AstType.Root;

	public override XPathResultType ReturnType => XPathResultType.NodeSet;

	internal override AstNode Clone()
	{
		return new Root();
	}
}

using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class Filter : AstNode
{
	private AstNode input;

	private AstNode condition;

	public override AstType Type => AstType.Filter;

	public override XPathResultType ReturnType => XPathResultType.NodeSet;

	public AstNode Input
	{
		get
		{
			return input;
		}
		set
		{
			input = value;
		}
	}

	public AstNode Condition => condition;

	public Filter(AstNode input, AstNode condition)
	{
		this.input = input;
		this.condition = condition;
	}

	internal override AstNode Clone()
	{
		return new Filter(Input.Clone(), Condition.Clone());
	}
}

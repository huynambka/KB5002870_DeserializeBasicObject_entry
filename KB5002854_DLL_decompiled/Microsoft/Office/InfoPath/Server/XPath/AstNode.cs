using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal abstract class AstNode
{
	public enum AstType
	{
		Axis,
		Operator,
		Filter,
		ConstantOperand,
		Function,
		Group,
		Root,
		Variable,
		Error
	}

	public abstract AstType Type { get; }

	public abstract XPathResultType ReturnType { get; }

	internal virtual AstNode Clone()
	{
		return null;
	}
}

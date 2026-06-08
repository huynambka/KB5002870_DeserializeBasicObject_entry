using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class Operator : AstNode
{
	public enum Op
	{
		PLUS,
		MINUS,
		MUL,
		MOD,
		DIV,
		LT,
		GT,
		LE,
		GE,
		EQ,
		NE,
		OR,
		AND,
		UNION,
		INVALID
	}

	private Op opType;

	private AstNode opnd1;

	private AstNode opnd2;

	public override AstType Type => AstType.Operator;

	public override XPathResultType ReturnType
	{
		get
		{
			if (opType < Op.LT)
			{
				return XPathResultType.Number;
			}
			if (opType < Op.UNION)
			{
				return XPathResultType.Boolean;
			}
			return XPathResultType.NodeSet;
		}
	}

	public Op OperatorType => opType;

	public AstNode Operand1 => opnd1;

	public AstNode Operand2 => opnd2;

	public Operator(Op op, AstNode opnd1, AstNode opnd2)
	{
		opType = op;
		this.opnd1 = opnd1;
		this.opnd2 = opnd2;
	}

	internal override AstNode Clone()
	{
		return new Operator(OperatorType, Operand1.Clone(), Operand2.Clone());
	}
}

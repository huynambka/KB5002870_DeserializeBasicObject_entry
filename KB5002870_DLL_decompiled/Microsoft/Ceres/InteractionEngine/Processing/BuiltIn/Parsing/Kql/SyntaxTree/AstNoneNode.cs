namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstNoneNode : AstOperatorNode
{
	public AstNoneNode(int pos, AstArgumentsNode operands)
		: base(pos, "NONE", operands)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

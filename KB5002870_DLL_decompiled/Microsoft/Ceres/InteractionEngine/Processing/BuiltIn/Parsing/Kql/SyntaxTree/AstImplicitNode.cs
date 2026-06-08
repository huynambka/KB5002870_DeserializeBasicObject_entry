namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstImplicitNode : AstOperatorNode
{
	public AstImplicitNode(int pos, params AstNode[] operands)
		: base(pos, "IMPL", operands)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

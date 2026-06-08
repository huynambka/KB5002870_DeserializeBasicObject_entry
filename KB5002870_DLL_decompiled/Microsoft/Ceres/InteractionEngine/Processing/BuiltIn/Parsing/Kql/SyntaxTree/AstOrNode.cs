namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstOrNode : AstOperatorNode
{
	public AstOrNode(int pos, params AstNode[] operands)
		: base(pos, "OR", operands)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

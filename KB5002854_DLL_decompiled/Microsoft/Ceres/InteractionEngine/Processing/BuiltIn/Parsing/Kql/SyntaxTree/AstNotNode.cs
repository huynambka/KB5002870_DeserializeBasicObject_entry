namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstNotNode : AstOperatorNode
{
	public AstNotNode(int pos, params AstNode[] operands)
		: base(pos, "NOT", operands)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

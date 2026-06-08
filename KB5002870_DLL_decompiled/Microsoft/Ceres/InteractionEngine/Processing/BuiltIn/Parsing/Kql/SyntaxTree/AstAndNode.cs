namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstAndNode : AstOperatorNode
{
	public AstAndNode(int pos, params AstNode[] operands)
		: base(pos, "AND", operands)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

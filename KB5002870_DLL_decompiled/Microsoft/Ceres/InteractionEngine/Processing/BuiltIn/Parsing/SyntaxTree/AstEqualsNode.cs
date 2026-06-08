namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstEqualsNode : AstOperatorNode
{
	public AstNode Expression { get; private set; }

	public AstEqualsNode(int pos, AstNode expression)
		: base(pos, "equals", null)
	{
		Expression = expression;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

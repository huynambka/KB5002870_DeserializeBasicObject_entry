namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstStartsWithNode : AstOperatorNode
{
	public AstNode Expression { get; private set; }

	public AstStartsWithNode(int pos, AstNode expression)
		: base(pos, "starts-with", null)
	{
		Expression = expression;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

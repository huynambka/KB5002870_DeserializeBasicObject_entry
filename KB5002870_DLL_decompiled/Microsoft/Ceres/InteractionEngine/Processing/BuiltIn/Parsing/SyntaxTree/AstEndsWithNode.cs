namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstEndsWithNode : AstOperatorNode
{
	public AstNode Expression { get; private set; }

	public AstEndsWithNode(int pos, AstNode expression)
		: base(pos, "ends-with", null)
	{
		Expression = expression;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

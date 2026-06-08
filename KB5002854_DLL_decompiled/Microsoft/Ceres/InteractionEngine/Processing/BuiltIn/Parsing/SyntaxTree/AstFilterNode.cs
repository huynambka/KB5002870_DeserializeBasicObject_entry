namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstFilterNode : AstOperatorNode
{
	public AstNode Expression { get; private set; }

	public AstFilterNode(int pos, AstNode expression)
		: base(pos, "filter", null)
	{
		Expression = expression;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

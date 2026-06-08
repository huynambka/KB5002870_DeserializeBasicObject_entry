namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstNotNode : AstOperatorNode
{
	public AstNode Expression { get; private set; }

	public AstNotNode(int pos, AstNode expression)
		: base(pos, "not", null)
	{
		Expression = expression;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstMeNode : AstOperatorNode
{
	public AstMeNode(int pos)
		: base(pos, "me", null)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstOrNode : AstOperatorNode
{
	public AstOrNode(int pos, AstArgumentsNode args)
		: base(pos, "or", args)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}

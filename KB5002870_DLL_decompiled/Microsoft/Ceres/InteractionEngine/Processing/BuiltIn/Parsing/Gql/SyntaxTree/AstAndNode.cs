namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstAndNode : AstOperatorNode
{
	public AstAndNode(int pos, AstArgumentsNode args)
		: base(pos, "and", args)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}

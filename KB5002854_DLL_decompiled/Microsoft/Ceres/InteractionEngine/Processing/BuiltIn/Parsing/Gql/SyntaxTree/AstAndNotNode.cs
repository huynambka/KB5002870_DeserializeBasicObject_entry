namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstAndNotNode : AstOperatorNode
{
	public AstAndNotNode(int pos, AstArgumentsNode args)
		: base(pos, "andnot", args)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}

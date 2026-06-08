namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public abstract class AstOperatorNode : AstNode
{
	public string OperatorName { get; set; }

	public AstArgumentsNode Arguments { get; protected set; }

	protected AstOperatorNode(int pos, string name, AstArgumentsNode args)
		: base(pos, name)
	{
		OperatorName = name;
		Arguments = args;
	}
}

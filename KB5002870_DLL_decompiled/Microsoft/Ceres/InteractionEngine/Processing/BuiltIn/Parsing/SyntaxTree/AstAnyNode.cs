namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstAnyNode : AstOperatorNode
{
	public AstAnyNode(int pos, AstArgumentsNode args)
		: base(pos, "any", args)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

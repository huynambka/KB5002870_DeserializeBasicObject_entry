namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstNearNode : AstProximityNode
{
	public AstNearNode(int pos, AstArgumentsNode args)
		: base(pos, "near", args)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

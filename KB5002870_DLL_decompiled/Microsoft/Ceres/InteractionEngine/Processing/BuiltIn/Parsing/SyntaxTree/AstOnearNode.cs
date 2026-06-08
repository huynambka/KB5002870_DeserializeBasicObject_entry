namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstOnearNode : AstProximityNode
{
	public AstOnearNode(int pos, AstArgumentsNode args)
		: base(pos, "onear", args)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

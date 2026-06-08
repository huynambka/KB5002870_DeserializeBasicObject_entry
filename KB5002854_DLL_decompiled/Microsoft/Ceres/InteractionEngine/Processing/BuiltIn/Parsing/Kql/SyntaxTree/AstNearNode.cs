namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstNearNode : AstProximityNode
{
	public AstNearNode(int pos, AstArgumentsNode operands, AstArgumentsNode param)
		: base(pos, "NEAR", operands, param)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

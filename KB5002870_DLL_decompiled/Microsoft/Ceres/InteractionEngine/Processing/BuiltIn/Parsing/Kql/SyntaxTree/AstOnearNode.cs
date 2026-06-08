namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstOnearNode : AstProximityNode
{
	public AstOnearNode(int pos, AstArgumentsNode operands, AstArgumentsNode param)
		: base(pos, "ONEAR", operands, param)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

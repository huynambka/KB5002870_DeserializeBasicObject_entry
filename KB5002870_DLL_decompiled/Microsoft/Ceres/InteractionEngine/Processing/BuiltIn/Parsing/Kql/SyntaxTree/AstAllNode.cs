namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstAllNode : AstOperatorNode
{
	public AstAllNode(int pos, AstArgumentsNode operands)
		: base(pos, "ALL", operands)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

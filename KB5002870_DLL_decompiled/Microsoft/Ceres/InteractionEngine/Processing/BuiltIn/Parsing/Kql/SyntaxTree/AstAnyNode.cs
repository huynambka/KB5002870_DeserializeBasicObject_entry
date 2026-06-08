namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstAnyNode : AstOperatorNode
{
	public AstAnyNode(int pos, AstArgumentsNode operands)
		: base(pos, "ANY", operands)
	{
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

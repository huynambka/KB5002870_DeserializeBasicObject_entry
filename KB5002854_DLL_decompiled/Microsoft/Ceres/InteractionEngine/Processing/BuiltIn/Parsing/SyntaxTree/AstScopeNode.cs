namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstScopeNode : AstNode
{
	internal bool Checked { get; set; }

	public string PropertyName { get; private set; }

	public AstNode Expression { get; set; }

	public AstScopeNode(int pos, string propertyName)
		: base(pos, propertyName)
	{
		PropertyName = propertyName;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

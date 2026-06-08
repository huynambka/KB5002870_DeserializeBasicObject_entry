namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstRankNode : AstOperatorNode
{
	public AstNode Expression { get; private set; }

	public AstRankNode(int pos, AstArgumentsNode args)
		: base(pos, "rank", args)
	{
		Expression = args[0];
		base.Arguments.RemoveAt(0);
		if (base.Arguments.Count == 0)
		{
			throw new ParseException(pos, base.OperatorName + " requires at least one operand in addition to the expression operand");
		}
		foreach (AstNode argument in base.Arguments.arguments)
		{
			if (!(argument is AstStringNode) && !(argument is AstPhraseNode) && (!(argument is AstScopeNode astScopeNode) || (!(astScopeNode.Expression is AstStringNode) && !(astScopeNode.Expression is AstPhraseNode))))
			{
				throw new ParseException(argument.Position, "only string token or phrase token operand accepted as additional operands");
			}
		}
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

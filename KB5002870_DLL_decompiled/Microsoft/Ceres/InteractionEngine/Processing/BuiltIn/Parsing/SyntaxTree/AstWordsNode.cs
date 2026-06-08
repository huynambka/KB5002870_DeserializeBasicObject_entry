namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstWordsNode : AstOperatorNode
{
	public AstWordsNode(int pos, AstArgumentsNode args)
		: base(pos, "words", args)
	{
		foreach (AstNode argument in base.Arguments.arguments)
		{
			if (!(argument is AstStringNode) && !(argument is AstPhraseNode))
			{
				throw new ParseException(argument.Position, base.OperatorName + " only allows string token or phrase token operands");
			}
		}
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

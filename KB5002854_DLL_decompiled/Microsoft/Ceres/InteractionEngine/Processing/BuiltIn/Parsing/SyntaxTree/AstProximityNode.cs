using System.Globalization;
using System.Linq;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public abstract class AstProximityNode : AstOperatorNode
{
	public int? N { get; private set; }

	protected AstProximityNode(int pos, string text, AstArgumentsNode args)
		: base(pos, text, args)
	{
		AstArgumentsNode astArgumentsNode = new AstArgumentsNode(args.Position);
		int num = args.arguments.Count((AstNode child) => !(child is AstParameterNode));
		foreach (AstNode argument in args.arguments)
		{
			if (!(argument is AstParameterNode astParameterNode))
			{
				if (argument is AstStringNode || argument is AstPhraseNode || argument is AstOrNode || argument is AstNearNode || argument is AstWordsNode || argument is AstAnyNode || (this is AstOnearNode && argument is AstOnearNode))
				{
					astArgumentsNode.Add(argument);
					continue;
				}
				if (!(this is AstNearNode) || !(argument is AstAndNode))
				{
					if (this is AstNearNode)
					{
						throw new ParseException(argument.Position, "only terms, phrases, or-/any-/near-/words-/and-expressions may be used as operands for " + base.OperatorName);
					}
					if (this is AstOnearNode)
					{
						throw new ParseException(argument.Position, "only terms, phrases, or-/any-/near-/words-/onear-expressions may be used as operands for " + base.OperatorName);
					}
					throw new ParseException(argument.Position, "only terms, phrases, or-/any-/near-/words-expressions may be used as operands for " + base.OperatorName);
				}
				if (num != 2)
				{
					throw new ParseException(argument.Position, "an and-node may not be nested inside a non-binary near node");
				}
				astArgumentsNode.Add(argument);
			}
			else
			{
				if (!astParameterNode.Name.Equals("n"))
				{
					throw new ParseException(astParameterNode.Key.Position, "invalid parameter for " + base.OperatorName + ": " + astParameterNode.Name);
				}
				if (!int.TryParse(astParameterNode.Value.TextValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					throw new ParseException(astParameterNode.Value.Position, "unable to parse N value as an integer: " + astParameterNode.Value.TextValue);
				}
				if (result < 0)
				{
					throw new ParseException(astParameterNode.Value.Position, "illegal negative value for N: " + astParameterNode.Value.TextValue);
				}
				N = result;
			}
		}
		if (astArgumentsNode.Count < 2)
		{
			throw new ParseException(base.Position, base.OperatorName + " requires at least two operands");
		}
		base.Arguments = astArgumentsNode;
	}
}

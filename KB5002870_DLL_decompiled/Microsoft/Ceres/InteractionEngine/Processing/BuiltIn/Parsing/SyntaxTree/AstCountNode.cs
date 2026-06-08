using System.Globalization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstCountNode : AstOperatorNode
{
	public AstNode Expression { get; set; }

	public int? From { get; private set; }

	public int? To { get; private set; }

	public AstCountNode(int pos, AstNode expr, AstArgumentsNode args)
		: base(pos, "count", args)
	{
		if (!(expr is AstStringNode) && !(expr is AstPhraseNode))
		{
			bool flag = false;
			if (expr is AstScopeNode astScopeNode && (astScopeNode.Expression is AstStringNode || astScopeNode.Expression is AstPhraseNode))
			{
				flag = true;
			}
			if (!flag)
			{
				throw new ParseException(expr.Position, base.OperatorName + " requires a string token or phrase token operand");
			}
		}
		Expression = expr;
		foreach (AstNode argument in args.arguments)
		{
			if (!(argument is AstParameterNode astParameterNode))
			{
				throw new ParseException(argument.Position, "expected parameter for " + base.OperatorName + ", got: " + argument.TextValue);
			}
			if (astParameterNode.Name.Equals("from"))
			{
				if (From.HasValue)
				{
					throw new ParseException(astParameterNode.Key.Position, "the from parameter cannot be specified more than once");
				}
				if (!int.TryParse(astParameterNode.Value.TextValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					throw new ParseException(astParameterNode.Value.Position, "unable to parse from value as an integer: " + astParameterNode.Value.TextValue);
				}
				if (result < 0)
				{
					throw new ParseException(astParameterNode.Value.Position, "illegal negative value for from: " + astParameterNode.Value.TextValue);
				}
				From = result;
				continue;
			}
			if (astParameterNode.Name.Equals("to"))
			{
				if (To.HasValue)
				{
					throw new ParseException(astParameterNode.Key.Position, "the to parameter cannot be specified more than once");
				}
				if (!int.TryParse(astParameterNode.Value.TextValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
				{
					throw new ParseException(astParameterNode.Value.Position, "unable to parse to value as an integer: " + astParameterNode.Value.TextValue);
				}
				if (result2 < 0)
				{
					throw new ParseException(astParameterNode.Value.Position, "illegal negative value for to: " + astParameterNode.Value.TextValue);
				}
				To = result2;
				continue;
			}
			throw new ParseException(astParameterNode.Key.Position, "invalid parameter for " + base.OperatorName + ": " + astParameterNode.Name);
		}
		if (From.HasValue && To.HasValue && To <= From)
		{
			throw new ParseException(base.Position, "to must be higher than from");
		}
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

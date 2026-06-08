using System.Globalization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.SyntaxTree;

public class AstPhraseNode : AstOperatorNode
{
	private const string ON = "ON";

	private const string OFF = "OFF";

	private const int DefaultWeight = 100;

	private const bool DefaultWildcard = true;

	public int Weight { get; private set; }

	public bool? Linguistics { get; private set; }

	public bool Wildcard { get; private set; }

	public AstPhraseNode(int pos, AstArgumentsNode args)
		: base(pos, "phrase", args)
	{
		Weight = 100;
		Wildcard = true;
		AstArgumentsNode astArgumentsNode = new AstArgumentsNode(args.Position);
		foreach (AstNode argument in args.arguments)
		{
			if (!(argument is AstParameterNode astParameterNode))
			{
				if (!(argument is AstStringNode))
				{
					bool flag = false;
					if (argument is AstScopeNode astScopeNode && astScopeNode.Expression is AstStringNode)
					{
						flag = true;
					}
					if (!flag)
					{
						throw new ParseException(argument.Position, "only string token is valid operand");
					}
				}
				astArgumentsNode.Add(argument);
				continue;
			}
			if (astParameterNode.Name.Equals("weight"))
			{
				if (!(astParameterNode.Value is AstIntegerNode astIntegerNode))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected integer value for parameter weight");
				}
				if (int.TryParse(astIntegerNode.TextValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result < 0)
				{
					throw new ParseException(astIntegerNode.Position, "illegal negative value for weight");
				}
				Weight = result;
				continue;
			}
			if (astParameterNode.TextValue.Equals("linguistics"))
			{
				if (!(astParameterNode.Value is AstStringNode astStringNode))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected string value for parameter linguistics");
				}
				string text = astStringNode.TextValue.ToUpperInvariant();
				if (text.Equals("ON"))
				{
					Linguistics = true;
					continue;
				}
				if (text.Equals("OFF"))
				{
					Linguistics = false;
					continue;
				}
				throw new ParseException(astStringNode.Position, "the value of linguistics must be either ON or OFF");
			}
			if (astParameterNode.TextValue.Equals("wildcard"))
			{
				if (!(astParameterNode.Value is AstStringNode astStringNode2))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected string value for parameter wildcard");
				}
				string text2 = astStringNode2.TextValue.ToUpperInvariant();
				if (text2.Equals("ON"))
				{
					Wildcard = true;
					continue;
				}
				if (text2.Equals("OFF"))
				{
					Wildcard = false;
					continue;
				}
				throw new ParseException(astStringNode2.Position, "the value of wildcard must be either ON or OFF");
			}
			throw new ParseException(astParameterNode.Key.Position, "invalid parameter for " + base.OperatorName + ": " + astParameterNode.Name);
		}
		if (astArgumentsNode.Count < 1)
		{
			throw new ParseException(base.Position, base.OperatorName + " requires at least one operand");
		}
		base.Arguments = astArgumentsNode;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

using System.Globalization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstStringNode : AstNode
{
	private const string ON = "ON";

	private const string OFF = "OFF";

	private const string DefaultMode = "PHRASE";

	private const int DefaultTokenDistance = 4;

	private const int DefaultWeight = 100;

	private const bool DefaultWildcard = true;

	public string Mode { get; private set; }

	public int N { get; private set; }

	public int Weight { get; private set; }

	public bool? Linguistics { get; private set; }

	public bool Wildcard { get; private set; }

	private bool Quoted { get; set; }

	public AstStringNode(int pos, string value)
		: this(pos, value, quoted: false, null)
	{
	}

	public AstStringNode(int pos, string text, bool quoted)
		: this(pos, text, quoted, null)
	{
	}

	public AstStringNode(int pos, AstArgumentsNode args)
		: this(pos, "", quoted: false, args)
	{
	}

	public AstStringNode(int pos, string text, bool quoted, AstArgumentsNode args)
		: base(pos, text)
	{
		Quoted = quoted;
		Mode = "PHRASE";
		N = 4;
		Weight = 100;
		Wildcard = true;
		if (args == null)
		{
			return;
		}
		AstArgumentsNode astArgumentsNode = new AstArgumentsNode(args.Position);
		foreach (AstNode argument in args.arguments)
		{
			if (!(argument is AstParameterNode astParameterNode))
			{
				astArgumentsNode.Add(argument);
				continue;
			}
			if (astParameterNode.Name.Equals("mode"))
			{
				if (!(astParameterNode.Value is AstStringNode { Quoted: not false } astStringNode))
				{
					throw new ParseException(astParameterNode.Value.Position, "the value of mode must be a quoted string");
				}
				string text2 = astStringNode.TextValue.ToUpperInvariant();
				if (!text2.Equals("PHRASE") && !text2.Equals("AND") && !text2.Equals("OR") && !text2.Equals("ANY") && !text2.Equals("NEAR") && !text2.Equals("ONEAR") && !text2.Equals("SIMPLEALL") && !text2.Equals("SIMPLEANY") && !text2.Equals("KQL"))
				{
					throw new ParseException(astStringNode.Position, "illegal value for mode: " + astStringNode.TextValue);
				}
				Mode = text2;
				continue;
			}
			if (astParameterNode.Name.Equals("n"))
			{
				if (!(astParameterNode.Value is AstIntegerNode astIntegerNode))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected integer value for parameter N");
				}
				if (!int.TryParse(astIntegerNode.TextValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					throw new ParseException(astIntegerNode.Position, "unable to parse N value as an integer: " + astIntegerNode.TextValue);
				}
				if (result < 0)
				{
					throw new ParseException(astIntegerNode.Position, "illegal negative value for N");
				}
				N = result;
				continue;
			}
			if (astParameterNode.Name.Equals("weight"))
			{
				if (!(astParameterNode.Value is AstIntegerNode astIntegerNode2))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected integer value for parameter weight");
				}
				if (!int.TryParse(astIntegerNode2.TextValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
				{
					throw new ParseException(astIntegerNode2.Position, "unable to parse weight value as an integer: " + astIntegerNode2.TextValue);
				}
				if (result2 < 0)
				{
					throw new ParseException(astIntegerNode2.Position, "illegal negative value for weight");
				}
				Weight = result2;
				continue;
			}
			if (astParameterNode.Name.Equals("linguistics"))
			{
				if (!(astParameterNode.Value is AstStringNode astStringNode2))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected string value for parameter linguistics");
				}
				string text3 = astStringNode2.TextValue.ToUpperInvariant();
				if (text3.Equals("ON"))
				{
					Linguistics = true;
					continue;
				}
				if (text3.Equals("OFF"))
				{
					Linguistics = false;
					continue;
				}
				throw new ParseException(astStringNode2.Position, "the value of linguistics must be either ON or OFF");
			}
			if (astParameterNode.Name.Equals("wildcard"))
			{
				if (!(astParameterNode.Value is AstStringNode astStringNode3))
				{
					throw new ParseException(astParameterNode.Value.Position, "expected string value for parameter wildcard");
				}
				string text4 = astStringNode3.TextValue.ToUpperInvariant();
				if (text4.Equals("ON"))
				{
					Wildcard = true;
					continue;
				}
				if (text4.Equals("OFF"))
				{
					Wildcard = false;
					continue;
				}
				throw new ParseException(astStringNode3.Position, "the value of wildcard must be either ON or OFF");
			}
			throw new ParseException(astParameterNode.Key.Position, "illegal parameter for string token operator: " + astParameterNode.Name);
		}
		if (astArgumentsNode.Count != 1)
		{
			throw new ParseException(base.Position, "the string token operator requires exactly 1 operand");
		}
		base.TextValue = astArgumentsNode[0].TextValue;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}
}

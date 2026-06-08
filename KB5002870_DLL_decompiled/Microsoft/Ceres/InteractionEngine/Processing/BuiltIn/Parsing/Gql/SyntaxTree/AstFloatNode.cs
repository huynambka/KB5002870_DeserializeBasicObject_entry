using System;
using System.Globalization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstFloatNode : AstNode, IAstNumericNode
{
	public double Value { get; private set; }

	public AstFloatNode(int pos, string text)
		: base(pos, text)
	{
		if (text != null)
		{
			double result;
			if (text.Equals("min", StringComparison.OrdinalIgnoreCase))
			{
				result = double.MinValue;
			}
			else if (text.Equals("max", StringComparison.OrdinalIgnoreCase))
			{
				result = double.MaxValue;
			}
			else if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				throw new ParseException(base.Position, "unable to parse value as a double: " + text);
			}
			Value = result;
		}
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}

	public double ToDouble()
	{
		return Value;
	}
}

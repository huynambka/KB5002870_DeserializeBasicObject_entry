using System;
using System.Globalization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstDecimalNode : AstNode, IAstNumericNode
{
	public decimal Value { get; private set; }

	public AstDecimalNode(int pos, string text)
		: base(pos, text)
	{
		if (text == null)
		{
			return;
		}
		decimal result;
		if (text.Equals("min", StringComparison.OrdinalIgnoreCase))
		{
			result = decimal.MinValue;
		}
		else if (text.Equals("max", StringComparison.OrdinalIgnoreCase))
		{
			result = decimal.MaxValue;
		}
		else
		{
			string text2 = text;
			char c = text2[text2.Length - 1];
			if (c == 'm' || c == 'M')
			{
				text2 = text2.Substring(0, text2.Length - 1);
			}
			if (!decimal.TryParse(text2, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
			{
				throw new ParseException(base.Position, "unable to parse value as a decimal: " + text);
			}
		}
		Value = result;
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}

	public double ToDouble()
	{
		return (double)Value;
	}
}

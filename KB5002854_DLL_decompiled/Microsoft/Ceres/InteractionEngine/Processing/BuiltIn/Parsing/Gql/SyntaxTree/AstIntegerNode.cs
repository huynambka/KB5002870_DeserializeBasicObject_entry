using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql.SyntaxTree;

public class AstIntegerNode : AstNode, IAstNumericNode
{
	public bool NumericOrMode { get; private set; }

	public long Value { get; private set; }

	public List<long> ValueList { get; private set; }

	public AstIntegerNode(int pos, string text, long number)
		: base(pos, text)
	{
		Value = number;
		NumericOrMode = false;
	}

	public AstIntegerNode(int pos, string text)
		: this(pos, text, pos, null)
	{
	}

	public AstIntegerNode(int pos, AstStringNode strNode)
		: this(pos, strNode.TextValue, strNode.Position, null)
	{
	}

	public AstIntegerNode(int pos, AstStringNode strNode, AstParameterNode paramNode)
		: this(pos, strNode.TextValue, strNode.Position, paramNode)
	{
	}

	public AstIntegerNode(int pos, string text, int textPos, AstParameterNode paramNode)
		: base(pos, text)
	{
		if (text == null)
		{
			throw new ParseException(textPos, "text is null");
		}
		if (paramNode == null)
		{
			NumericOrMode = false;
			if (!long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				throw new ParseException(textPos, "unable to parse value as an integer: " + text);
			}
			Value = result;
			return;
		}
		if (!paramNode.Name.ToLowerInvariant().Equals("mode"))
		{
			throw new ParseException(paramNode.Key.Position, "illegal parameter: " + paramNode.Name);
		}
		if (!paramNode.Value.TextValue.ToUpperInvariant().Equals("OR"))
		{
			throw new ParseException(paramNode.Value.Position, "illegal mode: " + paramNode.Value.TextValue);
		}
		NumericOrMode = true;
		ValueList = new List<long>();
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			int num = i;
			while (char.IsDigit(c))
			{
				i++;
				if (i == text.Length)
				{
					break;
				}
				c = text[i];
			}
			if (i == num)
			{
				throw new ParseException(textPos, "integer token value must contain one or more integers separated by a single space");
			}
			string text2 = text.Substring(num, i - num);
			if (!long.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				throw new ParseException(textPos, "unable to parse value as an integer: " + text2);
			}
			ValueList.Add(result2);
			if (c != ' ' && !char.IsDigit(c))
			{
				throw new ParseException(textPos, "illegal character in integer token value: " + c);
			}
		}
		if (ValueList.Count != 0)
		{
			return;
		}
		throw new ParseException(textPos, "integer token value must specify at least one integer");
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor?.Visit(this);
	}

	public double ToDouble()
	{
		if (NumericOrMode)
		{
			throw new ArgumentException("Integer has numeric or node, cannot convert to double");
		}
		return Value;
	}
}

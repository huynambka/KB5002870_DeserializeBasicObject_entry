using System;
using System.Text;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql.SyntaxTree;

public class AstPropertyNode : AstNode
{
	private static readonly char[] OpChars = new char[4] { ':', '=', '<', '>' };

	private static readonly string[] OpStrings = new string[7] { ":", "=", "<>", ">", ">=", "<", "<=" };

	public string Name { get; private set; }

	public bool NameQuoted { get; private set; }

	public string Value { get; private set; }

	public bool ValueQuoted { get; private set; }

	public AstNode NodeValue { get; private set; }

	public bool Wildcard { get; set; }

	public PropertyOperator OperatorType { get; private set; }

	public string OperatorAsString => OpStrings[(int)OperatorType];

	public bool Excluded { get; private set; }

	internal bool Checked { get; set; }

	internal PropertyInformation PropertyInfo { get; set; }

	internal TreeNode TreeForSpecialProperty { get; set; }

	public AstPropertyNode(int pos, string inPrefixText, AstNode nodeValue)
		: base(pos, nodeValue.TextValue)
	{
		NameQuoted = StringUtils.IsDoubleQuote(inPrefixText[0]);
		if (NameQuoted)
		{
			SetQuotedPropertyName(inPrefixText);
		}
		else
		{
			SetUnquotedPropertyName(inPrefixText);
		}
		NodeValue = nodeValue;
	}

	public AstPropertyNode(int pos, string textValue)
		: base(pos, textValue)
	{
		Excluded = false;
		switch (textValue[0])
		{
		case '+':
			textValue = textValue.Substring(1);
			break;
		case '-':
			Excluded = true;
			textValue = textValue.Substring(1);
			break;
		}
		NameQuoted = StringUtils.IsDoubleQuote(textValue[0]);
		int num = (NameQuoted ? SetQuotedPropertyName(textValue) : SetUnquotedPropertyName(textValue));
		switch (textValue[num])
		{
		case ':':
			OperatorType = PropertyOperator.Colon;
			break;
		case '=':
			OperatorType = PropertyOperator.Equal;
			break;
		case '<':
			switch (textValue[num + 1])
			{
			case '>':
				OperatorType = PropertyOperator.NotEqual;
				num++;
				break;
			case '=':
				OperatorType = PropertyOperator.LessOrEqual;
				num++;
				break;
			default:
				OperatorType = PropertyOperator.Less;
				break;
			}
			break;
		case '>':
		{
			char c = textValue[num + 1];
			char c2 = c;
			if (c2 == '=')
			{
				OperatorType = PropertyOperator.GreaterOrEqual;
				num++;
			}
			else
			{
				OperatorType = PropertyOperator.Greater;
			}
			break;
		}
		}
		string text = textValue.Substring(num + 1).Trim();
		ValueQuoted = text.Length > 0 && StringUtils.IsDoubleQuote(text[0]);
		Value = (ValueQuoted ? StringUtils.Unescape(text.Substring(1, text.Length - 2)) : text);
		Wildcard = !ValueQuoted && OperatorType == PropertyOperator.Colon && Value.EndsWith("*", StringComparison.OrdinalIgnoreCase);
	}

	private int SetUnquotedPropertyName(string text)
	{
		int num = text.IndexOfAny(OpChars);
		Name = text.Substring(0, num).Trim();
		return num;
	}

	private int SetQuotedPropertyName(string text)
	{
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		int i;
		for (i = 1; i < text.Length; i++)
		{
			char c = text[i];
			if (StringUtils.IsDoubleQuote(c))
			{
				i++;
				if (i >= text.Length)
				{
					break;
				}
				c = text[i];
				if (!StringUtils.IsDoubleQuote(c))
				{
					break;
				}
				stringBuilder.Append(c);
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		Name = stringBuilder.ToString();
		return text.IndexOfAny(OpChars, i);
	}

	public override void Accept(IAstNodeVisitor visitor)
	{
		visitor.Visit(this);
	}
}

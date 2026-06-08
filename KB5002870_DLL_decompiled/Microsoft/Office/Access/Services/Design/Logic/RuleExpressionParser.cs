using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Logic;

internal static class RuleExpressionParser
{
	private const string ConcatFunctionName = "Concat";

	public static XElement Parse(string expression)
	{
		if (string.IsNullOrEmpty(expression))
		{
			return ExpressionAxlBuilder.NullLiteral();
		}
		List<XElement> list = new List<XElement>();
		ParseExpression(expression, list);
		if (list.Count != 1)
		{
			return ExpressionAxlBuilder.FunctionCall("Concat", list.ToArray());
		}
		return list[0];
	}

	private static void ParseExpression(string expression, IList<XElement> expressionParts)
	{
		bool flag = false;
		foreach (string item in TokenizeExpression(expression))
		{
			flag = ((!flag) ? ParseUnbracketedToken(item, expression, expressionParts) : ParseBracketedToken(item, expression, expressionParts));
		}
		if (!flag)
		{
			return;
		}
		ULS.SendTraceTag(6940756u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.High, "Expression missing closing bracket: {0}", expression);
		throw new FormatException();
	}

	private static bool ParseUnbracketedToken(string token, string expression, ICollection<XElement> expressionParts)
	{
		if (IsCloseBracket(token))
		{
			ULS.SendTraceTag(6940757u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.High, "Expression has mismatched brackets: {0}", expression);
			throw new FormatException();
		}
		if (IsOpenBracket(token))
		{
			return true;
		}
		expressionParts.Add(ExpressionAxlBuilder.StringLiteral(token));
		return false;
	}

	private static bool ParseBracketedToken(string token, string expression, IList<XElement> expressionParts)
	{
		if (IsOpenBracket(token))
		{
			ULS.SendTraceTag(6940758u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.High, "Expression has nested brackets: {0}", expression);
			throw new FormatException();
		}
		if (IsCloseBracket(token))
		{
			if (IsIdentifier(GetLastExpressionPart(expressionParts)))
			{
				return false;
			}
			ULS.SendTraceTag(6940759u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.High, "Expression has empty identifier: {0}", expression);
			throw new FormatException();
		}
		expressionParts.Add(ExpressionAxlBuilder.Identifier(token));
		return true;
	}

	private static bool IsCloseBracket(string token)
	{
		return string.Equals(token, "]", StringComparison.Ordinal);
	}

	private static bool IsOpenBracket(string token)
	{
		return string.Equals(token, "[", StringComparison.Ordinal);
	}

	private static XElement GetLastExpressionPart(IList<XElement> parts)
	{
		if (parts.Count != 0)
		{
			return parts[parts.Count - 1];
		}
		return null;
	}

	private static bool IsIdentifier(XElement part)
	{
		if (part != null)
		{
			return part.Name == ExpressionAxlReader.AxlNames.Identifier;
		}
		return false;
	}

	private static IEnumerable<string> TokenizeExpression(string expression)
	{
		if (string.IsNullOrEmpty(expression))
		{
			yield break;
		}
		char[] brackets = new char[2] { '[', ']' };
		int startIndex = 0;
		while (startIndex < expression.Length)
		{
			int nextBracketIndex = expression.IndexOfAny(brackets, startIndex);
			if (nextBracketIndex == -1)
			{
				yield return expression.Substring(startIndex);
				break;
			}
			if (nextBracketIndex == startIndex)
			{
				yield return new string(expression[nextBracketIndex], 1);
				startIndex++;
			}
			else
			{
				yield return expression.Substring(startIndex, nextBracketIndex - startIndex);
				startIndex = nextBracketIndex;
			}
		}
	}
}

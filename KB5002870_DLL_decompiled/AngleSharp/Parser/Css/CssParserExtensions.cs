using System;
using System.Collections.Generic;
using System.Diagnostics;
using AngleSharp.Css;
using AngleSharp.Dom.Css;
using AngleSharp.Extensions;

namespace AngleSharp.Parser.Css;

[DebuggerStepThrough]
internal static class CssParserExtensions
{
	private static readonly Dictionary<string, Func<string, DocumentFunction>> functionTypes = new Dictionary<string, Func<string, DocumentFunction>>(StringComparer.OrdinalIgnoreCase)
	{
		{
			FunctionNames.Url,
			(string str) => new UrlFunction(str)
		},
		{
			FunctionNames.Domain,
			(string str) => new DomainFunction(str)
		},
		{
			FunctionNames.UrlPrefix,
			(string str) => new UrlPrefixFunction(str)
		}
	};

	private static readonly Dictionary<string, Func<IEnumerable<IConditionFunction>, IConditionFunction>> groupCreators = new Dictionary<string, Func<IEnumerable<IConditionFunction>, IConditionFunction>>(StringComparer.OrdinalIgnoreCase)
	{
		{
			Keywords.And,
			CreateAndCondition
		},
		{
			Keywords.Or,
			CreateOrCondition
		}
	};

	private static IConditionFunction CreateAndCondition(IEnumerable<IConditionFunction> conditions)
	{
		AndCondition andCondition = new AndCondition();
		foreach (IConditionFunction condition in conditions)
		{
			andCondition.AppendChild(condition);
		}
		return andCondition;
	}

	private static IConditionFunction CreateOrCondition(IEnumerable<IConditionFunction> conditions)
	{
		OrCondition orCondition = new OrCondition();
		foreach (IConditionFunction condition in conditions)
		{
			orCondition.AppendChild(condition);
		}
		return orCondition;
	}

	public static CssTokenType GetTypeFromName(this string functionName)
	{
		Func<string, DocumentFunction> value = null;
		if (!functionTypes.TryGetValue(functionName, out value))
		{
			return CssTokenType.Function;
		}
		return CssTokenType.Url;
	}

	public static Func<IEnumerable<IConditionFunction>, IConditionFunction> GetCreator(this string conjunction)
	{
		Func<IEnumerable<IConditionFunction>, IConditionFunction> value = null;
		groupCreators.TryGetValue(conjunction, out value);
		return value;
	}

	public static int GetCode(this CssParseError code)
	{
		return (int)code;
	}

	public static bool Is(this CssToken token, CssTokenType a, CssTokenType b)
	{
		CssTokenType type = token.Type;
		if (type != a)
		{
			return type == b;
		}
		return true;
	}

	public static bool IsNot(this CssToken token, CssTokenType a, CssTokenType b)
	{
		CssTokenType type = token.Type;
		if (type != a)
		{
			return type != b;
		}
		return false;
	}

	public static bool IsNot(this CssToken token, CssTokenType a, CssTokenType b, CssTokenType c)
	{
		CssTokenType type = token.Type;
		if (type != a && type != b)
		{
			return type != c;
		}
		return false;
	}

	public static bool IsDeclarationName(this CssToken token)
	{
		if (token.Type != CssTokenType.EndOfFile && token.Type != CssTokenType.Colon && token.Type != CssTokenType.Whitespace && token.Type != CssTokenType.Comment && token.Type != CssTokenType.CurlyBracketOpen)
		{
			return token.Type != CssTokenType.Semicolon;
		}
		return false;
	}

	public static DocumentFunction ToDocumentFunction(this CssToken token)
	{
		if (token.Type == CssTokenType.Url)
		{
			Func<string, DocumentFunction> value = null;
			string functionName = ((CssUrlToken)token).FunctionName;
			functionTypes.TryGetValue(functionName, out value);
			return value(token.Data);
		}
		if (token.Type == CssTokenType.Function && token.Data.Isi(FunctionNames.Regexp))
		{
			string text = ((CssFunctionToken)token).ArgumentTokens.ToCssString();
			if (text != null)
			{
				return new RegexpFunction(text);
			}
		}
		return null;
	}

	public static CssRule CreateRule(this CssParser parser, CssRuleType type)
	{
		return type switch
		{
			CssRuleType.Charset => new CssCharsetRule(parser), 
			CssRuleType.Document => new CssDocumentRule(parser), 
			CssRuleType.FontFace => new CssFontFaceRule(parser), 
			CssRuleType.Import => new CssImportRule(parser), 
			CssRuleType.Keyframe => new CssKeyframeRule(parser), 
			CssRuleType.Keyframes => new CssKeyframesRule(parser), 
			CssRuleType.Media => new CssMediaRule(parser), 
			CssRuleType.Namespace => new CssNamespaceRule(parser), 
			CssRuleType.Page => new CssPageRule(parser), 
			CssRuleType.Style => new CssStyleRule(parser), 
			CssRuleType.Supports => new CssSupportsRule(parser), 
			CssRuleType.Viewport => new CssViewportRule(parser), 
			_ => null, 
		};
	}
}

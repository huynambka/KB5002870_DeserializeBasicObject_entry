using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser.Aggregation;

namespace Microsoft.OData.UriParser;

internal sealed class UriQueryExpressionParser
{
	internal delegate QueryToken Parser();

	private readonly int maxDepth;

	private static readonly string supportedKeywords = string.Join("|", "aggregate", "filter", "groupby");

	private readonly HashSet<string> parameters = new HashSet<string>(StringComparer.Ordinal) { "$it" };

	private int recursionDepth;

	private ExpressionLexer lexer;

	private bool enableCaseInsensitiveBuiltinIdentifier;

	internal ExpressionLexer Lexer => lexer;

	internal UriQueryExpressionParser(int maxDepth, bool enableCaseInsensitiveBuiltinIdentifier = false)
	{
		this.maxDepth = maxDepth;
		this.enableCaseInsensitiveBuiltinIdentifier = enableCaseInsensitiveBuiltinIdentifier;
	}

	internal UriQueryExpressionParser(int maxDepth, ExpressionLexer lexer)
	{
		this.maxDepth = maxDepth;
		this.lexer = lexer;
	}

	internal static LiteralToken TryParseLiteral(ExpressionLexer lexer)
	{
		switch (lexer.CurrentToken.Kind)
		{
		case ExpressionTokenKind.BooleanLiteral:
		case ExpressionTokenKind.StringLiteral:
		case ExpressionTokenKind.IntegerLiteral:
		case ExpressionTokenKind.Int64Literal:
		case ExpressionTokenKind.SingleLiteral:
		case ExpressionTokenKind.DateTimeOffsetLiteral:
		case ExpressionTokenKind.DurationLiteral:
		case ExpressionTokenKind.DecimalLiteral:
		case ExpressionTokenKind.DoubleLiteral:
		case ExpressionTokenKind.GuidLiteral:
		case ExpressionTokenKind.BinaryLiteral:
		case ExpressionTokenKind.GeographyLiteral:
		case ExpressionTokenKind.GeometryLiteral:
		case ExpressionTokenKind.QuotedLiteral:
		case ExpressionTokenKind.DateLiteral:
		case ExpressionTokenKind.TimeOfDayLiteral:
		case ExpressionTokenKind.CustomTypeLiteral:
		{
			IEdmTypeReference literalEdmTypeReference = lexer.CurrentToken.GetLiteralEdmTypeReference();
			string edmConstantNames = GetEdmConstantNames(literalEdmTypeReference);
			return ParseTypedLiteral(lexer, literalEdmTypeReference, edmConstantNames);
		}
		case ExpressionTokenKind.BracedExpression:
		case ExpressionTokenKind.BracketedExpression:
		{
			LiteralToken result = new LiteralToken(lexer.CurrentToken.Text, lexer.CurrentToken.Text);
			lexer.NextToken();
			return result;
		}
		case ExpressionTokenKind.NullLiteral:
			return ParseNullLiteral(lexer);
		default:
			return null;
		}
	}

	internal static string GetEdmConstantNames(IEdmTypeReference edmTypeReference)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected I4, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected I4, but got Unknown
		EdmPrimitiveTypeKind val = EdmTypeSemantics.PrimitiveKind(edmTypeReference);
		switch (val - 1)
		{
		default:
			switch (val - 32)
			{
			case 1:
				return "Edm.TimeOfDay";
			case 0:
				return "Edm.Date";
			}
			break;
		case 1:
			return "Edm.Boolean";
		case 3:
			return "Edm.DateTimeOffset";
		case 14:
			return "Edm.Duration";
		case 4:
			return "Edm.Decimal";
		case 12:
			return "Edm.String";
		case 9:
			return "Edm.Int64";
		case 8:
			return "Edm.Int32";
		case 5:
			return "Edm.Double";
		case 11:
			return "Edm.Single";
		case 6:
			return "Edm.Guid";
		case 0:
			return "Edm.Binary";
		case 15:
			return "Edm.Geography";
		case 23:
			return "Edm.Geometry";
		case 2:
		case 7:
		case 10:
		case 13:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
			break;
		}
		return ExtensionMethods.FullTypeName(edmTypeReference.Definition);
	}

	internal QueryToken ParseFilter(string filter)
	{
		return ParseExpressionText(filter);
	}

	internal IEnumerable<QueryToken> ParseApply(string apply)
	{
		List<QueryToken> list = new List<QueryToken>();
		if (string.IsNullOrEmpty(apply))
		{
			return list;
		}
		recursionDepth = 0;
		lexer = CreateLexerForFilterOrOrderByOrApplyExpression(apply);
		while (true)
		{
			switch (lexer.CurrentToken.GetIdentifier())
			{
			case "aggregate":
				list.Add(ParseAggregate());
				break;
			case "filter":
				list.Add(ParseApplyFilter());
				break;
			case "groupby":
				list.Add(ParseGroupBy());
				break;
			default:
				throw ParseError(Strings.UriQueryExpressionParser_KeywordOrIdentifierExpected(supportedKeywords, lexer.CurrentToken.Position, lexer.ExpressionText));
			}
			if (lexer.CurrentToken.Kind != ExpressionTokenKind.Slash)
			{
				break;
			}
			lexer.NextToken();
		}
		lexer.ValidateToken(ExpressionTokenKind.End);
		return new ReadOnlyCollection<QueryToken>(list);
	}

	internal AggregateToken ParseAggregate()
	{
		lexer.NextToken();
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.OpenParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_OpenParenExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		List<AggregateExpressionToken> list = new List<AggregateExpressionToken>();
		while (true)
		{
			list.Add(ParseAggregateExpression());
			if (lexer.CurrentToken.Kind != ExpressionTokenKind.Comma)
			{
				break;
			}
			lexer.NextToken();
		}
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_CloseParenOrCommaExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		return new AggregateToken(list);
	}

	internal AggregateExpressionToken ParseAggregateExpression()
	{
		QueryToken expression = ParseExpression();
		AggregationMethod withVerb = ParseAggregateWith();
		StringLiteralToken stringLiteralToken = ParseAggregateAs();
		return new AggregateExpressionToken(expression, withVerb, stringLiteralToken.Text);
	}

	internal GroupByToken ParseGroupBy()
	{
		lexer.NextToken();
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.OpenParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_OpenParenExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.OpenParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_OpenParenExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		List<EndPathToken> list = new List<EndPathToken>();
		while (true)
		{
			if (!(ParsePrimary() is EndPathToken item))
			{
				throw ParseError(Strings.UriQueryExpressionParser_ExpressionExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
			}
			list.Add(item);
			if (lexer.CurrentToken.Kind != ExpressionTokenKind.Comma)
			{
				break;
			}
			lexer.NextToken();
		}
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_CloseParenOrOperatorExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		ApplyTransformationToken child = null;
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.Comma)
		{
			lexer.NextToken();
			if (!TokenIdentifierIs("aggregate"))
			{
				throw ParseError(Strings.UriQueryExpressionParser_KeywordOrIdentifierExpected("aggregate", lexer.CurrentToken.Position, lexer.ExpressionText));
			}
			child = ParseAggregate();
		}
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_CloseParenOrCommaExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		return new GroupByToken(list, child);
	}

	internal QueryToken ParseApplyFilter()
	{
		lexer.NextToken();
		return ParseParenExpression();
	}

	internal QueryToken ParseExpressionText(string expressionText)
	{
		recursionDepth = 0;
		lexer = CreateLexerForFilterOrOrderByOrApplyExpression(expressionText);
		QueryToken result = ParseExpression();
		lexer.ValidateToken(ExpressionTokenKind.End);
		return result;
	}

	internal IEnumerable<OrderByToken> ParseOrderBy(string orderBy)
	{
		recursionDepth = 0;
		lexer = CreateLexerForFilterOrOrderByOrApplyExpression(orderBy);
		List<OrderByToken> list = new List<OrderByToken>();
		while (true)
		{
			QueryToken expression = ParseExpression();
			bool flag = true;
			if (TokenIdentifierIs("asc"))
			{
				lexer.NextToken();
			}
			else if (TokenIdentifierIs("desc"))
			{
				lexer.NextToken();
				flag = false;
			}
			OrderByToken item = new OrderByToken(expression, (!flag) ? OrderByDirection.Descending : OrderByDirection.Ascending);
			list.Add(item);
			if (lexer.CurrentToken.Kind != ExpressionTokenKind.Comma)
			{
				break;
			}
			lexer.NextToken();
		}
		lexer.ValidateToken(ExpressionTokenKind.End);
		return new ReadOnlyCollection<OrderByToken>(list);
	}

	internal QueryToken ParseExpression()
	{
		RecurseEnter();
		QueryToken result = ParseLogicalOr();
		RecurseLeave();
		return result;
	}

	private static ExpressionLexer CreateLexerForFilterOrOrderByOrApplyExpression(string expression)
	{
		return new ExpressionLexer(expression, moveToFirstToken: true, useSemicolonDelimeter: false, parsingFunctionParameters: true);
	}

	private static Exception ParseError(string message)
	{
		return new ODataException(message);
	}

	private static Exception ParseError(string message, UriLiteralParsingException parsingException)
	{
		return new ODataException(message, parsingException);
	}

	private static FunctionParameterAliasToken ParseParameterAlias(ExpressionLexer lexer)
	{
		FunctionParameterAliasToken result = new FunctionParameterAliasToken(lexer.CurrentToken.Text);
		lexer.NextToken();
		return result;
	}

	private static LiteralToken ParseTypedLiteral(ExpressionLexer lexer, IEdmTypeReference targetTypeReference, string targetTypeName)
	{
		UriLiteralParsingException parsingException;
		object obj = DefaultUriLiteralParser.Instance.ParseUriStringToType(lexer.CurrentToken.Text, targetTypeReference, out parsingException);
		if (obj == null)
		{
			string message;
			if (parsingException == null)
			{
				message = Strings.UriQueryExpressionParser_UnrecognizedLiteral(targetTypeName, lexer.CurrentToken.Text, lexer.CurrentToken.Position, lexer.ExpressionText);
				throw ParseError(message);
			}
			message = Strings.UriQueryExpressionParser_UnrecognizedLiteralWithReason(targetTypeName, lexer.CurrentToken.Text, lexer.CurrentToken.Position, lexer.ExpressionText, parsingException.Message);
			throw ParseError(message, parsingException);
		}
		LiteralToken result = new LiteralToken(obj, lexer.CurrentToken.Text);
		lexer.NextToken();
		return result;
	}

	private static LiteralToken ParseNullLiteral(ExpressionLexer lexer)
	{
		LiteralToken result = new LiteralToken(null, lexer.CurrentToken.Text);
		lexer.NextToken();
		return result;
	}

	private QueryToken ParseLogicalOr()
	{
		RecurseEnter();
		QueryToken queryToken = ParseLogicalAnd();
		while (TokenIdentifierIs("or"))
		{
			lexer.NextToken();
			QueryToken right = ParseLogicalAnd();
			queryToken = new BinaryOperatorToken(BinaryOperatorKind.Or, queryToken, right);
		}
		RecurseLeave();
		return queryToken;
	}

	private QueryToken ParseLogicalAnd()
	{
		RecurseEnter();
		QueryToken queryToken = ParseComparison();
		while (TokenIdentifierIs("and"))
		{
			lexer.NextToken();
			QueryToken right = ParseComparison();
			queryToken = new BinaryOperatorToken(BinaryOperatorKind.And, queryToken, right);
		}
		RecurseLeave();
		return queryToken;
	}

	private QueryToken ParseComparison()
	{
		RecurseEnter();
		QueryToken queryToken = ParseAdditive();
		while (true)
		{
			BinaryOperatorKind operatorKind;
			if (TokenIdentifierIs("eq"))
			{
				operatorKind = BinaryOperatorKind.Equal;
			}
			else if (TokenIdentifierIs("ne"))
			{
				operatorKind = BinaryOperatorKind.NotEqual;
			}
			else if (TokenIdentifierIs("gt"))
			{
				operatorKind = BinaryOperatorKind.GreaterThan;
			}
			else if (TokenIdentifierIs("ge"))
			{
				operatorKind = BinaryOperatorKind.GreaterThanOrEqual;
			}
			else if (TokenIdentifierIs("lt"))
			{
				operatorKind = BinaryOperatorKind.LessThan;
			}
			else if (TokenIdentifierIs("le"))
			{
				operatorKind = BinaryOperatorKind.LessThanOrEqual;
			}
			else
			{
				if (!TokenIdentifierIs("has"))
				{
					break;
				}
				operatorKind = BinaryOperatorKind.Has;
			}
			lexer.NextToken();
			QueryToken right = ParseAdditive();
			queryToken = new BinaryOperatorToken(operatorKind, queryToken, right);
		}
		RecurseLeave();
		return queryToken;
	}

	private QueryToken ParseAdditive()
	{
		RecurseEnter();
		QueryToken queryToken = ParseMultiplicative();
		while (TokenIdentifierIs("add") || TokenIdentifierIs("sub"))
		{
			BinaryOperatorKind operatorKind = ((!TokenIdentifierIs("add")) ? BinaryOperatorKind.Subtract : BinaryOperatorKind.Add);
			lexer.NextToken();
			QueryToken right = ParseMultiplicative();
			queryToken = new BinaryOperatorToken(operatorKind, queryToken, right);
		}
		RecurseLeave();
		return queryToken;
	}

	private QueryToken ParseMultiplicative()
	{
		RecurseEnter();
		QueryToken queryToken = ParseUnary();
		while (TokenIdentifierIs("mul") || TokenIdentifierIs("div") || TokenIdentifierIs("mod"))
		{
			BinaryOperatorKind operatorKind = ((!TokenIdentifierIs("mul")) ? ((!TokenIdentifierIs("div")) ? BinaryOperatorKind.Modulo : BinaryOperatorKind.Divide) : BinaryOperatorKind.Multiply);
			lexer.NextToken();
			QueryToken right = ParseUnary();
			queryToken = new BinaryOperatorToken(operatorKind, queryToken, right);
		}
		RecurseLeave();
		return queryToken;
	}

	private QueryToken ParseUnary()
	{
		RecurseEnter();
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.Minus || TokenIdentifierIs("not"))
		{
			ExpressionToken currentToken = lexer.CurrentToken;
			lexer.NextToken();
			if (currentToken.Kind == ExpressionTokenKind.Minus && ExpressionLexerUtils.IsNumeric(lexer.CurrentToken.Kind))
			{
				ExpressionToken currentToken2 = lexer.CurrentToken;
				currentToken2.Text = "-" + currentToken2.Text;
				currentToken2.Position = currentToken.Position;
				lexer.CurrentToken = currentToken2;
				RecurseLeave();
				return ParsePrimary();
			}
			QueryToken operand = ParseUnary();
			UnaryOperatorKind operatorKind = ((currentToken.Kind != ExpressionTokenKind.Minus) ? UnaryOperatorKind.Not : UnaryOperatorKind.Negate);
			RecurseLeave();
			return new UnaryOperatorToken(operatorKind, operand);
		}
		RecurseLeave();
		return ParsePrimary();
	}

	private QueryToken ParsePrimary()
	{
		RecurseEnter();
		QueryToken queryToken = ((lexer.PeekNextToken().Kind != ExpressionTokenKind.Slash) ? ParsePrimaryStart() : ParseSegment(null));
		while (lexer.CurrentToken.Kind == ExpressionTokenKind.Slash)
		{
			lexer.NextToken();
			if (TokenIdentifierIs("any"))
			{
				queryToken = ParseAny(queryToken);
				continue;
			}
			if (TokenIdentifierIs("all"))
			{
				queryToken = ParseAll(queryToken);
				continue;
			}
			if (lexer.PeekNextToken().Kind == ExpressionTokenKind.Slash)
			{
				queryToken = ParseSegment(queryToken);
				continue;
			}
			IdentifierTokenizer identifierTokenizer = new IdentifierTokenizer(parameters, new FunctionCallParser(lexer, this));
			queryToken = identifierTokenizer.ParseIdentifier(queryToken);
		}
		RecurseLeave();
		return queryToken;
	}

	private QueryToken ParsePrimaryStart()
	{
		switch (lexer.CurrentToken.Kind)
		{
		case ExpressionTokenKind.ParameterAlias:
			return ParseParameterAlias(lexer);
		case ExpressionTokenKind.Identifier:
		{
			IdentifierTokenizer identifierTokenizer = new IdentifierTokenizer(parameters, new FunctionCallParser(lexer, this));
			return identifierTokenizer.ParseIdentifier(null);
		}
		case ExpressionTokenKind.OpenParen:
			return ParseParenExpression();
		case ExpressionTokenKind.Star:
		{
			IdentifierTokenizer identifierTokenizer2 = new IdentifierTokenizer(parameters, new FunctionCallParser(lexer, this));
			return identifierTokenizer2.ParseStarMemberAccess(null);
		}
		default:
		{
			QueryToken queryToken = TryParseLiteral(lexer);
			if (queryToken == null)
			{
				throw ParseError(Strings.UriQueryExpressionParser_ExpressionExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
			}
			return queryToken;
		}
		}
	}

	private QueryToken ParseParenExpression()
	{
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.OpenParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_OpenParenExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		QueryToken result = ParseExpression();
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_CloseParenOrOperatorExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		return result;
	}

	private QueryToken ParseAny(QueryToken parent)
	{
		return ParseAnyAll(parent, isAny: true);
	}

	private QueryToken ParseAll(QueryToken parent)
	{
		return ParseAnyAll(parent, isAny: false);
	}

	private QueryToken ParseAnyAll(QueryToken parent, bool isAny)
	{
		lexer.NextToken();
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.OpenParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_OpenParenExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		if (lexer.CurrentToken.Kind == ExpressionTokenKind.CloseParen)
		{
			lexer.NextToken();
			if (isAny)
			{
				return new AnyToken(new LiteralToken(true, "True"), null, parent);
			}
			return new AllToken(new LiteralToken(true, "True"), null, parent);
		}
		string identifier = lexer.CurrentToken.GetIdentifier();
		if (!parameters.Add(identifier))
		{
			throw ParseError(Strings.UriQueryExpressionParser_RangeVariableAlreadyDeclared(identifier));
		}
		lexer.NextToken();
		lexer.ValidateToken(ExpressionTokenKind.Colon);
		lexer.NextToken();
		QueryToken expression = ParseExpression();
		if (lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
		{
			throw ParseError(Strings.UriQueryExpressionParser_CloseParenOrCommaExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		parameters.Remove(identifier);
		lexer.NextToken();
		if (isAny)
		{
			return new AnyToken(expression, identifier, parent);
		}
		return new AllToken(expression, identifier, parent);
	}

	private QueryToken ParseSegment(QueryToken parent)
	{
		string identifier = lexer.CurrentToken.GetIdentifier();
		lexer.NextToken();
		if (parameters.Contains(identifier) && parent == null)
		{
			return new RangeVariableToken(identifier);
		}
		return new InnerPathToken(identifier, parent, null);
	}

	private AggregationMethod ParseAggregateWith()
	{
		if (!TokenIdentifierIs("with"))
		{
			throw ParseError(Strings.UriQueryExpressionParser_WithExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		AggregationMethod result = lexer.CurrentToken.GetIdentifier() switch
		{
			"average" => AggregationMethod.Average, 
			"countdistinct" => AggregationMethod.CountDistinct, 
			"max" => AggregationMethod.Max, 
			"min" => AggregationMethod.Min, 
			"sum" => AggregationMethod.Sum, 
			_ => throw ParseError(Strings.UriQueryExpressionParser_UnrecognizedWithVerb(lexer.CurrentToken.GetIdentifier(), lexer.CurrentToken.Position, lexer.ExpressionText)), 
		};
		lexer.NextToken();
		return result;
	}

	private StringLiteralToken ParseAggregateAs()
	{
		if (!TokenIdentifierIs("as"))
		{
			throw ParseError(Strings.UriQueryExpressionParser_AsExpected(lexer.CurrentToken.Position, lexer.ExpressionText));
		}
		lexer.NextToken();
		StringLiteralToken result = new StringLiteralToken(lexer.CurrentToken.Text);
		lexer.NextToken();
		return result;
	}

	private bool TokenIdentifierIs(string id)
	{
		return lexer.CurrentToken.IdentifierIs(id, enableCaseInsensitiveBuiltinIdentifier);
	}

	private void RecurseEnter()
	{
		recursionDepth++;
		if (recursionDepth > maxDepth)
		{
			throw new ODataException(Strings.UriQueryExpressionParser_TooDeep);
		}
	}

	private void RecurseLeave()
	{
		recursionDepth--;
	}
}

using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal static class ExpressionLexerLiteralExtensions
{
	internal static bool IsLiteralType(this ExpressionTokenKind tokenKind)
	{
		switch (tokenKind)
		{
		case ExpressionTokenKind.NullLiteral:
		case ExpressionTokenKind.BooleanLiteral:
		case ExpressionTokenKind.StringLiteral:
		case ExpressionTokenKind.IntegerLiteral:
		case ExpressionTokenKind.Int64Literal:
		case ExpressionTokenKind.SingleLiteral:
		case ExpressionTokenKind.DateTimeLiteral:
		case ExpressionTokenKind.DateTimeOffsetLiteral:
		case ExpressionTokenKind.DurationLiteral:
		case ExpressionTokenKind.DecimalLiteral:
		case ExpressionTokenKind.DoubleLiteral:
		case ExpressionTokenKind.GuidLiteral:
		case ExpressionTokenKind.BinaryLiteral:
		case ExpressionTokenKind.GeographyLiteral:
		case ExpressionTokenKind.GeometryLiteral:
		case ExpressionTokenKind.DateLiteral:
		case ExpressionTokenKind.TimeOfDayLiteral:
			return true;
		default:
			return false;
		}
	}

	internal static object ReadLiteralToken(this ExpressionLexer expressionLexer)
	{
		expressionLexer.NextToken();
		if (expressionLexer.CurrentToken.Kind.IsLiteralType())
		{
			return expressionLexer.TryParseLiteral();
		}
		throw new ODataException(Strings.ExpressionLexer_ExpectedLiteralToken(expressionLexer.CurrentToken.Text));
	}

	private static object ParseNullLiteral(this ExpressionLexer expressionLexer)
	{
		expressionLexer.NextToken();
		return new ODataNullValue();
	}

	private static object ParseTypedLiteral(this ExpressionLexer expressionLexer, IEdmTypeReference targetTypeReference)
	{
		UriLiteralParsingException parsingException;
		object obj = DefaultUriLiteralParser.Instance.ParseUriStringToType(expressionLexer.CurrentToken.Text, targetTypeReference, out parsingException);
		if (obj == null)
		{
			string message;
			if (parsingException == null)
			{
				message = Strings.UriQueryExpressionParser_UnrecognizedLiteral(ExtensionMethods.FullName(targetTypeReference), expressionLexer.CurrentToken.Text, expressionLexer.CurrentToken.Position, expressionLexer.ExpressionText);
				throw new ODataException(message);
			}
			message = Strings.UriQueryExpressionParser_UnrecognizedLiteralWithReason(ExtensionMethods.FullName(targetTypeReference), expressionLexer.CurrentToken.Text, expressionLexer.CurrentToken.Position, expressionLexer.ExpressionText, parsingException.Message);
			throw new ODataException(message, parsingException);
		}
		expressionLexer.NextToken();
		return obj;
	}

	private static object TryParseLiteral(this ExpressionLexer expressionLexer)
	{
		switch (expressionLexer.CurrentToken.Kind)
		{
		case ExpressionTokenKind.NullLiteral:
			return expressionLexer.ParseNullLiteral();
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
			return expressionLexer.ParseTypedLiteral(expressionLexer.CurrentToken.GetLiteralEdmTypeReference());
		default:
			return null;
		}
	}
}

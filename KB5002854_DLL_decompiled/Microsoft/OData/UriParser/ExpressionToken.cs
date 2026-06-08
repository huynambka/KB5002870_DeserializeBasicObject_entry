using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

[DebuggerDisplay("{InternalKind} @ {Position}: [{Text}]")]
internal struct ExpressionToken
{
	internal static readonly ExpressionToken GreaterThan = new ExpressionToken
	{
		Text = "gt",
		Kind = ExpressionTokenKind.Identifier,
		Position = 0
	};

	internal static readonly ExpressionToken EqualsTo = new ExpressionToken
	{
		Text = "eq",
		Kind = ExpressionTokenKind.Identifier,
		Position = 0
	};

	internal static readonly ExpressionToken LessThan = new ExpressionToken
	{
		Text = "lt",
		Kind = ExpressionTokenKind.Identifier,
		Position = 0
	};

	internal ExpressionTokenKind Kind;

	internal string Text;

	internal int Position;

	private IEdmTypeReference LiteralEdmType;

	internal bool IsKeyValueToken
	{
		get
		{
			if (Kind != ExpressionTokenKind.BinaryLiteral && Kind != ExpressionTokenKind.BooleanLiteral && Kind != ExpressionTokenKind.DateLiteral && Kind != ExpressionTokenKind.DateTimeLiteral && Kind != ExpressionTokenKind.DateTimeOffsetLiteral && Kind != ExpressionTokenKind.DurationLiteral && Kind != ExpressionTokenKind.GuidLiteral && Kind != ExpressionTokenKind.StringLiteral && Kind != ExpressionTokenKind.GeographyLiteral && Kind != ExpressionTokenKind.GeometryLiteral && Kind != ExpressionTokenKind.QuotedLiteral && Kind != ExpressionTokenKind.TimeOfDayLiteral)
			{
				return ExpressionLexerUtils.IsNumeric(Kind);
			}
			return true;
		}
	}

	internal bool IsFunctionParameterToken
	{
		get
		{
			if (!IsKeyValueToken && Kind != ExpressionTokenKind.BracketedExpression && Kind != ExpressionTokenKind.BracedExpression)
			{
				return Kind == ExpressionTokenKind.NullLiteral;
			}
			return true;
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} @ {1}: [{2}]", new object[3] { Kind, Position, Text });
	}

	internal string GetIdentifier()
	{
		if (Kind != ExpressionTokenKind.Identifier)
		{
			string message = Strings.ExpressionToken_IdentifierExpected(Position);
			throw new ODataException(message);
		}
		return Text;
	}

	internal bool IdentifierIs(string id, bool enableCaseInsensitive)
	{
		if (Kind == ExpressionTokenKind.Identifier)
		{
			return string.Equals(Text, id, enableCaseInsensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
		}
		return false;
	}

	internal void SetCustomEdmTypeLiteral(IEdmTypeReference edmType)
	{
		Kind = ExpressionTokenKind.CustomTypeLiteral;
		LiteralEdmType = edmType;
	}

	internal IEdmTypeReference GetLiteralEdmTypeReference()
	{
		if (LiteralEdmType == null && Kind != ExpressionTokenKind.CustomTypeLiteral)
		{
			LiteralEdmType = UriParserHelper.GetLiteralEdmTypeReference(Kind);
		}
		return LiteralEdmType;
	}
}

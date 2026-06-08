namespace Microsoft.Office.Visio.Server.Model;

internal static class TokenHelper
{
	public static bool IsError(this FormulaToken token)
	{
		return IsError(token.TokenType);
	}

	public static bool IsNumber(this FormulaToken token)
	{
		return token is INumericToken;
	}

	public static bool IsUnitType(this FormulaToken token)
	{
		return token.Unit.IsUnitType;
	}

	public static bool IsDateTime(this FormulaToken token)
	{
		return IsDateTime(token.TokenType);
	}

	public static bool IsCurrency(this FormulaToken token)
	{
		return IsCurrency(token.TokenType);
	}

	public static bool IsOperator(this FormulaToken token)
	{
		return IsOperator(token.TokenType);
	}

	public static bool IsUnaryOperator(this FormulaToken token)
	{
		return IsUnaryOperator(token.TokenType);
	}

	public static bool IsParserOnly(this FormulaToken token)
	{
		return IsParserOnly(token.TokenType);
	}

	public static bool IsMissArg(this FormulaToken token)
	{
		return IsMissArg(token.TokenType);
	}

	public static bool IsNumFrac(this FormulaToken token)
	{
		switch (token.Unit.UnitCode)
		{
		case UnitCode.NumFrac:
		case UnitCode.InchFrac:
		case UnitCode.MileFrac:
			return true;
		default:
			return false;
		}
	}

	public static bool IsDuration(this FormulaToken token)
	{
		if ((int)token.Unit.UnitCode >= 7)
		{
			return (int)token.Unit.UnitCode <= 14;
		}
		return false;
	}

	public static bool IsAngle(this FormulaToken token)
	{
		if ((int)token.Unit.UnitCode >= 40)
		{
			return (int)token.Unit.UnitCode <= 47;
		}
		return false;
	}

	public static bool IsObject(ISerializableToken token)
	{
		return token.GetRefCount() == 1;
	}

	public static bool IsError(TokenType tokenType)
	{
		return tokenType == TokenType.Error;
	}

	public static bool IsDateTime(TokenType tokenType)
	{
		return tokenType == TokenType.DateTime;
	}

	public static bool IsCurrency(TokenType tokenType)
	{
		return tokenType == TokenType.Currency;
	}

	public static bool IsOperator(TokenType tokenType)
	{
		if ((int)tokenType >= 24)
		{
			return (int)tokenType <= 44;
		}
		return false;
	}

	public static bool IsUnaryOperator(TokenType tokenType)
	{
		if ((int)tokenType >= 24)
		{
			return (int)tokenType <= 26;
		}
		return false;
	}

	public static bool IsParserOnly(TokenType tokenType)
	{
		if ((int)tokenType >= 24)
		{
			return (int)tokenType < 60;
		}
		return false;
	}

	public static bool IsMissArg(TokenType tokenType)
	{
		return tokenType == TokenType.Empty;
	}

	public static bool IsStoredAsDouble(TokenType tokenType)
	{
		switch (tokenType)
		{
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return true;
		default:
			return false;
		}
	}
}

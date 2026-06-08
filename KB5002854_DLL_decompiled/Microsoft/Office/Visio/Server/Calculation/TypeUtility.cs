using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal static class TypeUtility
{
	internal static FormulaToken CastType(FormulaToken token, char argType, EntryContext context)
	{
		if (token == null)
		{
			return ErrorToken.Value;
		}
		if (token.TokenType == TokenType.Empty)
		{
			return token;
		}
		switch (argType)
		{
		case 'A':
			return TBoolean.FromToken(token, context);
		case 'B':
			return Numeric.FromToken(token, context);
		case 'I':
			return TInt16.FromToken(token, context);
		case 'H':
			return TUInt16.FromToken(token, context);
		case 'J':
			return TInt32.FromToken(token, context);
		case 'K':
			return TUInt32.FromToken(token, context);
		case 'S':
		case 'Z':
			return TString.FromToken(token, context);
		case 'T':
		case 'V':
			return token;
		default:
			return ErrorToken.Value;
		}
	}
}

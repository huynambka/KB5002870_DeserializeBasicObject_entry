using System;

namespace Microsoft.Xslt;

internal static class Token
{
	private const int TokenTypeMask = -1073741824;

	private const int TokenNumberMask = 1073741823;

	public static int CreateToken(TokenType tokenType, int tokenNumber)
	{
		if ((tokenNumber & -1073741824) != 0)
		{
			throw new ArgumentOutOfRangeException("tokenNumber");
		}
		return ((int)tokenType << 30) | tokenNumber;
	}

	public static int GetNumber(int token)
	{
		return token & 0x3FFFFFFF;
	}

	public static TokenType GetType(int token)
	{
		return (TokenType)(token >>> 30);
	}

	public static int Encode(int token)
	{
		return (token << 2) | (token >>> 30);
	}

	public static int Decode(int encodedToken)
	{
		return (encodedToken >>> 2) | (encodedToken << 30);
	}
}

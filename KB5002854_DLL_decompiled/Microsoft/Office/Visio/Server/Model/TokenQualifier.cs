namespace Microsoft.Office.Visio.Server.Model;

internal struct TokenQualifier
{
	private const byte MultiDimFlag = 128;

	private const byte TokenTypeExMask = 127;

	private readonly TokenType tokenType;

	private readonly UnitCode unitCode;

	private readonly bool multiDimFlag;

	public TokenType TokenType => tokenType;

	public UnitCode UnitCode => unitCode;

	public bool IsMultiDim => multiDimFlag;

	public TokenQualifier(TokenType tokenType, UnitCode unitCode = UnitCode.None, bool multiDimFlag = false)
	{
		this.tokenType = tokenType;
		this.unitCode = unitCode;
		this.multiDimFlag = multiDimFlag;
	}

	internal static TokenQualifier FromToken(FormulaToken token)
	{
		if (token.TokenType != TokenType.Numeric)
		{
			return new TokenQualifier(token.TokenType);
		}
		return new TokenQualifier(TokenType.Numeric, token.Unit.UnitCode, token.Unit.Dimension > 1);
	}

	internal static TokenQualifier FromByte(byte qualifierByte)
	{
		if (qualifierByte < 60)
		{
			return new TokenQualifier((TokenType)qualifierByte);
		}
		byte b = checked((byte)(qualifierByte & 0x7F));
		UnitCode unitCode = (UnitCode)checked((byte)(b - 60));
		bool flag = b != qualifierByte;
		return new TokenQualifier(TokenType.Numeric, unitCode, flag);
	}

	internal static TokenQualifier FromBuffer(BasicBuffer buffer, int offset)
	{
		return FromByte(buffer.ReadByte(offset));
	}

	internal static byte ToByte(TokenQualifier qualifier)
	{
		byte b;
		if (qualifier.TokenType != TokenType.Numeric)
		{
			b = (byte)qualifier.TokenType;
		}
		else
		{
			checked
			{
				b = (byte)(60 + unchecked((int)qualifier.UnitCode));
				if (qualifier.IsMultiDim)
				{
					b |= 0x80;
				}
			}
		}
		return b;
	}

	internal static void ToBuffer(TokenQualifier qualifier, BasicBuffer buffer, int offset)
	{
		buffer.WriteByte(ToByte(qualifier), offset);
	}
}

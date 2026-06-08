using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TString : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public static readonly ILValueToken Null = new TString(null);

	public static readonly ILValueToken Empty = new TString(string.Empty);

	private readonly string value;

	public string Value => value;

	public TokenType TokenType => TokenType.String;

	public Unit Unit => Unit.None;

	public TString(string value)
	{
		this.value = value;
	}

	public static string ValueFromToken(FormulaToken token, EntryContext context)
	{
		TokenType tokenType = token.TokenType;
		if (tokenType == TokenType.CellRef)
		{
			return ((CellRefToken)token).DerefToken(context).ToString(context);
		}
		return token.ToString(context);
	}

	public static FormulaToken FromToken(FormulaToken token, EntryContext context)
	{
		return token.TokenType switch
		{
			TokenType.CellRef => FromToken(((CellRefToken)token).DerefToken(context), context), 
			TokenType.Empty => Empty, 
			_ => new TString(ValueFromToken(token, context)), 
		};
	}

	internal static TString FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return new TString((string)buffer.ReadObject(position.RefOffset));
	}

	public object GetTokenValue(EntryContext context)
	{
		return value;
	}

	public string ToString(EntryContext context)
	{
		return value;
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.String)
		{
			return false;
		}
		return value == ((TString)(object)other).value;
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		FormulaToken formulaToken;
		if (valueToken.TokenType == TokenType.CellRef)
		{
			CellRefToken cellRefToken = (CellRefToken)valueToken;
			formulaToken = cellRefToken.DerefToken(context);
		}
		else
		{
			formulaToken = valueToken;
		}
		return new TString(formulaToken.ToString(context));
	}

	int ISerializableToken.GetByteCount()
	{
		return 0;
	}

	int ISerializableToken.GetRefCount()
	{
		return 1;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteObject(value, position.RefOffset);
	}
}

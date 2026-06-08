using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TByte : INumericToken, ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	private const byte ByteCount = 1;

	private const byte RefCount = 0;

	public static readonly ILValueToken Zero = new TByte(0);

	private readonly byte value;

	public byte Value => value;

	public TokenType TokenType => TokenType.Byte;

	public Unit Unit => Unit.Num;

	double INumericToken.NumericValue => (int)value;

	public TByte(byte value)
	{
		this.value = value;
	}

	public static Result<byte> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (byte.TryParse(str, out var result))
		{
			return new Result<byte>(result);
		}
		if (ConvertHelper.HasFlags(options, ConvertOptions.EvaluateFormula))
		{
			FormulaToken token = FormulaBase.Evaluate(str, EntryContext.Empty);
			if (!token.IsError())
			{
				options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
				return ValueFromToken(token, context, options);
			}
		}
		return new Result<byte>(ErrorCode.Value);
	}

	public static Result<byte> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context, options);
		case TokenType.Boolean:
			return new Result<byte>(Convert.ToByte(((TBoolean)(object)token).Value));
		case TokenType.Byte:
			return new Result<byte>(((TByte)(object)token).Value);
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new Result<byte>(ConvertHelper.DoubleToByte(((INumericToken)token).NumericValue));
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Result<byte>(ConvertHelper.DoubleToByte(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new Result<byte>((byte)0);
		default:
			return new Result<byte>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<byte> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TByte(result.Value);
		}
		return ErrorToken.Value;
	}

	public static FormulaToken FromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			if (ConvertHelper.HasFlags(options, ConvertOptions.ThemeValue))
			{
				token = ThemedValue.GetValueToken(context);
				options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
				return FromToken(token, context, options);
			}
			return ThemedValue.Instance;
		case TokenType.Boolean:
			return new TByte(Convert.ToByte(((TBoolean)(object)token).Value));
		case TokenType.Byte:
			return token;
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new TByte(ConvertHelper.DoubleToByte(((INumericToken)token).NumericValue));
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new TByte(ConvertHelper.DoubleToByte(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new TByte(0);
		default:
			return ErrorToken.Value;
		}
	}

	public static TByte FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return new TByte(buffer.ReadByte(position.ByteOffset));
	}

	public object GetTokenValue(EntryContext context)
	{
		return value;
	}

	public string ToString(EntryContext context)
	{
		return Convert.ToString(value, Helper.GetCultureInfoForDocument(context));
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Byte)
		{
			return false;
		}
		return value == ((TByte)(object)other).value;
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		return FromToken(valueToken, context, options);
	}

	int ISerializableToken.GetByteCount()
	{
		return 1;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteByte(value, position.ByteOffset);
	}
}

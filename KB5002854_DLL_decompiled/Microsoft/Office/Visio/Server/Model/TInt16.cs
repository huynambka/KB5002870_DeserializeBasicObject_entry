using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TInt16 : INumericToken, ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	private const byte ByteCount = 2;

	private const byte RefCount = 0;

	public static readonly ILValueToken Zero = new TInt16(0);

	private readonly short value;

	public short Value => value;

	public TokenType TokenType => TokenType.Int16;

	public Unit Unit => Unit.Num;

	double INumericToken.NumericValue => value;

	public TInt16(short value)
	{
		this.value = value;
	}

	public static Result<short> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (short.TryParse(str, out var result))
		{
			return new Result<short>(result);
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
		return new Result<short>(ErrorCode.Value);
	}

	public static Result<short> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context, options);
		case TokenType.Boolean:
			return new Result<short>(Convert.ToInt16(((TBoolean)(object)token).Value));
		case TokenType.Int16:
			return new Result<short>(((TInt16)(object)token).Value);
		case TokenType.Byte:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new Result<short>(ConvertHelper.DoubleToInt16(((INumericToken)token).NumericValue));
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Result<short>(ConvertHelper.DoubleToInt16(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new Result<short>((short)0);
		default:
			return new Result<short>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<short> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TInt16(result.Value);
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
			return new TInt16(Convert.ToInt16(((TBoolean)(object)token).Value));
		case TokenType.Int16:
			return token;
		case TokenType.Byte:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new TInt16(ConvertHelper.DoubleToInt16(((INumericToken)token).NumericValue));
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new TInt16(ConvertHelper.DoubleToInt16(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return TUInt16.Zero;
		default:
			return ErrorToken.Value;
		}
	}

	internal static TInt16 FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return new TInt16(buffer.ReadInt16(position.ByteOffset));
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
		if (other == null || other.TokenType != TokenType.Int16)
		{
			return false;
		}
		return value == ((TInt16)(object)other).value;
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		return FromToken(valueToken, context, options);
	}

	int ISerializableToken.GetByteCount()
	{
		return 2;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteInt16(value, position.ByteOffset);
	}
}

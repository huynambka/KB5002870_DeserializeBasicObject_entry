using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TUInt16 : INumericToken, ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	private const byte ByteCount = 2;

	private const byte RefCount = 0;

	public static readonly ILValueToken Zero = new TUInt16(0);

	private readonly ushort value;

	public ushort Value => value;

	public TokenType TokenType => TokenType.UInt16;

	public Unit Unit => Unit.Num;

	double INumericToken.NumericValue => (int)value;

	public TUInt16(ushort value)
	{
		this.value = value;
	}

	public static Result<ushort> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (ushort.TryParse(str, out var result))
		{
			return new Result<ushort>(result);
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
		return new Result<ushort>(ErrorCode.Value);
	}

	public static Result<ushort> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context, options);
		case TokenType.Boolean:
			return new Result<ushort>(Convert.ToUInt16(((TBoolean)(object)token).Value));
		case TokenType.UInt16:
			return new Result<ushort>(((TUInt16)(object)token).Value);
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new Result<ushort>(ConvertHelper.DoubleToUInt16(((INumericToken)token).NumericValue));
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Result<ushort>(ConvertHelper.DoubleToUInt16(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new Result<ushort>((ushort)0);
		default:
			return new Result<ushort>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<ushort> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TUInt16(result.Value);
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
			return new TUInt16(Convert.ToUInt16(((TBoolean)(object)token).Value));
		case TokenType.UInt16:
			return token;
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new TUInt16(ConvertHelper.DoubleToUInt16(((INumericToken)token).NumericValue));
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new TUInt16(ConvertHelper.DoubleToUInt16(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return Zero;
		default:
			return ErrorToken.Value;
		}
	}

	internal static TUInt16 FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return new TUInt16(buffer.ReadUInt16(position.ByteOffset));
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
		if (other == null || other.TokenType != TokenType.UInt16)
		{
			return false;
		}
		return value == ((TUInt16)(object)other).value;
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
		buffer.WriteUInt16(value, position.ByteOffset);
	}
}

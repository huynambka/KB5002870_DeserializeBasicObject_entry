using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TUInt32 : INumericToken, ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	private const byte ByteCount = 4;

	private const byte RefCount = 0;

	public static readonly ILValueToken Zero = new TUInt32(0u);

	private readonly uint value;

	public uint Value => value;

	public TokenType TokenType => TokenType.UInt32;

	public Unit Unit => Unit.Num;

	double INumericToken.NumericValue => value;

	public TUInt32(uint value)
	{
		this.value = value;
	}

	public static Result<uint> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (uint.TryParse(str, out var result))
		{
			return new Result<uint>(result);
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
		return new Result<uint>(ErrorCode.Value);
	}

	public static Result<uint> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context, options);
		case TokenType.Boolean:
			return new Result<uint>(Convert.ToUInt32(((TBoolean)(object)token).Value));
		case TokenType.UInt32:
			return new Result<uint>(((TUInt32)(object)token).Value);
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new Result<uint>(ConvertHelper.DoubleToUInt32(((INumericToken)token).NumericValue));
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Result<uint>(ConvertHelper.DoubleToUInt32(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new Result<uint>(0u);
		default:
			return new Result<uint>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<uint> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TUInt32(result.Value);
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
			return new TUInt32(Convert.ToUInt32(((TBoolean)(object)token).Value));
		case TokenType.UInt32:
			return token;
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new TUInt32(ConvertHelper.DoubleToUInt32(((INumericToken)token).NumericValue));
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new TUInt32(ConvertHelper.DoubleToUInt16(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new TUInt32(0u);
		default:
			return ErrorToken.Value;
		}
	}

	internal static TUInt32 FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return new TUInt32(buffer.ReadUInt32(position.ByteOffset));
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
		if (other == null || other.TokenType != TokenType.UInt32)
		{
			return false;
		}
		return value == ((TUInt32)(object)other).value;
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		return FromToken(valueToken, context, options);
	}

	int ISerializableToken.GetByteCount()
	{
		return 4;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteUInt32(value, position.ByteOffset);
	}
}

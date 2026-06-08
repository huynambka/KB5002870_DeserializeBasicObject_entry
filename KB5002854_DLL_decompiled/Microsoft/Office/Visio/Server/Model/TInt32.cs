using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TInt32 : INumericToken, ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	internal const byte ByteCount = 4;

	internal const byte RefCount = 0;

	public static readonly ILValueToken Zero = new TInt32(0);

	private readonly int value;

	public int Value => value;

	public TokenType TokenType => TokenType.Int32;

	public Unit Unit => Unit.Num;

	double INumericToken.NumericValue => value;

	public TInt32(int value)
	{
		this.value = value;
	}

	public static Result<int> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (int.TryParse(str, out var result))
		{
			return new Result<int>(result);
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
		return new Result<int>(ErrorCode.Value);
	}

	public static Result<int> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context, options);
		case TokenType.Boolean:
			return new Result<int>(Convert.ToInt32(((TBoolean)(object)token).Value));
		case TokenType.Int32:
			return new Result<int>(((TInt32)(object)token).Value);
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new Result<int>(ConvertHelper.DoubleToInt32(((INumericToken)token).NumericValue));
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Result<int>(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new Result<int>(0);
		default:
			return new Result<int>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<int> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TInt32(result.Value);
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
			return new TInt32(Convert.ToInt32(((TBoolean)(object)token).Value));
		case TokenType.Int32:
			return token;
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new TInt32(ConvertHelper.DoubleToInt32(((INumericToken)token).NumericValue));
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new TInt32(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return Zero;
		default:
			return ErrorToken.Value;
		}
	}

	internal static TInt32 FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return new TInt32(buffer.ReadInt32(position.ByteOffset));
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
		if (other == null || other.TokenType != TokenType.Int32)
		{
			return false;
		}
		return value == ((TInt32)(object)other).value;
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
		buffer.WriteInt32(value, position.ByteOffset);
	}
}

using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TDouble : INumericToken, ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	private const byte ByteCount = 8;

	private const byte RefCount = 0;

	public static readonly ILValueToken Zero = new TDouble(0.0);

	private readonly double value;

	public double Value => value;

	public TokenType TokenType => TokenType.Double;

	public Unit Unit => Unit.Num;

	double INumericToken.NumericValue => value;

	public TDouble(double value)
	{
		this.value = value;
	}

	public static Result<double> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (double.TryParse(str, out var result))
		{
			return new Result<double>(result);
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
		return new Result<double>(ErrorCode.Value);
	}

	public static Result<double> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context, options);
		case TokenType.Boolean:
			return new Result<double>(Convert.ToDouble(((TBoolean)(object)token).Value));
		case TokenType.Double:
			return new Result<double>(((TDouble)(object)token).Value);
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new Result<double>(((INumericToken)token).NumericValue);
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Result<double>(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new Result<double>(0.0);
		default:
			return new Result<double>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<double> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TDouble(result.Value);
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
			return new TDouble(Convert.ToDouble(((TBoolean)(object)token).Value));
		case TokenType.Double:
			return token;
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new TDouble(((INumericToken)token).NumericValue);
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new TDouble(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return Zero;
		default:
			return ErrorToken.Value;
		}
	}

	internal static TDouble FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return new TDouble(buffer.ReadDouble(position.ByteOffset));
	}

	public object GetTokenValue(EntryContext context)
	{
		return value;
	}

	public string ToString(EntryContext context)
	{
		if (NumberFormatter.IsInScientificFormatRange(value))
		{
			return value.ToString("0.####e0", Helper.GetCultureInfoForDocument(context));
		}
		return value.ToString("0.####", Helper.GetCultureInfoForDocument(context));
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Double)
		{
			return false;
		}
		return Helper.IsFuzzyEqual(value, ((TDouble)(object)other).value);
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		return FromToken(valueToken, context, options);
	}

	int ISerializableToken.GetByteCount()
	{
		return 8;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteDouble(value, position.ByteOffset);
	}
}

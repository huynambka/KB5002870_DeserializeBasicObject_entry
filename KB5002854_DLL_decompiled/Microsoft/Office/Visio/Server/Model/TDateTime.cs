using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TDateTime : INumericToken, ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public const byte ByteCount = 9;

	public const byte RefCount = 0;

	public static readonly ILValueToken Zero = new TDateTime(0.0);

	private readonly DateTime value;

	private readonly bool timeOnly;

	public DateTime Value => value;

	public bool TimeOnly => timeOnly;

	public TokenType TokenType => TokenType.DateTime;

	public Unit Unit => Unit.Date;

	double INumericToken.NumericValue => ConvertHelper.DateTimeToDouble(value);

	public TDateTime(DateTime value, bool timeOnly = false)
	{
		this.value = value;
		this.timeOnly = timeOnly;
	}

	public TDateTime(double valueAsDouble, bool timeOnly = false)
	{
		value = ConvertHelper.DoubleToDateTime(valueAsDouble).Value;
		this.timeOnly = timeOnly;
	}

	public static Result<DateTime> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (DateTime.TryParse(str, out var result))
		{
			return new Result<DateTime>(result);
		}
		if (double.TryParse(str, out var result2))
		{
			return ConvertHelper.DoubleToDateTime(result2);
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
		return new Result<DateTime>(ErrorCode.Value);
	}

	public static Result<DateTime> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context);
		case TokenType.Boolean:
			return ConvertHelper.DoubleToDateTime(Convert.ToDouble(((TBoolean)(object)token).Value));
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.Currency:
			return ConvertHelper.DoubleToDateTime(((INumericToken)token).NumericValue);
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return ConvertHelper.DoubleToDateTime(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return ConvertHelper.DoubleToDateTime(0.0);
		default:
			return new Result<DateTime>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<DateTime> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TDateTime(result.Value);
		}
		return ErrorToken.Value;
	}

	public static FormulaToken FromDouble(double valueAsDouble)
	{
		Result<DateTime> result = ConvertHelper.DoubleToDateTime(valueAsDouble);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TDateTime(result.Value);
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
			return FromDouble(Convert.ToDouble(((TBoolean)(object)token).Value));
		case TokenType.DateTime:
			return token;
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.Currency:
			return FromDouble(((INumericToken)token).NumericValue);
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return FromDouble(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return Zero;
		default:
			return ErrorToken.Value;
		}
	}

	internal static TDateTime FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		double valueAsDouble = buffer.ReadDouble(position.ByteOffset);
		bool flag = buffer.ReadBoolean(checked(position.ByteOffset + 8));
		return new TDateTime(valueAsDouble, flag);
	}

	internal static double SplitDateTimePart(double dateTimeValue, out long datePart)
	{
		datePart = checked((long)Math.Floor(dateTimeValue));
		return dateTimeValue - (double)datePart;
	}

	public object GetTokenValue(EntryContext context)
	{
		return value;
	}

	public string ToString(EntryContext context)
	{
		long datePart;
		double num = SplitDateTimePart(value.ToOADate(), out datePart);
		if (timeOnly)
		{
			return value.ToString("T", Helper.GetCultureInfoForDocument(context));
		}
		if (num == 0.0)
		{
			return value.ToString("d", Helper.GetCultureInfoForDocument(context));
		}
		return value.ToString("G", Helper.GetCultureInfoForDocument(context));
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.DateTime)
		{
			return false;
		}
		return value == ((TDateTime)(object)other).value;
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		return FromToken(valueToken, context, options);
	}

	int ISerializableToken.GetByteCount()
	{
		return 9;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteDouble(ConvertHelper.DateTimeToDouble(value), position.ByteOffset);
		buffer.WriteBoolean(timeOnly, checked(position.ByteOffset + 8));
	}
}

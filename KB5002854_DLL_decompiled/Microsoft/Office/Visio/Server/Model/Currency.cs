using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct Currency : INumericToken, ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	private const byte ByteCount = 10;

	private const byte RefCount = 0;

	public static readonly ILValueToken Zero = new Currency(0.0);

	private double value;

	private VisioCurrency currencyID;

	public double Value => value;

	public TokenType TokenType => TokenType.Currency;

	public Unit Unit => Unit.Currency;

	double INumericToken.NumericValue => value;

	public VisioCurrency CurrencyID => currencyID;

	internal Currency(double value, VisioCurrency cyid)
	{
		currencyID = cyid;
		this.value = value;
	}

	internal Currency(double value)
	{
		currencyID = VisioCurrency.CYID_USEDEFAULT;
		this.value = value;
	}

	public static Result<Currency> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (CurrencyUtility.TryParse(str, out var currency))
		{
			return new Result<Currency>(currency);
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
		return new Result<Currency>(ErrorCode.Value);
	}

	public static Result<Currency> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context);
		case TokenType.Boolean:
			return new Result<Currency>(new Currency(Convert.ToDouble(((TBoolean)(object)token).Value)));
		case TokenType.Currency:
			return new Result<Currency>((Currency)(object)token);
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
			return new Result<Currency>(new Currency(Convert.ToDouble(((INumericToken)token).NumericValue)));
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Result<Currency>(new Currency(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		default:
			return new Result<Currency>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<Currency> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return result.Value;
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
			return new Currency(Convert.ToDouble(((TBoolean)(object)token).Value));
		case TokenType.Currency:
			return token;
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
			return new Currency(((INumericToken)token).NumericValue);
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Currency(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		default:
			return ErrorToken.Value;
		}
	}

	internal static Currency FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		double num = buffer.ReadDouble(position.ByteOffset);
		VisioCurrency cyid = (VisioCurrency)buffer.ReadInt16(checked(position.ByteOffset + 8));
		return new Currency(num, cyid);
	}

	public object GetTokenValue(EntryContext context)
	{
		return value;
	}

	public string ToString(EntryContext context)
	{
		return CurrencyUtility.TokenToString(this, context);
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Currency)
		{
			return false;
		}
		Currency currency = (Currency)(object)other;
		if (Helper.IsFuzzyEqual(value, currency.value))
		{
			return currencyID == currency.currencyID;
		}
		return false;
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		switch (valueToken.TokenType)
		{
		case TokenType.Themed:
			if (ConvertHelper.HasFlags(options, ConvertOptions.ThemeValue))
			{
				valueToken = ThemedValue.GetValueToken(context);
				options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
				return FromToken(valueToken, context, options);
			}
			return ThemedValue.Instance;
		case TokenType.Boolean:
			return new Currency(Convert.ToDouble(((TBoolean)(object)valueToken).Value), currencyID);
		case TokenType.Currency:
			return valueToken;
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
			return new Currency(((INumericToken)valueToken).NumericValue, currencyID);
		case TokenType.String:
			return FromString(((TString)(object)valueToken).Value, context, options);
		case TokenType.Color:
			return new Currency(((TColor)(object)valueToken).ToInt32(), currencyID);
		case TokenType.CellRef:
			return FromToken(((CellRefToken)valueToken).DerefToken(context), context);
		default:
			return ErrorToken.Value;
		}
	}

	int ISerializableToken.GetByteCount()
	{
		return 10;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteDouble(value, position.ByteOffset);
		buffer.WriteInt16((short)currencyID, checked(position.ByteOffset + 8));
	}
}

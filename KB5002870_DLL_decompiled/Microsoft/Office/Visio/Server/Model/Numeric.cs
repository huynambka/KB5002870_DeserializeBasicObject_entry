using System;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal struct Numeric : INumericToken, ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public const byte ByteCount = 10;

	public const byte RefCount = 0;

	public static readonly ILValueToken Zero = new Numeric(0.0, UnitCode.NumDFT);

	private readonly double value;

	private readonly Unit unit;

	public double Value => value;

	public TokenType TokenType => TokenType.Numeric;

	public Unit Unit => unit;

	double INumericToken.NumericValue => value;

	public Numeric(double value)
	{
		this.value = value;
		unit = new Unit(UnitCode.NumDFT);
	}

	public Numeric(double value, UnitCode unitCode)
	{
		CheckUnitCode(unitCode, "unitCode");
		this.value = value;
		unit = new Unit(unitCode);
	}

	public Numeric(double value, Unit unit)
	{
		CheckUnitCode(unit.UnitCode, "unit");
		this.value = value;
		this.unit = unit;
	}

	public static INumericToken Create(double value, UnitCode unitCode = UnitCode.Num)
	{
		switch (unitCode)
		{
		case UnitCode.None:
		case UnitCode.Num:
			return new TDouble(value);
		case UnitCode.Date:
			return new TDateTime(ConvertHelper.DoubleToDateTime(value).Value);
		case UnitCode.Cy:
			return new Currency(value);
		case UnitCode.UnitTypeFirst:
		case UnitCode.Hectare:
			return new Numeric(value, new Unit(unitCode, 2));
		default:
			return new Numeric(value, unitCode);
		}
	}

	public static INumericToken Create(double value, Unit unit)
	{
		switch (unit.UnitCode)
		{
		case UnitCode.None:
		case UnitCode.Num:
			return new TDouble(value);
		case UnitCode.Date:
			return new TDateTime(ConvertHelper.DoubleToDateTime(value).Value);
		case UnitCode.Cy:
			return new Currency(value);
		default:
			return new Numeric(value, unit);
		}
	}

	public static Result<INumericToken> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (double.TryParse(str, out var result))
		{
			return new Result<INumericToken>(new TDouble(result));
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
		return new Result<INumericToken>(ErrorCode.Value);
	}

	public static Result<INumericToken> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context);
		case TokenType.Boolean:
			return new Result<INumericToken>(new TByte(Convert.ToByte(((TBoolean)(object)token).Value)));
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new Result<INumericToken>((INumericToken)token);
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Result<INumericToken>(new Numeric(((TColor)(object)token).ToInt32()));
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new Result<INumericToken>(new Numeric(0.0));
		default:
			return new Result<INumericToken>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<INumericToken> result = ValueFromString(str, context, options);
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
			return new TByte(Convert.ToByte(((TBoolean)(object)token).Value));
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return token;
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new TInt32(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return TInt32.Zero;
		default:
			return ErrorToken.Value;
		}
	}

	internal static INumericToken FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		double num = buffer.ReadDouble(position.ByteOffset);
		Unit unit = Unit.FromBuffer(buffer, checked(position.ByteOffset + 8));
		return Create(num, unit);
	}

	public object GetTokenValue(EntryContext context)
	{
		return value;
	}

	public string ToString(EntryContext context)
	{
		if (this.unit.UnitCode == UnitCode.Percent)
		{
			double num = UnitUtility.ConvertFromInternalUnits(value, this.unit);
			return string.Format(CultureInfo.InvariantCulture, "{0} %", new object[1] { num });
		}
		Unit unit = UnitUtility.ConvertDefaultUnit(this.unit, context.VObject);
		string unitString = UnitUtility.GetUnitString(unit, UnitLabel.ShortLowercase, VisioCurrency.CYID_SYS, context);
		if (!string.IsNullOrEmpty(unitString))
		{
			double num2 = UnitUtility.ConvertFromInternalUnits(value, unit);
			if (NumberFormatter.IsInScientificFormatRange(num2))
			{
				return string.Format(Helper.GetCultureInfoForDocument(context), "{0} {1}", new object[2]
				{
					num2.ToString("0.####e0", CultureInfo.InvariantCulture),
					unitString
				});
			}
			return string.Format(Helper.GetCultureInfoForDocument(context), "{0} {1}", new object[2]
			{
				num2.ToString("0.####", CultureInfo.InvariantCulture),
				unitString
			});
		}
		if (NumberFormatter.IsInScientificFormatRange(value))
		{
			return value.ToString("0.####e0", Helper.GetCultureInfoForDocument(context));
		}
		return value.ToString("0.####", Helper.GetCultureInfoForDocument(context));
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (!(other is INumericToken numericToken))
		{
			return false;
		}
		return Helper.IsFuzzyEqual(value, numericToken.NumericValue);
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		FormulaToken formulaToken = FromToken(valueToken, context, options);
		if (!formulaToken.IsError())
		{
			if (formulaToken.IsCurrency())
			{
				return new Numeric(((Currency)(object)formulaToken).Value);
			}
			Unit dstUnit = formulaToken.Unit;
			double num = UnitUtility.ConvertUnitValue(valueToken, dstUnit, context);
			if (dstUnit.UnitCode == UnitCode.Num)
			{
				dstUnit = Unit;
			}
			return Create(num, dstUnit);
		}
		return formulaToken;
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
		unit.ToBuffer(buffer, checked(position.ByteOffset + 8));
	}

	private static void CheckUnitCode(UnitCode unitCode, string paramName)
	{
		switch (unitCode)
		{
		case UnitCode.None:
		case UnitCode.Num:
		case UnitCode.Date:
		case UnitCode.Cy:
		case UnitCode.NoCast:
		case UnitCode.Inval:
			throw new ArgumentException(null, paramName);
		}
	}
}

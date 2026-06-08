using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal class ShapeSheetFunctions
{
	internal FormulaToken NoOp(EntryContext context, params FormulaToken[] args)
	{
		return new Token(TokenType.NOP);
	}

	internal FormulaToken PassThrough(EntryContext context, params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return ErrorToken.NA;
		}
		return args[0];
	}

	internal FormulaToken CY(EntryContext context, params FormulaToken[] args)
	{
		VisioCurrency visioCurrency = VisioCurrency.CYID_INVALID;
		if (args.Length == 1)
		{
			visioCurrency = VisioCurrency.CYID_USEDEFAULT;
		}
		else if (args.Length >= 2)
		{
			visioCurrency = ((args[1].TokenType != TokenType.String) ? CurrencyUtility.NumberToCurrencyID(TInt16.ValueFromToken(args[1], context).Value) : CurrencyUtility.ISOStringToCurrencyID(((TString)(object)args[1]).Value));
		}
		if (visioCurrency == VisioCurrency.CYID_INVALID)
		{
			return ErrorToken.Value;
		}
		return new Currency(TDouble.ValueFromToken(args[0], context).Value, visioCurrency);
	}

	internal FormulaToken Add(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		FormulaToken formulaToken2 = Numeric.FromToken(args[1], context);
		if (!formulaToken.IsError() && !formulaToken2.IsError())
		{
			double value = ((INumericToken)formulaToken).NumericValue + ((INumericToken)formulaToken2).NumericValue;
			if (formulaToken.IsCurrency() || formulaToken2.IsCurrency())
			{
				if (SSFUtil.TryGetCurrencyIdForOperators(formulaToken, formulaToken2, out var currencyID))
				{
					return new Currency(value, currencyID);
				}
				return ErrorToken.Value;
			}
			ValueToken multiDim = Numeric.Create(value, SSFUtil.GetSumUnitResult(formulaToken, formulaToken2, isSubFunc: false));
			return SSFUtil.SetMultiDim(multiDim);
		}
		return ErrorToken.Value;
	}

	internal FormulaToken Sub(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		FormulaToken formulaToken2 = Numeric.FromToken(args[1], context);
		if (!formulaToken.IsError() && !formulaToken2.IsError())
		{
			double value = ((INumericToken)formulaToken).NumericValue - ((INumericToken)formulaToken2).NumericValue;
			if (formulaToken.IsCurrency() || formulaToken2.IsCurrency())
			{
				if (SSFUtil.TryGetCurrencyIdForOperators(formulaToken, formulaToken2, out var currencyID))
				{
					return new Currency(value, currencyID);
				}
				return ErrorToken.Value;
			}
			ValueToken multiDim = Numeric.Create(value, SSFUtil.GetSumUnitResult(formulaToken, formulaToken2, isSubFunc: true));
			return SSFUtil.SetMultiDim(multiDim);
		}
		return ErrorToken.Value;
	}

	internal FormulaToken Mul(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		FormulaToken formulaToken2 = Numeric.FromToken(args[1], context);
		if (!formulaToken.IsError() && !formulaToken2.IsError())
		{
			double value = ((INumericToken)formulaToken).NumericValue * ((INumericToken)formulaToken2).NumericValue;
			if (formulaToken.IsCurrency() || formulaToken2.IsCurrency())
			{
				if (SSFUtil.TryGetCurrencyIdForOperators(formulaToken, formulaToken2, out var currencyID))
				{
					return new Currency(value, currencyID);
				}
				return ErrorToken.Value;
			}
			if (!SSFUtil.TryGetMulUnitResult(formulaToken, formulaToken2, isDiv: false, isAdjustDivUnits: false, out var newUnit))
			{
				return ErrorToken.Dim;
			}
			ValueToken valueToken = Numeric.Create(value, newUnit);
			SSFUtil.SetMultiDim(valueToken);
			return valueToken;
		}
		return ErrorToken.Value;
	}

	internal FormulaToken Div(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		FormulaToken formulaToken2 = args[1];
		ValueToken valueToken = ((args.Length <= 2) ? TBoolean.False : (args[2] as ValueToken));
		if (formulaToken == null || formulaToken2 == null)
		{
			return null;
		}
		formulaToken = Numeric.FromToken(formulaToken, context);
		formulaToken2 = Numeric.FromToken(formulaToken2, context);
		if (!formulaToken.IsError() && !formulaToken2.IsError())
		{
			double numericValue = ((INumericToken)formulaToken).NumericValue;
			double numericValue2 = ((INumericToken)formulaToken2).NumericValue;
			if (numericValue2 == 0.0)
			{
				return ErrorToken.Div0;
			}
			if (formulaToken.IsCurrency() || formulaToken2.IsCurrency())
			{
				if (SSFUtil.TryGetCurrencyIdForOperators(formulaToken, formulaToken2, out var currencyID))
				{
					return new Currency(numericValue / numericValue2, currencyID);
				}
				return ErrorToken.Value;
			}
			if (!SSFUtil.TryGetMulUnitResult(formulaToken, formulaToken2, isDiv: true, (bool)valueToken.GetTokenValue(context), out var newUnit))
			{
				return ErrorToken.Dim;
			}
			double num = 0.0;
			num = ((formulaToken.IsUnitType() || !formulaToken2.IsUnitType() || !(bool)valueToken.GetTokenValue(context)) ? (numericValue / numericValue2) : UnitUtility.ConvertToInternalUnits(numericValue / numericValue2, formulaToken2.Unit));
			ValueToken valueToken2 = Numeric.Create(num, newUnit);
			SSFUtil.SetMultiDim(valueToken2);
			return valueToken2;
		}
		return ErrorToken.Value;
	}

	internal FormulaToken UPlus(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		return Numeric.Create(((INumericToken)formulaToken).NumericValue, SSFUtil.GetUnaryUnitResult(formulaToken, context));
	}

	internal FormulaToken UMinus(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		return Numeric.Create(0.0 - ((INumericToken)formulaToken).NumericValue, SSFUtil.GetUnaryUnitResult(formulaToken, context));
	}

	internal FormulaToken Percent(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		return Numeric.Create(((INumericToken)formulaToken).NumericValue / 100.0, new Unit(UnitCode.Percent));
	}

	internal FormulaToken Pow(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		FormulaToken formulaToken2 = Numeric.FromToken(args[1], context);
		if (!formulaToken.IsError() && !formulaToken2.IsError())
		{
			double numericValue = ((INumericToken)formulaToken).NumericValue;
			double numericValue2 = ((INumericToken)formulaToken2).NumericValue;
			if (numericValue == 0.0 && numericValue2 < 0.0)
			{
				return ErrorToken.Div0;
			}
			if ((numericValue == 0.0 && numericValue2 == 0.0) || (numericValue < 0.0 && Math.Truncate(numericValue2) != numericValue2))
			{
				return ErrorToken.Num;
			}
			double value = Math.Pow(numericValue, numericValue2);
			Result<sbyte> result = ConvertHelper.DoubleToSByte((double)formulaToken.Unit.Dimension * numericValue2);
			if (result.ErrorCode != ErrorCode.NoError)
			{
				return ErrorToken.Dim;
			}
			sbyte b = result.Value;
			if (args[0].Unit.UnitCode == UnitCode.Percent)
			{
				b = 1;
			}
			ValueToken valueToken = (ValueToken)((b != 0) ? Numeric.Create(value, new Unit(formulaToken.Unit.UnitCode, b)) : ((object)new TDouble(value)));
			SSFUtil.SetMultiDim(valueToken);
			return valueToken;
		}
		return ErrorToken.Value;
	}

	internal FormulaToken Concat(EntryContext context, params FormulaToken[] args)
	{
		return new TString(TString.ValueFromToken(args[0], context) + TString.ValueFromToken(args[1], context));
	}

	internal FormulaToken EQfuzzy(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		return TBoolean.FromBoolean(SSFUtil.IsFuzzyEqual(result.Value, result2.Value));
	}

	internal FormulaToken EQexact(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		return TBoolean.FromBoolean(result.Value == result2.Value);
	}

	internal FormulaToken NEfuzzy(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		return TBoolean.FromBoolean(!SSFUtil.IsFuzzyEqual(result.Value, result2.Value));
	}

	internal FormulaToken NEexact(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		return TBoolean.FromBoolean(result.Value != result2.Value);
	}

	internal FormulaToken LEfuzzy(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		double value = result.Value;
		double value2 = result2.Value;
		bool value3 = value < value2 || SSFUtil.IsFuzzyEqual(value, value2);
		return TBoolean.FromBoolean(value3);
	}

	internal FormulaToken LEexact(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		double value = result.Value;
		double value2 = result2.Value;
		bool value3 = value <= value2;
		return TBoolean.FromBoolean(value3);
	}

	internal FormulaToken GEfuzzy(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		double value = result.Value;
		double value2 = result2.Value;
		bool value3 = value > value2 || SSFUtil.IsFuzzyEqual(value, value2);
		return TBoolean.FromBoolean(value3);
	}

	internal FormulaToken GEexact(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		double value = result.Value;
		double value2 = result2.Value;
		bool value3 = value >= value2;
		return TBoolean.FromBoolean(value3);
	}

	internal FormulaToken LTfuzzy(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		double value = result.Value;
		double value2 = result2.Value;
		bool value3 = value < value2 && !SSFUtil.IsFuzzyEqual(value, value2);
		return TBoolean.FromBoolean(value3);
	}

	internal FormulaToken LTexact(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		double value = result.Value;
		double value2 = result2.Value;
		bool value3 = value < value2;
		return TBoolean.FromBoolean(value3);
	}

	internal FormulaToken GTfuzzy(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		double value = result.Value;
		double value2 = result2.Value;
		bool value3 = value > value2 && !SSFUtil.IsFuzzyEqual(value, value2);
		return TBoolean.FromBoolean(value3);
	}

	internal FormulaToken GTexact(EntryContext context, params FormulaToken[] args)
	{
		Result<double> result = TDouble.ValueFromToken(args[0], context);
		Result<double> result2 = TDouble.ValueFromToken(args[1], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return TBoolean.False;
		}
		double value = result.Value;
		double value2 = result2.Value;
		bool value3 = value > value2;
		return TBoolean.FromBoolean(value3);
	}

	internal FormulaToken Sum(EntryContext context, params FormulaToken[] args)
	{
		double num = 0.0;
		FormulaToken formulaToken = null;
		for (int i = 0; i < args.Length; i = checked(i + 1))
		{
			if (args[i] == null)
			{
				return null;
			}
			FormulaToken formulaToken2 = Numeric.FromToken(args[i], context);
			if (formulaToken2.IsError())
			{
				return ErrorToken.Value;
			}
			num += ((INumericToken)formulaToken2).NumericValue;
			if (formulaToken == null && formulaToken2.IsUnitType())
			{
				formulaToken = formulaToken2;
			}
		}
		return Numeric.Create(num, SSFUtil.GetUnaryUnitResult(formulaToken, context));
	}

	internal FormulaToken Max(EntryContext context, params FormulaToken[] args)
	{
		bool flag = true;
		double num = 0.0;
		FormulaToken tok = new TDouble(num);
		for (int i = 0; i < args.Length; i = checked(i + 1))
		{
			if (args[i] == null)
			{
				return null;
			}
			FormulaToken formulaToken = Numeric.FromToken(args[i], context);
			if (!formulaToken.IsError())
			{
				double numericValue = ((INumericToken)formulaToken).NumericValue;
				if (flag || numericValue > num)
				{
					num = numericValue;
					tok = formulaToken;
					flag = false;
				}
			}
		}
		ValueToken valueToken = Numeric.Create(num, SSFUtil.GetUnaryUnitResult(tok, context));
		SSFUtil.SetMultiDim(valueToken);
		return valueToken;
	}

	internal FormulaToken Min(EntryContext context, params FormulaToken[] args)
	{
		bool flag = true;
		double num = 0.0;
		FormulaToken tok = new TDouble(num);
		for (int i = 0; i < args.Length; i = checked(i + 1))
		{
			if (args[i] == null)
			{
				return null;
			}
			FormulaToken formulaToken = Numeric.FromToken(args[i], context);
			if (!formulaToken.IsError())
			{
				double numericValue = ((INumericToken)formulaToken).NumericValue;
				if (flag || numericValue < num)
				{
					num = numericValue;
					tok = formulaToken;
					flag = false;
				}
			}
		}
		ValueToken valueToken = Numeric.Create(num, SSFUtil.GetUnaryUnitResult(tok, context));
		SSFUtil.SetMultiDim(valueToken);
		return valueToken;
	}

	internal FormulaToken Abs(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double value = Math.Abs(((INumericToken)formulaToken).NumericValue);
		return Numeric.Create(value, formulaToken.Unit);
	}

	internal FormulaToken Sqrt(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (!formulaToken.IsError())
		{
			double numericValue = ((INumericToken)formulaToken).NumericValue;
			if (numericValue < 0.0)
			{
				return ErrorToken.Num;
			}
			ValueToken valueToken;
			if (!formulaToken.IsUnitType())
			{
				valueToken = new TDouble(Math.Sqrt(numericValue));
			}
			else
			{
				if (formulaToken.Unit.Dimension % 2 != 0)
				{
					return ErrorToken.Dim;
				}
				Result<sbyte> result = ConvertHelper.DoubleToSByte(formulaToken.Unit.Dimension / 2);
				if (result.ErrorCode != ErrorCode.NoError)
				{
					return ErrorToken.Dim;
				}
				sbyte value = result.Value;
				valueToken = Numeric.Create(Math.Sqrt(numericValue), new Unit(formulaToken.Unit.UnitCode, value));
			}
			SSFUtil.SetMultiDim(valueToken);
			return valueToken;
		}
		return ErrorToken.Value;
	}

	internal FormulaToken Ln(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		if (numericValue <= 0.0)
		{
			return ErrorToken.Num;
		}
		double value = Math.Log(numericValue);
		return Numeric.Create(value, formulaToken.Unit);
	}

	internal FormulaToken Log10(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		if (numericValue <= 0.0)
		{
			return ErrorToken.Num;
		}
		double value = Math.Log10(numericValue);
		return Numeric.Create(value, formulaToken.Unit);
	}

	internal FormulaToken Rand(EntryContext context, params FormulaToken[] args)
	{
		Random random = new Random();
		double value = random.NextDouble();
		return new TDouble(value);
	}

	internal FormulaToken Int(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		numericValue = UnitUtility.ConvertFromInternalUnits(numericValue, formulaToken.Unit);
		if (!SSFUtil.IsFuzzyEqual(numericValue, Math.Ceiling(numericValue)))
		{
			numericValue = Math.Floor(numericValue);
		}
		numericValue = UnitUtility.ConvertToInternalUnits(numericValue, formulaToken.Unit);
		return Numeric.Create(numericValue, formulaToken.Unit);
	}

	internal FormulaToken Round(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		numericValue = UnitUtility.ConvertFromInternalUnits(numericValue, formulaToken.Unit);
		FormulaToken token = Numeric.FromToken(args[1], context);
		if (token.IsError())
		{
			return ErrorToken.Value;
		}
		int value = TInt16.ValueFromToken(token, context).Value;
		bool flag = numericValue < 0.0;
		if (value > 15 || value < -308)
		{
			numericValue = UnitUtility.ConvertToInternalUnits(numericValue, formulaToken.Unit);
			return Numeric.Create(numericValue, args[0].Unit);
		}
		double num = Math.Pow(10.0, value);
		if (SSFUtil.IsFuzzyEqual(num, 0.0))
		{
			return args[0];
		}
		if (flag)
		{
			numericValue = 0.0 - numericValue;
		}
		numericValue *= num;
		numericValue += 0.5;
		numericValue = Math.Truncate(numericValue);
		numericValue /= num;
		if (flag)
		{
			numericValue = 0.0 - numericValue;
		}
		double value2 = numericValue;
		value2 = UnitUtility.ConvertToInternalUnits(value2, formulaToken.Unit);
		return Numeric.Create(value2, formulaToken.Unit);
	}

	internal FormulaToken Trunc(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		numericValue = UnitUtility.ConvertFromInternalUnits(numericValue, formulaToken.Unit);
		FormulaToken token = Numeric.FromToken(args[1], context);
		if (token.IsError())
		{
			return ErrorToken.Value;
		}
		int value = TInt16.ValueFromToken(token, context).Value;
		double num = 0.0;
		bool flag = numericValue < 0.0;
		if (value > 15 || value < -308)
		{
			numericValue = UnitUtility.ConvertToInternalUnits(numericValue, formulaToken.Unit);
			return Numeric.Create(numericValue, formulaToken.Unit);
		}
		if (flag)
		{
			numericValue = 0.0 - numericValue;
		}
		double num2 = Math.Pow(10.0, value);
		if (SSFUtil.IsFuzzyEqual(num2, 0.0))
		{
			return formulaToken;
		}
		if (value == 0)
		{
			num = Math.Truncate(numericValue);
		}
		else if (value > 0)
		{
			double num3 = Math.Pow(10.0, value);
			numericValue *= num3;
			numericValue = Math.Truncate(numericValue);
			numericValue /= num3;
			num = numericValue;
		}
		else if (value < 0)
		{
			double num4 = Math.Pow(10.0, checked(-value));
			numericValue /= num4;
			numericValue = Math.Truncate(numericValue);
			numericValue *= num4;
			num = numericValue;
		}
		if (flag)
		{
			num = 0.0 - num;
		}
		num = UnitUtility.ConvertToInternalUnits(num, formulaToken.Unit);
		return Numeric.Create(num, formulaToken.Unit);
	}

	internal FormulaToken Magnitude(EntryContext context, params FormulaToken[] args)
	{
		if (args[1].Unit.Dimension > 1 || args[3].Unit.Dimension > 1)
		{
			return ErrorToken.Dim;
		}
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		FormulaToken formulaToken2 = Numeric.FromToken(args[1], context);
		if (formulaToken2.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue2 = ((INumericToken)formulaToken2).NumericValue;
		FormulaToken formulaToken3 = Numeric.FromToken(args[2], context);
		if (formulaToken3.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue3 = ((INumericToken)formulaToken3).NumericValue;
		FormulaToken formulaToken4 = Numeric.FromToken(args[3], context);
		if (formulaToken4.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue4 = ((INumericToken)formulaToken4).NumericValue;
		double value = Math.Sqrt(numericValue * numericValue2 * numericValue * numericValue2 + numericValue3 * numericValue4 * numericValue3 * numericValue4);
		return new TDouble(value);
	}

	internal FormulaToken Intup(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		numericValue = UnitUtility.ConvertFromInternalUnits(numericValue, formulaToken.Unit);
		numericValue = (SSFUtil.IsFuzzyEqual(numericValue, Math.Floor(numericValue)) ? Math.Floor(numericValue) : Math.Ceiling(numericValue));
		numericValue = UnitUtility.ConvertToInternalUnits(numericValue, formulaToken.Unit);
		return Numeric.Create(numericValue, formulaToken.Unit);
	}

	internal FormulaToken Floor(EntryContext context, params FormulaToken[] args)
	{
		return SSFUtil.CeilingFloor(context, isCeiling: false, args);
	}

	internal FormulaToken Ceiling(EntryContext context, params FormulaToken[] args)
	{
		return SSFUtil.CeilingFloor(context, isCeiling: true, args);
	}

	internal FormulaToken Modulus(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		FormulaToken formulaToken2 = Numeric.FromToken(args[1], context);
		if (formulaToken2.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue2 = ((INumericToken)formulaToken2).NumericValue;
		FormulaToken formulaToken3 = Div(context, args);
		if (formulaToken3.IsError())
		{
			return formulaToken3;
		}
		double value = numericValue - Math.Floor(TDouble.ValueFromToken(formulaToken3, context).Value) * numericValue2;
		return Numeric.Create(value, formulaToken.Unit);
	}

	internal FormulaToken IntersectX(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken[] array = new FormulaToken[6]
		{
			Numeric.FromToken(args[0], context),
			null,
			null,
			null,
			null,
			null
		};
		if (array[0].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)array[0]).NumericValue;
		array[1] = Numeric.FromToken(args[1], context);
		if (array[1].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue2 = ((INumericToken)array[1]).NumericValue;
		array[2] = Numeric.FromToken(args[2], context);
		if (array[2].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue3 = ((INumericToken)array[2]).NumericValue;
		array[3] = Numeric.FromToken(args[3], context);
		if (array[3].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue4 = ((INumericToken)array[3]).NumericValue;
		array[4] = Numeric.FromToken(args[4], context);
		if (array[4].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue5 = ((INumericToken)array[4]).NumericValue;
		array[5] = Numeric.FromToken(args[5], context);
		if (array[5].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue6 = ((INumericToken)array[5]).NumericValue;
		double num = Math.Cos(numericValue3);
		double num2 = Math.Sin(numericValue3);
		double num3 = Math.Cos(numericValue6);
		double num4 = Math.Sin(numericValue6);
		double num5 = num * num4 - num2 * num3;
		if (SSFUtil.IsFuzzyEqual(num5, 0.0))
		{
			return ErrorToken.Div0;
		}
		double num6 = (num3 * (numericValue2 - numericValue5) - num4 * (numericValue - numericValue4)) / num5;
		Unit unit = Unit.None;
		for (int i = 0; i < 5; i = checked(i + 1))
		{
			if (i != 2 && array[i].IsUnitType())
			{
				unit = array[i].Unit;
				break;
			}
		}
		return Numeric.Create(numericValue + num6 * num, unit);
	}

	internal FormulaToken IntersectY(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken[] array = new FormulaToken[6]
		{
			Numeric.FromToken(args[0], context),
			null,
			null,
			null,
			null,
			null
		};
		if (array[0].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)array[0]).NumericValue;
		array[1] = Numeric.FromToken(args[1], context);
		if (array[1].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue2 = ((INumericToken)array[1]).NumericValue;
		array[2] = Numeric.FromToken(args[2], context);
		if (array[2].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue3 = ((INumericToken)array[2]).NumericValue;
		array[3] = Numeric.FromToken(args[3], context);
		if (array[3].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue4 = ((INumericToken)array[3]).NumericValue;
		array[4] = Numeric.FromToken(args[4], context);
		if (array[4].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue5 = ((INumericToken)array[4]).NumericValue;
		array[5] = Numeric.FromToken(args[5], context);
		if (array[5].IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue6 = ((INumericToken)array[5]).NumericValue;
		double num = Math.Cos(numericValue3);
		double num2 = Math.Sin(numericValue3);
		double num3 = Math.Cos(numericValue6);
		double num4 = Math.Sin(numericValue6);
		double num5 = num * num4 - num2 * num3;
		if (SSFUtil.IsFuzzyEqual(num5, 0.0))
		{
			return ErrorToken.Div0;
		}
		double num6 = (num3 * (numericValue2 - numericValue5) - num4 * (numericValue - numericValue4)) / num5;
		Unit unit = Unit.None;
		for (int i = 0; i < 5; i = checked(i + 1))
		{
			if (i != 2 && array[i].IsUnitType())
			{
				unit = array[i].Unit;
				break;
			}
		}
		return Numeric.Create(numericValue2 + num6 * num2, unit);
	}

	internal FormulaToken Bound(EntryContext context, params FormulaToken[] args)
	{
		if (checked(args.Length - 2) % 3 != 0)
		{
			return ErrorToken.Value;
		}
		Unit unit = Unit.None;
		bool flag = false;
		if (args[0].TokenType == TokenType.Point)
		{
			return ErrorToken.Value;
		}
		double num;
		if (!args[0].IsNumber())
		{
			num = ((!args[0].IsMissArg()) ? TDouble.ValueFromToken(args[0], context).Value : 0.0);
		}
		else
		{
			num = TDouble.ValueFromToken(args[0], context).Value;
			unit = args[0].Unit;
			flag = args[0].IsAngle();
			if (flag)
			{
				num = SSFUtil.NormalizeAngle360(num);
			}
		}
		BoundTypes value = (BoundTypes)TInt16.ValueFromToken(args[1], context).Value;
		switch (value)
		{
		case BoundTypes.Disabled:
			return Numeric.Create(num, unit);
		default:
			return ErrorToken.Value;
		case BoundTypes.Inclusive:
		case BoundTypes.Exclusive:
		{
			BoundRange[] array = new BoundRange[checked(args.Length - 2) / 3];
			int num2 = 0;
			checked
			{
				for (int i = 2; i < args.Length; i += 3)
				{
					if (!TBoolean.ValueFromToken(args[i], context).Value)
					{
						double num3 = TDouble.ValueFromToken(args[i + 1], context).Value;
						double num4 = TDouble.ValueFromToken(args[i + 2], context).Value;
						if (flag)
						{
							num3 = SSFUtil.NormalizeAngle360(num3);
							num4 = SSFUtil.NormalizeAngle360(num4);
						}
						if (num4 < num3)
						{
							double num5 = num4;
							num4 = num3;
							num3 = num5;
						}
						array[num2].NumMin = num3;
						array[num2].NumMax = num4;
						num2++;
					}
				}
				double value2 = SSFUtil.BoundHelper(num, value, array, num2, flag);
				return Numeric.Create(value2, unit);
			}
		}
		}
	}

	internal FormulaToken Ang360(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		double value = SSFUtil.NormalizeAngle360(numericValue);
		UnitCode unitCode = (formulaToken.IsAngle() ? formulaToken.Unit.UnitCode : UnitCode.AngDFT);
		return Numeric.Create(value, new Unit(unitCode));
	}

	internal FormulaToken Cos(EntryContext context, params FormulaToken[] args)
	{
		double value = Math.Cos(TDouble.ValueFromToken(args[0], context).Value);
		return new TDouble(value);
	}

	internal FormulaToken CosH(EntryContext context, params FormulaToken[] args)
	{
		double value = Math.Cosh(TDouble.ValueFromToken(args[0], context).Value);
		return new TDouble(value);
	}

	internal FormulaToken Sin(EntryContext context, params FormulaToken[] args)
	{
		double value = Math.Sin(TDouble.ValueFromToken(args[0], context).Value);
		return new TDouble(value);
	}

	internal FormulaToken SinH(EntryContext context, params FormulaToken[] args)
	{
		double value = Math.Sinh(TDouble.ValueFromToken(args[0], context).Value);
		return new TDouble(value);
	}

	internal FormulaToken ATan(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		return new Numeric(Math.Atan(numericValue), new Unit(UnitCode.AngDFT));
	}

	internal FormulaToken Atan2(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		FormulaToken formulaToken2 = Numeric.FromToken(args[1], context);
		if (formulaToken2.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue2 = ((INumericToken)formulaToken2).NumericValue;
		double value = ((numericValue2 != 0.0 || numericValue != 0.0) ? Math.Atan2(numericValue, numericValue2) : 0.0);
		return new Numeric(value, new Unit(UnitCode.AngDFT));
	}

	internal FormulaToken Tan(EntryContext context, params FormulaToken[] args)
	{
		double value = Math.Tan(TDouble.ValueFromToken(args[0], context).Value);
		return new TDouble(value);
	}

	internal FormulaToken TanH(EntryContext context, params FormulaToken[] args)
	{
		double value = Math.Tanh(TDouble.ValueFromToken(args[0], context).Value);
		return new TDouble(value);
	}

	internal FormulaToken ACos(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double num = ((INumericToken)formulaToken).NumericValue;
		if (num < -1.0 && SSFUtil.IsFuzzyEqual(num, -1.0))
		{
			num = -1.0;
		}
		else if (num > 1.0 && SSFUtil.IsFuzzyEqual(num, 1.0))
		{
			num = 1.0;
		}
		if (num < -1.0 || num > 1.0)
		{
			return ErrorToken.Num;
		}
		return new Numeric(Math.Acos(num), new Unit(UnitCode.AngDFT));
	}

	internal FormulaToken ASin(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double num = ((INumericToken)formulaToken).NumericValue;
		if (num < -1.0 && SSFUtil.IsFuzzyEqual(num, -1.0))
		{
			num = -1.0;
		}
		else if (num > 1.0 && SSFUtil.IsFuzzyEqual(num, 1.0))
		{
			num = 1.0;
		}
		if (num < -1.0 || num > 1.0)
		{
			return ErrorToken.Num;
		}
		return new Numeric(Math.Asin(num), new Unit(UnitCode.AngDFT));
	}

	internal FormulaToken Sign(EntryContext context, params FormulaToken[] args)
	{
		if (args.Length < 1 || args.Length > 2)
		{
			return null;
		}
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		double num;
		if (args.Length == 2)
		{
			FormulaToken formulaToken2 = Numeric.FromToken(args[1], context);
			if (formulaToken2.IsError())
			{
				return ErrorToken.Value;
			}
			num = Math.Abs(((INumericToken)formulaToken2).NumericValue);
		}
		else
		{
			num = 1E-09;
		}
		double value = ((Math.Abs(numericValue) <= num) ? 0.0 : ((!(numericValue > num)) ? (-1.0) : 1.0));
		return new TDouble(value);
	}

	internal FormulaToken Pi(EntryContext context, params FormulaToken[] args)
	{
		return new TDouble(Math.PI);
	}

	internal FormulaToken Rad(EntryContext context, params FormulaToken[] args)
	{
		if (args[0].IsAngle())
		{
			return new Numeric(((INumericToken)args[0]).NumericValue, new Unit(UnitCode.AngRad));
		}
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		return new Numeric(numericValue * (Math.PI / 180.0), new Unit(UnitCode.AngRad));
	}

	internal FormulaToken Deg(EntryContext context, params FormulaToken[] args)
	{
		if (args[0].IsAngle())
		{
			return new Numeric(((INumericToken)args[0]).NumericValue, new Unit(UnitCode.AngDD));
		}
		FormulaToken formulaToken = Numeric.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		double numericValue = ((INumericToken)formulaToken).NumericValue;
		return new Numeric(numericValue, new Unit(UnitCode.AngDD));
	}

	internal FormulaToken And(EntryContext context, params FormulaToken[] args)
	{
		for (int i = 0; i < args.Length; i = checked(i + 1))
		{
			if (!TBoolean.ValueFromToken(args[i], context).Value)
			{
				return TBoolean.False;
			}
		}
		return TBoolean.True;
	}

	internal FormulaToken Or(EntryContext context, params FormulaToken[] args)
	{
		for (int i = 0; i < args.Length; i = checked(i + 1))
		{
			if (TBoolean.ValueFromToken(args[i], context).Value)
			{
				return TBoolean.True;
			}
		}
		return TBoolean.False;
	}

	internal FormulaToken Not(EntryContext context, params FormulaToken[] args)
	{
		return TBoolean.FromBoolean(!TBoolean.ValueFromToken(args[0], context).Value);
	}

	internal FormulaToken BitAnd(EntryContext context, params FormulaToken[] args)
	{
		uint value = TUInt32.ValueFromToken(args[0], context).Value;
		uint value2 = TUInt32.ValueFromToken(args[1], context).Value;
		return new TUInt32(value & value2);
	}

	internal FormulaToken BitOr(EntryContext context, params FormulaToken[] args)
	{
		uint value = TUInt32.ValueFromToken(args[0], context).Value;
		uint value2 = TUInt32.ValueFromToken(args[1], context).Value;
		return new TUInt32(value | value2);
	}

	internal FormulaToken BitXor(EntryContext context, params FormulaToken[] args)
	{
		uint value = TUInt32.ValueFromToken(args[0], context).Value;
		uint value2 = TUInt32.ValueFromToken(args[1], context).Value;
		return new TUInt32(value ^ value2);
	}

	internal FormulaToken BitNot(EntryContext context, params FormulaToken[] args)
	{
		uint value = TUInt32.ValueFromToken(args[0], context).Value;
		return new TUInt32(~value);
	}

	internal FormulaToken Date(EntryContext context, params FormulaToken[] args)
	{
		Result<short> result = TInt16.ValueFromToken(args[0], context);
		Result<short> result2 = TInt16.ValueFromToken(args[1], context);
		Result<short> result3 = TInt16.ValueFromToken(args[2], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError || result3.ErrorCode != ErrorCode.NoError)
		{
			return ErrorToken.Value;
		}
		int num = result.Value & 0xFFFF;
		int num2 = result2.Value;
		int num3 = result3.Value;
		int num4 = 0;
		checked
		{
			if (num < 30)
			{
				num += 2000;
			}
			else if (num < 100)
			{
				num += 1900;
			}
			if (num2 < 1)
			{
				num += unchecked(checked(num2 - 12) / 12);
				num2 = 12 + unchecked(num2 % 12);
			}
			else if (num2 > 12)
			{
				num += unchecked(checked(num2 - 1) / 12);
				num2 = 1 + unchecked(checked(num2 - 1) % 12);
			}
			if (num3 < 1 || num3 > DateTime.DaysInMonth(num, num2))
			{
				num4 = num3 - 1;
				num3 = 1;
			}
			if (num < 1899 || (num == 1900 && num2 < 12) || num2 < 1 || num2 > 12 || num3 < 1 || num3 > 31)
			{
				return ErrorToken.Num;
			}
			return TDateTime.FromDouble(new DateTime(num, num2, num3).ToOADate() + (double)num4);
		}
	}

	internal FormulaToken Time(EntryContext context, params FormulaToken[] args)
	{
		Result<short> result = TInt16.ValueFromToken(args[0], context);
		Result<short> result2 = TInt16.ValueFromToken(args[1], context);
		Result<short> result3 = TInt16.ValueFromToken(args[2], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError || result3.ErrorCode != ErrorCode.NoError)
		{
			return ErrorToken.Value;
		}
		int num = result.Value & 0xFFFF;
		int num2 = result2.Value & 0xFFFF;
		int num3 = result3.Value & 0xFFFF;
		num3 = checked(num3 + (num2 * 60 + num * 3600));
		num3 %= 86400;
		return TDateTime.FromDouble((double)num3 / 86400.0);
	}

	internal FormulaToken Now(EntryContext context, params FormulaToken[] args)
	{
		double valueAsDouble = DateTime.Now.ToOADate();
		return TDateTime.FromDouble(valueAsDouble);
	}

	internal FormulaToken DateTimeValue(EntryContext context, params FormulaToken[] args)
	{
		double valueAsDouble;
		if (args[0].TokenType == TokenType.String)
		{
			string s;
			CultureInfo provider;
			if (args.Length == 2)
			{
				s = TString.ValueFromToken(args[0], context);
				Result<short> result = TInt16.ValueFromToken(args[1], context);
				if (result.ErrorCode != ErrorCode.NoError)
				{
					return ErrorToken.Value;
				}
				int value = result.Value;
				try
				{
					provider = new CultureInfo(value);
				}
				catch (CultureNotFoundException)
				{
					return ErrorToken.Value;
				}
				catch (ArgumentOutOfRangeException)
				{
					return ErrorToken.Value;
				}
			}
			else
			{
				s = TString.ValueFromToken(args[0], context);
				provider = Helper.GetCultureInfoForDocument(context);
			}
			if (!DateTime.TryParse(s, provider, DateTimeStyles.None, out var result2))
			{
				return ErrorToken.Value;
			}
			valueAsDouble = result2.ToOADate();
		}
		else
		{
			valueAsDouble = TDouble.ValueFromToken(args[0], context).Value;
		}
		return TDateTime.FromDouble(valueAsDouble);
	}

	internal FormulaToken DateValue(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			value = ((value < 0.0) ? Math.Ceiling(value) : Math.Floor(value));
			return TDateTime.FromDouble(value);
		}
		return formulaToken;
	}

	internal FormulaToken TimeValue(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			double num = ((value < 0.0) ? Math.Ceiling(value) : Math.Floor(value));
			double valueAsDouble = value - num;
			return new TDateTime(valueAsDouble, timeOnly: true);
		}
		return formulaToken;
	}

	internal FormulaToken Hour(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			return new TDouble(DateTime.FromOADate(value).Hour);
		}
		return formulaToken;
	}

	internal FormulaToken Minute(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			return new TDouble(DateTime.FromOADate(value).Minute);
		}
		return formulaToken;
	}

	internal FormulaToken Second(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			return new TDouble(DateTime.FromOADate(value).Second);
		}
		return formulaToken;
	}

	internal FormulaToken Year(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			return new TDouble(DateTime.FromOADate(value).Year);
		}
		return formulaToken;
	}

	internal FormulaToken Month(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			return new TDouble(DateTime.FromOADate(value).Month);
		}
		return formulaToken;
	}

	internal FormulaToken Day(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			return new TDouble(DateTime.FromOADate(value).Day);
		}
		return formulaToken;
	}

	internal FormulaToken WeekDay(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			int num = Convert.ToInt32(DateTime.FromOADate(value).DayOfWeek, CultureInfo.InvariantCulture);
			return new TDouble((num == 0) ? 7 : num);
		}
		return formulaToken;
	}

	internal FormulaToken DayOfYear(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = DateTimeValue(context, args);
		if (formulaToken == null)
		{
			return null;
		}
		if (formulaToken.IsDateTime())
		{
			double value = TDouble.ValueFromToken(formulaToken, context).Value;
			return new TDouble(DateTime.FromOADate(value).DayOfYear);
		}
		return formulaToken;
	}

	internal FormulaToken Index(EntryContext context, params FormulaToken[] args)
	{
		int value = TInt16.ValueFromToken(args[0], context).Value;
		string text = TString.ValueFromToken(args[1], context);
		string text2 = ";";
		if (args.Length >= 3 && args[2] != null && !args[2].IsMissArg())
		{
			text2 = TString.ValueFromToken(args[2], context);
		}
		FormulaToken tokErr = null;
		if (args.Length >= 4 && args[3] != null)
		{
			tokErr = args[3];
		}
		if (value < 0)
		{
			return SSFUtil.GetIndexError(tokErr);
		}
		int num = 0;
		checked
		{
			while (value-- > 0 && (num = text.IndexOf(text2, num, StringComparison.Ordinal)) >= 0)
			{
				num += text2.Length;
			}
			if (num < 0)
			{
				return SSFUtil.GetIndexError(tokErr);
			}
			int num2 = text.IndexOf(text2, num, StringComparison.Ordinal);
			if (num2 < 0)
			{
				num2 = text.Length;
			}
			string text3 = text.Substring(num, num2 - num);
			FormulaToken result;
			if ((result = Formula.ParseToSingleNumberToken(text3)) != null)
			{
				return result;
			}
			return new TString(text3);
		}
	}

	internal FormulaToken Char(EntryContext context, params FormulaToken[] args)
	{
		Result<short> result = TInt16.ValueFromToken(args[0], context);
		if (result.ErrorCode != ErrorCode.NoError)
		{
			return ErrorToken.Value;
		}
		int value = result.Value;
		if (value < 1 || value > 255)
		{
			return ErrorToken.Value;
		}
		Encoding encoding = Encoding.GetEncoding(CultureInfo.InvariantCulture.TextInfo.ANSICodePage);
		Decoder decoder = encoding.GetDecoder();
		byte[] bytes = new byte[1] { Convert.ToByte(value) };
		char[] array = new char[1];
		decoder.GetChars(bytes, 0, 1, array, 0);
		string value2 = new string(array[0], 1);
		return new TString(value2);
	}

	internal FormulaToken StrSame(EntryContext context, params FormulaToken[] args)
	{
		string @string = TString.ValueFromToken(args[0], context);
		string string2 = TString.ValueFromToken(args[1], context);
		CompareOptions options = CompareOptions.None;
		if (args.Length == 3 && args[2] != null && TBoolean.ValueFromToken(args[2], context).Value)
		{
			options = CompareOptions.IgnoreCase;
		}
		bool value = Helper.GetCultureInfoForDocument(context).CompareInfo.Compare(@string, string2, options) == 0;
		return TBoolean.FromBoolean(value);
	}

	internal FormulaToken StrSameEx(EntryContext context, params FormulaToken[] args)
	{
		string @string = TString.ValueFromToken(args[0], context);
		string string2 = TString.ValueFromToken(args[1], context);
		int value = TInt16.ValueFromToken(args[2], context).Value;
		int value2 = TInt32.ValueFromToken(args[3], context).Value;
		if (value2 < 0)
		{
			return TBoolean.False;
		}
		CompareOptions compareOptions = CompareOptions.None;
		if ((value2 & 1) != 0)
		{
			compareOptions |= CompareOptions.IgnoreCase;
		}
		if ((value2 & 2) != 0)
		{
			compareOptions |= CompareOptions.IgnoreNonSpace;
		}
		if ((value2 & 4) != 0)
		{
			compareOptions |= CompareOptions.IgnoreSymbols;
		}
		if ((value2 & 0x1000) != 0)
		{
			compareOptions |= CompareOptions.StringSort;
		}
		if ((value2 & 0x10000) != 0)
		{
			compareOptions |= CompareOptions.IgnoreKanaType;
		}
		if ((value2 & 0x20000) != 0)
		{
			compareOptions |= CompareOptions.IgnoreWidth;
		}
		bool flag = false;
		if (value < 0)
		{
			return TBoolean.False;
		}
		CultureInfo cultureInfo = ((value == 0) ? CultureInfo.InvariantCulture : CultureInfo.GetCultureInfo(value));
		flag = cultureInfo.CompareInfo.Compare(@string, string2, compareOptions) == 0;
		return TBoolean.FromBoolean(flag);
	}

	internal FormulaToken Find(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		string text2 = TString.ValueFromToken(args[1], context);
		int num = 0;
		checked
		{
			if (args.Length > 2 && !args[2].IsMissArg())
			{
				num = TInt16.ValueFromToken(args[2], context).Value - 1;
			}
			bool flag = args.Length > 3 && TBoolean.ValueFromToken(args[3], context).Value;
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			Thread.CurrentThread.CurrentCulture = Helper.GetCultureInfoForDocument(context);
			StringComparison comparisonType = (flag ? StringComparison.CurrentCultureIgnoreCase : StringComparison.CurrentCulture);
			Thread.CurrentThread.CurrentCulture = currentCulture;
			if (text.Length == 0)
			{
				if (num >= text2.Length)
				{
					return new TDouble(text2.Length + 1);
				}
				return new TDouble(num + 1);
			}
			if (num < 0 || num >= text2.Length)
			{
				return ErrorToken.Value;
			}
			int num2 = text2.IndexOf(text, num, comparisonType);
			if (num2 == -1)
			{
				return ErrorToken.Value;
			}
			return new TDouble(num2 + 1);
		}
	}

	internal FormulaToken Left(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		int num = ((args.Length <= 1) ? 1 : TInt16.ValueFromToken(args[1], context).Value);
		string value = text;
		if (text.Length > 0 && num >= 0 && num <= text.Length)
		{
			value = text.Substring(0, num);
		}
		return new TString(value);
	}

	internal FormulaToken Len(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		return new TDouble(text.Length);
	}

	internal FormulaToken Right(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		int num = ((args.Length <= 1) ? 1 : TInt16.ValueFromToken(args[1], context).Value);
		string value = text;
		int num2 = checked(text.Length - num);
		if (num2 >= 0 && num2 <= text.Length)
		{
			value = text.Substring(num2);
		}
		return new TString(value);
	}

	internal FormulaToken Lookup(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		string text2 = TString.ValueFromToken(args[1], context);
		string text3 = ";";
		int length = text.Length;
		bool flag = false;
		int num = -1;
		if (args.Length == 3 && args[2] != null)
		{
			string text4 = TString.ValueFromToken(args[2], context).ToUpper(CultureInfo.InvariantCulture);
			if (text4.Length != 0)
			{
				text3 = text4;
			}
		}
		int length2 = text3.Length;
		checked
		{
			if (text.Contains(text3))
			{
				num = -1;
			}
			else if (text.Length == 0 && text2.Trim().Length == 0)
			{
				num = 0;
				flag = true;
			}
			else
			{
				int num2 = 0;
				while (num2 < text2.Length)
				{
					int num3 = text2.IndexOf(text3, num2, StringComparison.OrdinalIgnoreCase);
					int num4 = ((num3 >= 0) ? (num3 - num2) : (text2.Length - num2));
					num++;
					string text5 = text2.Substring(num2, num4);
					if (text5.Equals(text, StringComparison.OrdinalIgnoreCase) || text5.Trim().Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
					num2 += num4 + length2;
					if (num3 >= 0 && num2 == text2.Length && length == 0)
					{
						num++;
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				num = -1;
			}
			return new TDouble(num);
		}
	}

	internal FormulaToken Mid(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		Result<short> result = TInt16.ValueFromToken(args[1], context);
		Result<short> result2 = TInt16.ValueFromToken(args[2], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return ErrorToken.Value;
		}
		int value = result.Value;
		int num = result2.Value;
		if (value == 0)
		{
			return ErrorToken.Value;
		}
		if (value > text.Length || value < 0)
		{
			return new TString(string.Empty);
		}
		if (num < 0)
		{
			num = text.Length;
		}
		checked
		{
			num = Math.Min(num, text.Length - value + 1);
			string value2 = text.Substring(value - 1, num);
			return new TString(value2);
		}
	}

	internal FormulaToken Replace(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		Result<short> result = TInt16.ValueFromToken(args[1], context);
		Result<short> result2 = TInt16.ValueFromToken(args[2], context);
		if (result.ErrorCode != ErrorCode.NoError || result2.ErrorCode != ErrorCode.NoError)
		{
			return ErrorToken.Value;
		}
		int value = result.Value;
		int num = result2.Value;
		string text2 = TString.ValueFromToken(args[3], context);
		if (num < 0)
		{
			num = text.Length;
		}
		if (value < 1 || value > text.Length)
		{
			return new TString(text + text2);
		}
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			stringBuilder.Append(text.Substring(0, value - 1));
			stringBuilder.Append(text2);
			stringBuilder.Append((value + num > text.Length) ? string.Empty : text.Substring(value + num - 1));
			return new TString(stringBuilder.ToString());
		}
	}

	internal FormulaToken Trim(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.EnsureCapacity(text.Length);
		int num = -1;
		checked
		{
			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (num == -1)
				{
					if (!char.IsWhiteSpace(c))
					{
						num = i;
					}
				}
				else if (char.IsWhiteSpace(c))
				{
					if (i + 1 < text.Length)
					{
						stringBuilder.Append(text.Substring(num, i - num));
						stringBuilder.Append(" ");
					}
					num = -1;
				}
			}
			if (num != -1)
			{
				stringBuilder.Append(text.Substring(num));
			}
			if (stringBuilder.Length > 0 && char.IsWhiteSpace(stringBuilder[stringBuilder.Length - 1]))
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return new TString(stringBuilder.ToString());
		}
	}

	internal FormulaToken Substitute(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		string text2 = TString.ValueFromToken(args[1], context);
		string text3 = TString.ValueFromToken(args[2], context);
		int num = 0;
		if (args.Length >= 4 && !args[3].IsMissArg())
		{
			num = TInt16.ValueFromToken(args[3], context).Value;
			if (num == 0)
			{
				return ErrorToken.Value;
			}
		}
		bool flag = false;
		if (args.Length == 5)
		{
			Result<short> result = TInt16.ValueFromToken(args[4], context);
			if (result.ErrorCode != ErrorCode.NoError)
			{
				return ErrorToken.Value;
			}
			flag = result.Value != 0;
		}
		int num2 = 0;
		int num3 = 0;
		string text4 = text;
		checked
		{
			if (num >= 0)
			{
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = Helper.GetCultureInfoForDocument(context);
				StringComparison comparisonType = (flag ? StringComparison.CurrentCultureIgnoreCase : StringComparison.CurrentCulture);
				Thread.CurrentThread.CurrentCulture = currentCulture;
				do
				{
					num3 = text4.IndexOf(text2, num2, comparisonType);
					if (num3 >= 0)
					{
						if (--num <= 0)
						{
							text4 = text4.Substring(0, num3) + text3 + text4.Substring(num3 + text2.Length);
							num2 = num3 + text3.Length;
						}
						else
						{
							num2 += num3 + text2.Length;
						}
					}
				}
				while (num3 >= 0 && num != 0);
			}
			return new TString(text4);
		}
	}

	internal FormulaToken Upper(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		return new TString(text.ToUpper(Helper.GetCultureInfoForDocument(context)));
	}

	internal FormulaToken Lower(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		return new TString(text.ToLower(Helper.GetCultureInfoForDocument(context)));
	}

	internal FormulaToken NA(EntryContext context, params FormulaToken[] args)
	{
		return ErrorToken.NA;
	}

	internal FormulaToken REF(EntryContext context, params FormulaToken[] args)
	{
		return ErrorToken.Ref;
	}

	internal FormulaToken IsErr(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType == TokenType.CellRef)
		{
			formulaToken = ((CellRefToken)formulaToken).DerefToken(context);
		}
		if (formulaToken.IsError())
		{
			return TBoolean.FromBoolean(((ErrorToken)(object)formulaToken).ErrorCode != ErrorCode.NA);
		}
		return TBoolean.False;
	}

	internal FormulaToken IsErrNA(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType == TokenType.CellRef)
		{
			formulaToken = ((CellRefToken)formulaToken).DerefToken(context);
		}
		if (formulaToken.IsError())
		{
			return TBoolean.FromBoolean(((ErrorToken)(object)formulaToken).ErrorCode == ErrorCode.NA);
		}
		return TBoolean.False;
	}

	internal FormulaToken IsError(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType == TokenType.CellRef)
		{
			formulaToken = ((CellRefToken)formulaToken).DerefToken(context);
		}
		return TBoolean.FromBoolean(formulaToken.IsError());
	}

	internal FormulaToken IsErrValue(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType == TokenType.CellRef)
		{
			formulaToken = ((CellRefToken)formulaToken).DerefToken(context);
		}
		if (formulaToken.IsError())
		{
			return TBoolean.FromBoolean(((ErrorToken)(object)formulaToken).ErrorCode == ErrorCode.Value);
		}
		return TBoolean.False;
	}

	internal FormulaToken RGBValue(EntryContext context, params FormulaToken[] args)
	{
		int red = TUInt16.ValueFromToken(args[0], context).Value & 0xFF;
		int green = TUInt16.ValueFromToken(args[1], context).Value & 0xFF;
		int blue = TUInt16.ValueFromToken(args[2], context).Value & 0xFF;
		Color color = Color.FromRgb(red, green, blue);
		return new TColor(color);
	}

	internal FormulaToken HSL(EntryContext context, params FormulaToken[] args)
	{
		int hue = TUInt16.ValueFromToken(args[0], context).Value & 0xFF;
		int sat = TUInt16.ValueFromToken(args[1], context).Value & 0xFF;
		int lum = TUInt16.ValueFromToken(args[2], context).Value & 0xFF;
		Color color = SSFUtil.HSLtoRGB(hue, sat, lum);
		return new TColor(color);
	}

	internal FormulaToken Hue(EntryContext context, params FormulaToken[] args)
	{
		return ColorHelper.GetHSL(context, args[0], HSLSelectors.Hue);
	}

	internal FormulaToken Sat(EntryContext context, params FormulaToken[] args)
	{
		return ColorHelper.GetHSL(context, args[0], HSLSelectors.Sat);
	}

	internal FormulaToken Lum(EntryContext context, params FormulaToken[] args)
	{
		return ColorHelper.GetHSL(context, args[0], HSLSelectors.Lum);
	}

	internal FormulaToken Tint(EntryContext context, params FormulaToken[] args)
	{
		return SSFUtil.ModifyHSL(context, args[0], TInt16.ValueFromToken(args[1], context).Value, HSLSelectors.Lum);
	}

	internal FormulaToken Shade(EntryContext context, params FormulaToken[] args)
	{
		return SSFUtil.ModifyHSL(context, args[0], checked(-TInt16.ValueFromToken(args[1], context).Value), HSLSelectors.Lum);
	}

	internal FormulaToken SSMsoTint(EntryContext context, params FormulaToken[] args)
	{
		return SSFUtil.MSOTintShadeHelper(context, args[0], TInt16.ValueFromToken(args[1], context).Value, ColorAlgorithm.MsoTint);
	}

	internal FormulaToken SSMsoShade(EntryContext context, params FormulaToken[] args)
	{
		return SSFUtil.MSOTintShadeHelper(context, args[0], TInt16.ValueFromToken(args[1], context).Value, ColorAlgorithm.MsoShade);
	}

	internal FormulaToken Tone(EntryContext context, params FormulaToken[] args)
	{
		return SSFUtil.ModifyHSL(context, args[0], checked(-TInt16.ValueFromToken(args[1], context).Value), HSLSelectors.Sat);
	}

	internal FormulaToken LumDiff(EntryContext context, params FormulaToken[] args)
	{
		return ColorHelper.HSLDiff(context, args[0], args[1], HSLSelectors.Lum);
	}

	internal FormulaToken SatDiff(EntryContext context, params FormulaToken[] args)
	{
		return ColorHelper.HSLDiff(context, args[0], args[1], HSLSelectors.Sat);
	}

	internal FormulaToken HueDiff(EntryContext context, params FormulaToken[] args)
	{
		return ColorHelper.HSLDiff(context, args[0], args[1], HSLSelectors.Hue);
	}

	internal FormulaToken Blend(EntryContext context, params FormulaToken[] args)
	{
		Color value = TColor.ColorFromToken(args[0], context).Value;
		Color value2 = TColor.ColorFromToken(args[1], context).Value;
		double value3 = TDouble.ValueFromToken(args[2], context).Value;
		if (value3 < 0.0 || value3 > 1.0)
		{
			return ErrorToken.Value;
		}
		checked
		{
			int red = (int)((double)unchecked((int)value.R) + (double)(value2.R - value.R) * value3);
			int green = (int)((double)unchecked((int)value.G) + (double)(value2.G - value.G) * value3);
			int blue = (int)((double)unchecked((int)value.B) + (double)(value2.B - value.B) * value3);
			return new TColor(Color.FromRgb(red, green, blue));
		}
	}

	internal FormulaToken IsThemed(EntryContext context, params FormulaToken[] args)
	{
		ThemeInfo themeInfo = ThemeInfo.Create(context.VObject);
		return TBoolean.FromBoolean(themeInfo.Exists);
	}

	internal FormulaToken ThemeVal(EntryContext context, params FormulaToken[] args)
	{
		if (args.Length == 0)
		{
			return ThemedValue.Instance;
		}
		ThemeInfo themeInfo = ThemeInfo.Create(context.VObject);
		if (!themeInfo.Exists && args.Length == 2)
		{
			return args[1];
		}
		byte b;
		if (args[0].IsNumber())
		{
			b = TByte.ValueFromToken(args[0], context).Value;
		}
		else
		{
			string text = TString.ValueFromToken(args[0], context);
			if (string.IsNullOrEmpty(text))
			{
				return ErrorToken.Value;
			}
			if (SchemeManager.TryResolveColorItem(text, out var colorItem))
			{
				b = (byte)colorItem;
			}
			else
			{
				if (!SchemeManager.TryResolveVariationColorItem(text, out var colorIndex))
				{
					if (!themeInfo.Exists && SchemeManager.TryHandlePropertyForNoTheme(text, out var valueToken))
					{
						return valueToken;
					}
					if (!SchemeManager.TryResolveProperty(text, out var treePath))
					{
						return ErrorToken.Value;
					}
					return SchemeManager.ComputeThemedValue(context.VObject, themeInfo, treePath);
				}
				b = colorIndex;
			}
		}
		Color empty = Color.Empty;
		if (themeInfo.Exists)
		{
			empty = SchemeManager.ComputeThemeColorFromColorMatrix(context.VObject, themeInfo.ColorScheme, b);
		}
		else
		{
			if (!Enum.IsDefined(typeof(ColorItem), b))
			{
				b = (byte)ColorScheme.FallBackColorItem;
			}
			empty = SchemeManager.GetColorFromNoThemeColorScheme((ColorItem)b);
		}
		return new TColor(empty);
	}

	internal FormulaToken ThemeProp(EntryContext context, params FormulaToken[] args)
	{
		string text = TString.ValueFromToken(args[0], context);
		ThemeInfo themeInfo = ThemeInfo.Create(context.VObject);
		if (!themeInfo.Exists || themeInfo.ThemeScheme == null)
		{
			return TInt32.Zero;
		}
		switch (Helper.GetSpecialStringId(text.ToUpperInvariant()))
		{
		case SpecialStringId.EmbellishmentUppercase:
		{
			ushort num = SchemeManager.GetComputedSchemeIndex(ThemeProperties.EmbellishmentIndexProperty.Position, context.VObject);
			switch (num)
			{
			case 0:
			{
				int computedSchemeIndex2 = SchemeManager.GetComputedSchemeIndex(ThemeProperties.VariationStyleIndexProperty.Position, context.VObject);
				num = themeInfo.ThemeScheme.GetVariationStyleScheme(computedSchemeIndex2)?.Embellishment ?? ThemeScheme.DefaultEmbellishment;
				break;
			}
			default:
				num = ThemeScheme.DefaultEmbellishment;
				break;
			case 1:
			case 2:
			case 3:
				break;
			}
			return new TInt32(num);
		}
		case SpecialStringId.MultiformatUppercase:
		{
			ushort computedSchemeIndex = SchemeManager.GetComputedSchemeIndex(ThemeProperties.VariationColorIndexProperty.Position, context.VObject);
			VariationColorScheme variationColorScheme = themeInfo.ColorScheme.GetVariationColorScheme(computedSchemeIndex);
			if (variationColorScheme != null)
			{
				return new TBoolean(!variationColorScheme.IsMonotone);
			}
			return TBoolean.True;
		}
		default:
			return ErrorToken.Value;
		}
	}

	internal FormulaToken ThemeCBV(EntryContext context, params FormulaToken[] args)
	{
		Result<Color> result = TColor.ColorFromToken(args[0], context);
		if (result.ErrorCode != ErrorCode.NoError)
		{
			return ErrorToken.Value;
		}
		Color value = result.Value;
		int value2 = TUInt16.ValueFromToken(args[1], context).Value;
		if (value2 < 0 || value2 > 10)
		{
			return ErrorToken.Value;
		}
		ITreePath treePath = new PositionTreePath(VObject.FillGradientStopsProperty.Position, FillGradientStopList.GradientStopProperty.CreatePosition(checked(value2 - 1)), GradientStop.ColorProperty.Position);
		return SchemeManager.ComputeThemedGradientStopColor(context.VObject, treePath, value);
	}

	internal FormulaToken Pnt(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken token = args[0];
		FormulaToken token2 = args[1];
		TreeRef xobj = TreeRef.Empty;
		TreeRef yobj = TreeRef.Empty;
		if (args[0].TokenType == TokenType.CellRef)
		{
			xobj = ((CellRefToken)args[0]).OwnerPropertyRef.TreeRef;
		}
		if (args[1].TokenType == TokenType.CellRef)
		{
			yobj = ((CellRefToken)args[1]).OwnerPropertyRef.TreeRef;
		}
		token = Numeric.FromToken(token, context);
		token2 = Numeric.FromToken(token2, context);
		if (!token.IsError() && !token2.IsError())
		{
			double numericValue = ((INumericToken)token).NumericValue;
			double numericValue2 = ((INumericToken)token2).NumericValue;
			Unit xunit = (token.IsUnitType() ? token.Unit : new Unit(UnitCode.NumDFT));
			Unit yunit = (token2.IsUnitType() ? token2.Unit : new Unit(UnitCode.NumDFT));
			return new Point(numericValue, numericValue2, xunit, yunit, xobj, yobj);
		}
		return ErrorToken.Value;
	}

	internal FormulaToken PntXPart(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType == TokenType.CellRef)
		{
			formulaToken = ((CellRefToken)formulaToken).DerefToken(context);
		}
		if (formulaToken.TokenType == TokenType.Point)
		{
			Point point = (Point)formulaToken;
			return Numeric.Create(point.X, point.XUnit);
		}
		if (formulaToken.IsNumber())
		{
			return formulaToken;
		}
		Result<double> result = TDouble.ValueFromToken(formulaToken, context);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new Numeric(result.Value, UnitCode.NumDFT);
		}
		return ErrorToken.Value;
	}

	internal FormulaToken PntYPart(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType == TokenType.CellRef)
		{
			formulaToken = ((CellRefToken)formulaToken).DerefToken(context);
		}
		if (formulaToken.TokenType == TokenType.Point)
		{
			Point point = (Point)formulaToken;
			return Numeric.Create(point.Y, point.YUnit);
		}
		if (formulaToken.IsNumber())
		{
			return formulaToken;
		}
		Result<double> result = TDouble.ValueFromToken(formulaToken, context);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new Numeric(result.Value, UnitCode.NumDFT);
		}
		return ErrorToken.Value;
	}

	internal FormulaToken IfThenElse(EntryContext context, params FormulaToken[] args)
	{
		bool value = TBoolean.ValueFromToken(args[0], context).Value;
		FormulaToken formulaToken = ((!value) ? args[2] : args[1]);
		if (formulaToken.TokenType == TokenType.Empty)
		{
			formulaToken = TBoolean.FromBoolean(value);
		}
		return formulaToken;
	}

	internal FormulaToken IfError(EntryContext context, params FormulaToken[] args)
	{
		if (args[0].TokenType == TokenType.Error)
		{
			if (args[1].IsMissArg())
			{
				return TBoolean.False;
			}
			return args[1];
		}
		return args[0];
	}

	internal FormulaToken Format(EntryContext context, params FormulaToken[] args)
	{
		DataFormatter dataFormatter = new DataFormatter(context);
		string value = dataFormatter.Format(args[0], TString.ValueFromToken(args[1], context));
		return new TString(value);
	}

	internal FormulaToken FormatEx(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken token = args[0];
		string format = TString.ValueFromToken(args[1], context);
		Unit srcUnit = Unit.None;
		Unit dstUnit = Unit.None;
		CultureInfo culture = Helper.GetCultureInfoForDocument(context);
		int calendarID = 0;
		if (args.Length > 2)
		{
			for (int i = 2; i < args.Length; i = checked(i + 1))
			{
				switch (i)
				{
				case 2:
					if (args[2].IsMissArg())
					{
						srcUnit = Unit.None;
						break;
					}
					srcUnit = UnitUtility.ParseUnitString(TString.ValueFromToken(args[2], context));
					if (srcUnit.UnitCode != UnitCode.Inval)
					{
						break;
					}
					return ErrorToken.Value;
				case 3:
					if (args[3].IsMissArg())
					{
						dstUnit = Unit.None;
						break;
					}
					dstUnit = UnitUtility.ParseUnitString(TString.ValueFromToken(args[3], context));
					if (dstUnit.UnitCode != UnitCode.Inval)
					{
						break;
					}
					return ErrorToken.Value;
				case 4:
					if (args[4].IsMissArg())
					{
						culture = Helper.GetCultureInfoForDocument(context);
						break;
					}
					try
					{
						culture = new CultureInfo(TInt16.ValueFromToken(args[4], context).Value);
					}
					catch (CultureNotFoundException)
					{
						return ErrorToken.Value;
					}
					catch (ArgumentOutOfRangeException)
					{
						return ErrorToken.Value;
					}
					break;
				case 5:
					if (!args[5].IsMissArg())
					{
						calendarID = TInt16.ValueFromToken(args[5], context).Value;
					}
					break;
				}
			}
		}
		DataFormatter dataFormatter = new DataFormatter(context);
		string value = dataFormatter.Format(token, format, srcUnit, dstUnit, culture, calendarID);
		return new TString(value);
	}

	internal FormulaToken FieldPicture(EntryContext context, params FormulaToken[] args)
	{
		FieldPictuerFmt value = (FieldPictuerFmt)TInt16.ValueFromToken(args[0], context).Value;
		if (value >= FieldPictuerFmt.FLDFMT_PrimitiveBaseNum && value <= FieldPictuerFmt.FLDFMT_FEExtra5)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{<");
			stringBuilder.Append((int)value);
			stringBuilder.Append(">}");
			return new TString(stringBuilder.ToString());
		}
		if (value >= FieldPictuerFmt.FLDFMT_BASENUM && value <= FieldPictuerFmt.FLDFMT_NUMFRAC2DFUN)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("esc(");
			stringBuilder2.Append((int)value);
			stringBuilder2.Append(")");
			return new TString(stringBuilder2.ToString());
		}
		if (value >= FieldPictuerFmt.FLDFMT_DateNotSuppportedBegin && value <= FieldPictuerFmt.FLDFMT_axpxhhmm_s)
		{
			return new TString(DataFormatUtil.GetFieldPictureFormat(FieldPictuerFmt.FLDFMT_PrimitiveBaseNum));
		}
		return new TString(DataFormatUtil.GetFieldPictureFormat(value));
	}

	internal FormulaToken UniChar(EntryContext context, params FormulaToken[] args)
	{
		uint value = TUInt32.ValueFromToken(args[0], context).Value;
		if (value < 1 || value > 65535)
		{
			return ErrorToken.Value;
		}
		char c = (char)checked((ushort)value);
		string text = "";
		text += c;
		return new TString(text);
	}

	internal FormulaToken Gravity(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		Unit unit;
		if (!formulaToken.IsAngle())
		{
			formulaToken = TypeUtility.CastType(formulaToken, 'B', context);
			if (formulaToken.IsError())
			{
				return formulaToken;
			}
			unit = new Unit(UnitCode.AngDFT);
		}
		else
		{
			unit = formulaToken.Unit;
		}
		double num = SSFUtil.NormalizeAngle360(((INumericToken)formulaToken).NumericValue);
		double num2 = Math.PI / 2.0;
		double num3 = 4.71238898038469;
		if (args.Length >= 3)
		{
			num2 = SSFUtil.NormalizeAngle360(TDouble.ValueFromToken(args[1], context).Value);
			num3 = SSFUtil.NormalizeAngle360(TDouble.ValueFromToken(args[2], context).Value);
			if (num2 > num3)
			{
				double num4 = num2;
				num2 = num3;
				num3 = num4;
			}
		}
		num = ((num > num2 + 4.84813681109536E-06 && num <= num3 + 4.84813681109536E-06) ? Math.PI : 0.0);
		return new Numeric(num, unit);
	}

	internal FormulaToken BkgPageName(EntryContext context, params FormulaToken[] args)
	{
		Page page = Helper.GetPage(context.VObject);
		string value = "";
		if (page != null)
		{
			if (page.BackgroundPage != null)
			{
				value = page.BackgroundPage.DisplayName;
				if (args.Length == 1)
				{
					NameLanguage nameLanguage = SSFUtil.IntToNameLang(TInt16.ValueFromToken(args[0], context).Value);
					if (nameLanguage == NameLanguage.NameLangUniveral)
					{
						value = page.BackgroundPage.Name;
					}
				}
			}
			else
			{
				value = StringResourceManager.GetString("NoBackground");
			}
		}
		return new TString(value);
	}

	internal FormulaToken CurPageName(EntryContext context, params FormulaToken[] args)
	{
		PageBase pageBase = Helper.GetPageBase(context.VObject);
		if (pageBase != null)
		{
			if (pageBase is Page { IsBackground: not false } page)
			{
				Page page2 = RecalcManager.ActivePage;
				while (page2.BackgroundPage != null)
				{
					if (page2.BackgroundPage == page)
					{
						pageBase = RecalcManager.ActivePage;
						break;
					}
					page2 = page2.BackgroundPage;
				}
			}
			if (args.Length == 1)
			{
				NameLanguage nameLanguage = SSFUtil.IntToNameLang(TInt16.ValueFromToken(args[0], context).Value);
				if (nameLanguage == NameLanguage.NameLangUniveral)
				{
					return new TString(pageBase.Name);
				}
			}
		}
		return new TString(pageBase.DisplayName);
	}

	internal FormulaToken ObjID(EntryContext context, params FormulaToken[] args)
	{
		return new TDouble(context.VObject.ID);
	}

	internal FormulaToken ObjName(EntryContext context, params FormulaToken[] args)
	{
		string value = context.VObject.DisplayName;
		if (args.Length == 1)
		{
			NameLanguage nameLanguage = SSFUtil.IntToNameLang(TInt16.ValueFromToken(args[0], context).Value);
			if (nameLanguage == NameLanguage.NameLangUniveral)
			{
				value = context.VObject.Name;
			}
		}
		return new TString(value);
	}

	internal FormulaToken ObjMastName(EntryContext context, params FormulaToken[] args)
	{
		string text = "";
		if (context.VObject.Prototype != null)
		{
			Master masterBy = Helper.GetMasterBy(context.VObject.Prototype);
			text = masterBy.DisplayName;
			if (args.Length == 1)
			{
				NameLanguage nameLanguage = SSFUtil.IntToNameLang(TInt16.ValueFromToken(args[0], context).Value);
				if (nameLanguage == NameLanguage.NameLangUniveral)
				{
					text = masterBy.Name;
				}
			}
		}
		else
		{
			text = StringResourceManager.GetString("NoMaster");
		}
		return new TString(text);
	}

	internal FormulaToken DocPageCount(EntryContext context, params FormulaToken[] args)
	{
		int num = 0;
		checked
		{
			for (int i = 0; i < context.VObject.OwnerDocument.Pages.Count; i++)
			{
				if (!context.VObject.OwnerDocument.Pages[i].IsBackground)
				{
					num++;
				}
			}
			return new TDouble(num);
		}
	}

	internal FormulaToken PageNum(EntryContext context, params FormulaToken[] args)
	{
		int num = 0;
		Page page = Helper.GetPage(context.VObject);
		if (page == null)
		{
			return TDouble.Zero;
		}
		if (page.IsBackground)
		{
			Page page2 = RecalcManager.ActivePage;
			while (page2.BackgroundPage != null)
			{
				if (page2.BackgroundPage == page)
				{
					page = RecalcManager.ActivePage;
					break;
				}
				page2 = page2.BackgroundPage;
			}
		}
		checked
		{
			for (int i = 0; i < context.VObject.OwnerDocument.Pages.Count; i++)
			{
				if (!context.VObject.OwnerDocument.Pages[i].IsBackground)
				{
					num++;
				}
				if (page == context.VObject.OwnerDocument.Pages[i])
				{
					return new TDouble(num);
				}
			}
			return TDouble.Zero;
		}
	}

	internal FormulaToken Directory(EntryContext context, params FormulaToken[] args)
	{
		string url = context.VObject.OwnerDocument.Info.Url;
		url = HttpUtility.UrlDecode(url);
		string value = "";
		if (url != null)
		{
			value = Path.GetDirectoryName(url);
		}
		return new TString(value);
	}

	internal FormulaToken Filename(EntryContext context, params FormulaToken[] args)
	{
		string url = context.VObject.OwnerDocument.Info.Url;
		url = HttpUtility.UrlDecode(url);
		string value = "";
		if (url != null)
		{
			value = Path.GetFileName(url);
		}
		return new TString(value);
	}

	internal FormulaToken DocHLBase(EntryContext context, params FormulaToken[] args)
	{
		return new TString(context.VObject.OwnerDocument.Settings.HyperlinkBase);
	}

	internal FormulaToken DocCreateDT(EntryContext context, params FormulaToken[] args)
	{
		DateTime value = TimeZoneInfo.ConvertTime(context.VObject.OwnerDocument.Info.TimeCreated, TimeZoneInfo.Utc, TimeZoneInfo.Local);
		return new TDateTime(value);
	}

	internal FormulaToken DocLastEditDT(EntryContext context, params FormulaToken[] args)
	{
		DateTime value = TimeZoneInfo.ConvertTime(context.VObject.OwnerDocument.Info.TimeSaved, TimeZoneInfo.Utc, TimeZoneInfo.Local);
		return new TDateTime(value);
	}

	internal FormulaToken DocLastSaveDT(EntryContext context, params FormulaToken[] args)
	{
		DateTime value = TimeZoneInfo.ConvertTime(context.VObject.OwnerDocument.Info.TimeSaved, TimeZoneInfo.Utc, TimeZoneInfo.Local);
		return new TDateTime(value);
	}

	internal FormulaToken DocPrintDT(EntryContext context, params FormulaToken[] args)
	{
		DateTime value = TimeZoneInfo.ConvertTime(context.VObject.OwnerDocument.Info.TimePrinted, TimeZoneInfo.Utc, TimeZoneInfo.Local);
		return new TDateTime(value);
	}

	internal FormulaToken Version(EntryContext context, params FormulaToken[] args)
	{
		return new TDouble(context.VObject.OwnerDocument.Info.AppVersion.Major);
	}

	internal FormulaToken DocCreator(EntryContext context, params FormulaToken[] args)
	{
		return new TString(context.VObject.OwnerDocument.Info.Creator);
	}

	internal FormulaToken DocDesc(EntryContext context, params FormulaToken[] args)
	{
		return new TString(context.VObject.OwnerDocument.Info.Description);
	}

	internal FormulaToken DocKeyWords(EntryContext context, params FormulaToken[] args)
	{
		return new TString(context.VObject.OwnerDocument.Info.Keywords);
	}

	internal FormulaToken DocSubject(EntryContext context, params FormulaToken[] args)
	{
		return new TString(context.VObject.OwnerDocument.Info.Subject);
	}

	internal FormulaToken DocTitle(EntryContext context, params FormulaToken[] args)
	{
		return new TString(context.VObject.OwnerDocument.Info.Title);
	}

	internal FormulaToken DocManager(EntryContext context, params FormulaToken[] args)
	{
		return new TString(context.VObject.OwnerDocument.Info.Manager);
	}

	internal FormulaToken DocCompany(EntryContext context, params FormulaToken[] args)
	{
		return new TString(context.VObject.OwnerDocument.Info.Company);
	}

	internal FormulaToken DocCategory(EntryContext context, params FormulaToken[] args)
	{
		return new TString(context.VObject.OwnerDocument.Info.Category);
	}

	internal FormulaToken HasCategory(EntryContext context, params FormulaToken[] args)
	{
		if (context.VObject.GetTypeCode() != VObject.TypeCode.Shape)
		{
			return ErrorToken.Value;
		}
		UserItem userItem = ((Shape)context.VObject).User["msvShapeCategories"];
		checked
		{
			if (userItem != null)
			{
				string text = (string)userItem.Value;
				string text2 = TString.ValueFromToken(args[0], context);
				char[] separator = new char[1] { ';' };
				string[] array = text.Split(separator);
				string[] array2 = text2.Split(separator);
				for (int i = 0; i < array.Length; i++)
				{
					for (int j = 0; j < array2.Length; j++)
					{
						string text3 = array[i].Trim();
						string text4 = array2[j].Trim();
						if (text3.Length > 0 && text4.Length > 0 && text3.Equals(text4, StringComparison.Ordinal))
						{
							return TBoolean.True;
						}
					}
				}
			}
			return TBoolean.False;
		}
	}

	internal FormulaToken Is1D(EntryContext context, params FormulaToken[] args)
	{
		if (context.VObject.GetTypeCode() != VObject.TypeCode.Shape)
		{
			return ErrorToken.Ref;
		}
		return TBoolean.FromBoolean(Helper.Is1D((Shape)context.VObject));
	}

	internal FormulaToken GetVal(EntryContext context, params FormulaToken[] args)
	{
		if (args[0].TokenType != TokenType.CellRef)
		{
			return ErrorToken.Value;
		}
		return ((CellRefToken)args[0]).DerefToken(context);
	}

	internal FormulaToken DependsOn(EntryContext context, params FormulaToken[] args)
	{
		return TBoolean.False;
	}

	internal FormulaToken Use(EntryContext context, params FormulaToken[] args)
	{
		if (context.Flag != ContextFlag.RenderContext)
		{
			return new TByte(254);
		}
		if (args.Length == 0 || context.VObject == null)
		{
			return ErrorToken.Value;
		}
		MasterContainer masters = context.VObject.OwnerDocument.Masters;
		FormulaToken token = args[0];
		Result<Guid> result = TGuid.ValueFromToken(token, context, ConvertOptions.Default);
		Master item;
		if (result.ErrorCode == ErrorCode.NoError)
		{
			if (masters.GuidTable != null && masters.GuidTable.TryGetItem(result.Value, out item))
			{
				return item;
			}
		}
		else
		{
			string key = TString.ValueFromToken(token, context);
			if (masters.NameTable != null && masters.NameTable.TryGetItem(key, out item))
			{
				return item;
			}
		}
		return ErrorToken.Value;
	}

	internal FormulaToken SetAtRef(EntryContext context, params FormulaToken[] args)
	{
		if (args[0].TokenType != TokenType.CellRef)
		{
			return ErrorToken.Value;
		}
		if (context.Flag == ContextFlag.RefreshContext && args.Length == 1)
		{
			if (args[0] is CellRefToken cellRefToken)
			{
				VObject vObjectFromTreeRef = SSFUtil.GetVObjectFromTreeRef(context.VObject, cellRefToken.OwnerPropertyRef.TreeRef);
				FormulaToken formulaToken = context.VObject.RetrieveToken(context.TreePath);
				vObjectFromTreeRef.SetValue(cellRefToken.OwnerPropertyRef.TreePath, formulaToken, allowChaining: false);
				return formulaToken;
			}
			return ErrorToken.Value;
		}
		return args[0];
	}

	internal FormulaToken SetAtRefExpr(EntryContext context, params FormulaToken[] args)
	{
		if (args.Length == 0)
		{
			return TDouble.Zero;
		}
		return args[0];
	}

	internal FormulaToken Loc(EntryContext context, params FormulaToken[] args)
	{
		if (!(args[0] is Point { YObject: var treeRef } point))
		{
			return ErrorToken.Value;
		}
		if (treeRef.IsEmpty)
		{
			treeRef = point.XObject;
			if (treeRef.IsEmpty)
			{
				return point;
			}
		}
		VObject vObject = (VObject)context.VObject.OwnerDocument.GetVObject(treeRef);
		if (Helper.GetPage(vObject) != Helper.GetPage(context.VObject))
		{
			return ErrorToken.Value;
		}
		return SSFUtil.LocalWCToLocalWC(point, vObject, context.VObject);
	}

	internal FormulaToken Par(EntryContext context, params FormulaToken[] args)
	{
		if (!(args[0] is Point { YObject: var treeRef } point))
		{
			return ErrorToken.Value;
		}
		if (treeRef.IsEmpty)
		{
			treeRef = point.XObject;
			if (treeRef.IsEmpty)
			{
				treeRef = context.VObject.TreeRef;
			}
		}
		VObject vObject = (VObject)context.VObject.OwnerDocument.GetVObject(treeRef);
		if (Helper.GetPage(vObject) != Helper.GetPage(context.VObject))
		{
			return ErrorToken.Value;
		}
		return SSFUtil.LocalWCToLocalWC(point, vObject, vObject.Parent);
	}

	internal FormulaToken LocToLoc(EntryContext context, params FormulaToken[] args)
	{
		if (args[0].TokenType != TokenType.Point)
		{
			return ErrorToken.Value;
		}
		if (args[1].TokenType != TokenType.CellRef || args[2].TokenType != TokenType.CellRef)
		{
			return ErrorToken.Value;
		}
		VObject vObjectFromTreeRef = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[1]).OwnerPropertyRef.TreeRef);
		VObject vObjectFromTreeRef2 = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[2]).OwnerPropertyRef.TreeRef);
		if (Helper.GetPage(vObjectFromTreeRef) != Helper.GetPage(vObjectFromTreeRef2))
		{
			return ErrorToken.Value;
		}
		return SSFUtil.LocalWCToLocalWC((Point)args[0], vObjectFromTreeRef, vObjectFromTreeRef2);
	}

	internal FormulaToken LocToPar(EntryContext context, params FormulaToken[] args)
	{
		if (args[0].TokenType != TokenType.Point)
		{
			return ErrorToken.Value;
		}
		if (args[1].TokenType != TokenType.CellRef || args[2].TokenType != TokenType.CellRef)
		{
			return ErrorToken.Value;
		}
		VObject vObjectFromTreeRef = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[1]).OwnerPropertyRef.TreeRef);
		VObject vObject = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[2]).OwnerPropertyRef.TreeRef);
		if (Helper.GetPage(vObjectFromTreeRef) != Helper.GetPage(vObject))
		{
			return ErrorToken.Value;
		}
		if (vObject.GetTypeCode() == VObject.TypeCode.Shape)
		{
			vObject = vObject.Parent;
		}
		return SSFUtil.LocalWCToLocalWC((Point)args[0], vObjectFromTreeRef, vObject);
	}

	internal FormulaToken AngToLoc(EntryContext context, params FormulaToken[] args)
	{
		if (args[1].TokenType != TokenType.CellRef || args[2].TokenType != TokenType.CellRef)
		{
			return ErrorToken.Value;
		}
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType == TokenType.CellRef)
		{
			formulaToken = ((CellRefToken)formulaToken).DerefToken(context);
		}
		formulaToken = Numeric.FromToken(formulaToken, context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		VObject vObjectFromTreeRef = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[1]).OwnerPropertyRef.TreeRef);
		VObject vObjectFromTreeRef2 = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[2]).OwnerPropertyRef.TreeRef);
		if (Helper.GetPage(vObjectFromTreeRef) != Helper.GetPage(vObjectFromTreeRef2))
		{
			return ErrorToken.Value;
		}
		double numIn = SSFUtil.LocalAngleToLocalAngle(((INumericToken)formulaToken).NumericValue, vObjectFromTreeRef, vObjectFromTreeRef2);
		numIn = SSFUtil.NormalizeAngle360PlusMinus(numIn);
		return Numeric.Create(numIn, formulaToken.Unit);
	}

	internal FormulaToken AngToPar(EntryContext context, params FormulaToken[] args)
	{
		if (args[1].TokenType != TokenType.CellRef || args[2].TokenType != TokenType.CellRef)
		{
			return ErrorToken.Value;
		}
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType == TokenType.CellRef)
		{
			formulaToken = ((CellRefToken)formulaToken).DerefToken(context);
		}
		formulaToken = Numeric.FromToken(formulaToken, context);
		if (formulaToken.IsError())
		{
			return ErrorToken.Value;
		}
		VObject vObjectFromTreeRef = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[1]).OwnerPropertyRef.TreeRef);
		VObject vObject = SSFUtil.GetVObjectFromTreeRef(context.VObject, ((CellRefToken)args[2]).OwnerPropertyRef.TreeRef);
		if (Helper.GetPage(vObjectFromTreeRef) != Helper.GetPage(vObject))
		{
			return ErrorToken.Value;
		}
		if (vObject.GetTypeCode() == VObject.TypeCode.Shape)
		{
			vObject = vObject.Parent;
		}
		double numIn = SSFUtil.LocalAngleToLocalAngle(((INumericToken)formulaToken).NumericValue, vObjectFromTreeRef, vObject);
		numIn = SSFUtil.NormalizeAngle360PlusMinus(numIn);
		return Numeric.Create(numIn, formulaToken.Unit);
	}

	internal FormulaToken Nurbs(EntryContext context, params FormulaToken[] args)
	{
		double value = TDouble.ValueFromToken(args[0], context).Value;
		int value2 = TInt16.ValueFromToken(args[1], context).Value;
		uint value3 = TUInt16.ValueFromToken(args[2], context).Value;
		uint value4 = TUInt16.ValueFromToken(args[3], context).Value;
		if (checked(args.Length - 4) % 4 != 0)
		{
			return ErrorToken.Value;
		}
		int num = checked(args.Length - 4) / 4;
		double[] array = new double[num];
		double[] array2 = new double[num];
		double[] array3 = new double[num];
		double[] array4 = new double[num];
		checked
		{
			for (int i = 0; i < num; i++)
			{
				int num2 = i * 4 + 4;
				array[i] = TDouble.ValueFromToken(args[num2], context).Value;
				array2[i] = TDouble.ValueFromToken(args[num2 + 1], context).Value;
				array3[i] = TDouble.ValueFromToken(args[num2 + 2], context).Value;
				array4[i] = TDouble.ValueFromToken(args[num2 + 3], context).Value;
			}
			return new Nurbs(value, value2, value3, value4, array, array2, array3, array4);
		}
	}

	internal FormulaToken Polyline(EntryContext context, params FormulaToken[] args)
	{
		uint value = TUInt16.ValueFromToken(args[0], context).Value;
		uint value2 = TUInt16.ValueFromToken(args[1], context).Value;
		if (checked(args.Length - 2) % 2 != 0)
		{
			return ErrorToken.Value;
		}
		int num = checked(args.Length - 2) / 2;
		double[] array = new double[num];
		double[] array2 = new double[num];
		checked
		{
			for (int i = 0; i < num; i++)
			{
				int num2 = i * 2 + 2;
				array[i] = TDouble.ValueFromToken(args[num2], context).Value;
				array2[i] = TDouble.ValueFromToken(args[num2 + 1], context).Value;
			}
			return new Polyline(value, value2, array, array2);
		}
	}

	internal FormulaToken TextWidth(EntryContext context, params FormulaToken[] args)
	{
		float textWidth = 0f;
		float textHeight = 0f;
		if (SSFUtil.ComputeTextWidthHeight(context, args, isComputingWidth: true, ref textWidth, ref textHeight))
		{
			return new TDouble(textWidth);
		}
		return ErrorToken.Value;
	}

	internal FormulaToken TextHeight(EntryContext context, params FormulaToken[] args)
	{
		float textWidth = 0f;
		float textHeight = 0f;
		if (SSFUtil.ComputeTextWidthHeight(context, args, isComputingWidth: false, ref textWidth, ref textHeight))
		{
			return new TDouble(textHeight);
		}
		return ErrorToken.Value;
	}

	internal FormulaToken ShapeText(EntryContext context, params FormulaToken[] args)
	{
		if (!(args[0] is CellRefToken cellRefToken))
		{
			return ErrorToken.Ref;
		}
		VObject vObjectFromTreeRef = SSFUtil.GetVObjectFromTreeRef(context.VObject, cellRefToken.OwnerPropertyRef.TreeRef);
		if (!(vObjectFromTreeRef is Shape shape))
		{
			return ErrorToken.Ref;
		}
		if (!SSFUtil.IsTheTextCellReference(cellRefToken, vObjectFromTreeRef))
		{
			return ErrorToken.Ref;
		}
		byte b = 0;
		if (args.Length >= 2)
		{
			b = TByte.ValueFromToken(args[1], context).Value;
		}
		string collapsedText = shape.RichText.GetCollapsedText(shape, RecalcManager.ActivePage.ID, out var _, out var _, out var _, out var fieldTexts, out var _);
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = 0;
		int num3 = -1;
		string text = string.Empty;
		checked
		{
			while (num < collapsedText.Length)
			{
				char c;
				if (num3 < 0)
				{
					c = collapsedText[num++];
				}
				else
				{
					if (num3 >= text.Length)
					{
						num3 = -1;
						continue;
					}
					c = text[num3++];
				}
				switch (c)
				{
				case '\u00ad':
					if ((b & 1) > 0)
					{
						SSFUtil.ShapeTextDoDefaultCopy(stringBuilder, c);
					}
					break;
				case '\t':
					if ((b & 4) > 0)
					{
						stringBuilder.Append(' ');
					}
					else if ((b & 8) > 0)
					{
						for (int i = 0; i < 4; i++)
						{
							stringBuilder.Append(' ');
						}
					}
					else
					{
						SSFUtil.ShapeTextDoDefaultCopy(stringBuilder, c);
					}
					break;
				case '\n':
				case '\u000e':
					if ((b & 0x10) > 0)
					{
						stringBuilder.Append(' ');
						break;
					}
					stringBuilder.Append('\r');
					stringBuilder.Append('\n');
					break;
				case '￼':
					if ((b & 2) == 0 && num2 < fieldTexts.Count)
					{
						text = fieldTexts[num2++];
						num3 = 0;
					}
					break;
				case '‘':
				case '’':
					if ((b & 0x20) == 0)
					{
						SSFUtil.ShapeTextDoDefaultCopy(stringBuilder, c);
					}
					else
					{
						stringBuilder.Append('\'');
					}
					break;
				case '“':
				case '”':
					if ((b & 0x20) == 0)
					{
						SSFUtil.ShapeTextDoDefaultCopy(stringBuilder, c);
					}
					else
					{
						stringBuilder.Append('"');
					}
					break;
				case '‑':
					stringBuilder.Append('-');
					break;
				default:
					SSFUtil.ShapeTextDoDefaultCopy(stringBuilder, c);
					break;
				case '\r':
					break;
				}
			}
			if ((b & 0x40) > 0)
			{
				collapsedText = stringBuilder.ToString();
				stringBuilder.Clear();
				SSFUtil.CompactWhiteSpaces(collapsedText, stringBuilder);
			}
			return new TString(stringBuilder.ToString());
		}
	}

	internal FormulaToken Language(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = TUInt32.FromToken(args[0], context);
		if (formulaToken.IsError())
		{
			if (args[0].TokenType != TokenType.String)
			{
				return ErrorToken.Value;
			}
			try
			{
				CultureInfo cultureInfo = new CultureInfo(((TString)(object)args[0]).Value);
				return new TInt32(cultureInfo.LCID);
			}
			catch (CultureNotFoundException)
			{
				return ErrorToken.Value;
			}
			catch (ArgumentNullException)
			{
				return ErrorToken.Value;
			}
		}
		return formulaToken;
	}

	internal FormulaToken FormulaExists(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType != TokenType.CellRef)
		{
			return TBoolean.False;
		}
		FormulaBase formulaBase = context.VObject.RetrieveFormula(context.TreePath);
		if (formulaBase == null)
		{
			return TBoolean.False;
		}
		return TBoolean.True;
	}

	internal FormulaToken LocalFormulaExists(EntryContext context, params FormulaToken[] args)
	{
		FormulaToken formulaToken = args[0];
		if (formulaToken.TokenType != TokenType.CellRef)
		{
			return TBoolean.False;
		}
		FormulaBase formulaBase = context.VObject.RetrieveLocalFormula(context.TreePath);
		if (formulaBase == null)
		{
			return TBoolean.False;
		}
		return TBoolean.True;
	}

	internal FormulaToken CellIsThemed(EntryContext context, params FormulaToken[] args)
	{
		if (args.Length != 1)
		{
			return ErrorToken.NA;
		}
		if (args[0].TokenType == TokenType.Boolean)
		{
			return args[0];
		}
		return TBoolean.FromToken(args[0], context);
	}

	internal FormulaToken ThemeRestore(EntryContext context, params FormulaToken[] args)
	{
		return TByte.Zero;
	}

	internal FormulaToken Theme(EntryContext context, params FormulaToken[] args)
	{
		if (args.Length == 1)
		{
			if (args[0].TokenType == TokenType.Color)
			{
				Color baseColorForEvaluateColor = LegacySchemeManager.GetBaseColorForEvaluateColor(context);
				ColorHelper.RGBtoHSL(baseColorForEvaluateColor.R, baseColorForEvaluateColor.G, baseColorForEvaluateColor.B, out var _, out var sat, out var lum);
				Color value = TColor.ColorFromToken(args[0], context).Value;
				ColorHelper.RGBtoHSL(value.R, value.G, value.B, out var hue2, out var sat2, out var lum2);
				lum2 = ((sat2 != 0) ? ((byte)((double)(0.3f * (float)lum) + 83.99999856948853)) : lum);
				if (sat2 != 0 && sat != 0)
				{
					sat2 = sat;
					sat2 = checked((240 - sat2 <= 70) ? 240 : (sat2 + 70));
					sat2 = Math.Max(sat2, 120);
				}
				return new TColor(SSFUtil.HSLtoRGB(hue2, sat2, lum2));
			}
			if (args[0].TokenType == TokenType.String)
			{
				string value2 = ((TString)(object)args[0]).Value;
				if (string.IsNullOrEmpty(value2))
				{
					return TInt32.Zero;
				}
				return LegacySchemeManager.GetThemeValue(context, value2);
			}
			return ErrorToken.Value;
		}
		return ErrorToken.Value;
	}
}

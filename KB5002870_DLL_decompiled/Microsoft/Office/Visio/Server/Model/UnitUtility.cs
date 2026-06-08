using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.Model;

internal static class UnitUtility
{
	private static Dictionary<string, Unit> unitStringTable = CreateUnitStringTable();

	private static Dictionary<UnitCode, double> unitConversionTable = CreateUnitConversionTable();

	internal static bool IsMetric(EntryContext context)
	{
		if (context.VObject == null)
		{
			return true;
		}
		return context.VObject.OwnerDocument.Info.IsMetric;
	}

	internal static Unit ConvertDefaultUnit(Unit unit, VObject context)
	{
		VObject pageBase = Helper.GetPageBase(context);
		switch (unit.UnitCode)
		{
		case UnitCode.PageDFT:
			if (pageBase != null)
			{
				ValueToken valueToken2 = pageBase.RetrieveValueToken(PageProperties.PageScaleProperty.ValuePath);
				return valueToken2.Unit;
			}
			return Unit.Num;
		case UnitCode.NumDFT:
			if (pageBase != null)
			{
				ValueToken valueToken = pageBase.RetrieveValueToken(PageProperties.DrawingScaleProperty.ValuePath);
				return valueToken.Unit;
			}
			return Unit.Num;
		case UnitCode.AngDFT:
			return new Unit(UnitCode.AngDD);
		case UnitCode.DurDFT:
			return new Unit(UnitCode.EDay);
		case UnitCode.TypDFT:
			return new Unit(UnitCode.TypPT);
		default:
			return unit;
		}
	}

	internal static string GetUnitString(FormulaToken token, UnitLabel unitLabel, EntryContext context)
	{
		VisioCurrency currencyID = VisioCurrency.CYID_SYS;
		if (token.TokenType == TokenType.Currency)
		{
			currencyID = ((Currency)(object)token).CurrencyID;
		}
		if (token.Unit.UnitCode == UnitCode.Percent)
		{
			return "%";
		}
		if (token.IsUnitType())
		{
			return GetUnitString(token.Unit, unitLabel, currencyID, context);
		}
		return string.Empty;
	}

	internal static string GetUnitString(Unit unit, UnitLabel unitLabel, VisioCurrency currencyID, EntryContext context)
	{
		bool convertToLower = true;
		bool flag = IsMetric(context);
		string unitLabelString = GetUnitLabelString(unitLabel, ref convertToLower);
		string text;
		if (unit.UnitCode == UnitCode.Cy && currencyID > VisioCurrency.CYID_SYS && currencyID <= VisioCurrency.CYID_CSD)
		{
			text = GetCurrencyUnitString(unitLabel, currencyID, convertToLower, unitLabelString, context);
		}
		else
		{
			string text2 = ((!flag) ? string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
			{
				Enum.GetName(typeof(PTGTypeUnitsFormatting), unit.UnitCode),
				unitLabelString
			}) : string.Format(CultureInfo.InvariantCulture, "{0}_{1}_Metric", new object[2]
			{
				Enum.GetName(typeof(PTGTypeUnitsFormatting), unit.UnitCode),
				unitLabelString
			}));
			text = StringResourceManager.GetString(text2);
			if (text == null)
			{
				text = "";
			}
			if (convertToLower)
			{
				text = text.ToLowerInvariant();
			}
		}
		int num = unit.Dimension;
		if (unit.UnitCode == UnitCode.UnitTypeFirst || unit.UnitCode == UnitCode.Hectare)
		{
			num = unit.Dimension / 2;
		}
		if (num > 1)
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}^{1}", new object[2] { text, num });
		}
		return text;
	}

	private static string GetCurrencyUnitString(UnitLabel unitLabel, VisioCurrency currencyID, bool convertToLower, string unitLabelString, EntryContext context)
	{
		string text;
		if (unitLabel == UnitLabel.ShortLowercase || unitLabel == UnitLabel.ShortUppercase)
		{
			text = CurrencyUtility.GetCurrencySymbol(currencyID, context, Helper.GetCultureInfoForDocument(context).NumberFormat);
		}
		else
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
			{
				currencyID.ToString(),
				unitLabelString
			});
			text = StringResourceManager.GetString(text2);
		}
		if (unitLabel != UnitLabel.None && convertToLower)
		{
			text = text.ToLowerInvariant();
		}
		return text;
	}

	private static string GetUnitLabelString(UnitLabel unitLabel, ref bool convertToLower)
	{
		switch (unitLabel)
		{
		case UnitLabel.LongLowercase:
			convertToLower = true;
			return "Long";
		case UnitLabel.LongUppercase:
			convertToLower = false;
			return "Long";
		case UnitLabel.ShortLowercase:
			convertToLower = true;
			return "Short";
		case UnitLabel.ShortUppercase:
			convertToLower = false;
			return "Short";
		case UnitLabel.UniversalLowercase:
			convertToLower = true;
			return "Short";
		case UnitLabel.UniversalUppercase:
			convertToLower = false;
			return "Short";
		default:
			convertToLower = true;
			return string.Empty;
		}
	}

	internal static Unit ParseUnitString(string unitString)
	{
		if (SpecialStringId.DollarSymbol == Helper.GetSpecialStringId(unitString))
		{
			return new Unit(UnitCode.Cy, 1);
		}
		if (!unitStringTable.TryGetValue(unitString.ToUpper(CultureInfo.InvariantCulture), out var value))
		{
			value = new Unit(UnitCode.Inval, 0);
		}
		return value;
	}

	internal static Unit MakeCompoundUnit(Unit major, Unit minor)
	{
		UnitCode unitCode = major.UnitCode;
		UnitCode unitCode2 = minor.UnitCode;
		sbyte dimension = major.Dimension;
		if (dimension != 1 && dimension != 0)
		{
			unitCode = Unit2UnitDimensionOK(major);
		}
		else if (unitCode == UnitCode.Feet && (unitCode2 == UnitCode.Inches || unitCode2 == UnitCode.InchFrac))
		{
			unitCode = UnitCode.FeetInches;
		}
		else if (unitCode == UnitCode.TypPI && (unitCode2 == UnitCode.TypPT || unitCode2 == UnitCode.None))
		{
			unitCode = UnitCode.TypPP;
		}
		else if (unitCode == UnitCode.TypCI && (unitCode2 == UnitCode.TypDI || unitCode2 == UnitCode.None))
		{
			unitCode = UnitCode.TypCD;
		}
		else if (unitCode == UnitCode.AngDD && (unitCode2 == UnitCode.AngMin || unitCode2 == UnitCode.AngSec))
		{
			unitCode = UnitCode.AngDMS;
		}
		else if (unitCode == UnitCode.AngMin && (unitCode2 == UnitCode.AngSec || unitCode2 == UnitCode.Inval))
		{
			unitCode = UnitCode.AngDMS;
		}
		else if (unitCode == UnitCode.AngSec && unitCode2 == UnitCode.Inval)
		{
			unitCode = UnitCode.AngDMS;
		}
		return new Unit(unitCode, dimension);
	}

	internal static UnitCode Unit2UnitDimensionOK(Unit unit)
	{
		if (unit.Dimension == 1 || unit.Dimension == 0)
		{
			return unit.UnitCode;
		}
		switch (unit.UnitCode)
		{
		case UnitCode.InchFrac:
			return UnitCode.Inches;
		case UnitCode.MileFrac:
			return UnitCode.Miles;
		case UnitCode.FeetInches:
			return UnitCode.Feet;
		case UnitCode.TypPP:
			return UnitCode.TypPI;
		case UnitCode.TypCD:
			return UnitCode.TypCI;
		case UnitCode.AngDMS:
		case UnitCode.AngMin:
		case UnitCode.AngSec:
			return UnitCode.AngDD;
		default:
			return unit.UnitCode;
		}
	}

	internal static void AdjustMinorUnit(Unit major, ref Unit minor)
	{
		if (major.UnitCode == UnitCode.AngDD || major.UnitCode == UnitCode.AngDMS)
		{
			if (minor.UnitCode == UnitCode.Feet)
			{
				minor.UnitCode = UnitCode.AngMin;
				minor.Dimension = 1;
			}
			else if (minor.UnitCode == UnitCode.Inches)
			{
				minor.UnitCode = UnitCode.AngSec;
				minor.Dimension = 1;
			}
		}
		if (major.UnitCode == UnitCode.AngMin && minor.UnitCode == UnitCode.Inches)
		{
			minor.UnitCode = UnitCode.AngSec;
			minor.Dimension = 1;
		}
		switch (major.UnitCode)
		{
		case UnitCode.Feet:
			if (minor.UnitCode == UnitCode.None)
			{
				minor.UnitCode = UnitCode.Inches;
				minor.Dimension = 1;
			}
			else if (minor.UnitCode != UnitCode.InchFrac && minor.UnitCode != UnitCode.Inches)
			{
				minor.UnitCode = UnitCode.None;
				minor.Dimension = 0;
			}
			break;
		case UnitCode.TypPI:
			if (minor.UnitCode == UnitCode.None)
			{
				minor.UnitCode = UnitCode.TypPT;
				minor.Dimension = 1;
			}
			else if (minor.UnitCode != UnitCode.TypPT)
			{
				minor.UnitCode = UnitCode.None;
				minor.Dimension = 0;
			}
			break;
		case UnitCode.TypCI:
			if (minor.UnitCode == UnitCode.None)
			{
				minor.UnitCode = UnitCode.TypDI;
				minor.Dimension = 1;
			}
			else if (minor.UnitCode != UnitCode.TypDI)
			{
				minor.UnitCode = UnitCode.None;
				minor.Dimension = 0;
			}
			break;
		case UnitCode.AngDD:
		case UnitCode.AngDMS:
			if (minor.UnitCode == UnitCode.None)
			{
				minor.UnitCode = UnitCode.AngMin;
				minor.Dimension = 1;
			}
			else if (minor.UnitCode != UnitCode.AngMin && minor.UnitCode != UnitCode.AngSec)
			{
				minor.UnitCode = UnitCode.None;
				minor.Dimension = 0;
			}
			break;
		case UnitCode.AngMin:
			if (minor.UnitCode == UnitCode.None)
			{
				minor.UnitCode = UnitCode.AngSec;
				minor.Dimension = 1;
			}
			else if (minor.UnitCode != UnitCode.AngSec)
			{
				minor.UnitCode = UnitCode.None;
				minor.Dimension = 0;
			}
			break;
		}
	}

	internal static void AdjustFractionalUnit(ref Unit unit)
	{
		switch (unit.UnitCode)
		{
		case UnitCode.Num:
			unit.UnitCode = UnitCode.NumFrac;
			break;
		case UnitCode.Inches:
			unit.UnitCode = UnitCode.InchFrac;
			break;
		case UnitCode.Miles:
			unit.UnitCode = UnitCode.MileFrac;
			break;
		}
	}

	internal static double ConvertUnitValue(FormulaToken tokenToConvert, Unit dstUnit, EntryContext context)
	{
		if (tokenToConvert.TokenType == TokenType.CellRef)
		{
			tokenToConvert = ((CellRefToken)tokenToConvert).DerefToken(context);
		}
		double value = TDouble.ValueFromToken(tokenToConvert, context).Value;
		double tokenValueIU = ConvertToInternalUnits(value, tokenToConvert.Unit);
		return ConvertFromInternalUnits(tokenValueIU, dstUnit);
	}

	internal static double ConvertUnitValue(FormulaToken tokenToConvert, Unit srcUnit, Unit dstUnit, EntryContext context)
	{
		if (tokenToConvert.TokenType == TokenType.CellRef)
		{
			tokenToConvert = ((CellRefToken)tokenToConvert).DerefToken(context);
		}
		double value = TDouble.ValueFromToken(tokenToConvert, context).Value;
		double tokenValueIU = value;
		if (!tokenToConvert.Unit.IsUnitType() && !tokenToConvert.IsCurrency() && srcUnit.IsUnitType())
		{
			tokenValueIU = ConvertToInternalUnits(value, srcUnit);
		}
		return ConvertFromInternalUnits(tokenValueIU, dstUnit);
	}

	internal static double ConvertToInternalUnits(double value, Unit unit)
	{
		double result = value;
		if (unit.UnitCode == UnitCode.Percent || unit.IsUnitType())
		{
			double num = GetConversionFactor(unit);
			if (unit.Dimension != 1)
			{
				num = Math.Pow(num, unit.Dimension);
			}
			result = value * num;
		}
		return result;
	}

	internal static double ConvertFromInternalUnits(double tokenValueIU, Unit unit)
	{
		double result = tokenValueIU;
		if (unit.UnitCode == UnitCode.Percent || unit.IsUnitType())
		{
			double num = ((unit.Dimension == 1) ? GetConversionFactor(unit) : Math.Pow(GetConversionFactor(unit), unit.Dimension));
			result = ((num == 1.0) ? tokenValueIU : (tokenValueIU / num));
		}
		return result;
	}

	internal static double GetConversionFactor(Unit unit)
	{
		double value = 1.0;
		if (!unitConversionTable.TryGetValue(unit.UnitCode, out value))
		{
			value = 1.0;
		}
		return value;
	}

	private static Dictionary<UnitCode, double> CreateUnitConversionTable()
	{
		unitConversionTable = new Dictionary<UnitCode, double>();
		unitConversionTable.Add(UnitCode.UnitTypeFirst, 2504.52390685335);
		unitConversionTable.Add(UnitCode.Hectare, 3937.0078740157483);
		unitConversionTable.Add(UnitCode.EWeek, 7.0);
		unitConversionTable.Add(UnitCode.EDay, 1.0);
		unitConversionTable.Add(UnitCode.EHour, 1.0 / 24.0);
		unitConversionTable.Add(UnitCode.EMin, 0.0006944444444444445);
		unitConversionTable.Add(UnitCode.ESec, 1.1574074074074073E-05);
		unitConversionTable.Add(UnitCode.TypPP, 1.0 / 6.0);
		unitConversionTable.Add(UnitCode.TypPT, 1.0 / 72.0);
		unitConversionTable.Add(UnitCode.TypPI, 1.0 / 6.0);
		unitConversionTable.Add(UnitCode.TypCD, 45.0 / 254.0);
		unitConversionTable.Add(UnitCode.TypDI, 0.014763779527559055);
		unitConversionTable.Add(UnitCode.TypCI, 45.0 / 254.0);
		unitConversionTable.Add(UnitCode.Inches, 1.0);
		unitConversionTable.Add(UnitCode.Feet, 12.0);
		unitConversionTable.Add(UnitCode.FeetInches, 12.0);
		unitConversionTable.Add(UnitCode.Miles, 63360.0);
		unitConversionTable.Add(UnitCode.Centimeters, 0.39370078740157477);
		unitConversionTable.Add(UnitCode.Millimeters, 0.03937007874015748);
		unitConversionTable.Add(UnitCode.Meters, 39.37007874015748);
		unitConversionTable.Add(UnitCode.Kilometers, 39370.07874015748);
		unitConversionTable.Add(UnitCode.InchFrac, 1.0);
		unitConversionTable.Add(UnitCode.MileFrac, 63360.0);
		unitConversionTable.Add(UnitCode.Yards, 36.0);
		unitConversionTable.Add(UnitCode.NMiles, 72913.38582677166);
		unitConversionTable.Add(UnitCode.AngDD, Math.PI / 180.0);
		unitConversionTable.Add(UnitCode.AngDMS, Math.PI / 180.0);
		unitConversionTable.Add(UnitCode.AngRad, 1.0);
		unitConversionTable.Add(UnitCode.AngMin, 0.0002908882086657216);
		unitConversionTable.Add(UnitCode.AngSec, 4.84813681109536E-06);
		unitConversionTable.Add(UnitCode.Percent, 0.01);
		return unitConversionTable;
	}

	private static Dictionary<string, Unit> CreateUnitStringTable()
	{
		unitStringTable = new Dictionary<string, Unit>();
		unitStringTable.Add("DFT", new Unit(UnitCode.TypDFT, 1));
		unitStringTable.Add("DT", new Unit(UnitCode.TypDFT, 1));
		unitStringTable.Add("DFA", new Unit(UnitCode.AngDFT, 1));
		unitStringTable.Add("DA", new Unit(UnitCode.AngDFT, 1));
		unitStringTable.Add("DFL", new Unit(UnitCode.NumDFT, 1));
		unitStringTable.Add("DL", new Unit(UnitCode.NumDFT, 1));
		unitStringTable.Add("DFP", new Unit(UnitCode.PageDFT, 1));
		unitStringTable.Add("DP", new Unit(UnitCode.PageDFT, 1));
		unitStringTable.Add("DE", new Unit(UnitCode.DurDFT, 1));
		unitStringTable.Add("IN", new Unit(UnitCode.Inches, 1));
		unitStringTable.Add("FT", new Unit(UnitCode.Feet, 1));
		unitStringTable.Add("YD", new Unit(UnitCode.Yards, 1));
		unitStringTable.Add("MI", new Unit(UnitCode.Miles, 1));
		unitStringTable.Add("NM", new Unit(UnitCode.NMiles, 1));
		unitStringTable.Add("MM", new Unit(UnitCode.Millimeters, 1));
		unitStringTable.Add("CM", new Unit(UnitCode.Centimeters, 1));
		unitStringTable.Add("M", new Unit(UnitCode.Meters, 1));
		unitStringTable.Add("KM", new Unit(UnitCode.Kilometers, 1));
		unitStringTable.Add("P", new Unit(UnitCode.TypPI, 1));
		unitStringTable.Add("PT", new Unit(UnitCode.TypPT, 1));
		unitStringTable.Add("C", new Unit(UnitCode.TypCI, 1));
		unitStringTable.Add("D", new Unit(UnitCode.TypDI, 1));
		unitStringTable.Add("RAD", new Unit(UnitCode.AngRad, 1));
		unitStringTable.Add("DEG", new Unit(UnitCode.AngDD, 1));
		unitStringTable.Add("°", new Unit(UnitCode.AngDMS, 1));
		unitStringTable.Add("'", new Unit(UnitCode.AngMin, 1));
		unitStringTable.Add("\"", new Unit(UnitCode.AngSec, 1));
		unitStringTable.Add("AD", new Unit(UnitCode.AngDMS, 1));
		unitStringTable.Add("AM", new Unit(UnitCode.AngMin, 1));
		unitStringTable.Add("AS", new Unit(UnitCode.AngSec, 1));
		unitStringTable.Add("DATE", new Unit(UnitCode.Date, 1));
		unitStringTable.Add("%", new Unit(UnitCode.Percent, 1));
		unitStringTable.Add("IN_F", new Unit(UnitCode.InchFrac, 1));
		unitStringTable.Add("MI_F", new Unit(UnitCode.MileFrac, 1));
		unitStringTable.Add("EW", new Unit(UnitCode.EWeek, 1));
		unitStringTable.Add("ED", new Unit(UnitCode.EDay, 1));
		unitStringTable.Add("EH", new Unit(UnitCode.EHour, 1));
		unitStringTable.Add("EM", new Unit(UnitCode.EMin, 1));
		unitStringTable.Add("ES", new Unit(UnitCode.ESec, 1));
		unitStringTable.Add("NOCAST", new Unit(UnitCode.NoCast, 0));
		unitStringTable.Add("F_I", new Unit(UnitCode.FeetInches, 1));
		unitStringTable.Add("FEET/INCH", new Unit(UnitCode.FeetInches, 1));
		unitStringTable.Add("PICAPOINTS", new Unit(UnitCode.TypPP, 1));
		unitStringTable.Add("CICERO/DIDOT", new Unit(UnitCode.TypCD, 1));
		unitStringTable.Add("SQ IN", new Unit(UnitCode.Inches, 2));
		unitStringTable.Add("SQ FT", new Unit(UnitCode.Feet, 2));
		unitStringTable.Add("SQ YD", new Unit(UnitCode.Yards, 2));
		unitStringTable.Add("SQ MI", new Unit(UnitCode.Miles, 2));
		unitStringTable.Add("ACRE", new Unit(UnitCode.UnitTypeFirst, 2));
		unitStringTable.Add("HA", new Unit(UnitCode.Hectare, 2));
		unitStringTable.Add("SQ MM", new Unit(UnitCode.Millimeters, 2));
		unitStringTable.Add("SQ CM", new Unit(UnitCode.Centimeters, 2));
		unitStringTable.Add("SQ M", new Unit(UnitCode.Meters, 2));
		unitStringTable.Add("SQ KM", new Unit(UnitCode.Kilometers, 2));
		unitStringTable.Add("WID", new Unit(UnitCode.PctWid, 1));
		unitStringTable.Add("HGT", new Unit(UnitCode.PctHgt, 1));
		return unitStringTable;
	}
}

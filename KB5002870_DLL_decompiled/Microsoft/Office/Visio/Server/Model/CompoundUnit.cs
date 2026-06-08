using System;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class CompoundUnit
{
	private UnitCode unit;

	private double value;

	private UnitLabel unitLabel;

	private string formatString;

	private EntryContext context;

	private string strval;

	private CultureInfo cultureInfo;

	private bool isEscFormat;

	internal CompoundUnit(UnitCode u, double d, UnitLabel l, EntryContext context, string formatString, CultureInfo culture, bool isEscFormat)
	{
		unit = u;
		value = d;
		unitLabel = l;
		this.context = context;
		this.formatString = formatString;
		cultureInfo = culture;
		this.isEscFormat = isEscFormat;
		Reduce();
	}

	public static bool IsCompoundUnit(UnitCode u)
	{
		switch (u)
		{
		case UnitCode.TypPP:
		case UnitCode.TypCD:
		case UnitCode.FeetInches:
		case UnitCode.AngDMS:
			return true;
		default:
			return false;
		}
	}

	public override string ToString()
	{
		return strval;
	}

	private void Reduce()
	{
		UnitCode majorUnitCode = UnitCode.None;
		UnitCode minorUnitCode = UnitCode.None;
		GetMajorMinorUnitCode(ref majorUnitCode, ref minorUnitCode);
		value = UnitUtility.ConvertFromInternalUnits(value, new Unit(majorUnitCode));
		string text = UnitUtility.GetUnitString(new Unit(majorUnitCode), unitLabel, VisioCurrency.CYID_SYS, context);
		string text2 = UnitUtility.GetUnitString(new Unit(minorUnitCode), unitLabel, VisioCurrency.CYID_SYS, context);
		switch (unit)
		{
		case UnitCode.FeetInches:
		{
			if (unitLabel != UnitLabel.None && isEscFormat)
			{
				text = "'";
				text2 = "\"";
			}
			double num = Math.Truncate(value);
			double num3 = 12.0 * (value - num);
			string minorFormattedString = GetMinorFormattedString(text2, num3);
			strval = string.Format(cultureInfo, "{0} {1} {2}", new object[3] { num, text, minorFormattedString });
			break;
		}
		case UnitCode.TypPP:
		case UnitCode.TypCD:
		{
			text2 = string.Empty;
			double num = Math.Truncate(value);
			double num3 = 12.0 * (value - num);
			string minorFormattedString = GetMinorFormattedString(text2, num3);
			strval = string.Format(cultureInfo, "{0} {1} {2}", new object[3] { num, text, minorFormattedString });
			break;
		}
		case UnitCode.AngDMS:
		{
			string unitString = UnitUtility.GetUnitString(new Unit(UnitCode.AngSec), unitLabel, VisioCurrency.CYID_SYS, context);
			double num = Math.Truncate(value);
			double num2 = 60.0 * (value - num);
			double num3 = Math.Truncate(num2);
			double num4 = 60.0 * (num2 - num3);
			if (Helper.IsFuzzyEqual(num4, 60.0))
			{
				num3 += 1.0;
				num4 = 0.0;
			}
			string minorFormattedString = GetMinorFormattedString(unitString, num4);
			strval = string.Format(cultureInfo, "{0} {1} {2} {3} {4}", num, text, num3, text2, minorFormattedString);
			break;
		}
		default:
		{
			text = UnitUtility.GetUnitString(new Unit(unit), unitLabel, VisioCurrency.CYID_SYS, context);
			double num = value;
			strval = string.Format(cultureInfo, "{0} {1}", new object[2] { num, text });
			break;
		}
		}
	}

	private string GetMinorFormattedString(string minorUnit, double minorValue)
	{
		if (Fraction.IsFractionalFormat(formatString))
		{
			Fraction fraction = new Fraction(minorValue, formatString, cultureInfo);
			return fraction.ToString() + " " + minorUnit;
		}
		return string.Format(cultureInfo, formatString, new object[2] { minorValue, minorUnit });
	}

	private void GetMajorMinorUnitCode(ref UnitCode majorUnitCode, ref UnitCode minorUnitCode)
	{
		switch (unit)
		{
		case UnitCode.FeetInches:
			majorUnitCode = UnitCode.Feet;
			minorUnitCode = UnitCode.Inches;
			break;
		case UnitCode.TypPP:
			majorUnitCode = UnitCode.TypPI;
			minorUnitCode = UnitCode.TypPT;
			break;
		case UnitCode.TypCD:
			majorUnitCode = UnitCode.TypCI;
			minorUnitCode = UnitCode.TypDI;
			break;
		case UnitCode.AngDMS:
			majorUnitCode = UnitCode.AngDMS;
			minorUnitCode = UnitCode.AngMin;
			break;
		default:
			majorUnitCode = unit;
			break;
		}
	}
}

using System;
using System.Globalization;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class CompoundUnit
{
	private PTGTypeUnitsFormatting unit;

	private double value;

	private UnitLabel unitLabel;

	private string formatString;

	private bool isMetric;

	private string strval;

	private CultureInfo cultureInfo;

	internal CompoundUnit(PTGTypeUnitsFormatting u, double d, UnitLabel l, bool isMetric, string formatString, CultureInfo culture)
	{
		unit = u;
		value = d;
		unitLabel = l;
		this.isMetric = isMetric;
		this.formatString = formatString;
		cultureInfo = culture;
		Reduce();
	}

	public static bool IsCompoundUnit(PTGTypeUnitsFormatting u)
	{
		switch (u)
		{
		case PTGTypeUnitsFormatting.ptgTypPP:
		case PTGTypeUnitsFormatting.ptgTypCD:
		case PTGTypeUnitsFormatting.ptgNumFI:
		case PTGTypeUnitsFormatting.ptgAngDMS:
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
		switch (unit)
		{
		case PTGTypeUnitsFormatting.ptgNumFI:
		{
			string unitString = DataFormatter.GetUnitString(PTGTypeUnitsFormatting.ptgNumF, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			string unitString2 = DataFormatter.GetUnitString(PTGTypeUnitsFormatting.ptgNumI, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			double num = Math.Truncate(value);
			double num3 = 12.0 * (value - num);
			string text = string.Format(cultureInfo, formatString, new object[2] { num3, unitString2 });
			strval = string.Format(cultureInfo, "{0} {1} {2}", new object[3] { num, unitString, text });
			break;
		}
		case PTGTypeUnitsFormatting.ptgTypPP:
		{
			string unitString = DataFormatter.GetUnitString(PTGTypeUnitsFormatting.ptgTypPI, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			string unitString2 = DataFormatter.GetUnitString(PTGTypeUnitsFormatting.ptgTypPT, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			double num = Math.Truncate(value);
			double num3 = 12.0 * (value - num);
			strval = string.Format(cultureInfo, "{0} {1} {2} {3}", num, unitString, num3, unitString2);
			break;
		}
		case PTGTypeUnitsFormatting.ptgTypCD:
		{
			string unitString = DataFormatter.GetUnitString(PTGTypeUnitsFormatting.ptgTypCI, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			string unitString2 = DataFormatter.GetUnitString(PTGTypeUnitsFormatting.ptgTypDI, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			double num = Math.Truncate(value);
			double num3 = 12.0 * (value - num);
			strval = string.Format(cultureInfo, "{0} {1} {2} {3}", num, unitString, num3, unitString2);
			break;
		}
		case PTGTypeUnitsFormatting.ptgAngDMS:
		{
			string unitString = DataFormatter.GetUnitString(PTGTypeUnitsFormatting.ptgAngDMS, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			string unitString2 = DataFormatter.GetUnitString(PTGTypeUnitsFormatting.ptgAngMin, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			string unitString3 = DataFormatter.GetUnitString(PTGTypeUnitsFormatting.ptgAngSec, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			double num = Math.Truncate(value);
			double num2 = 60.0 * (value - num);
			double num3 = Math.Truncate(num2);
			double num4 = 60.0 * (num2 - num3);
			num4 = Math.Round(num4, 2);
			if (num4 == 60.0)
			{
				num3 += 1.0;
				num4 = 0.0;
			}
			strval = string.Format(cultureInfo, "{0} {1} {2} {3} {4:0.00} {5}", num, unitString, num3, unitString2, num4, unitString3);
			break;
		}
		default:
		{
			string unitString = DataFormatter.GetUnitString(unit, unitLabel, VisioCurrency.CYID_SYS, isMetric);
			double num = value;
			strval = string.Format(cultureInfo, "{0} {1}", new object[2] { num, unitString });
			break;
		}
		}
	}
}

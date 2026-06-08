using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal class NumberFormatter
{
	internal const string DefaultNumberFormat = "0.####";

	internal const string DefaultNetNumberFormat = "{0:0.####} {1}";

	internal const string DefaultScientificNumberFormat = "0.####e0";

	private const string NumberFormatChars = "#0";

	internal static string Format(FormulaToken token, string format, Unit dstUnit, CultureInfo cultureInfo, bool isEscFmt, EntryContext context)
	{
		UnitLabel unitLabel = UnitLabel.UniversalLowercase;
		string text = "";
		Result<double> result = TDouble.ValueFromToken(token, context);
		if (result.ErrorCode != ErrorCode.NoError)
		{
			return string.Empty;
		}
		double value = result.Value;
		if (IsInScientificFormatRange(value))
		{
			return value.ToString("0.####e0", Helper.GetCultureInfoForDocument(context));
		}
		if (string.IsNullOrEmpty(format))
		{
			format = "{0:0.####} {1}";
		}
		else
		{
			if (!dstUnit.IsUnitType)
			{
				dstUnit = token.Unit;
			}
			format = ConvertVisioNumberformatToNetFormat(format, out unitLabel);
		}
		if (unitLabel != UnitLabel.None)
		{
			text = UnitUtility.GetUnitString(token, unitLabel, context);
		}
		dstUnit.UnitCode = UnitUtility.Unit2UnitDimensionOK(dstUnit);
		if (CompoundUnit.IsCompoundUnit(dstUnit.UnitCode))
		{
			value = UnitUtility.ConvertToInternalUnits(value, dstUnit);
			CompoundUnit compoundUnit = new CompoundUnit(dstUnit.UnitCode, value, unitLabel, context, format, cultureInfo, isEscFmt);
			return compoundUnit.ToString().Trim();
		}
		string text2;
		if (Fraction.IsFractionalFormat(format))
		{
			Fraction fraction = new Fraction(value, format, cultureInfo);
			text2 = fraction.ToString() + " " + text;
		}
		else
		{
			text2 = string.Format(cultureInfo, format, new object[2] { value, text });
		}
		return text2.Trim();
	}

	internal static bool IsNumberFormatString(string formatStr)
	{
		char[] anyOf = "#0".ToCharArray();
		return formatStr.IndexOfAny(anyOf) >= 0;
	}

	internal static bool IsInScientificFormatRange(double value)
	{
		if (!(value > 999999999999999.0))
		{
			return value < -999999999999999.0;
		}
		return true;
	}

	private static string ConvertVisioNumberformatToNetFormat(string formatStr, out UnitLabel unitLabel)
	{
		formatStr = ConvertVisioScientificFormatToNetFormat(formatStr);
		unitLabel = UnitLabel.UniversalLowercase;
		char[] anyOf = new char[2] { 'u', 'U' };
		char[] anyOf2 = new char[4] { '0', '#', '.', ',' };
		int num = formatStr.IndexOfAny(anyOf);
		int num2 = formatStr.IndexOfAny(anyOf2);
		if (num2 < 0)
		{
			return "{0:0.####} {1}";
		}
		if (num < 0)
		{
			unitLabel = UnitLabel.None;
			string text = "{0:";
			text += formatStr;
			return text + "}";
		}
		int num3 = 0;
		int i = num;
		bool flag = formatStr[num] == 'u';
		checked
		{
			for (; i < formatStr.Length; i++)
			{
				if (formatStr[i] == 'U' || formatStr[i] == 'u')
				{
					num3++;
				}
			}
			if (num3 >= 3)
			{
				unitLabel = (flag ? UnitLabel.UniversalLowercase : UnitLabel.UniversalUppercase);
			}
			else if (num3 == 2)
			{
				unitLabel = (flag ? UnitLabel.LongLowercase : UnitLabel.LongUppercase);
			}
			else
			{
				unitLabel = ((!flag) ? UnitLabel.ShortUppercase : UnitLabel.ShortLowercase);
			}
			string text;
			if (num2 < num)
			{
				text = formatStr.Substring(0, num2);
				text += "{0:";
				text += formatStr.Substring(num2, num - num2);
				text += "}";
				text += "{1}";
				return text + formatStr.Substring(num + num3);
			}
			text = formatStr.Substring(0, num);
			text += "{1}";
			text += formatStr.Substring(num + num3, num2 - (num + num3));
			text += "{0:";
			text += formatStr.Substring(num2);
			return text + "}";
		}
	}

	private static string ConvertVisioScientificFormatToNetFormat(string formatStr)
	{
		char[] anyOf = new char[2] { 'e', 'E' };
		int num = -1;
		checked
		{
			if ((num = formatStr.IndexOfAny(anyOf)) >= 0)
			{
				char[] anyOf2 = new char[2] { '+', '-' };
				int num2 = formatStr.IndexOfAny(anyOf2, num);
				if (num2 == num + 1)
				{
					string text = formatStr.Substring(0, num2 + 1);
					string text2 = formatStr.Substring(num2 + 1, formatStr.Length - num2 - 1);
					text2 = text2.Replace('#', '0');
					formatStr = text + text2;
				}
			}
			return formatStr;
		}
	}
}

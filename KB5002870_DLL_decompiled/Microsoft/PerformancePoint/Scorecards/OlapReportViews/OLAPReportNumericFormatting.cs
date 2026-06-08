using System;
using System.Globalization;
using System.Text;
using Microsoft.PerformancePoint.Scorecards.Formatting;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

public class OLAPReportNumericFormatting
{
	private readonly INumericFormatProperties _formatProps;

	private readonly NumberFormatInfo _numberFormatter;

	private readonly string _formatString;

	public OLAPReportNumericFormatting(INumericFormatProperties formatProps)
	{
		if (formatProps == null)
		{
			throw new ArgumentNullException("formatProps");
		}
		_formatProps = formatProps;
		_numberFormatter = (NumberFormatInfo)CultureInfo.CurrentCulture.NumberFormat.Clone();
		if (CultureInfo.CurrentCulture.TwoLetterISOLanguageName == "en")
		{
			_numberFormatter.PercentPositivePattern = 1;
		}
		_formatString = generateGridValueFormatString();
	}

	public string FormatValue(object value, string defaultFormattedValue)
	{
		if (_formatProps.FormatType == FormatType.Default)
		{
			return defaultFormattedValue;
		}
		if (value == null)
		{
			return "";
		}
		if (value.GetType() == typeof(string))
		{
			return (string)value;
		}
		bool flag = false;
		bool flag2 = false;
		object obj = null;
		NumberFormatInfo numberFormatInfo = null;
		if (value.GetType() == typeof(double))
		{
			double num = (double)value;
			flag2 = num == 0.0;
			flag = num < 0.0;
			num = ((_formatProps.FormatType == FormatType.Percentage) ? (num * 100.0) : num);
			obj = Math.Abs(num);
		}
		else if (value.GetType() == typeof(int))
		{
			int num2 = (int)value;
			flag2 = num2 == 0;
			flag = num2 < 0;
			num2 = ((_formatProps.FormatType == FormatType.Percentage) ? (num2 * 100) : num2);
			obj = Math.Abs(num2);
		}
		else if (value.GetType() == typeof(short))
		{
			short num3 = (short)value;
			flag2 = num3 == 0;
			flag = num3 < 0;
			num3 = (short)((_formatProps.FormatType == FormatType.Percentage) ? (num3 * 100) : num3);
			obj = Math.Abs(num3);
		}
		else if (value.GetType() == typeof(long))
		{
			long num4 = (long)value;
			flag2 = num4 == 0;
			flag = num4 < 0;
			num4 = ((_formatProps.FormatType == FormatType.Percentage) ? (num4 * 100) : num4);
			obj = Math.Abs(num4);
		}
		else if (value.GetType() == typeof(uint))
		{
			uint num5 = (uint)value;
			flag2 = num5 == 0;
			flag = false;
			num5 = (ushort)((_formatProps.FormatType == FormatType.Percentage) ? (num5 * 100) : num5);
			obj = num5;
		}
		else if (value.GetType() == typeof(ushort))
		{
			ushort num6 = (ushort)value;
			flag2 = num6 == 0;
			flag = false;
			num6 = (ushort)((_formatProps.FormatType == FormatType.Percentage) ? (num6 * 100) : num6);
			obj = num6;
		}
		else if (value.GetType() == typeof(ulong))
		{
			ulong num7 = (ulong)value;
			flag2 = num7 == 0;
			flag = false;
			num7 = ((_formatProps.FormatType == FormatType.Percentage) ? (num7 * 100) : num7);
			obj = num7;
		}
		else if (value.GetType() == typeof(decimal))
		{
			decimal num8 = (decimal)value;
			flag2 = num8 == 0m;
			flag = num8 < 0m;
			num8 = ((_formatProps.FormatType == FormatType.Percentage) ? (num8 * 100m) : num8);
			obj = Math.Abs(num8);
		}
		else if (value.GetType() == typeof(float))
		{
			float num9 = (float)value;
			flag2 = num9 == 0f;
			flag = num9 < 0f;
			num9 = ((_formatProps.FormatType == FormatType.Percentage) ? (num9 * 100f) : num9);
			obj = Math.Abs(num9);
		}
		if (flag2 && _formatProps.ShowZeroAs != null && _formatProps.ShowZeroAs.Length > 0)
		{
			return _formatProps.ShowZeroAs;
		}
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		if (flag)
		{
			switch (_formatProps.NegativeSymbol)
			{
			case FormatNegativeSymbol.NegativeSign:
				if (_formatProps.FormatType == FormatType.Currency)
				{
					switch (_numberFormatter.CurrencyNegativePattern)
					{
					case 0:
					case 1:
					case 5:
					case 8:
					case 9:
						text = "-";
						break;
					case 2:
					case 12:
						text3 = "-";
						break;
					case 6:
					case 13:
						text4 = "-";
						break;
					case 3:
					case 7:
					case 10:
					case 11:
						text2 = "-";
						break;
					}
				}
				else if (_formatProps.FormatType == FormatType.Percentage)
				{
					switch (_numberFormatter.PercentNegativePattern)
					{
					case 0:
					case 1:
					case 2:
					case 7:
						text = "-";
						break;
					case 3:
					case 10:
						text3 = "-";
						break;
					case 5:
					case 11:
						text4 = "-";
						break;
					case 4:
					case 6:
					case 8:
					case 9:
						text2 = "-";
						break;
					}
				}
				else
				{
					text = "-";
				}
				break;
			case FormatNegativeSymbol.Parenthesis:
				text = "(";
				text2 = ")";
				break;
			}
		}
		if (_formatProps.FormatType == FormatType.Currency)
		{
			numberFormatInfo = _numberFormatter.Clone() as NumberFormatInfo;
			if (numberFormatInfo != null)
			{
				numberFormatInfo.NumberGroupSeparator = _numberFormatter.CurrencyGroupSeparator;
				numberFormatInfo.NumberDecimalSeparator = _numberFormatter.CurrencyDecimalSeparator;
			}
		}
		return string.Format(numberFormatInfo ?? _numberFormatter, _formatString, text, text3, obj, text4, text2);
	}

	private string generateGridValueFormatString()
	{
		string text = encodeString(_formatProps.AdditionalTextLeft);
		string text2 = encodeString(_formatProps.AdditionalTextRight);
		string text3 = "";
		string text4 = "";
		if (_formatProps.FormatType == FormatType.Currency)
		{
			switch (_numberFormatter.CurrencyPositivePattern)
			{
			case 0:
				text3 = encodeString(_formatProps.CurrencySymbol);
				break;
			case 1:
				text4 = encodeString(_formatProps.CurrencySymbol);
				break;
			case 2:
				text3 = encodeString(_formatProps.CurrencySymbol) + " ";
				break;
			case 3:
				text4 = " " + encodeString(_formatProps.CurrencySymbol);
				break;
			}
		}
		if (_formatProps.FormatType == FormatType.Percentage)
		{
			switch (_numberFormatter.PercentPositivePattern)
			{
			case 0:
				text4 = " " + _numberFormatter.PercentSymbol;
				break;
			case 1:
				text4 = _numberFormatter.PercentSymbol;
				break;
			case 2:
				text3 = _numberFormatter.PercentSymbol;
				break;
			case 3:
				text3 = _numberFormatter.PercentSymbol + " ";
				break;
			}
		}
		string text5 = ((!_formatProps.UseThousandsSeparator) ? "f" : "n");
		text5 += _formatProps.DecimalPlaces;
		return string.Format(CultureInfo.InvariantCulture, "{0}{{0}}{1}{{1}}{{2:{2}}}{{3}}{3}{{4}}{4}", text, text3, text5, text4, text2);
	}

	private static string encodeString(string stringToEncode)
	{
		if (string.IsNullOrEmpty(stringToEncode))
		{
			return stringToEncode;
		}
		StringBuilder stringBuilder = new StringBuilder(stringToEncode.Length);
		foreach (char c in stringToEncode)
		{
			switch (c)
			{
			case '{':
				stringBuilder.Append("{{");
				break;
			case '}':
				stringBuilder.Append("}}");
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		return stringBuilder.ToString();
	}
}

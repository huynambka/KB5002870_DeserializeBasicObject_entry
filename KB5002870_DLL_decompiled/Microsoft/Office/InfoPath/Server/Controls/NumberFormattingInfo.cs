using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class NumberFormattingInfo : FormattingInfo, IBinarySerializable
{
	internal enum Mode
	{
		Unknown = -1,
		Number = 1,
		Percentage = 2,
		Currency = 3,
		None = 4
	}

	private static readonly string[] NegativeCurrencyFormats = new string[16]
	{
		"({0}{1})", "-{0}{1}", "{0}-{1}", "{0}{1}-", "({1}{0})", "-{1}{0}", "{1}-{0}", "{1}{0}-", "-{1} {0}", "-{0} {1}",
		"{1} {0}-", "{0} {1}-", "{0} -{1}", "{1}- {0}", "({0} {1})", "({1} {0})"
	};

	private static readonly string[] PositiveCurrencyFormats = new string[4] { "{0}{1}", "{1}{0}", "{0} {1}", "{1} {0}" };

	private static readonly string[] NegativeNumberFormats = new string[5] { "({0})", "-{0}", "- {0}", "{0}-", "{0} -" };

	private static readonly Regex[] negativeValuePatterns = new Regex[3]
	{
		new Regex("^\\s*\\(\\s*(.*)\\s*\\)\\s*$", RegexOptions.Compiled),
		new Regex("^\\s*-\\s*(.*)\\s*$", RegexOptions.Compiled),
		new Regex("^\\s*(.*)\\s*-\\s*$", RegexOptions.Compiled)
	};

	private static readonly char[] scientificNotationExponentialSeparators = new char[2] { 'E', 'e' };

	private DigitSeparator _decimalSeparator;

	private DigitSeparator _groupSeparator;

	private int _nonnegativeFormat;

	private int _negativeFormat;

	private int _numberOfDecimalDigits;

	private Mode _dataType;

	private int _grouping;

	private char DecimalSeparatorAsChar
	{
		get
		{
			if (_decimalSeparator != DigitSeparator.UseLocale)
			{
				return _decimalSeparator switch
				{
					DigitSeparator.Comma => ',', 
					DigitSeparator.Period => '.', 
					_ => '\0', 
				};
			}
			string numberDecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
			if (string.IsNullOrEmpty(numberDecimalSeparator))
			{
				return '\0';
			}
			return numberDecimalSeparator[0];
		}
	}

	internal DigitSeparator DecimalSeparator
	{
		get
		{
			if (_decimalSeparator != DigitSeparator.UseLocale)
			{
				return _decimalSeparator;
			}
			string numberDecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
			return ParseSeparatorString(numberDecimalSeparator);
		}
	}

	private char GroupSeparatorAsChar
	{
		get
		{
			if (_groupSeparator != DigitSeparator.UseLocale)
			{
				return _groupSeparator switch
				{
					DigitSeparator.Comma => ',', 
					DigitSeparator.None => '\0', 
					DigitSeparator.Period => '.', 
					DigitSeparator.Space => ' ', 
					DigitSeparator.SingleQuote => '\'', 
					DigitSeparator.ArabicComma => '،', 
					_ => '\0', 
				};
			}
			string numberGroupSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator;
			if (string.IsNullOrEmpty(numberGroupSeparator))
			{
				return '\0';
			}
			return numberGroupSeparator[0];
		}
	}

	internal DigitSeparator GroupSeparator
	{
		get
		{
			if (_groupSeparator != DigitSeparator.UseLocale)
			{
				return _groupSeparator;
			}
			string numberGroupSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator;
			return ParseSeparatorString(numberGroupSeparator);
		}
	}

	internal int NonnegativeFormat
	{
		get
		{
			if (_nonnegativeFormat != -1)
			{
				return _nonnegativeFormat;
			}
			if (_dataType == Mode.Currency)
			{
				return CultureInfo.CurrentCulture.NumberFormat.CurrencyPositivePattern;
			}
			return 0;
		}
	}

	internal int NegativeFormat
	{
		get
		{
			if (_negativeFormat != -1)
			{
				return _negativeFormat;
			}
			if (_dataType == Mode.Currency)
			{
				return CultureInfo.CurrentCulture.NumberFormat.CurrencyNegativePattern;
			}
			return CultureInfo.CurrentCulture.NumberFormat.NumberNegativePattern;
		}
	}

	internal int NumberOfDecimalDigits => _numberOfDecimalDigits;

	internal int Grouping
	{
		get
		{
			if (_grouping != -1)
			{
				return _grouping;
			}
			return EncodeNumberGroupSizes(CultureInfo.CurrentCulture);
		}
	}

	internal Mode FormattingMode => _dataType;

	internal string CurrencySymbol
	{
		get
		{
			if (_dataType == Mode.Currency)
			{
				return CultureInfo.GetCultureInfo(Lcid).NumberFormat.CurrencySymbol;
			}
			return string.Empty;
		}
	}

	internal NumberFormattingInfo(EnhancedBinaryReader reader)
	{
		Deserialize(reader);
	}

	internal NumberFormattingInfo(string xslDisplayFormat)
		: this(xslDisplayFormat, null)
	{
	}

	internal NumberFormattingInfo(string xslDisplayFormat, BaseControl control)
		: base(control)
	{
		_dataType = Mode.Unknown;
		_decimalSeparator = DigitSeparator.UseLocale;
		_groupSeparator = DigitSeparator.UseLocale;
		_nonnegativeFormat = -1;
		_negativeFormat = -1;
		_grouping = -1;
		_numberOfDecimalDigits = -1;
		ParseDisplayFormatting(xslDisplayFormat);
	}

	private void ParseDisplayFormatting(string displayFormat)
	{
		NumberFormatInfo numberFormat = CultureInfo.InvariantCulture.NumberFormat;
		FormattingInfo.SplitDisplayFormattingFromXsl(displayFormat, out var type, out var keys, out var values);
		switch (type.ToLowerInvariant())
		{
		case "\"number\"":
			_dataType = Mode.Number;
			break;
		case "\"currency\"":
			_dataType = Mode.Currency;
			break;
		case "\"percentage\"":
			_dataType = Mode.Percentage;
			break;
		default:
			_dataType = Mode.Unknown;
			break;
		}
		for (int i = 0; i < keys.Length; i++)
		{
			string text = keys[i];
			string text2 = values[i];
			switch (text)
			{
			case "locale":
			{
				if (int.TryParse(text2, NumberStyles.Any, numberFormat, out var result2))
				{
					SetLcid(result2);
					break;
				}
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormattingInfoBadLocal);
			}
			case "numDigits":
				if (text2 == "auto")
				{
					_numberOfDecimalDigits = -1;
				}
				else if (!int.TryParse(text2, NumberStyles.Any, numberFormat, out _numberOfDecimalDigits))
				{
					_numberOfDecimalDigits = -1;
				}
				break;
			case "grouping":
				if (!int.TryParse(text2, NumberStyles.Any, numberFormat, out _grouping))
				{
					_grouping = 0;
				}
				if (_grouping < 0 || (_grouping > 9 && _grouping != 32))
				{
					_grouping = 0;
				}
				break;
			case "thousandSep":
				_groupSeparator = ParseSeparatorString(text2);
				break;
			case "decimalSep":
				_decimalSeparator = ParseSeparatorString(text2);
				break;
			case "negativeOrder":
				if (!int.TryParse(text2, NumberStyles.Any, numberFormat, out _negativeFormat))
				{
					_negativeFormat = 0;
				}
				break;
			case "positiveOrder":
				if (!int.TryParse(text2, NumberStyles.Any, numberFormat, out _nonnegativeFormat))
				{
					_nonnegativeFormat = 0;
				}
				break;
			case "currencyLocale":
			{
				if (int.TryParse(text2, NumberStyles.Any, numberFormat, out var result))
				{
					SetLcid(result);
					break;
				}
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormattingInfoBadCurrencyLocal);
			}
			}
		}
	}

	internal static DigitSeparator ParseSeparatorString(string separator)
	{
		if (separator == null || separator.Length != 1)
		{
			return DigitSeparator.None;
		}
		switch (separator[0])
		{
		case '.':
			return DigitSeparator.Period;
		case ',':
			return DigitSeparator.Comma;
		case ' ':
		case '\u00a0':
			return DigitSeparator.Space;
		case '\'':
			return DigitSeparator.SingleQuote;
		case '،':
			return DigitSeparator.ArabicComma;
		default:
			return DigitSeparator.None;
		}
	}

	internal static int EncodeNumberGroupSizes(CultureInfo culture)
	{
		int[] numberGroupSizes = culture.NumberFormat.NumberGroupSizes;
		if (numberGroupSizes.Length == 1)
		{
			return numberGroupSizes[0];
		}
		if (numberGroupSizes.Length == 2 && numberGroupSizes[0] == 3 && numberGroupSizes[1] == 2)
		{
			return 32;
		}
		return 0;
	}

	private string NormalizeValue(string formattedValue)
	{
		if (string.IsNullOrEmpty(formattedValue))
		{
			return string.Empty;
		}
		string text = ((_dataType != Mode.Currency) ? formattedValue : formattedValue.Replace(CurrencySymbol, string.Empty));
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		string text2 = string.Empty + GroupSeparatorAsChar;
		if (text2 == "." || text2 == ",")
		{
			text = text.Replace(text2, string.Empty);
		}
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		switch (DecimalSeparator)
		{
		case DigitSeparator.Comma:
			text = text.Replace(',', '.');
			break;
		}
		Regex[] array = negativeValuePatterns;
		foreach (Regex regex in array)
		{
			Match match = regex.Match(text);
			if (match.Groups.Count == 2 && match.Groups[1].Captures.Count == 1)
			{
				text = "-" + match.Groups[1].Captures[0].Value;
				break;
			}
		}
		return FormattingInfo.ReplaceNonLatinDigitsAndPunctuation(text);
	}

	internal override string Unformat(string formattedValue)
	{
		string s = NormalizeValue(formattedValue);
		string result = formattedValue;
		switch (_dataType)
		{
		case Mode.Currency:
		{
			if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result4))
			{
				result = result4.ToString(CultureInfo.InvariantCulture.NumberFormat);
			}
			break;
		}
		case Mode.Percentage:
		{
			if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result3))
			{
				result = (result3 / 100.0).ToString("R", CultureInfo.InvariantCulture.NumberFormat);
			}
			break;
		}
		default:
		{
			if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result2))
			{
				if (_numberOfDecimalDigits == 0)
				{
					double num = Math.Truncate(result2);
					result = ((result2 - num != 0.0) ? result2.ToString("R", CultureInfo.InvariantCulture.NumberFormat) : num.ToString("R", CultureInfo.InvariantCulture.NumberFormat));
				}
				else
				{
					result = result2.ToString("R", CultureInfo.InvariantCulture.NumberFormat);
				}
			}
			break;
		}
		}
		return result;
	}

	internal override string Format(string unformattedValue)
	{
		bool flag = false;
		int num = ((_numberOfDecimalDigits < 0) ? 9 : _numberOfDecimalDigits);
		string text;
		if (_numberOfDecimalDigits != 0 && _dataType != Mode.Currency)
		{
			if (!double.TryParse(unformattedValue, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result))
			{
				return unformattedValue;
			}
			if (_dataType == Mode.Percentage)
			{
				result *= 100.0;
			}
			if (result < 0.0)
			{
				flag = true;
				result = 0.0 - result;
			}
			text = ((_numberOfDecimalDigits == -1) ? result.ToString("G", CultureInfo.InvariantCulture.NumberFormat) : ((!(result > 10000000000.0)) ? result.ToString("F" + num.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture.NumberFormat) : result.ToString("E" + num.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture.NumberFormat)));
		}
		else if (_dataType == Mode.Currency)
		{
			if (!decimal.TryParse(unformattedValue, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result2))
			{
				return unformattedValue;
			}
			if (result2 < 0m)
			{
				flag = true;
				result2 = -result2;
			}
			text = ((_numberOfDecimalDigits != -1) ? result2.ToString("F" + num.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture.NumberFormat) : result2.ToString("G", CultureInfo.InvariantCulture.NumberFormat));
		}
		else
		{
			if (!double.TryParse(unformattedValue, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat, out var result3))
			{
				return unformattedValue;
			}
			if (_dataType == Mode.Percentage)
			{
				result3 *= 100.0;
			}
			if (result3 < 0.0)
			{
				flag = true;
				result3 = 0.0 - result3;
			}
			text = Math.Round(result3).ToString("F0", CultureInfo.InvariantCulture.NumberFormat);
		}
		if (flag && double.Parse(text, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat) == 0.0)
		{
			flag = false;
		}
		if (_grouping != 0)
		{
			text = AddGrouping(text);
		}
		else
		{
			switch (DecimalSeparator)
			{
			case DigitSeparator.Comma:
				text = text.Replace('.', ',');
				break;
			}
		}
		if (_dataType == Mode.Currency)
		{
			return FormatCurrency(text, flag);
		}
		if (flag)
		{
			return string.Format(CultureInfo.InvariantCulture, NegativeNumberFormats[NegativeFormat], new object[1] { text });
		}
		return text;
	}

	private string AddGrouping(string value)
	{
		int grouping = Grouping;
		if (grouping == 0)
		{
			return value;
		}
		char groupSeparatorAsChar = GroupSeparatorAsChar;
		char decimalSeparatorAsChar = DecimalSeparatorAsChar;
		int num = ((grouping == 32) ? 3 : grouping);
		int num2 = ((grouping == 32) ? 2 : grouping);
		int num3 = 0;
		string[] array = value.Split(scientificNotationExponentialSeparators);
		string[] array2 = array[0].Split('.');
		int length = array2[0].Length;
		StringBuilder stringBuilder = new StringBuilder();
		if (groupSeparatorAsChar != 0 && length > num)
		{
			num3 = (length - num) % num2;
			if (num3 > 0)
			{
				for (int i = 0; i < num3; i++)
				{
					stringBuilder.Append(value[i]);
				}
				stringBuilder.Append(groupSeparatorAsChar);
			}
			for (int j = num3; j < length - num; j += num2)
			{
				for (int k = 0; k < num2; k++)
				{
					stringBuilder.Append(value[j + k]);
				}
				stringBuilder.Append(groupSeparatorAsChar);
			}
			for (int l = length - num; l < length; l++)
			{
				stringBuilder.Append(value[l]);
			}
		}
		else
		{
			stringBuilder.Append(array2[0]);
		}
		if (array2.Length != 1)
		{
			stringBuilder.Append(decimalSeparatorAsChar);
			stringBuilder.Append(array2[1]);
		}
		if (array.Length > 1)
		{
			stringBuilder.Append(scientificNotationExponentialSeparators[0]);
			stringBuilder.Append(array[1]);
		}
		return stringBuilder.ToString();
	}

	private string FormatCurrency(string number, bool negative)
	{
		return string.Format(format: (!negative) ? PositiveCurrencyFormats[NonnegativeFormat] : NegativeCurrencyFormats[NegativeFormat], provider: CultureInfo.InvariantCulture, args: new object[2] { CurrencySymbol, number });
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteVariableReference("BaseControl._objDoubleFormatting");
		scriptWriter.WriteStartArray();
		scriptWriter.WriteValue((int)_decimalSeparator);
		scriptWriter.WriteValue((int)_groupSeparator);
		scriptWriter.WriteValue(_nonnegativeFormat);
		scriptWriter.WriteValue(_negativeFormat);
		scriptWriter.WriteValue(NumberOfDecimalDigits);
		scriptWriter.WriteValue(CurrencySymbol);
		scriptWriter.WriteValue(_grouping);
		scriptWriter.WriteValue((int)FormattingMode);
		scriptWriter.WriteEndArray();
		scriptWriter.WriteEndArray();
	}

	internal override void RegisterScriptReferences(ScriptIncludes includes, AspxInfoPathControl aspxControl)
	{
		if (Lcid == -1)
		{
			includes.AddCurrentCultureReference();
		}
		else
		{
			includes.AddCultureReference(Lcid);
		}
		base.RegisterScriptReferences(includes, aspxControl);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		SerializeBase(writer);
		writer.Write((int)_decimalSeparator);
		writer.Write((int)_groupSeparator);
		writer.Write(_nonnegativeFormat);
		writer.Write(_nonnegativeFormat);
		writer.Write(_negativeFormat);
		writer.Write(_numberOfDecimalDigits);
		writer.Write((int)_dataType);
		writer.Write(_grouping);
	}

	private void Deserialize(EnhancedBinaryReader reader)
	{
		DeserializeBase(reader);
		_decimalSeparator = (DigitSeparator)reader.ReadInt32();
		_groupSeparator = (DigitSeparator)reader.ReadInt32();
		_nonnegativeFormat = reader.ReadInt32();
		_nonnegativeFormat = reader.ReadInt32();
		_negativeFormat = reader.ReadInt32();
		_numberOfDecimalDigits = reader.ReadInt32();
		_dataType = (Mode)reader.ReadInt32();
		_grouping = reader.ReadInt32();
	}
}

using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public static class FormattingUtils
{
	public const string CUSTOM_FORMAT_EURO_123 = "€ Euro(€ 123)";

	public const string CUSTOM_FORMAT_123_EURO = "€ Euro(123 €)";

	public const string CUSTOM_FORMAT_CHINESE_PRC = "¥ Chinese (PRC)";

	public const string CUSTOM_FORMAT_EURO_SYMBOL = "€";

	public const string CUSTOM_FORMAT_CHINESE_PRC_SYMBOL = "¥";

	public const string GENERAL_CURRENCY_FORMAT = "#,0.###############";

	public const string BOOLEAN_FORMAT_STRING = "\"TRUE\";\"TRUE\";\"FALSE\"";

	private static Dictionary<string, CurrencyFormatting> mapStringToCurrencyFormatting;

	private static Dictionary<string, CurrencyFormatting> mapStringToISOCurrencyFormatting;

	static FormattingUtils()
	{
		mapStringToCurrencyFormatting = new Dictionary<string, CurrencyFormatting>();
		mapStringToISOCurrencyFormatting = new Dictionary<string, CurrencyFormatting>();
		mapStringToCurrencyFormatting.Add(CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol, new CurrencyFormatting(CultureInfo.CurrentCulture.LCID, CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol, CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol, CultureInfo.CurrentCulture.NumberFormat.CurrencyPositivePattern, CultureInfo.CurrentCulture.NumberFormat.CurrencyNegativePattern));
		mapStringToCurrencyFormatting.Add("€ Euro(€ 123)", new CurrencyFormatting(1040, "€ Euro(€ 123)", "€", 2, 9));
		mapStringToCurrencyFormatting.Add("€ Euro(123 €)", new CurrencyFormatting(1027, "€ Euro(123 €)", "€", 3, 8));
		mapStringToCurrencyFormatting.Add("¥ Chinese (PRC)", new CurrencyFormatting(2128, "¥ Chinese (PRC)", "¥", 0, 2));
		CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.AllCultures);
		CultureInfo[] array = cultures;
		foreach (CultureInfo cultureInfo in array)
		{
			if (cultureInfo.IsNeutralCulture)
			{
				continue;
			}
			string currencyName = GetCurrencyName(cultureInfo);
			if (!mapStringToCurrencyFormatting.ContainsKey(currencyName))
			{
				mapStringToCurrencyFormatting.Add(currencyName, new CurrencyFormatting(cultureInfo.LCID, currencyName, cultureInfo.NumberFormat.CurrencySymbol, cultureInfo.NumberFormat.CurrencyPositivePattern, cultureInfo.NumberFormat.CurrencyNegativePattern));
			}
			if (cultureInfo.LCID == 127)
			{
				continue;
			}
			try
			{
				RegionInfo regionInfo = new RegionInfo(cultureInfo.Name);
				if (!mapStringToISOCurrencyFormatting.ContainsKey(regionInfo.ISOCurrencySymbol))
				{
					mapStringToISOCurrencyFormatting.Add(regionInfo.ISOCurrencySymbol, new CurrencyFormatting(cultureInfo.LCID, regionInfo.ISOCurrencySymbol, regionInfo.ISOCurrencySymbol, 3, 8));
				}
			}
			catch (ArgumentException)
			{
			}
		}
	}

	public static string GetCurrencyName(CultureInfo cl)
	{
		return string.Format(CultureInfo.CurrentCulture, "{0} {1}", cl.NumberFormat.CurrencySymbol, cl.DisplayName);
	}

	public static string[] GetCurrencies()
	{
		string[] array = mapStringToCurrencyFormatting.Keys.ToArray();
		Array.Sort(array);
		return array;
	}

	public static string[] GetISOCurrencies()
	{
		string[] array = mapStringToISOCurrencyFormatting.Keys.ToArray();
		Array.Sort(array);
		return array;
	}

	public static bool IsISOCurrencyName(string currencyName)
	{
		return mapStringToISOCurrencyFormatting.ContainsKey(currencyName);
	}

	public static CurrencyFormatting CurrencyLabelToCurrencyFormatting(string currencyName, string nameOfEmptyCurrencySymbol)
	{
		if (!string.IsNullOrEmpty(currencyName) && string.CompareOrdinal(currencyName, nameOfEmptyCurrencySymbol) != 0)
		{
			if (IsISOCurrencyName(currencyName))
			{
				return StringToISOCurrencyFormatting(currencyName);
			}
			return StringToNonISOCurrencyFormatting(currencyName);
		}
		return new CurrencyFormatting(CultureInfo.CurrentCulture.LCID, string.Empty, string.Empty, CultureInfo.CurrentCulture.NumberFormat.CurrencyPositivePattern, CultureInfo.CurrentCulture.NumberFormat.CurrencyNegativePattern);
	}

	private static CurrencyFormatting StringToNonISOCurrencyFormatting(string currencyName)
	{
		if (!mapStringToCurrencyFormatting.TryGetValue(currencyName, out var value))
		{
			throw new ArgumentOutOfRangeException();
		}
		return value;
	}

	private static CurrencyFormatting StringToISOCurrencyFormatting(string currencyName)
	{
		if (!mapStringToISOCurrencyFormatting.TryGetValue(currencyName, out var value))
		{
			throw new ArgumentOutOfRangeException();
		}
		return value;
	}

	public static CurrencyFormatting RetrieveCurrencyFormatting(string currencySymbol, int positivePattern, int negativePattern)
	{
		CurrencyFormatting currencyFormatting = null;
		if (IsISOCurrencyName(currencySymbol))
		{
			return StringToISOCurrencyFormatting(currencySymbol);
		}
		return mapStringToCurrencyFormatting.Values.FirstOrDefault((CurrencyFormatting r) => string.CompareOrdinal(r.CurrencySymbol, currencySymbol) == 0 && r.PositivePattern == positivePattern && r.NegativePattern == negativePattern);
	}

	public static FormatCategory[] GetFormatCategories()
	{
		List<FormatCategory> list = new List<FormatCategory>();
		list.Add(FormatCategory.General);
		list.Add(FormatCategory.Number);
		list.Add(FormatCategory.Currency);
		list.Add(FormatCategory.DateTime);
		list.Add(FormatCategory.Boolean);
		return list.ToArray();
	}

	public static Format GetDefaultFormatByCategory(FormatCategory category)
	{
		return category switch
		{
			FormatCategory.General => Format.General, 
			FormatCategory.Number => Format.NumberDecimal, 
			FormatCategory.Currency => Format.Currency, 
			FormatCategory.DateTime => Format.DateTimeGeneral, 
			FormatCategory.Boolean => Format.Boolean, 
			FormatCategory.Binary => Format.Binary, 
			_ => Format.Other, 
		};
	}

	public static bool IsAccuracyApplicableForFormat(Format format)
	{
		switch (format)
		{
		case Format.Text:
		case Format.General:
		case Format.NumberWhole:
		case Format.DateTimeGeneral:
		case Format.DateTimeShortDatePattern:
		case Format.DateTimeCustom:
		case Format.Boolean:
		case Format.Custom:
			return false;
		case Format.NumberDecimal:
		case Format.CurrencyGeneral:
		case Format.Currency:
		case Format.Percentage:
		case Format.Scientific:
			return true;
		default:
			return false;
		}
	}

	public static bool IsThousandSeparatorApplicableForFormat(Format format)
	{
		switch (format)
		{
		case Format.Text:
		case Format.General:
		case Format.Scientific:
		case Format.DateTimeGeneral:
		case Format.DateTimeShortDatePattern:
		case Format.DateTimeCustom:
		case Format.Boolean:
		case Format.Custom:
			return false;
		case Format.NumberDecimal:
		case Format.NumberWhole:
		case Format.CurrencyGeneral:
		case Format.Currency:
		case Format.Percentage:
			return true;
		default:
			return false;
		}
	}

	private static int GetDefaultAccuracyByFormat(CultureInfo culture, Format format)
	{
		int result = 0;
		if (!IsAccuracyApplicableForFormat(format))
		{
			return result;
		}
		switch (format)
		{
		case Format.NumberDecimal:
		case Format.Scientific:
			return culture.NumberFormat.NumberDecimalDigits;
		case Format.Percentage:
			return culture.NumberFormat.PercentDecimalDigits;
		case Format.Currency:
			return culture.NumberFormat.CurrencyDecimalDigits;
		default:
			throw new NotSupportedException("We are not aware about this format");
		}
	}

	private static bool GetDefaultThousandSeparatorByFormat(CultureInfo culture, Format format)
	{
		if (!IsThousandSeparatorApplicableForFormat(format))
		{
			return false;
		}
		switch (format)
		{
		case Format.NumberDecimal:
		case Format.NumberWhole:
		case Format.Percentage:
			return false;
		case Format.CurrencyGeneral:
		case Format.Currency:
			return true;
		default:
			throw new NotSupportedException("We are not aware about this format");
		}
	}

	public static Format[] GetFormattingOptions(FormatCategory category)
	{
		List<Format> list = new List<Format>();
		switch (category)
		{
		case FormatCategory.General:
			list.Add(Format.General);
			break;
		case FormatCategory.Number:
			list.Add(Format.NumberDecimal);
			list.Add(Format.NumberWhole);
			list.Add(Format.Percentage);
			list.Add(Format.Scientific);
			break;
		case FormatCategory.Currency:
			list.Add(Format.Currency);
			break;
		case FormatCategory.DateTime:
			list.Add(Format.DateTimeGeneral);
			list.Add(Format.DateTimeShortDatePattern);
			list.Add(Format.DateTimeCustom);
			break;
		case FormatCategory.Boolean:
			list.Add(Format.Boolean);
			break;
		}
		return list.ToArray();
	}

	public static string GetLabelByFormatCategory(FormatCategory category)
	{
		return category switch
		{
			FormatCategory.General => StorageSR.CategoryGeneral, 
			FormatCategory.Number => StorageSR.CategoryNumber, 
			FormatCategory.Currency => StorageSR.CategoryCurrency, 
			FormatCategory.DateTime => StorageSR.CategoryDate, 
			FormatCategory.Boolean => StorageSR.CategoryBoolean, 
			_ => throw new NotSupportedException("Not supported category"), 
		};
	}

	public static FormatCategory GetFormatCategoryByLabel(string label)
	{
		FormatCategory[] formatCategories = GetFormatCategories();
		foreach (FormatCategory formatCategory in formatCategories)
		{
			if (string.CompareOrdinal(label, GetLabelByFormatCategory(formatCategory)) == 0)
			{
				return formatCategory;
			}
		}
		throw new NotSupportedException("Cannot find category for provided label");
	}

	public static Format[] GetFormattingOptionsOfAllCategories()
	{
		List<Format> list = new List<Format>();
		foreach (FormatCategory value in Enum.GetValues(typeof(FormatCategory)))
		{
			list.AddRange(GetFormattingOptions(value));
		}
		return list.ToArray();
	}

	public static FormatCategory GetFormattingCategoryByFormat(Format format)
	{
		FormatCategory result = FormatCategory.Other;
		switch (format)
		{
		case Format.Text:
		case Format.General:
			result = FormatCategory.General;
			break;
		case Format.NumberDecimal:
		case Format.NumberWhole:
		case Format.Percentage:
		case Format.Scientific:
			result = FormatCategory.Number;
			break;
		case Format.Currency:
			result = FormatCategory.Currency;
			break;
		case Format.Boolean:
			result = FormatCategory.Boolean;
			break;
		case Format.DateTimeGeneral:
		case Format.DateTimeShortDatePattern:
		case Format.DateTimeCustom:
			result = FormatCategory.DateTime;
			break;
		}
		return result;
	}

	public static List<BasicDataType> GetDataTypes(BasicDataType type)
	{
		List<BasicDataType> list = new List<BasicDataType>();
		switch (type)
		{
		case BasicDataType.Text:
			list.Add(BasicDataType.Text);
			list.Add(BasicDataType.NumberDecimal);
			list.Add(BasicDataType.NumberNatural);
			list.Add(BasicDataType.Currency);
			list.Add(BasicDataType.DateTime);
			list.Add(BasicDataType.Boolean);
			break;
		case BasicDataType.NumberNatural:
			list.Add(BasicDataType.Text);
			list.Add(BasicDataType.NumberDecimal);
			list.Add(BasicDataType.NumberNatural);
			list.Add(BasicDataType.Currency);
			list.Add(BasicDataType.Boolean);
			break;
		case BasicDataType.NumberDecimal:
			list.Add(BasicDataType.Text);
			list.Add(BasicDataType.NumberDecimal);
			list.Add(BasicDataType.NumberNatural);
			list.Add(BasicDataType.Currency);
			list.Add(BasicDataType.DateTime);
			break;
		case BasicDataType.Currency:
			list.Add(BasicDataType.Text);
			list.Add(BasicDataType.NumberDecimal);
			list.Add(BasicDataType.NumberNatural);
			list.Add(BasicDataType.Currency);
			break;
		case BasicDataType.DateTime:
			list.Add(BasicDataType.Text);
			list.Add(BasicDataType.NumberDecimal);
			list.Add(BasicDataType.DateTime);
			break;
		case BasicDataType.Boolean:
			list.Add(BasicDataType.Text);
			list.Add(BasicDataType.NumberNatural);
			list.Add(BasicDataType.Boolean);
			break;
		case BasicDataType.Binary:
			list.Add(BasicDataType.Binary);
			break;
		default:
			throw new NotSupportedException();
		}
		return list;
	}

	public static FormatInformation GetDefaultFormatInformationByFormat(Format format)
	{
		int accuracy;
		switch (format)
		{
		case Format.Currency:
			accuracy = CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalDigits;
			break;
		case Format.NumberDecimal:
		case Format.Scientific:
			accuracy = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalDigits;
			break;
		case Format.Percentage:
			accuracy = CultureInfo.CurrentCulture.NumberFormat.PercentDecimalDigits;
			break;
		default:
			accuracy = 0;
			break;
		}
		if (IsCurrency(format))
		{
			return new FormatInformation(format, accuracy, thousandSeparator: true, CultureInfo.CurrentCulture.LCID, GetCurrencyName(CultureInfo.CurrentCulture), CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol, CultureInfo.CurrentCulture.NumberFormat.CurrencyPositivePattern, CultureInfo.CurrentCulture.NumberFormat.CurrencyNegativePattern);
		}
		if (format == Format.Other)
		{
			return FormatInformation.DefaultFormating;
		}
		return new FormatInformation(format, accuracy, thousandSeparator: false);
	}

	public static FormatInformation GetDefaultFormatInformationByType(BasicDataType type)
	{
		return GetDefaultFormatInformationByFormat(GetDefaultFormatByType(type));
	}

	public static FormatInformation GetDefaultFormatInformationByType(OleDbType type)
	{
		if (type != OleDbType.Empty)
		{
			return GetDefaultFormatInformationByType(DataModelingColumn.OleDbTypeToBasicDataType(type));
		}
		return FormatInformation.DefaultFormating;
	}

	public static FormatInformation GetDefaultFormatInformationByFormatCategory(FormatCategory formatCategory)
	{
		return GetDefaultFormatInformationByFormat(GetDefaultFormatByCategory(formatCategory));
	}

	private static Format GetDefaultFormatByType(BasicDataType type)
	{
		switch (type)
		{
		case BasicDataType.Text:
			return Format.Text;
		case BasicDataType.NumberDecimal:
		case BasicDataType.NumberNatural:
			return Format.General;
		case BasicDataType.Currency:
			return Format.Currency;
		case BasicDataType.DateTime:
			return Format.DateTimeGeneral;
		case BasicDataType.Boolean:
			return Format.Boolean;
		default:
			return Format.Other;
		}
	}

	public static Format[] GetFormattingOptions(BasicDataType type, int dbCompatLevel)
	{
		List<Format> list = new List<Format>();
		switch (type)
		{
		case BasicDataType.Text:
			list.Add(Format.Text);
			break;
		case BasicDataType.NumberDecimal:
		case BasicDataType.NumberNatural:
			list.Add(Format.General);
			list.Add(Format.NumberDecimal);
			list.Add(Format.NumberWhole);
			list.Add(Format.Currency);
			list.Add(Format.Percentage);
			list.Add(Format.Scientific);
			if (dbCompatLevel >= 1200)
			{
				list.Add(Format.Custom);
			}
			break;
		case BasicDataType.Currency:
			list.Add(Format.CurrencyGeneral);
			list.Add(Format.NumberDecimal);
			list.Add(Format.NumberWhole);
			list.Add(Format.Currency);
			list.Add(Format.Percentage);
			list.Add(Format.Scientific);
			if (dbCompatLevel >= 1200)
			{
				list.Add(Format.Custom);
			}
			break;
		case BasicDataType.DateTime:
			list.Add(Format.DateTimeGeneral);
			list.Add(Format.DateTimeShortDatePattern);
			list.Add(Format.DateTimeCustom);
			if (dbCompatLevel >= 1200)
			{
				list.Add(Format.Custom);
			}
			break;
		case BasicDataType.Boolean:
			list.Add(Format.Boolean);
			break;
		}
		return list.ToArray();
	}

	public static bool IsValidFormatting(BasicDataType basicDataType, Format format)
	{
		return IsValidFormatting(basicDataType, format, 1103);
	}

	public static bool IsValidFormatting(BasicDataType basicDataType, Format format, int dbCompatLevel)
	{
		return GetFormattingOptions(basicDataType, dbCompatLevel).Any((Format x) => x == format);
	}

	public static string GetDataTimeToGenericDateTimePattern(CultureInfo culture)
	{
		string[] source = new string[6] { "yyyy", "d", "M", "H", "mm", "ss" };
		string[] source2 = new string[7] { "MMM", "ddd", "f", "F", "k", "t", "z" };
		string[] allDateTimePatterns = culture.DateTimeFormat.GetAllDateTimePatterns();
		foreach (string pattern in allDateTimePatterns)
		{
			Func<string, bool> predicate = (string r) => !pattern.Contains(r);
			if (!source.Any(predicate) && !source2.Any((string r) => pattern.Contains(r)))
			{
				return pattern;
			}
		}
		return string.Empty;
	}

	public static bool IsLargerThanMaxDateTime(DateTime dateTime, CultureInfo culture)
	{
		DateTime dateTime2 = dateTime.AddSeconds(1.0);
		return dateTime2 >= culture.Calendar.MaxSupportedDateTime;
	}

	public static bool IsSmallerThanMinDateTime(DateTime dateTime, CultureInfo culture)
	{
		DateTime dateTime2 = dateTime.AddSeconds(-1.0);
		return dateTime2 <= culture.Calendar.MinSupportedDateTime;
	}

	public static bool TryFormatValue(object value, FormatInformation formatInformation, out string formattedValue)
	{
		formattedValue = string.Empty;
		if (value == null || formatInformation == null)
		{
			return false;
		}
		bool result = false;
		try
		{
			switch (formatInformation.Format)
			{
			case Format.General:
			case Format.NumberDecimal:
			case Format.NumberWhole:
			case Format.CurrencyGeneral:
			case Format.Currency:
			case Format.Percentage:
			case Format.Scientific:
			case Format.Boolean:
			{
				if (double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, NumberFormatInfo.InvariantInfo, out var result3))
				{
					if (formatInformation.Format == Format.Boolean)
					{
						formattedValue = result3.ToString(formatInformation.FormatStringForCaptions, CultureInfo.CurrentCulture);
					}
					else
					{
						formattedValue = result3.ToString(formatInformation.FormatString, CultureInfo.CurrentCulture);
					}
					result = true;
				}
				break;
			}
			case Format.DateTimeGeneral:
			case Format.DateTimeShortDatePattern:
			case Format.DateTimeCustom:
			{
				if (DateTime.TryParse(Convert.ToString(value, CultureInfo.CurrentCulture), out var result2))
				{
					formattedValue = result2.ToString(formatInformation.FormatString, CultureInfo.CurrentCulture);
					result = true;
				}
				break;
			}
			case Format.Custom:
				formattedValue = string.Format("{0:" + EscapeFormatString(formatInformation.FormatString) + "}", value);
				result = true;
				break;
			case Format.Binary:
			case Format.Other:
			case Format.Ambiguous:
				break;
			}
		}
		catch
		{
		}
		return result;
	}

	private static string EscapeFormatString(string formatString)
	{
		if (string.IsNullOrEmpty(formatString))
		{
			return formatString;
		}
		return formatString.Replace("{", "{{").Replace("}", "}}");
	}

	public static Format? GetCommonFormat(IEnumerable<FormatInformation> formatInformationCollection)
	{
		Format? format = null;
		foreach (FormatInformation item in formatInformationCollection)
		{
			if (!format.HasValue)
			{
				format = item.Format;
			}
			else if (format.Value != item.Format)
			{
				return null;
			}
		}
		return format ?? ((Format?)null);
	}

	public static FormatCategory? GetCommonFormatCategory(IEnumerable<FormatInformation> formatInformationCollection)
	{
		FormatCategory? formatCategory = null;
		foreach (FormatInformation item in formatInformationCollection)
		{
			if (!formatCategory.HasValue)
			{
				formatCategory = GetFormattingCategoryByFormat(item.Format);
			}
			else if (formatCategory.Value != GetFormattingCategoryByFormat(item.Format))
			{
				return null;
			}
		}
		return formatCategory ?? ((FormatCategory?)null);
	}

	public static FormatInformation GetCommonFormatInformation(IEnumerable<FormatInformation> formatInformationCollection)
	{
		FormatInformation formatInformation = null;
		foreach (FormatInformation item in formatInformationCollection)
		{
			if (formatInformation == null)
			{
				formatInformation = item;
			}
			else if (!formatInformation.Equals(item))
			{
				formatInformation = null;
				break;
			}
		}
		return formatInformation;
	}

	public static string GetFormatter(Format format)
	{
		return GetFormatter(new FormatInformation(format, 0, thousandSeparator: false));
	}

	public static string GetFormatter(FormatInformation formatInformation)
	{
		switch (formatInformation.Format)
		{
		case Format.Text:
			return "";
		case Format.General:
			return "G";
		case Format.NumberDecimal:
			if (formatInformation.ThousandSeparator)
			{
				return string.Format(CultureInfo.CurrentCulture, "#,0{0}", (formatInformation.Accuracy <= 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy)));
			}
			return string.Format(CultureInfo.CurrentCulture, "0{0}", (formatInformation.Accuracy <= 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy)));
		case Format.NumberWhole:
			if (formatInformation.ThousandSeparator)
			{
				return string.Format(CultureInfo.CurrentCulture, "#,0");
			}
			return string.Format(CultureInfo.CurrentCulture, "0");
		case Format.CurrencyGeneral:
		{
			string currencyPositiveFormater2 = GetCurrencyPositiveFormater(formatInformation.CurrencyFormatting.CurrencySymbol, formatInformation.CurrencyFormatting.PositivePattern, "#,0.###############");
			string currencyNegativeFormatter2 = GetCurrencyNegativeFormatter(formatInformation.CurrencyFormatting.CurrencySymbol, formatInformation.CurrencyFormatting.NegativePattern, "#,0.###############");
			return string.Format(CultureInfo.CurrentCulture, "{0};{1};{2}", currencyPositiveFormater2, currencyNegativeFormatter2, currencyPositiveFormater2);
		}
		case Format.Currency:
		{
			string valueFormatter2 = string.Format(CultureInfo.CurrentCulture, "#,0{0}", (formatInformation.Accuracy == 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy)));
			string currencyPositiveFormater = GetCurrencyPositiveFormater(formatInformation.CurrencyFormatting.CurrencySymbol, formatInformation.CurrencyFormatting.PositivePattern, valueFormatter2);
			string currencyNegativeFormatter = GetCurrencyNegativeFormatter(formatInformation.CurrencyFormatting.CurrencySymbol, formatInformation.CurrencyFormatting.NegativePattern, valueFormatter2);
			return string.Format(CultureInfo.CurrentCulture, "{0};{1};{2}", currencyPositiveFormater, currencyNegativeFormatter, currencyPositiveFormater);
		}
		case Format.Percentage:
		{
			string valueFormatter = ((!formatInformation.ThousandSeparator) ? string.Format(CultureInfo.CurrentCulture, "0{0}", (formatInformation.Accuracy <= 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy))) : string.Format(CultureInfo.CurrentCulture, "#,0{0}", (formatInformation.Accuracy <= 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy))));
			NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
			string percentPositiveFormater = GetPercentPositiveFormater(numberFormat.PercentSymbol, numberFormat.PercentPositivePattern, valueFormatter);
			string percentNegativeFormatter = GetPercentNegativeFormatter(numberFormat.PercentSymbol, numberFormat.PercentNegativePattern, valueFormatter);
			return string.Format(CultureInfo.CurrentCulture, "{0};{1};{2}", percentPositiveFormater, percentNegativeFormatter, percentPositiveFormater);
		}
		case Format.Scientific:
			return string.Format(CultureInfo.CurrentCulture, "E{0}", formatInformation.Accuracy);
		case Format.DateTimeGeneral:
			return "G";
		case Format.DateTimeShortDatePattern:
			return DateTimeFormatInfo.CurrentInfo.ShortDatePattern;
		case Format.DateTimeCustom:
			return formatInformation.FormatString;
		case Format.Boolean:
			return "b";
		default:
			return string.Empty;
		}
	}

	public static string GetFormatterForExcel(FormatInformation formatInformation)
	{
		switch (formatInformation.Format)
		{
		case Format.NumberDecimal:
			if (formatInformation.ThousandSeparator)
			{
				return string.Format(CultureInfo.CurrentCulture, "#,0{0}", (formatInformation.Accuracy <= 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy)));
			}
			return string.Format(CultureInfo.CurrentCulture, "0{0}", (formatInformation.Accuracy <= 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy)));
		case Format.NumberWhole:
			if (formatInformation.ThousandSeparator)
			{
				return string.Format(CultureInfo.CurrentCulture, "#,0");
			}
			return string.Format(CultureInfo.CurrentCulture, "0");
		case Format.General:
			return "";
		case Format.CurrencyGeneral:
		case Format.Currency:
			return GetFormatter(formatInformation);
		case Format.Percentage:
		{
			string valueFormatter = ((!formatInformation.ThousandSeparator) ? string.Format(CultureInfo.CurrentCulture, "0{0}", (formatInformation.Accuracy <= 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy))) : string.Format(CultureInfo.CurrentCulture, "#,0{0}", (formatInformation.Accuracy <= 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy))));
			NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
			string percentPositiveFormater = GetPercentPositiveFormater(numberFormat.PercentSymbol, numberFormat.PercentPositivePattern, valueFormatter);
			string percentNegativeFormatter = GetPercentNegativeFormatter(numberFormat.PercentSymbol, numberFormat.PercentNegativePattern, valueFormatter);
			return string.Format(CultureInfo.CurrentCulture, "{0};{1};{2}", percentPositiveFormater, percentNegativeFormatter, percentPositiveFormater);
		}
		case Format.Scientific:
			return string.Format(CultureInfo.CurrentCulture, "0{0}E+000", (formatInformation.Accuracy <= 0) ? string.Empty : ("." + new string('0', formatInformation.Accuracy)));
		case Format.DateTimeGeneral:
			return "General Date";
		case Format.DateTimeShortDatePattern:
			return "Short Date";
		case Format.DateTimeCustom:
			return formatInformation.FormatStringForCaptions;
		case Format.Boolean:
			return "\"TRUE\";\"TRUE\";\"FALSE\"";
		default:
			return string.Empty;
		}
	}

	private static string GetCurrencyNegativeFormatter(string currencySymbol, int NegativePattern, string valueFormatter)
	{
		string result = string.Empty;
		currencySymbol = ((string.CompareOrdinal(currencySymbol, "$") != 0) ? string.Format(CultureInfo.InvariantCulture, "\"{0}\"", currencySymbol) : "\\$");
		switch (NegativePattern)
		{
		case 0:
			result = string.Format(CultureInfo.CurrentCulture, "({0}{1})", currencySymbol, valueFormatter);
			break;
		case 1:
			result = string.Format(CultureInfo.CurrentCulture, "-{0}{1}", currencySymbol, valueFormatter);
			break;
		case 2:
			result = string.Format(CultureInfo.CurrentCulture, "{0}-{1}", currencySymbol, valueFormatter);
			break;
		case 3:
			result = string.Format(CultureInfo.CurrentCulture, "{0}{1}-", currencySymbol, valueFormatter);
			break;
		case 4:
			result = string.Format(CultureInfo.CurrentCulture, "({1}{0})", currencySymbol, valueFormatter);
			break;
		case 5:
			result = string.Format(CultureInfo.CurrentCulture, "-{1}{0}", currencySymbol, valueFormatter);
			break;
		case 6:
			result = string.Format(CultureInfo.CurrentCulture, "{1}-{0}", currencySymbol, valueFormatter);
			break;
		case 7:
			result = string.Format(CultureInfo.CurrentCulture, "{1}{0}-", currencySymbol, valueFormatter);
			break;
		case 8:
			result = string.Format(CultureInfo.CurrentCulture, "-{1} {0}", currencySymbol, valueFormatter);
			break;
		case 9:
			result = string.Format(CultureInfo.CurrentCulture, "-{0} {1}", currencySymbol, valueFormatter);
			break;
		case 10:
			result = string.Format(CultureInfo.CurrentCulture, "{1} {0}-", currencySymbol, valueFormatter);
			break;
		case 11:
			result = string.Format(CultureInfo.CurrentCulture, "{0} {1}-", currencySymbol, valueFormatter);
			break;
		case 12:
			result = string.Format(CultureInfo.CurrentCulture, "{1} -{0}", currencySymbol, valueFormatter);
			break;
		case 13:
			result = string.Format(CultureInfo.CurrentCulture, "{1}- {0}", currencySymbol, valueFormatter);
			break;
		case 14:
			result = string.Format(CultureInfo.CurrentCulture, "({0} {1})", currencySymbol, valueFormatter);
			break;
		case 15:
			result = string.Format(CultureInfo.CurrentCulture, "({1} {0})", currencySymbol, valueFormatter);
			break;
		}
		return result;
	}

	private static string GetCurrencyPositiveFormater(string currencySymbol, int PositivePattern, string valueFormatter)
	{
		string result = string.Empty;
		currencySymbol = ((string.CompareOrdinal(currencySymbol, "$") != 0) ? string.Format(CultureInfo.InvariantCulture, "\"{0}\"", currencySymbol) : "\\$");
		switch (PositivePattern)
		{
		case 0:
			result = string.Format(CultureInfo.CurrentCulture, "{0}{1}", currencySymbol, valueFormatter);
			break;
		case 1:
			result = string.Format(CultureInfo.CurrentCulture, "{1}{0}", currencySymbol, valueFormatter);
			break;
		case 2:
			result = string.Format(CultureInfo.CurrentCulture, "{0} {1}", currencySymbol, valueFormatter);
			break;
		case 3:
			result = string.Format(CultureInfo.CurrentCulture, "{1} {0}", currencySymbol, valueFormatter);
			break;
		}
		return result;
	}

	private static string GetPercentNegativeFormatter(string percentSymbol, int NegativePattern, string valueFormatter)
	{
		string result = string.Empty;
		switch (NegativePattern)
		{
		case 0:
			result = string.Format(CultureInfo.CurrentCulture, "-{1} {0}", percentSymbol, valueFormatter);
			break;
		case 1:
			result = string.Format(CultureInfo.CurrentCulture, "-{1}{0}", percentSymbol, valueFormatter);
			break;
		case 2:
			result = string.Format(CultureInfo.CurrentCulture, "-{0}{1}", percentSymbol, valueFormatter);
			break;
		case 3:
			result = string.Format(CultureInfo.CurrentCulture, "{0}-{1}", percentSymbol, valueFormatter);
			break;
		case 4:
			result = string.Format(CultureInfo.CurrentCulture, "{0}{1}-", percentSymbol, valueFormatter);
			break;
		case 5:
			result = string.Format(CultureInfo.CurrentCulture, "{1}-{0}", percentSymbol, valueFormatter);
			break;
		case 6:
			result = string.Format(CultureInfo.CurrentCulture, "{1}{0}-", percentSymbol, valueFormatter);
			break;
		case 7:
			result = string.Format(CultureInfo.CurrentCulture, "-{0} {1}", percentSymbol, valueFormatter);
			break;
		case 8:
			result = string.Format(CultureInfo.CurrentCulture, "{1} {0}-", percentSymbol, valueFormatter);
			break;
		case 9:
			result = string.Format(CultureInfo.CurrentCulture, "{0} {1}-", percentSymbol, valueFormatter);
			break;
		case 10:
			result = string.Format(CultureInfo.CurrentCulture, "{1} -{0}", percentSymbol, valueFormatter);
			break;
		case 11:
			result = string.Format(CultureInfo.CurrentCulture, "{1}- {0}", percentSymbol, valueFormatter);
			break;
		}
		return result;
	}

	private static string GetPercentPositiveFormater(string percentSymbol, int PositivePattern, string valueFormatter)
	{
		string result = string.Empty;
		switch (PositivePattern)
		{
		case 0:
			result = string.Format(CultureInfo.CurrentCulture, "{1} {0}", percentSymbol, valueFormatter);
			break;
		case 1:
			result = string.Format(CultureInfo.CurrentCulture, "{1}{0}", percentSymbol, valueFormatter);
			break;
		case 2:
			result = string.Format(CultureInfo.CurrentCulture, "{0}{1}", percentSymbol, valueFormatter);
			break;
		case 3:
			result = string.Format(CultureInfo.CurrentCulture, "{0} {1}", percentSymbol, valueFormatter);
			break;
		}
		return result;
	}

	public static bool IsDateTime(Format format)
	{
		if (!IsCustomDateTime(format))
		{
			return IsCultureInvariantDateTime(format);
		}
		return true;
	}

	public static bool IsCustomDateTime(Format format)
	{
		return format == Format.DateTimeCustom;
	}

	public static bool IsCultureInvariantDateTime(Format format)
	{
		if (format != Format.DateTimeGeneral)
		{
			return format == Format.DateTimeShortDatePattern;
		}
		return true;
	}

	public static bool IsCurrency(Format format)
	{
		if (format != Format.CurrencyGeneral)
		{
			return format == Format.Currency;
		}
		return true;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal class CultureDataBuilder
{
	private class DateUnformattingData
	{
		internal int positionYear;

		internal int positionMonth;

		internal int positionDay;

		internal StringBuilder regExp;

		internal bool parseMonthAsText;

		internal DateUnformattingData()
		{
			regExp = new StringBuilder(100);
		}
	}

	internal const string CommentText = "// culture info for {0}";

	internal const string SingleStringValueFormat = "{0}=\"{1}\"; ";

	internal const string SingleLiteralValueFormat = "{0}={1}; ";

	internal const string VariableTemplate = "dateTime";

	internal const string FieldFDOW = "k_intFirstDayOfWeek";

	internal const string FieldLanguage = "k_strLanguage";

	internal const string FieldShortDay = "k_objAbbreviationsOfDays";

	internal const string FieldLongDay = "k_objNamesOfDays";

	internal const string FieldAnyDay = "k_objAnyNamesOfDays";

	internal const string FieldShortMonth = "k_objAbbreviationsOfMonths";

	internal const string FieldLongMonth = "k_objNamesOfMonths";

	internal const string FieldShortMonthGenitiveNames = "k_objAbbrevMonthGenitiveNames";

	internal const string FieldLongMonthGenitiveNames = "k_objMonthGenitiveNames";

	internal const string FieldIgnorableStrings = "k_arrIgnorableStrings";

	internal const string FieldIgnorableStringsRegex = "k_reIgnorableStrings";

	internal const string FieldIgnorableDateformatStringsRegex = "k_reIgnorableDateformatStrings";

	internal const string FieldTwoDigitYearMax = "k_intTwoDigitYearMax";

	internal const string FieldEraInfo = "k_strEraInfo";

	internal const string FieldDateSeparator = "k_strDateSeparator";

	internal const string FieldTimeSeparator = "k_strTimeSeparator";

	internal const string FieldLcid = "Lcid";

	internal const string FieldCalendarType = "CalendarType";

	internal const string FieldAM = "AMDesignator";

	internal const string FieldPM = "PMDesignator";

	internal const string FieldFormatLongDate = "formatLongDate";

	internal const string FieldFormatShortDate = "formatShortDate";

	internal const string FieldFormatMonthYear = "formatMonthYear";

	internal const string FieldFormatLongTime = "formatLongTime";

	internal const string FieldFormatShortTime = "formatShortTime";

	internal const string FieldMonthRegExp = "k_objMonthREs";

	internal const string FieldDayRegExp = "k_objDayREs";

	internal const string FieldDecimalSeparator = "k_intDecimalSeparator";

	internal const string FieldGroupSeparator = "k_intGroupSeparator";

	internal const string FieldNonNegativeFormat = "k_intNonNegativeFormat";

	internal const string FieldCurrencyNonNegativeFormat = "k_intCurrencyNonNegativeFormat";

	internal const string FieldNegativeFormat = "k_intNegativeFormat";

	internal const string FieldCurrencyNegativeFormat = "k_intCurrencyNegativeFormat";

	internal const string FieldGrouping = "k_intGrouping";

	internal const string RegExpLongShortFormat = "new RegExp(\"^({0}|{1})$\", \"i\")";

	internal const string RegExpMonthFormat = "new RegExp(\"^({0}|{1}|{2}|{3})$\", \"i\")";

	internal const string FieldUnformattingData = "k_objDateInfo";

	internal const string FieldUnformattingTime = "k_strUnformatTime";

	internal const string RegExpDateUnformatter = "{{objRE: new RegExp(\"{0}\", \"i\"), intYear: {1}, intMonth: {2}, intDay: {3}, boolParseMonthAsText: {4}}}";

	internal const string RegExpTimeUnformatter = "{{strRegExp: '{0}', intHours: {1}, intMinutes: {2}, intSeconds: {3}, intAMPM: {4}}}";

	internal const string RegExpYear = "(\\\\d\\\\d|\\\\d\\\\d\\\\d|\\\\d\\\\d\\\\d\\\\d)";

	internal const string RegExpDateSeparator = "(\\\\s*[\\\\/\\\\.\\\\,\\\\-\\\\s\\\\\\\\]\\\\s*)";

	private const string RegExpTime = "(\\d?\\d)(?:\\s*[:\\.{0}]\\s*(\\d?\\d)(?:\\s*[:\\.{0}]\\s*(\\d?\\d))?)?";

	private const string RegExpAMPM = "({1}|{2})?";

	private static string RegExpTimeLeadingAMPM = string.Format(CultureInfo.InvariantCulture, "{0}\\s*{1}", new object[2] { "({1}|{2})?", "(\\d?\\d)(?:\\s*[:\\.{0}]\\s*(\\d?\\d)(?:\\s*[:\\.{0}]\\s*(\\d?\\d))?)?" });

	private static string RegExpTimeTrailingAMPM = string.Format(CultureInfo.InvariantCulture, "{0}\\s*{1}", new object[2] { "(\\d?\\d)(?:\\s*[:\\.{0}]\\s*(\\d?\\d)(?:\\s*[:\\.{0}]\\s*(\\d?\\d))?)?", "({1}|{2})?" });

	private static string RegExpTime24Hour = string.Format(CultureInfo.InvariantCulture, "{0}()", new object[1] { "(\\d?\\d)(?:\\s*[:\\.{0}]\\s*(\\d?\\d)(?:\\s*[:\\.{0}]\\s*(\\d?\\d))?)?" });

	private static string RegExpFormattingLiterals = "^(?:(?:\\\\'|\\\\\\\\|[^'\\\\])*'\\s*((?:\\\\'|\\\\\\\\|[^'\\\\])*)\\s*')*(?:\\\\'|\\\\\\\\|[^'\\\\])*$";

	private static Regex IgnorableStringsRegex = new Regex(RegExpFormattingLiterals, RegexOptions.Compiled | RegexOptions.RightToLeft | RegexOptions.CultureInvariant);

	internal static void Generate(CultureInfo culture, StreamWriter outputText, out string variableName)
	{
		string text = "dateTime" + culture.LCID.ToString(CultureInfo.InvariantCulture);
		outputText.WriteLine("// culture info for {0}", culture.EnglishName);
		outputText.WriteLine("var {0}=new Object;", text);
		string text2 = text + ".";
		OutputArray(outputText, text2 + "k_objAbbreviationsOfDays", culture.DateTimeFormat.AbbreviatedDayNames);
		OutputArray(outputText, text2 + "k_objNamesOfDays", culture.DateTimeFormat.DayNames);
		OutputArray(outputText, text2 + "k_objAbbreviationsOfMonths", culture.DateTimeFormat.AbbreviatedMonthNames);
		OutputArray(outputText, text2 + "k_objNamesOfMonths", culture.DateTimeFormat.MonthNames);
		OutputArray(outputText, text2 + "k_objAbbrevMonthGenitiveNames", culture.DateTimeFormat.AbbreviatedMonthGenitiveNames);
		OutputArray(outputText, text2 + "k_objMonthGenitiveNames", culture.DateTimeFormat.MonthGenitiveNames);
		OutputArray(outputText, text2 + "k_arrIgnorableStrings", GenerateIgnorableStrings(culture));
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "k_reIgnorableDateformatStrings", GenerateIgnorableDateformatStringsRegex(culture));
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "k_strLanguage", culture.TwoLetterISOLanguageName);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "k_reIgnorableStrings", Regex.Escape(RegExpFormattingLiterals));
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "k_strEraInfo", culture.DateTimeFormat.GetEraName(culture.Calendar.Eras[0]));
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "Lcid", culture.LCID.ToString(CultureInfo.InvariantCulture));
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "CalendarType", culture.Calendar.ToString());
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "AMDesignator", culture.DateTimeFormat.AMDesignator);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "PMDesignator", culture.DateTimeFormat.PMDesignator);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "k_intTwoDigitYearMax", culture.DateTimeFormat.Calendar.TwoDigitYearMax);
		outputText.WriteLine("{0}={1}; ", text2 + "k_intFirstDayOfWeek", (int)culture.DateTimeFormat.FirstDayOfWeek);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "k_strDateSeparator", culture.DateTimeFormat.DateSeparator);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "k_strTimeSeparator", culture.DateTimeFormat.TimeSeparator);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "formatLongDate", culture.DateTimeFormat.LongDatePattern);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "formatShortDate", culture.DateTimeFormat.ShortDatePattern);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "formatMonthYear", culture.DateTimeFormat.YearMonthPattern);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "formatLongTime", culture.DateTimeFormat.LongTimePattern);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "formatShortTime", culture.DateTimeFormat.ShortTimePattern);
		outputText.WriteLine("{0}=\"{1}\"; ", text2 + "k_objAnyNamesOfDays", BuildAnyMonthDayRegExp(culture.DateTimeFormat.DayNames, culture.DateTimeFormat.AbbreviatedDayNames));
		BuildMonthRegExp(outputText, text2 + "k_objMonthREs", culture.DateTimeFormat);
		BuildDayRegExp(outputText, text2 + "k_objDayREs", culture.DateTimeFormat.DayNames, culture.DateTimeFormat.AbbreviatedDayNames);
		BuildUnformatDateRegExp(outputText, text2 + "k_objDateInfo", culture);
		BuildUnformatTimeRegExp(outputText, text2 + "k_strUnformatTime", culture);
		outputText.WriteLine("{0}={1}; ", text2 + "k_intDecimalSeparator", (int)NumberFormattingInfo.ParseSeparatorString(culture.NumberFormat.NumberDecimalSeparator));
		outputText.WriteLine("{0}={1}; ", text2 + "k_intGroupSeparator", (int)NumberFormattingInfo.ParseSeparatorString(culture.NumberFormat.NumberGroupSeparator));
		outputText.WriteLine("{0}={1}; ", text2 + "k_intNonNegativeFormat", 0);
		outputText.WriteLine("{0}={1}; ", text2 + "k_intCurrencyNonNegativeFormat", culture.NumberFormat.CurrencyPositivePattern);
		outputText.WriteLine("{0}={1}; ", text2 + "k_intNegativeFormat", culture.NumberFormat.NumberNegativePattern);
		outputText.WriteLine("{0}={1}; ", text2 + "k_intCurrencyNegativeFormat", culture.NumberFormat.CurrencyNegativePattern);
		outputText.WriteLine("{0}={1}; ", text2 + "k_intGrouping", NumberFormattingInfo.EncodeNumberGroupSizes(culture));
		variableName = text;
	}

	private static void OutputArray(StreamWriter outputText, string name, string[] data)
	{
		outputText.Write("{0}=new Array(", name);
		for (int i = 0; i < data.Length; i++)
		{
			if (i != 0)
			{
				outputText.Write(",");
			}
			outputText.Write("\"{0}\"", data[i]);
		}
		outputText.WriteLine(");");
	}

	private static void BuildDayRegExp(StreamWriter outputText, string name, string[] longNames, string[] shortNames)
	{
		if (longNames.Length != shortNames.Length)
		{
			ULS.ShipAssertTag(1831874610u, ULSCat.msoulscat_formservices_runtime, false, "Array length mismatch between 'longNames' and 'shortNames' parameters.");
			throw new ArgumentException(string.Empty, "shortNames");
		}
		outputText.Write("{0}=new Array(", name);
		for (int i = 0; i < longNames.Length; i++)
		{
			if (i != 0)
			{
				outputText.Write(",");
			}
			outputText.Write("new RegExp(\"^({0}|{1})$\", \"i\")", longNames[i], shortNames[i]);
		}
		outputText.WriteLine(");");
	}

	private static void BuildMonthRegExp(StreamWriter outputText, string name, DateTimeFormatInfo dateTimeFormatInfo)
	{
		string[] abbreviatedMonthNames = dateTimeFormatInfo.AbbreviatedMonthNames;
		string[] abbreviatedMonthGenitiveNames = dateTimeFormatInfo.AbbreviatedMonthGenitiveNames;
		string[] monthNames = dateTimeFormatInfo.MonthNames;
		string[] monthGenitiveNames = dateTimeFormatInfo.MonthGenitiveNames;
		outputText.Write("{0}=new Array(", name);
		for (int i = 0; i < abbreviatedMonthNames.Length; i++)
		{
			if (i != 0)
			{
				outputText.Write(",");
			}
			outputText.Write("new RegExp(\"^({0}|{1}|{2}|{3})$\", \"i\")", abbreviatedMonthNames[i], abbreviatedMonthGenitiveNames[i], monthNames[i], monthGenitiveNames[i]);
		}
		outputText.WriteLine(");");
	}

	private static string BuildAnyMonthDayRegExp(string[] longNames, string[] shortNames)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < longNames.Length; i++)
		{
			if (!string.IsNullOrEmpty(longNames[i]))
			{
				if (stringBuilder.Length > 1)
				{
					stringBuilder.Append('|');
				}
				stringBuilder.Append(Regex.Escape(longNames[i]));
				stringBuilder.Append('|');
				stringBuilder.Append(Regex.Escape(shortNames[i]));
			}
		}
		return stringBuilder.ToString();
	}

	private static void BuildUnformatDateRegExp(StreamWriter outputText, string name, CultureInfo culture)
	{
		outputText.Write("{0}=new Array(", name);
		string value = BuildAnyMonthDayRegExp(culture.DateTimeFormat.MonthNames, culture.DateTimeFormat.AbbreviatedMonthNames);
		string value2 = BuildAnyMonthDayRegExp(culture.DateTimeFormat.MonthGenitiveNames, culture.DateTimeFormat.AbbreviatedMonthGenitiveNames);
		DateUnformattingData dateUnformattingData = new DateUnformattingData();
		DateUnformattingData dateUnformattingData2 = new DateUnformattingData();
		string shortDatePattern = culture.DateTimeFormat.ShortDatePattern;
		int num = 0;
		char c = '\0';
		bool flag = false;
		int num2 = 0;
		dateUnformattingData.regExp.Append("^");
		dateUnformattingData2.regExp.Append("^");
		while (num < shortDatePattern.Length)
		{
			char c2 = shortDatePattern[num];
			num++;
			if (c == c2)
			{
				continue;
			}
			switch (c2)
			{
			case 'd':
				c = 'd';
				dateUnformattingData.regExp.Append("(\\\\d\\\\d?)");
				dateUnformattingData2.regExp.Append("(\\\\d\\\\d?)");
				flag = false;
				num2++;
				if (dateUnformattingData.positionDay != 0)
				{
					ULS.SendTraceTag(1831874611u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Day found twice in string shortDateInfo: {0}", dateUnformattingData.ToString());
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormattingInfoInvalid, dateUnformattingData.ToString());
				}
				dateUnformattingData.positionDay = num2;
				dateUnformattingData2.positionDay = num2;
				break;
			case 'M':
				c = 'M';
				dateUnformattingData.regExp.Append("(\\\\d\\\\d?)");
				dateUnformattingData2.regExp.Append('(');
				dateUnformattingData2.regExp.Append(value);
				dateUnformattingData2.regExp.Append('|');
				dateUnformattingData2.regExp.Append(value2);
				dateUnformattingData2.regExp.Append(')');
				flag = false;
				num2++;
				if (dateUnformattingData.positionMonth != 0)
				{
					ULS.SendTraceTag(1831874612u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Month found twice in string shortDateInfo: {0}", dateUnformattingData.ToString());
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormattingInfoInvalid, dateUnformattingData.ToString());
				}
				dateUnformattingData.positionMonth = num2;
				dateUnformattingData2.positionMonth = num2;
				dateUnformattingData2.parseMonthAsText = true;
				break;
			case 'y':
				c = 'y';
				dateUnformattingData.regExp.Append("(\\\\d\\\\d|\\\\d\\\\d\\\\d|\\\\d\\\\d\\\\d\\\\d)");
				dateUnformattingData2.regExp.Append("(\\\\d\\\\d|\\\\d\\\\d\\\\d|\\\\d\\\\d\\\\d\\\\d)");
				flag = false;
				num2++;
				if (dateUnformattingData.positionYear != 0)
				{
					ULS.SendTraceTag(1831874613u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Year found twice in string shortDateInfo: {0}", dateUnformattingData.ToString());
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormattingInfoInvalid, dateUnformattingData.ToString());
				}
				dateUnformattingData.positionYear = num2;
				dateUnformattingData2.positionYear = num2;
				break;
			default:
				if (!flag)
				{
					dateUnformattingData.regExp.Append("(\\\\s*[\\\\/\\\\.\\\\,\\\\-\\\\s\\\\\\\\]\\\\s*)");
					dateUnformattingData2.regExp.Append("(\\\\s*[\\\\/\\\\.\\\\,\\\\-\\\\s\\\\\\\\]\\\\s*)");
					flag = true;
					num2++;
				}
				break;
			}
		}
		if (dateUnformattingData.positionYear == 0 || dateUnformattingData.positionMonth == 0 || dateUnformattingData.positionDay == 0)
		{
			ULS.SendTraceTag(1831874614u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "One of required components of date structure was not detected in shortDateInfo: {0}", dateUnformattingData.ToString());
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormattingInfoInvalid, dateUnformattingData.ToString());
		}
		dateUnformattingData.regExp.Append("$");
		dateUnformattingData2.regExp.Append("$");
		outputText.WriteLine("{{objRE: new RegExp(\"{0}\", \"i\"), intYear: {1}, intMonth: {2}, intDay: {3}, boolParseMonthAsText: {4}}}", dateUnformattingData.regExp.ToString(), dateUnformattingData.positionYear, dateUnformattingData.positionMonth, dateUnformattingData.positionDay, dateUnformattingData.parseMonthAsText ? "true" : "false");
		outputText.WriteLine(",");
		outputText.WriteLine("{{objRE: new RegExp(\"{0}\", \"i\"), intYear: {1}, intMonth: {2}, intDay: {3}, boolParseMonthAsText: {4}}}", dateUnformattingData2.regExp.ToString(), dateUnformattingData2.positionYear, dateUnformattingData2.positionMonth, dateUnformattingData2.positionDay, dateUnformattingData2.parseMonthAsText ? "true" : "false");
		outputText.WriteLine(");");
	}

	private static void BuildUnformatTimeRegExp(StreamWriter outputText, string name, CultureInfo culture)
	{
		outputText.Write("{0}=", name);
		int num = 0;
		if (culture.DateTimeFormat.ShortTimePattern[0] == 't' || culture.DateTimeFormat.LongTimePattern[0] == 't')
		{
			num = 1;
		}
		else if (culture.DateTimeFormat.ShortTimePattern[culture.DateTimeFormat.ShortTimePattern.Length - 1] == 't' || culture.DateTimeFormat.LongTimePattern[culture.DateTimeFormat.LongTimePattern.Length - 1] == 't')
		{
			num = 2;
		}
		else
		{
			string[] allDateTimePatterns = culture.DateTimeFormat.GetAllDateTimePatterns();
			foreach (string text in allDateTimePatterns)
			{
				int num2 = text.IndexOf('t');
				int num3 = text.IndexOf('h');
				if (num2 >= 0 && num3 >= 0)
				{
					num = ((num3 >= num2) ? 1 : 2);
					break;
				}
			}
		}
		string text2;
		int num4;
		int num5;
		int num6;
		int num7;
		switch (num)
		{
		case 1:
			text2 = Regex.Escape(string.Format(CultureInfo.InvariantCulture, RegExpTimeLeadingAMPM, new object[3]
			{
				culture.DateTimeFormat.TimeSeparator,
				culture.DateTimeFormat.AMDesignator.ToUpper(culture),
				culture.DateTimeFormat.PMDesignator.ToUpper(culture)
			}));
			num4 = 2;
			num5 = 3;
			num6 = 4;
			num7 = 1;
			break;
		case 2:
			text2 = Regex.Escape(string.Format(CultureInfo.InvariantCulture, RegExpTimeTrailingAMPM, new object[3]
			{
				culture.DateTimeFormat.TimeSeparator,
				culture.DateTimeFormat.AMDesignator.ToUpper(culture),
				culture.DateTimeFormat.PMDesignator.ToUpper(culture)
			}));
			num4 = 1;
			num5 = 2;
			num6 = 3;
			num7 = 4;
			break;
		default:
			text2 = Regex.Escape(string.Format(CultureInfo.InvariantCulture, RegExpTime24Hour, new object[1] { culture.DateTimeFormat.TimeSeparator }));
			num4 = 1;
			num5 = 2;
			num6 = 3;
			num7 = 4;
			break;
		}
		outputText.Write("{{strRegExp: '{0}', intHours: {1}, intMinutes: {2}, intSeconds: {3}, intAMPM: {4}}}", text2, num4, num5, num6, num7);
		outputText.WriteLine(";");
	}

	private static string[] GenerateIgnorableStrings(CultureInfo culture)
	{
		List<string> list = new List<string>();
		string[] allDateTimePatterns = culture.DateTimeFormat.GetAllDateTimePatterns();
		foreach (string input in allDateTimePatterns)
		{
			Match match = IgnorableStringsRegex.Match(input);
			if (match == null || match.Groups[1].Captures == null)
			{
				continue;
			}
			foreach (Capture capture in match.Groups[1].Captures)
			{
				string text = capture.Value.Replace(".", "").Replace("-", "").Replace("/", "")
					.Replace("\\", "")
					.Trim();
				if (!string.IsNullOrEmpty(text) && !list.Contains(text))
				{
					list.Add(text);
				}
			}
		}
		return list.ToArray();
	}

	private static string GenerateIgnorableDateformatStringsRegex(CultureInfo culture)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = GenerateIgnorableStrings(culture);
		foreach (string str in array)
		{
			stringBuilder.Append(Regex.Escape(str));
			stringBuilder.Append("|");
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Length--;
		}
		return stringBuilder.ToString();
	}
}

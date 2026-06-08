using System;
using System.Globalization;
using System.Threading;
using System.Xml.XPath;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class DataFormatter
{
	private const string ShapeDataTypeAttribute = "Type";

	private const string ShapeDataLanguageIdAttribute = "LangID";

	private const string ShapeDataFormatAttribute = "Format";

	private const string ShapeDataBindingUnitAttribute = "Unit";

	private const string ShapeDataBindingDisplayUnitAttribute = "DisplayUnit";

	private const string ShapeDataBindingUnitLabelAttribute = "UnitLabel";

	private const string ShapeDataBindingServerActionAttribute = "ServerAction";

	private const string ShapeDataBindingCalendarIdAttribute = "CalendarID";

	private const string ShapeDataBindingCurrencyIdAttribute = "CurrencyID";

	private const string DefaultNumberFormat = "{0:0.####} {1}";

	private const string DefaultScientificNumberFormat = "{0:0.####e0} {1}";

	private const string DefaultStringFormat = "{0} {1}";

	private const string DefaultDateTimeFormat = "G";

	private const string DefaultDateFormat = "d";

	private const string DefaultEscFormat = "{0:0.####}";

	private static DateTime visioDateTimeMinValue = new DateTime(1899, 12, 30);

	internal static DateTime VisioDateTimeMinValue => visioDateTimeMinValue;

	internal static string GetUnitString(PTGTypeUnitsFormatting tokenType, UnitLabel unitLabel, VisioCurrency currencyId, bool isMetric)
	{
		bool flag = true;
		string text;
		switch (unitLabel)
		{
		case UnitLabel.LongLowercase:
			flag = true;
			text = "Long";
			break;
		case UnitLabel.LongUppercase:
			flag = false;
			text = "Long";
			break;
		case UnitLabel.ShortLowercase:
			flag = true;
			text = "Short";
			break;
		case UnitLabel.ShortUppercase:
			flag = false;
			text = "Short";
			break;
		case UnitLabel.UniversalLowercase:
			flag = true;
			text = "Short";
			break;
		case UnitLabel.UniversalUppercase:
			flag = false;
			text = "Short";
			break;
		default:
			flag = true;
			text = "Short";
			break;
		}
		string text2;
		if (FormulaToken.IsCurrency((PTGType)tokenType) && currencyId > VisioCurrency.CYID_SYS && currencyId <= VisioCurrency.CYID_CSD)
		{
			if (unitLabel == UnitLabel.ShortLowercase || unitLabel == UnitLabel.ShortUppercase)
			{
				text2 = Thread.CurrentThread.CurrentCulture.NumberFormat.CurrencySymbol;
			}
			else
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
				{
					currencyId.ToString(),
					text
				});
				text2 = StringResourceManager.GetString(text3);
			}
			if (unitLabel != UnitLabel.None && flag)
			{
				text2 = text2.ToLowerInvariant();
			}
		}
		else
		{
			string text4 = ((!isMetric) ? string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
			{
				Enum.GetName(typeof(PTGTypeUnitsFormatting), tokenType),
				text
			}) : string.Format(CultureInfo.InvariantCulture, "{0}_{1}_Metric", new object[2]
			{
				Enum.GetName(typeof(PTGTypeUnitsFormatting), tokenType),
				text
			}));
			text2 = StringResourceManager.GetString(text4);
			if (text2 == null)
			{
				text2 = "";
			}
			if (flag)
			{
				text2 = text2.ToLowerInvariant();
			}
		}
		return text2;
	}

	internal static string ExecuteServerAction(string formattedValue, ServerAction serverAction, CultureInfo cultureInfo)
	{
		if (serverAction == ServerAction.NoAction)
		{
			return formattedValue;
		}
		if (ServerAction.Lowercase == serverAction)
		{
			return formattedValue.ToLower(cultureInfo);
		}
		if (ServerAction.Uppercase == serverAction)
		{
			return formattedValue.ToUpper(cultureInfo);
		}
		return formattedValue;
	}

	internal static Calendar GetCalendar(CultureInfo culture, VisioCalendar calendarId)
	{
		Calendar calendar;
		switch (calendarId)
		{
		case VisioCalendar.Western:
		case VisioCalendar.GregorianUS:
			calendar = new GregorianCalendar(GregorianCalendarTypes.Localized);
			break;
		case VisioCalendar.ArabicHijri:
			calendar = new HijriCalendar();
			break;
		case VisioCalendar.HebrewLunar:
			calendar = new HebrewCalendar();
			break;
		case VisioCalendar.ChineseNational:
			calendar = new TaiwanCalendar();
			break;
		case VisioCalendar.JapaneseEmperor:
			calendar = new JapaneseCalendar();
			break;
		case VisioCalendar.ThaiBuddhist:
			calendar = new ThaiBuddhistCalendar();
			break;
		case VisioCalendar.KoreanDanki:
			calendar = new KoreanCalendar();
			break;
		case VisioCalendar.SakaEra:
			calendar = new JapaneseCalendar();
			break;
		case VisioCalendar.TranslitEnglish:
			calendar = new GregorianCalendar(GregorianCalendarTypes.TransliteratedEnglish);
			break;
		case VisioCalendar.TranslitFrench:
			calendar = new GregorianCalendar(GregorianCalendarTypes.TransliteratedFrench);
			break;
		case VisioCalendar.GregorianMEFrench:
			calendar = new GregorianCalendar(GregorianCalendarTypes.MiddleEastFrench);
			break;
		case VisioCalendar.GregorianArabic:
			calendar = new GregorianCalendar(GregorianCalendarTypes.Arabic);
			break;
		case VisioCalendar.Umalqura:
			calendar = new UmAlQuraCalendar();
			break;
		default:
			calendar = culture.DateTimeFormat.Calendar;
			break;
		}
		bool flag = false;
		Calendar[] optionalCalendars = culture.OptionalCalendars;
		foreach (Calendar calendar2 in optionalCalendars)
		{
			if (calendar2.GetType() == calendar.GetType())
			{
				if (!(calendar2 is GregorianCalendar gregorianCalendar))
				{
					flag = true;
					break;
				}
				if (gregorianCalendar.CalendarType == ((GregorianCalendar)calendar).CalendarType)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			calendar = culture.DateTimeFormat.Calendar;
		}
		return calendar;
	}

	internal static string ParseFormatPicture(string formatString)
	{
		char[] separator = new char[1] { '@' };
		string[] array = formatString.Split(separator);
		return (array.Length > 0) ? array[0] : "{0}";
	}

	internal static string ParseFormatPictureElements(string formatString, PTGTypeUnitsFormatting dftlDstUnitType, out ServerAction serverAction, out UnitLabel unitLabel, out VisioCurrency curID, out PTGTypeUnitsFormatting displayUnitType)
	{
		int languageId;
		VisioCalendar calendarId;
		return ParseFormatPictureElements(formatString, dftlDstUnitType, out serverAction, out unitLabel, out curID, out displayUnitType, out languageId, out calendarId);
	}

	internal static string ParseFormatPictureElements(string formatString, PTGTypeUnitsFormatting dftlDstUnitType, out ServerAction serverAction, out UnitLabel unitLabel, out VisioCurrency curID, out PTGTypeUnitsFormatting displayUnitType, out int languageId, out VisioCalendar calendarId)
	{
		serverAction = ServerAction.NoAction;
		unitLabel = UnitLabel.None;
		curID = VisioCurrency.CYID_SYS;
		displayUnitType = dftlDstUnitType;
		languageId = 1033;
		calendarId = VisioCalendar.Western;
		char[] separator = new char[1] { '@' };
		string[] array = formatString.Split(separator);
		int num = 0;
		string result = ((num < array.Length) ? array[num] : "{0}");
		if (1 < array.Length)
		{
			string value = array[1];
			serverAction = (ServerAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		if (2 < array.Length)
		{
			string value = array[2];
			unitLabel = (UnitLabel)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		if (3 < array.Length)
		{
			string value = array[3];
			curID = (VisioCurrency)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		if (4 < array.Length)
		{
			string value = array[4];
			PTGTypeUnitsFormatting pTGTypeUnitsFormatting = (PTGTypeUnitsFormatting)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			if (pTGTypeUnitsFormatting != 0)
			{
				displayUnitType = pTGTypeUnitsFormatting;
			}
		}
		if (5 < array.Length)
		{
			string value = array[5];
			languageId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		if (6 < array.Length)
		{
			string value = array[6];
			calendarId = (VisioCalendar)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		return result;
	}

	internal static PTGTypeUnitsFormatting ConvertDefaultUnits(PublishedDiagram publishedDiagram, PTGTypeUnitsFormatting dfltUnit)
	{
		PTGTypeUnitsFormatting result = dfltUnit;
		if (publishedDiagram != null)
		{
			VGSPage currentPage = publishedDiagram.GetCurrentPage();
			if (currentPage != null)
			{
				VGSShapeInfo vGSShapeInfo = currentPage.VGSShapeInfo;
				if (vGSShapeInfo != null)
				{
					switch (dfltUnit)
					{
					case PTGTypeUnitsFormatting.ptgAngDFT:
						result = vGSShapeInfo.DefaultUnitsAngle;
						break;
					case PTGTypeUnitsFormatting.ptgTDurDFT:
						result = vGSShapeInfo.DefaultUnitsDuration;
						break;
					case PTGTypeUnitsFormatting.ptgTypDFT:
						result = vGSShapeInfo.DefaultUnitsText;
						break;
					case PTGTypeUnitsFormatting.ptgPageDFT:
						result = vGSShapeInfo.DefaultUnitsPage;
						break;
					}
				}
			}
		}
		return result;
	}

	internal static object ConvertNumberUnits(object value, PTGTypeUnitsFormatting srcUnit, PTGTypeUnitsFormatting dstUnit, int srcDegree, int dstDegree, CultureInfo cultureInfo)
	{
		double value2 = ((!(value is DateTime dateTime)) ? Convert.ToDouble(value, cultureInfo) : dateTime.ToOADate());
		FormulaToken tokenToConvert = new FormulaToken((PTGType)srcUnit, value2, srcDegree);
		value2 = FormulaToken.ConvertValue(tokenToConvert, dstUnit, dstDegree);
		if (dstUnit == PTGTypeUnitsFormatting.ptgEDay || dstUnit == PTGTypeUnitsFormatting.ptgEWeek)
		{
			value2 = Convert.ToInt32(Math.Floor(value2), cultureInfo);
		}
		return value2;
	}

	internal static string FormatDateType(object value, string formatString, CultureInfo cultureInfo)
	{
		if (string.IsNullOrEmpty(formatString))
		{
			formatString = "G";
		}
		if (cultureInfo.LCID == 1041 && cultureInfo.DateTimeFormat.Calendar is JapaneseCalendar)
		{
			formatString = FixCustomFormatForJapaneseLocale(formatString);
		}
		double num = 0.0;
		DateTime dateTime;
		try
		{
			num = Convert.ToDouble(value, cultureInfo);
			dateTime = DateTime.FromOADate(num);
		}
		catch (ArgumentException)
		{
			dateTime = DateTime.MinValue;
			num = dateTime.ToOADate();
		}
		catch (InvalidCastException)
		{
			dateTime = DateTime.MinValue;
			num = dateTime.ToOADate();
		}
		if (dateTime > VisioDateTimeMinValue && dateTime.Date == VisioDateTimeMinValue)
		{
			formatString = "T";
		}
		if (formatString == "G")
		{
			try
			{
				if ((double)Convert.ToInt32(num, cultureInfo) == num)
				{
					formatString = "d";
				}
			}
			catch (ArgumentException)
			{
			}
		}
		return dateTime.ToString(formatString, cultureInfo);
	}

	internal static string FormatDurationType(object value, string formatString, CultureInfo cultureInfo, string unitString)
	{
		if (string.IsNullOrEmpty(formatString))
		{
			return string.Format(cultureInfo, "{0} {1}", new object[2]
			{
				value.ToString(),
				unitString
			});
		}
		double num = Convert.ToDouble(value, cultureInfo);
		checked
		{
			int num2 = (int)num;
			int num3 = (int)((num - (double)num2) * 60.0);
			return string.Format(cultureInfo, "{0}:{1:00}", new object[2] { num2, num3 });
		}
	}

	internal static string FormatNumberType(object value, string formatString, PTGTypeUnitsFormatting dstUnit, int dstDegree, UnitLabel unitLabel, bool isMetric, CultureInfo cultureInfo, string unitString)
	{
		if (string.IsNullOrEmpty(formatString))
		{
			formatString = "{0:0.####} {1}";
		}
		double num;
		try
		{
			num = Convert.ToDouble(value, cultureInfo);
		}
		catch (InvalidCastException)
		{
			num = 0.0;
		}
		string text;
		if (CompoundUnit.IsCompoundUnit(dstUnit))
		{
			CompoundUnit compoundUnit = new CompoundUnit(dstUnit, num, unitLabel, isMetric, formatString, cultureInfo);
			text = compoundUnit.ToString();
		}
		else if (!Fraction.IsFractionalFormat(formatString))
		{
			text = ((!(num > 999999999999999.0) && !(num < -999999999999999.0)) ? string.Format(cultureInfo, formatString, new object[2] { num, unitString }) : string.Format(cultureInfo, "{0:0.####e0} {1}", new object[2] { num, unitString }));
		}
		else
		{
			Fraction fraction = new Fraction(num, formatString, cultureInfo);
			text = fraction.ToString() + " " + unitString;
		}
		if (dstDegree > 1 && formatString.Contains("{1}"))
		{
			text = string.Format(cultureInfo, "{0}^{1}", new object[2] { text, dstDegree });
		}
		return text;
	}

	internal static VisioDataType GetDataTypeFromFormatString(VisioDataType visioDataType, string formatStr)
	{
		if (string.IsNullOrEmpty(formatStr))
		{
			return visioDataType;
		}
		if (string.Compare(formatStr, "{0:0.####}", StringComparison.OrdinalIgnoreCase) == 0 && visioDataType == VisioDataType.String)
		{
			return visioDataType;
		}
		if (visioDataType == VisioDataType.Boolean)
		{
			return VisioDataType.String;
		}
		if (string.Compare(formatStr, "@", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(formatStr, "@+", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(formatStr, "@-", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return VisioDataType.String;
		}
		if (formatStr.StartsWith("U0", StringComparison.Ordinal) || formatStr.StartsWith("u0", StringComparison.Ordinal) || formatStr.EndsWith("UU", StringComparison.Ordinal) || formatStr.EndsWith("UUU", StringComparison.Ordinal))
		{
			return VisioDataType.Currency;
		}
		if (formatStr.Contains("#") || formatStr.Contains("0") || formatStr.Contains("0,") || formatStr.Contains("0."))
		{
			return VisioDataType.Number;
		}
		if (formatStr.Contains("[y]") || formatStr.Contains("[w]") || formatStr.Contains("[d]") || formatStr.Contains("[h]") || formatStr.Contains("[m]") || formatStr.Contains("[s]") || formatStr.Contains("[Y]") || formatStr.Contains("[W]") || formatStr.Contains("[D]") || formatStr.Contains("[H]") || formatStr.Contains("[h]:[mm]") || formatStr.Contains("[m]:[ss]"))
		{
			return VisioDataType.Duration;
		}
		if (formatStr.Contains("m") || formatStr.Contains("M") || formatStr.Contains("d") || formatStr.Contains("y") || formatStr.Contains("h") || formatStr.Contains("H") || formatStr.Contains("s"))
		{
			return VisioDataType.Date;
		}
		return visioDataType;
	}

	internal static string Format(PublishedDiagram publishedDiagram, object value, VisioDataType visioDataType, string formatString, PTGTypeUnitsFormatting srcUnit, PTGTypeUnitsFormatting dstUnit, int srcDegree, int dstDegree, int languageId, VisioCalendar calendarID, ServerAction serverAction, UnitLabel unitLabel, VisioCurrency currencyId)
	{
		if (string.IsNullOrEmpty(value.ToString()))
		{
			if (visioDataType == VisioDataType.Date)
			{
				return "0";
			}
			return string.Empty;
		}
		visioDataType = GetDataTypeFromFormatString(visioDataType, formatString);
		bool isMetric = publishedDiagram?.VGSApp.IsMetric ?? false;
		languageId = ((languageId == 0) ? CultureInfo.CurrentCulture.LCID : languageId);
		CultureInfo cultureInfo = new CultureInfo(languageId);
		if (VisioDataType.Date == visioDataType)
		{
			cultureInfo.DateTimeFormat.Calendar = GetCalendar(cultureInfo, calendarID);
		}
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = cultureInfo;
		if (FormulaToken.IsDefaultType((PTGType)srcUnit))
		{
			srcUnit = ConvertDefaultUnits(publishedDiagram, srcUnit);
		}
		if (FormulaToken.IsDefaultType((PTGType)dstUnit))
		{
			dstUnit = ConvertDefaultUnits(publishedDiagram, dstUnit);
		}
		if (dstUnit != srcUnit && FormulaToken.IsNum((PTGType)srcUnit) && FormulaToken.IsNum((PTGType)dstUnit))
		{
			value = ConvertNumberUnits(value, srcUnit, dstUnit, srcDegree, dstDegree, cultureInfo);
		}
		string unitString = GetUnitString(dstUnit, unitLabel, currencyId, isMetric);
		string formattedValue;
		try
		{
			if (VisioDataType.Date == visioDataType)
			{
				formattedValue = FormatDateType(value, formatString, cultureInfo);
			}
			else if (VisioDataType.Number == visioDataType)
			{
				formattedValue = FormatNumberType(value, formatString, dstUnit, dstDegree, unitLabel, isMetric, cultureInfo, unitString);
			}
			else if (VisioDataType.Duration == visioDataType)
			{
				formattedValue = FormatDurationType(value, formatString, cultureInfo, unitString);
			}
			else
			{
				if (string.IsNullOrEmpty(formatString))
				{
					formatString = "{0} {1}";
				}
				formattedValue = string.Format(cultureInfo, formatString, new object[2] { value, unitString });
			}
		}
		catch (FormatException)
		{
			formatString = "{0} {1}";
			unitString = "";
			formattedValue = string.Format(cultureInfo, formatString, new object[2] { value, unitString });
		}
		formattedValue = ExecuteServerAction(formattedValue, serverAction, cultureInfo).Trim();
		Thread.CurrentThread.CurrentCulture = currentCulture;
		return formattedValue;
	}

	internal static string Format(PublishedDiagram publishedDiagram, XPathNavigator shapeData, object value)
	{
		if (string.IsNullOrEmpty(value.ToString()))
		{
			return string.Empty;
		}
		XmlDataRetriever xmlDataRetriever = new XmlDataRetriever(shapeData);
		VisioDataType visioDataType = VisioDataType.String;
		if (xmlDataRetriever.TryGetAttribute("Type", out var attributeValue))
		{
			visioDataType = (VisioDataType)Enum.Parse(typeof(VisioDataType), attributeValue, ignoreCase: true);
		}
		string attributeValue2;
		int languageId = ((!xmlDataRetriever.TryGetAttribute("LangID", out attributeValue2)) ? CultureInfo.CurrentCulture.LCID : Convert.ToInt32(attributeValue2, CultureInfo.InvariantCulture));
		VisioCalendar calendarID = VisioCalendar.Western;
		if (xmlDataRetriever.TryGetAttribute("CalendarID", out var attributeValue3))
		{
			calendarID = (VisioCalendar)Enum.Parse(typeof(VisioCalendar), attributeValue3, ignoreCase: true);
		}
		if (!xmlDataRetriever.TryGetAttribute("Format", out var attributeValue4))
		{
			attributeValue4 = string.Empty;
		}
		PTGTypeUnitsFormatting pTGTypeUnitsFormatting = PTGTypeUnitsFormatting.ptgNum;
		if (xmlDataRetriever.TryGetAttribute("Unit", out var attributeValue5))
		{
			pTGTypeUnitsFormatting = (PTGTypeUnitsFormatting)Enum.Parse(typeof(PTGTypeUnitsFormatting), attributeValue5, ignoreCase: true);
		}
		PTGTypeUnitsFormatting pTGTypeUnitsFormatting2 = PTGTypeUnitsFormatting.ptgNum;
		pTGTypeUnitsFormatting2 = ((!xmlDataRetriever.TryGetAttribute("DisplayUnit", out var attributeValue6)) ? pTGTypeUnitsFormatting : ((PTGTypeUnitsFormatting)Enum.Parse(typeof(PTGTypeUnitsFormatting), attributeValue6, ignoreCase: true)));
		UnitLabel unitLabel = UnitLabel.None;
		if (xmlDataRetriever.TryGetAttribute("UnitLabel", out var attributeValue7))
		{
			unitLabel = (UnitLabel)Enum.Parse(typeof(UnitLabel), attributeValue7, ignoreCase: true);
		}
		ServerAction serverAction = ServerAction.NoAction;
		if (xmlDataRetriever.TryGetAttribute("ServerAction", out var attributeValue8))
		{
			serverAction = (ServerAction)Enum.Parse(typeof(ServerAction), attributeValue8, ignoreCase: true);
		}
		VisioCurrency currencyId = VisioCurrency.CYID_SYS;
		if (xmlDataRetriever.TryGetAttribute("CurrencyID", out var attributeValue9))
		{
			currencyId = (VisioCurrency)Enum.Parse(typeof(VisioCurrency), attributeValue9, ignoreCase: true);
		}
		int srcDegree = 1;
		int dstDegree = 1;
		return Format(publishedDiagram, value, visioDataType, attributeValue4, pTGTypeUnitsFormatting, pTGTypeUnitsFormatting2, srcDegree, dstDegree, languageId, calendarID, serverAction, unitLabel, currencyId);
	}

	private static string FixCustomFormatForJapaneseLocale(string formatString)
	{
		formatString = formatString.Replace("aaaa", "dddd");
		formatString = formatString.Replace("aaa", "ddd");
		formatString = formatString.Replace("ee", "yy");
		formatString = formatString.Replace("e", "y");
		return formatString;
	}
}

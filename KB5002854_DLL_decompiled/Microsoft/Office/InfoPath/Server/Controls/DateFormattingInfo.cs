using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class DateFormattingInfo : FormattingInfo, IBinarySerializable
{
	internal enum Mode
	{
		Unknown = -1,
		Date = 1,
		Time = 2,
		DateTime = 3,
		None = 4
	}

	internal enum DateFormattingType
	{
		ShortDate,
		LongDate,
		YearMonth,
		Custom,
		None
	}

	internal enum TimeFormattingType
	{
		ShortTime = 7,
		LongTime,
		Custom,
		None
	}

	internal enum InfoPathCalendarType
	{
		NotSet = -1,
		Gregorian = 1,
		Japan = 3,
		Taiwan = 4,
		Korea = 5,
		Hijri = 6,
		Hebrew = 8
	}

	internal class BlockedDateTimeFormats
	{
		internal class DateTimeFormat
		{
			internal string _format;

			internal int _culture;

			internal DateTimeFormat(string format, int culture)
			{
				_format = format;
				_culture = culture;
			}

			public override bool Equals(object obj)
			{
				if (!(obj is DateTimeFormat dateTimeFormat))
				{
					return false;
				}
				if (dateTimeFormat._culture.Equals(_culture))
				{
					return dateTimeFormat._format.Equals(_format);
				}
				return false;
			}

			public override int GetHashCode()
			{
				return _format.GetHashCode() ^ _culture.GetHashCode();
			}
		}

		private Hashtable _blockedFormatTable;

		internal BlockedDateTimeFormats()
		{
			_blockedFormatTable = new Hashtable();
			AddBlockedFormat(1028, "M'月'd'日'");
			AddBlockedFormat(1036, "HH' h 'mm");
			AddBlockedFormat(1037, "dd בMMMM yyyy");
			AddBlockedFormat(1037, "dddd dd בMMMM yyyy");
			AddBlockedFormat(1037, "ddd dd בMMMM yyyy");
			AddBlockedFormat(1038, "MMMM d.");
			AddBlockedFormat(1041, "M'月'd'日'");
			AddBlockedFormat(1042, "M'월' d'일'");
			AddBlockedFormat(1045, "d MMMM");
			AddBlockedFormat(1052, "MMMM dd");
			AddBlockedFormat(1052, "h:mm.tt");
			AddBlockedFormat(1052, "h:mm:ss.tt");
			AddBlockedFormat(1053, "'den 'd MMMM");
			AddBlockedFormat(1054, "MMMM dd");
			AddBlockedFormat(1062, "d. MMMM");
			AddBlockedFormat(1063, "MMMM d 'd.'");
			AddBlockedFormat(1066, "dd MMMM yyyy");
			AddBlockedFormat(1066, "dd MMMM");
			AddBlockedFormat(1066, "MMMM yyyy");
			AddBlockedFormat(1069, "MMMM dd");
			AddBlockedFormat(1078, "dd MMMM");
			AddBlockedFormat(1079, "yyyy 'წლის' dd MM, dddd");
			AddBlockedFormat(1104, "d MMMM");
			AddBlockedFormat(1125, "MMMM dd");
			AddBlockedFormat(2052, "M'月'd'日'");
			AddBlockedFormat(2060, "dd-MMM-yy");
			AddBlockedFormat(2060, "H' h 'mm");
			AddBlockedFormat(2060, "H' h 'm' min '");
			AddBlockedFormat(2060, "H' h 'm' min 's' s '");
			AddBlockedFormat(2067, "H.mm' u.'");
			AddBlockedFormat(2070, "HH'H'mm'm'");
			AddBlockedFormat(3079, "d.MMMyyyy");
			AddBlockedFormat(3082, "HH'H'mm'''");
			AddBlockedFormat(3084, "d MMMM");
			AddBlockedFormat(3084, "H' h 'mm");
			AddBlockedFormat(5132, "HH' h 'mm");
			AddBlockedFormat(6156, "HH' h 'mm");
			AddBlockedFormat(7177, "dd MMMM");
		}

		private void AddBlockedFormat(int lcid, string format)
		{
			DateTimeFormat dateTimeFormat = new DateTimeFormat(format, lcid);
			_blockedFormatTable.Add(dateTimeFormat, dateTimeFormat);
		}

		public bool IsFormatBlocked(int lcid, string format)
		{
			return _blockedFormatTable.Contains(new DateTimeFormat(format, lcid));
		}
	}

	internal const string Iso8601_TimeFormat = "HH:mm:ss";

	internal const string Iso8601_DateFormat = "yyyy-MM-dd";

	internal const string Iso8601_DateTimeFormat = "yyyy-MM-ddTHH:mm:ss";

	private static Regex _timeZonePresent = new Regex("(Z|[-\\+]\\d\\d:\\d\\d)", RegexOptions.Compiled | RegexOptions.RightToLeft | RegexOptions.CultureInvariant);

	private static Regex _stripSeconds = new Regex(".ss(:?\\.f+)?", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private string _displayFormat = string.Empty;

	private Mode _dataType;

	private bool _noSeconds;

	private bool _useAltCalendar;

	private bool _englishStringsAlways;

	private string _timeFormat;

	private string _dateFormat;

	private DateFormattingType _dateFormatType;

	private TimeFormattingType _timeFormatType;

	private InfoPathCalendarType _calendar = InfoPathCalendarType.NotSet;

	internal static readonly BlockedDateTimeFormats _blockedDateTimeFormats = new BlockedDateTimeFormats();

	internal override int Lcid
	{
		get
		{
			if (_englishStringsAlways)
			{
				return 1033;
			}
			return base.Lcid;
		}
	}

	internal string DisplayFormat
	{
		get
		{
			if (IsUsingCurrentCulture())
			{
				return ConstructDisplayFormat();
			}
			return _displayFormat;
		}
	}

	internal bool IsCalendarSet => _calendar != InfoPathCalendarType.NotSet;

	internal SPCalendarType CalendarType
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (_calendar != InfoPathCalendarType.NotSet)
			{
				return (SPCalendarType)_calendar;
			}
			return GetCalendarId(Lcid, _useAltCalendar);
		}
	}

	private string Iso8601Format
	{
		get
		{
			string result = "yyyy-MM-ddTHH:mm:ss";
			switch (_dataType)
			{
			case Mode.Date:
				result = "yyyy-MM-dd";
				break;
			case Mode.Time:
				result = "HH:mm:ss";
				break;
			}
			return result;
		}
	}

	internal Mode DataType => _dataType;

	internal DateFormattingInfo()
	{
		_dataType = Mode.Unknown;
	}

	internal DateFormattingInfo(EnhancedBinaryReader reader)
	{
		Deserialize(reader);
	}

	internal DateFormattingInfo(string xslDisplayFormat)
		: this(xslDisplayFormat, null)
	{
	}

	internal DateFormattingInfo(string xslDisplayFormat, BaseControl control)
		: base(control)
	{
		_dateFormatType = DateFormattingType.ShortDate;
		if (ParseDisplayFormatting(xslDisplayFormat) && !IsUsingCurrentCulture())
		{
			_displayFormat = ConstructDisplayFormat();
		}
	}

	private static Mode GetModeFromString(string formatType)
	{
		if (formatType.Equals("\"time\"", StringComparison.OrdinalIgnoreCase))
		{
			return Mode.Time;
		}
		if (formatType.Equals("\"date\"", StringComparison.OrdinalIgnoreCase))
		{
			return Mode.Date;
		}
		if (formatType.Equals("\"datetime\"", StringComparison.OrdinalIgnoreCase))
		{
			return Mode.DateTime;
		}
		return Mode.Unknown;
	}

	private bool ParseDisplayFormatting(string displayFormat)
	{
		string timeFormat = null;
		string dateFormat = null;
		FormattingInfo.SplitDisplayFormattingFromXsl(displayFormat, out var type, out var keys, out var values);
		_dataType = GetModeFromString(type);
		for (int i = 0; i < keys.Length; i++)
		{
			string text = keys[i];
			string text2 = values[i];
			switch (text)
			{
			case "locale":
			{
				if (int.TryParse(text2, out var result4))
				{
					SetLcid(result4);
					break;
				}
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormattingInfoBadLocal);
			}
			case "dateFormat":
				dateFormat = text2;
				break;
			case "timeFormat":
				timeFormat = text2;
				break;
			case "noSeconds":
			{
				_noSeconds = int.TryParse(text2, out var result2) && result2 != 0;
				break;
			}
			case "useAltCalendar":
			{
				_useAltCalendar = int.TryParse(text2, out var result3) && result3 != 0;
				break;
			}
			case "englishStringsAlways":
			{
				_englishStringsAlways = int.TryParse(text2, out var result) && result != 0;
				break;
			}
			case "calendar":
				try
				{
					text2 = text2.Trim();
					if (!text2.Equals("2", StringComparison.Ordinal))
					{
						_calendar = (InfoPathCalendarType)Enum.Parse(typeof(InfoPathCalendarType), text2);
						break;
					}
					_calendar = InfoPathCalendarType.Gregorian;
					_englishStringsAlways = true;
					SetLcid(1033);
				}
				catch (ArgumentException)
				{
					_calendar = InfoPathCalendarType.NotSet;
				}
				break;
			}
		}
		if (_dataType == Mode.Date || _dataType == Mode.DateTime)
		{
			SetDateFormat(dateFormat);
		}
		else
		{
			_dateFormatType = DateFormattingType.None;
			_dateFormat = string.Empty;
		}
		if (_dataType == Mode.Time || _dataType == Mode.DateTime)
		{
			SetTimeFormat(timeFormat);
		}
		else
		{
			_timeFormatType = TimeFormattingType.None;
			_timeFormat = string.Empty;
		}
		if (_dataType == Mode.DateTime && _dateFormatType != DateFormattingType.None && _timeFormatType != TimeFormattingType.None)
		{
			AddErrorOrThrowException(InfoPathResourceManager.Ids.FormattingInfoDateTimeNotAllowed, ConverterLogId.FormattingInfoDateTimeNotAllowed);
			return false;
		}
		return true;
	}

	private void SetTimeFormat(string timeFormat)
	{
		if (timeFormat == null)
		{
			if (_noSeconds)
			{
				_timeFormatType = TimeFormattingType.ShortTime;
				if (!IsUsingCurrentCulture())
				{
					_timeFormat = CultureInfo.GetCultureInfo(Lcid).DateTimeFormat.ShortTimePattern;
				}
			}
			else
			{
				_timeFormatType = TimeFormattingType.LongTime;
				if (!IsUsingCurrentCulture())
				{
					_timeFormat = CultureInfo.GetCultureInfo(Lcid).DateTimeFormat.LongTimePattern;
				}
			}
		}
		else
		{
			_timeFormatType = TimeFormattingType.Custom;
			if (timeFormat == "none")
			{
				_timeFormatType = TimeFormattingType.None;
				_timeFormat = string.Empty;
			}
			else if (_noSeconds)
			{
				_timeFormat = _stripSeconds.Replace(timeFormat, "");
			}
			else
			{
				_timeFormat = timeFormat;
			}
		}
		if (!string.IsNullOrEmpty(_timeFormat) && _blockedDateTimeFormats.IsFormatBlocked(Lcid, _timeFormat))
		{
			AddErrorOrThrowException(InfoPathResourceManager.Ids.FormattingInfoTimeFormatNotAllowed, ConverterLogId.FormattingInfoTimeFormatNotAllowed, _timeFormat);
		}
	}

	private void SetDateFormat(string dateFormat)
	{
		switch (dateFormat)
		{
		case "Short Date":
			_dateFormatType = DateFormattingType.ShortDate;
			break;
		case "Long Date":
			_dateFormatType = DateFormattingType.LongDate;
			break;
		case "Year Month":
			_dateFormatType = DateFormattingType.YearMonth;
			break;
		case "none":
			_dateFormatType = DateFormattingType.None;
			_dateFormat = string.Empty;
			break;
		default:
			_dateFormatType = DateFormattingType.Custom;
			_dateFormat = dateFormat;
			break;
		}
		if (!string.IsNullOrEmpty(_dateFormat) && _blockedDateTimeFormats.IsFormatBlocked(Lcid, _dateFormat))
		{
			AddErrorOrThrowException(InfoPathResourceManager.Ids.FormattingInfoDateFormatNotAllowed, ConverterLogId.FormattingInfoDateFormatNotAllowed, _dateFormat);
		}
	}

	private string GetTimeFormat()
	{
		if (_timeFormat != null)
		{
			return _timeFormat;
		}
		int timeFormatType = (int)_timeFormatType;
		return timeFormatType.ToString(CultureInfo.InvariantCulture);
	}

	private string GetDateFormat()
	{
		switch (_dateFormatType)
		{
		case DateFormattingType.ShortDate:
		case DateFormattingType.LongDate:
		case DateFormattingType.YearMonth:
		{
			int dateFormatType = (int)_dateFormatType;
			return dateFormatType.ToString(CultureInfo.InvariantCulture);
		}
		case DateFormattingType.Custom:
		case DateFormattingType.None:
			return _dateFormat;
		default:
			return "";
		}
	}

	private string ConstructDisplayFormat()
	{
		if (_dataType == Mode.Unknown)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormattingInfoInvalid);
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { (int)_dataType });
		switch (_dataType)
		{
		case Mode.Time:
			return string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2]
			{
				text,
				GetTimeFormat()
			});
		case Mode.Date:
			return string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2]
			{
				text,
				GetDateFormat()
			});
		case Mode.DateTime:
			if (_dateFormatType != DateFormattingType.None)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2]
				{
					text,
					GetDateFormat()
				});
			}
			if (_timeFormatType != TimeFormattingType.None)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2]
				{
					text,
					GetTimeFormat()
				});
			}
			return "";
		default:
			return text;
		}
	}

	internal static bool HasStarDateFormatting(FormattingInfo formattingInfo)
	{
		if (formattingInfo is DateFormattingInfo dateFormattingInfo)
		{
			return !dateFormattingInfo.IsCalendarSet;
		}
		return false;
	}

	internal static SPCalendarType GetCalendarId(int lcid, bool useAlternateCalendar)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		SPCalendarType result = (SPCalendarType)1;
		switch (lcid)
		{
		case 1025:
		case 1125:
			result = (SPCalendarType)6;
			break;
		case 1054:
			result = (SPCalendarType)7;
			break;
		case 1056:
		case 1065:
			if (useAlternateCalendar)
			{
				result = (SPCalendarType)6;
			}
			break;
		case 1041:
			if (useAlternateCalendar)
			{
				result = (SPCalendarType)3;
			}
			break;
		case 1042:
			if (useAlternateCalendar)
			{
				result = (SPCalendarType)5;
			}
			break;
		case 1028:
			if (useAlternateCalendar)
			{
				result = (SPCalendarType)4;
			}
			break;
		}
		if (useAlternateCalendar && lcid != 1025 && CultureInfo.GetCultureInfo(lcid).TwoLetterISOLanguageName.Equals("ar", StringComparison.OrdinalIgnoreCase))
		{
			result = (SPCalendarType)6;
		}
		return result;
	}

	private static CultureInfo GetCultureInfoFromLCIDAndCalendarType(int lcid, SPCalendarType calendarId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected I4, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		CultureInfo cultureInfo;
		Calendar calendar;
		switch (calendarId - 1)
		{
		default:
			if ((int)calendarId != 16)
			{
				goto case 1;
			}
			cultureInfo = new CultureInfo("hi-IN");
			calendar = new GregorianCalendar();
			calendar.TwoDigitYearMax = 1960;
			break;
		case 0:
			cultureInfo = new CultureInfo(lcid, useUserOverride: false);
			calendar = ((lcid != 1065) ? new GregorianCalendar() : new GregorianCalendar(GregorianCalendarTypes.USEnglish));
			break;
		case 2:
			cultureInfo = new CultureInfo("ja-JP");
			calendar = new JapaneseCalendar();
			break;
		case 3:
			cultureInfo = new CultureInfo("zh-TW");
			calendar = new TaiwanCalendar();
			break;
		case 4:
			cultureInfo = new CultureInfo("ko-KR");
			calendar = new KoreanCalendar();
			break;
		case 5:
			cultureInfo = new CultureInfo("ar-SA");
			calendar = new HijriCalendar();
			break;
		case 6:
			cultureInfo = new CultureInfo("th-TH");
			calendar = new ThaiBuddhistCalendar();
			break;
		case 7:
			cultureInfo = new CultureInfo("he-IL");
			calendar = new HebrewCalendar();
			break;
		case 1:
			cultureInfo = new CultureInfo(lcid, useUserOverride: false);
			calendar = new GregorianCalendar();
			break;
		}
		cultureInfo.DateTimeFormat.Calendar = calendar;
		return cultureInfo;
	}

	internal static string GetTimezone(string strIsoDateTime)
	{
		Match match = _timeZonePresent.Match(strIsoDateTime);
		if (!match.Success)
		{
			return string.Empty;
		}
		return match.Value;
	}

	private static bool ValidateUnformatedDate(DateTime dateValue, CultureInfo culture)
	{
		bool result = true;
		Calendar calendar = culture.DateTimeFormat.Calendar;
		if (calendar is JapaneseCalendar && calendar.GetEra(dateValue) == calendar.Eras[0])
		{
			result = calendar.GetYear(dateValue) <= calendar.TwoDigitYearMax;
		}
		return result;
	}

	private bool TryParseIso8601(string formattedValue, out DateTime dateValue, out string isoString)
	{
		bool flag = false;
		dateValue = DateTime.Now;
		isoString = string.Empty;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		flag = DateTime.TryParseExact(formattedValue, Iso8601Format, invariantCulture, DateTimeStyles.None, out dateValue);
		if (flag)
		{
			isoString = formattedValue;
		}
		else if (_dataType == Mode.DateTime)
		{
			if (_dateFormatType != DateFormattingType.None)
			{
				flag = DateTime.TryParseExact(formattedValue, "yyyy-MM-dd", invariantCulture, DateTimeStyles.None, out dateValue);
			}
			else if (_timeFormatType != TimeFormattingType.None)
			{
				flag = DateTime.TryParseExact(formattedValue, "HH:mm:ss", invariantCulture, DateTimeStyles.NoCurrentDateDefault, out dateValue);
			}
			if (flag)
			{
				isoString = dateValue.ToString(Iso8601Format, CultureInfo.InvariantCulture);
			}
		}
		return flag;
	}

	internal override string Unformat(string formattedValue)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (_dataType != Mode.DateTime && _dataType != Mode.Date && _dataType != Mode.Time)
		{
			return formattedValue;
		}
		CultureInfo cultureInfoFromLCIDAndCalendarType = GetCultureInfoFromLCIDAndCalendarType(Lcid, CalendarType);
		string text = FormattingInfo.ReplaceNonLatinDigitsAndPunctuation(formattedValue);
		string timezone = GetTimezone(text);
		string text2 = (string.IsNullOrEmpty(timezone) ? text : text.Replace(timezone, null));
		if (!TryParseIso8601(text2, out var dateValue, out var isoString))
		{
			if (!DateTime.TryParse(text2, cultureInfoFromLCIDAndCalendarType, (_dataType == Mode.Time) ? (DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.NoCurrentDateDefault) : DateTimeStyles.None, out dateValue) || !ValidateUnformatedDate(dateValue, cultureInfoFromLCIDAndCalendarType))
			{
				cultureInfoFromLCIDAndCalendarType = GetCultureInfoFromLCIDAndCalendarType(Lcid, (SPCalendarType)1);
				if (!DateTime.TryParse(text2, cultureInfoFromLCIDAndCalendarType, (_dataType == Mode.Time) ? (DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.NoCurrentDateDefault) : DateTimeStyles.None, out dateValue))
				{
					return formattedValue;
				}
			}
			isoString = dateValue.ToString(Iso8601Format, CultureInfo.InvariantCulture);
		}
		if (timezone != null)
		{
			isoString += timezone;
		}
		return isoString;
	}

	internal override string Format(string unformattedValue)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		string text2 = null;
		bool flag = string.IsNullOrEmpty(GetTimezone(unformattedValue));
		CultureInfo cultureInfoFromLCIDAndCalendarType = GetCultureInfoFromLCIDAndCalendarType(Lcid, CalendarType);
		if (!DateTime.TryParse(unformattedValue, CultureInfo.InvariantCulture, (!flag) ? DateTimeStyles.AdjustToUniversal : DateTimeStyles.None, out var result))
		{
			return unformattedValue;
		}
		if (!flag)
		{
			result = AdjustUtcToSPLocalTime(result);
		}
		text2 = FormatDateInternal(result, cultureInfoFromLCIDAndCalendarType, unformattedValue);
		text = FormatTimeInternal(result, cultureInfoFromLCIDAndCalendarType);
		switch (_dataType)
		{
		case Mode.Date:
			return text2;
		case Mode.Time:
			return text;
		case Mode.DateTime:
			if (!string.IsNullOrEmpty(text2))
			{
				return text2;
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return "";
		default:
			return unformattedValue;
		}
	}

	private string FormatDateInternal(DateTime dateValue, CultureInfo culture, string unformattedValue)
	{
		string result = string.Empty;
		if (_dataType == Mode.Date || (_dataType == Mode.DateTime && _dateFormatType != DateFormattingType.None))
		{
			string text;
			switch (_dateFormatType)
			{
			case DateFormattingType.LongDate:
				text = "D";
				break;
			case DateFormattingType.ShortDate:
				text = "d";
				break;
			case DateFormattingType.YearMonth:
				text = "Y";
				break;
			case DateFormattingType.Custom:
			case DateFormattingType.None:
				text = _dateFormat;
				break;
			default:
				text = "d";
				break;
			}
			if (string.IsNullOrEmpty(text))
			{
				result = string.Empty;
			}
			else
			{
				try
				{
					result = dateValue.ToString(text, culture.DateTimeFormat);
				}
				catch (ArgumentOutOfRangeException)
				{
					result = unformattedValue;
				}
			}
		}
		return result;
	}

	private string FormatTimeInternal(DateTime dateValue, CultureInfo culture)
	{
		string result = string.Empty;
		if (_dataType == Mode.Time || (_dataType == Mode.DateTime && _timeFormatType != TimeFormattingType.None))
		{
			string text;
			switch (_timeFormatType)
			{
			case TimeFormattingType.ShortTime:
				text = "t";
				break;
			case TimeFormattingType.LongTime:
				text = "T";
				break;
			case TimeFormattingType.Custom:
			case TimeFormattingType.None:
				text = _timeFormat;
				break;
			default:
				text = "t";
				break;
			}
			result = ((!string.IsNullOrEmpty(text)) ? dateValue.ToString(text, culture.DateTimeFormat) : string.Empty);
		}
		return result;
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		string variableName = (IsUsingCurrentCulture() ? null : string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "dateTime", Lcid }));
		scriptWriter.WriteStartArray();
		scriptWriter.WriteVariableReference("BaseControl._objDateFormatting");
		scriptWriter.WriteStartArray();
		if (!IsUsingCurrentCulture())
		{
			scriptWriter.WriteVariableReference(variableName);
		}
		else
		{
			scriptWriter.WriteValue(value: false);
		}
		scriptWriter.WriteValue(DisplayFormat);
		scriptWriter.WriteValue((int)_dateFormatType);
		scriptWriter.WriteValue((int)_timeFormatType);
		scriptWriter.WriteValue(_useAltCalendar);
		scriptWriter.WriteValue(_englishStringsAlways);
		scriptWriter.WriteValue((int)_calendar);
		scriptWriter.WriteEndArray();
		scriptWriter.WriteEndArray();
	}

	internal static void SetTimeZoneForRequest(ushort timeZoneId)
	{
		GlobalStorage.SetItem(GlobalItems.TimeZoneId, timeZoneId);
	}

	internal static ushort GetCurrentTimeZoneId()
	{
		SPTimeZone sPTimeZoneObject = GetSPTimeZoneObject();
		if (sPTimeZoneObject == null)
		{
			return 0;
		}
		return sPTimeZoneObject.ID;
	}

	private static bool TryGetCachedTimeZoneId(out ushort timeZoneId)
	{
		timeZoneId = 0;
		if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			if (GlobalStorage.IsDefined(GlobalItems.TimeZoneId))
			{
				timeZoneId = GlobalStorage.GetItem<ushort>(GlobalItems.TimeZoneId);
			}
		}
		else if (!GlobalStorage.GetItem<bool>(GlobalItems.IsConversionInProgress))
		{
			GlobalPTCContext item = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData);
			timeZoneId = item.LocalTimeZone;
		}
		return timeZoneId != 0;
	}

	private static SPTimeZone GetSPTimeZoneObject()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPTimeZone val = null;
		ushort timeZoneId = 0;
		if (TryGetCachedTimeZoneId(out timeZoneId))
		{
			foreach (SPTimeZone item in (SPBaseCollection)SPRegionalSettings.GlobalTimeZones)
			{
				SPTimeZone val2 = item;
				if (val2.ID == timeZoneId)
				{
					val = val2;
					break;
				}
			}
		}
		else if (SPContext.Current != null && SPContext.Current.RegionalSettings != null)
		{
			val = SPContext.Current.RegionalSettings.TimeZone;
			SetTimeZoneForRequest(val.ID);
		}
		if (val == null)
		{
			ULS.SendTraceTag(1831874667u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "DateFormattingInfo:GetSPTimeZoneObject. Could not resolve to a valid SPTimeZone.");
		}
		return val;
	}

	internal static int CalculateSPLocalTimeOffset()
	{
		SPTimeZone sPTimeZoneObject = GetSPTimeZoneObject();
		if (sPTimeZoneObject != null)
		{
			DateTime utcNow = DateTime.UtcNow;
			return (int)(sPTimeZoneObject.UTCToLocalTime(utcNow) - utcNow).TotalMinutes;
		}
		ULS.SendTraceTag(1831874668u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "DateFormattingInfo:CalculateSPLocalTimeOffset:SPTimeZone object is Null, using server time zone.");
		DateTime now = DateTime.Now;
		return (int)TimeZone.CurrentTimeZone.GetUtcOffset(now).TotalMinutes;
	}

	internal static DateTime AdjustUtcToSPLocalTime(DateTime dateValue)
	{
		SPTimeZone sPTimeZoneObject = GetSPTimeZoneObject();
		if (sPTimeZoneObject != null)
		{
			return sPTimeZoneObject.UTCToLocalTime(dateValue);
		}
		ULS.SendTraceTag(1831874670u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "DateFormattingInfo:AdjustUtcToSPLocalTime. TimeZone is null, using Server TimeZone.");
		return dateValue.ToLocalTime();
	}

	internal static DateTime AdjustSPLocalTimeToUtc(DateTime dateValue)
	{
		SPTimeZone sPTimeZoneObject = GetSPTimeZoneObject();
		if (sPTimeZoneObject != null)
		{
			return sPTimeZoneObject.LocalTimeToUTC(dateValue);
		}
		ULS.SendTraceTag(1831874671u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "DateFormattingInfo:AdjustSPLocalTimeToUtc. TimeZone is null, using Server TimeZone.");
		return dateValue.ToUniversalTime();
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		SerializeBase(writer);
		writer.WriteStringOrNull(_displayFormat);
		writer.Write((int)_dataType);
		writer.Write(_noSeconds);
		writer.Write(_useAltCalendar);
		writer.Write(_englishStringsAlways);
		writer.WriteStringOrNull(_timeFormat);
		writer.WriteStringOrNull(_dateFormat);
		writer.Write((int)_dateFormatType);
		writer.Write((int)_timeFormatType);
		writer.Write((int)_calendar);
	}

	private void Deserialize(EnhancedBinaryReader reader)
	{
		DeserializeBase(reader);
		_displayFormat = reader.ReadStringOrNull();
		_dataType = (Mode)reader.ReadInt32();
		_noSeconds = reader.ReadBoolean();
		_useAltCalendar = reader.ReadBoolean();
		_englishStringsAlways = reader.ReadBoolean();
		_timeFormat = reader.ReadStringOrNull();
		_dateFormat = reader.ReadStringOrNull();
		_dateFormatType = (DateFormattingType)reader.ReadInt32();
		_timeFormatType = (TimeFormattingType)reader.ReadInt32();
		_calendar = (InfoPathCalendarType)reader.ReadInt32();
	}

	internal string AdjustValueForDateTimeNode(string unformatedOldValue, string unformatedNewValue)
	{
		bool flag = true;
		if (string.IsNullOrEmpty(unformatedNewValue) || string.IsNullOrEmpty(unformatedOldValue))
		{
			return unformatedNewValue;
		}
		if (_dateFormatType == DateFormattingType.None && _timeFormatType == TimeFormattingType.None)
		{
			return unformatedNewValue;
		}
		if (_dateFormatType != DateFormattingType.None && _timeFormatType != TimeFormattingType.None)
		{
			return unformatedNewValue;
		}
		string text = unformatedNewValue;
		bool flag2 = !string.IsNullOrEmpty(GetTimezone(unformatedOldValue));
		if (DateTime.TryParse(unformatedOldValue, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var result))
		{
			if (flag2)
			{
				result = AdjustUtcToSPLocalTime(result);
			}
			string timezone = GetTimezone(unformatedNewValue);
			if (!string.IsNullOrEmpty(timezone))
			{
				unformatedNewValue = unformatedNewValue.Replace(timezone, null);
			}
			if (DateTime.TryParse(unformatedNewValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
			{
				DateTime localTime = result2;
				if (_dateFormatType != DateFormattingType.None)
				{
					localTime = MergeDateTime(result2, result);
				}
				else if (_timeFormatType != TimeFormattingType.None)
				{
					localTime = MergeDateTime(result, result2);
				}
				text = localTime.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(timezone))
				{
					text += timezone;
				}
				else if (flag2)
				{
					text += CalculateISO8601TimeZoneOffset(localTime);
				}
			}
		}
		return text;
	}

	private static DateTime MergeDateTime(DateTime datePart, DateTime timePart)
	{
		return new DateTime(datePart.Year, datePart.Month, datePart.Day, timePart.Hour, timePart.Minute, timePart.Second);
	}

	private static string CalculateISO8601TimeZoneOffset(DateTime localTime)
	{
		StringBuilder stringBuilder = new StringBuilder();
		TimeSpan timeSpan = AdjustSPLocalTimeToUtc(localTime) - localTime;
		if (timeSpan.TotalMinutes == 0.0)
		{
			stringBuilder.Append("Z");
		}
		else
		{
			if (timeSpan.TotalMinutes > 0.0)
			{
				stringBuilder.Append("-");
			}
			else
			{
				stringBuilder.Append("+");
				timeSpan = timeSpan.Negate();
			}
			stringBuilder.Append(timeSpan.Hours.ToString("00", CultureInfo.InvariantCulture));
			stringBuilder.Append(":");
			stringBuilder.Append(timeSpan.Minutes.ToString("00", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	internal static bool IsIso8601DateTime(string formattedDate)
	{
		string timezone = GetTimezone(formattedDate);
		if (!string.IsNullOrEmpty(timezone))
		{
			formattedDate = formattedDate.Replace(timezone, null);
		}
		DateTime result;
		return DateTime.TryParseExact(formattedDate, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
	}
}

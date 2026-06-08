using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldDateTime", ServerTypeId = "{4F9DC9B4-D900-40eb-94B9-008ABBFB22E1}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldDateTime : SPField
{
	private const string FromFieldName = "From";

	private const string UntilFieldName = "Until";

	private static readonly Guid s_guidRefactorParseValueInternal = new Guid("68FE2CCF-9CA7-43CF-B507-016D451DE94C");

	private SPRegionalSettings m_regionalSettings;

	private SPTimeZone m_timeZone;

	private DateOptions m_dateOptions;

	private Dictionary<string, object> m_fieldSchema;

	private static readonly Guid s_guidRefactorGetJsonClientFormFieldSchema = new Guid("8502B764-21E1-4DA3-8086-5EA27CC14BBB");

	public override Type FieldValueType => typeof(DateTime);

	public override object PreviewValueTyped => DateTime.Now;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = null;
			bool flag = base.Fields.List != null && base.Fields.List.BaseTemplate == SPListTemplateType.Whereabouts;
			baseFieldControl = ((flag && base.InternalName == "From") ? new FromField() : ((!flag || !(base.InternalName == "Until")) ? new DateTimeField() : new UntilField()));
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileDateTimeField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileDateTimeField();

	[ClientCallable(Name = "DateTimeCalendarType")]
	[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.Custom, Value = "If the list has an external data source, the value MUST be CalendarType.None")]
	public SPCalendarType CalendarType
	{
		get
		{
			if (!base.HasExternalDataSource && GetFieldIntValue("CalType", out var outInt))
			{
				return (SPCalendarType)outInt;
			}
			return SPCalendarType.None;
		}
		set
		{
			SetFieldIntValue("CalType", (int)value);
		}
	}

	[ClientCallable]
	public SPDateTimeFieldFormatType DisplayFormat
	{
		get
		{
			SPDateTimeFieldFormatType result = SPDateTimeFieldFormatType.DateTime;
			if (!base.HasExternalDataSource)
			{
				string fieldAttributeValue = GetFieldAttributeValue("Format", 16);
				if (!string.IsNullOrEmpty(fieldAttributeValue) && (fieldAttributeValue == "DateOnly" || fieldAttributeValue == "DateTime"))
				{
					result = (SPDateTimeFieldFormatType)Enum.Parse(typeof(SPDateTimeFieldFormatType), fieldAttributeValue);
				}
			}
			return result;
		}
		set
		{
			SetFieldAttributeValue("Format", Enum.GetName(SPDateTimeFieldFormatType.DateOnly.GetType(), value));
		}
	}

	[ClientCallable]
	public SPDateTimeFieldFriendlyFormatType FriendlyDisplayFormat
	{
		get
		{
			SPDateTimeFieldFriendlyFormatType result = SPDateTimeFieldFriendlyFormatType.Unspecified;
			if (!base.HasExternalDataSource)
			{
				string fieldAttributeValue = GetFieldAttributeValue("FriendlyDisplayFormat", 42);
				if (!string.IsNullOrEmpty(fieldAttributeValue))
				{
					switch (fieldAttributeValue)
					{
					case "Unspecified":
					case "Disabled":
					case "Relative":
						result = (SPDateTimeFieldFriendlyFormatType)Enum.Parse(typeof(SPDateTimeFieldFriendlyFormatType), fieldAttributeValue);
						break;
					}
				}
			}
			return result;
		}
		set
		{
			SetFieldAttributeValue("FriendlyDisplayFormat", Enum.GetName(SPDateTimeFieldFriendlyFormatType.Unspecified.GetType(), value));
		}
	}

	public override object DefaultValueTyped
	{
		get
		{
			string text = (string)base.DefaultValueTyped;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if (SPUtility.StsCompareStrings(text, "[Today]"))
			{
				SPWeb web = base.Fields.Web;
				SPTimeZone timeZone = SPContext.GetContext(web).RegionalSettings.TimeZone;
				DateTime dateTime = timeZone.UTCToLocalTime(DateTime.UtcNow);
				if (DisplayFormat != SPDateTimeFieldFormatType.DateOnly)
				{
					dateTime = dateTime.AddHours(1.0);
				}
				DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0, new GregorianCalendar());
				return dateTime2;
			}
			try
			{
				DateTime dateTime3 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text);
				if (DefaultValue == null || DisplayFormat != SPDateTimeFieldFormatType.DateTime)
				{
					return dateTime3;
				}
				SPWeb web2 = base.Fields.Web;
				SPTimeZone timeZone2 = SPContext.GetContext(web2).RegionalSettings.TimeZone;
				return timeZone2.UTCToLocalTime(dateTime3);
			}
			catch (FormatException)
			{
				return null;
			}
		}
	}

	private SPRegionalSettings RegionalSettings
	{
		get
		{
			if (m_regionalSettings == null && base.Fields.Web != null)
			{
				if (base.Fields.Web.CurrentUser != null && base.Fields.Web.CurrentUser.RegionalSettings != null)
				{
					m_regionalSettings = base.Fields.Web.CurrentUser.RegionalSettings;
				}
				else
				{
					m_regionalSettings = base.Fields.Web.RegionalSettings;
				}
			}
			return m_regionalSettings;
		}
	}

	private SPTimeZone TimeZone
	{
		get
		{
			if (m_timeZone == null)
			{
				SPRegionalSettings regionalSettings = RegionalSettings;
				if (regionalSettings != null)
				{
					m_timeZone = regionalSettings.TimeZone;
				}
			}
			return m_timeZone;
		}
	}

	private string TimeZoneDifference
	{
		get
		{
			SPTimeZone timeZone = TimeZone;
			if (timeZone != null)
			{
				DateTime utcNow = DateTime.UtcNow;
				return timeZone.UTCToLocalTime(utcNow).Subtract(utcNow).ToString();
			}
			return string.Empty;
		}
	}

	private SPCalendarType CSRFieldCalendarType
	{
		get
		{
			if (CalendarType != SPCalendarType.None)
			{
				return CalendarType;
			}
			return (SPCalendarType)(((int?)RegionalSettings?.CalendarType) ?? ((int)CalendarType));
		}
	}

	private DateOptions DateOptions
	{
		get
		{
			if (m_dateOptions == null)
			{
				SPRegionalSettings regionalSettings = RegionalSettings;
				if (regionalSettings != null)
				{
					m_dateOptions = new DateOptions(regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), CSRFieldCalendarType, SPUtility.BitsToString(regionalSettings.WorkDays, 7), (regionalSettings.FirstDayOfWeek >= 0) ? regionalSettings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (regionalSettings.TimeZone.ID >= 0) ? TimeZoneDifference : null, null);
				}
			}
			return m_dateOptions;
		}
	}

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldDateTime) && FieldRenderingControl.GetType() == typeof(DateTimeField))
			{
				return "clienttemplates.js";
			}
			return string.Empty;
		}
		set
		{
			base.JSLink = value;
		}
	}

	public SPFieldDateTime(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldDateTime(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldDateTime(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	internal SPFieldDateTime(SPFieldCollection fields, int index, string typeName)
		: base(fields, index, typeName)
	{
	}

	public static string GetFieldValueAsText(DateTime data, SPWeb web, SPDateFormat dateformat)
	{
		return SPUtility.FormatDate(web, data, dateformat);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null || value is DBNull)
		{
			return string.Empty;
		}
		DateTime data = (DateTime)value;
		return GetFieldValueAsText(data, base.Fields.Web, (DisplayFormat != SPDateTimeFieldFormatType.DateTime) ? SPDateFormat.DateOnly : SPDateFormat.DateTime);
	}

	public static string GetFieldValueAsHtml(DateTime data, SPWeb web, SPDateFormat dateformat)
	{
		return SPHttpUtility.HtmlEncode(GetFieldValueAsText(data, web, dateformat));
	}

	public override void ParseAndSetValue(SPListItem item, string value)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		item[base.InternalName] = ParseValue(item, value);
	}

	public override object ParseValue(SPListItem item, string value)
	{
		return ParseValueInternal(item, value, bDefaultDateToday: true);
	}

	private object ParseValueInternal(SPListItem item, string value, bool bDefaultDateToday)
	{
		CheckRequiredValue(value);
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!SPKillSwitch.IsActivated(s_guidRefactorParseValueInternal, "03/27/2018", "Refactor ParseValueInternal"))
		{
			SPWeb parentWeb = base.ParentList.ParentWeb;
			return ParseDateTimeValue(parentWeb, value, DateOptions, DisplayFormat, CSRFieldCalendarType, bDefaultDateToday, item.ListItems.QueryInternal.DatesInUtc);
		}
		SPWeb parentWeb2 = base.ParentList.ParentWeb;
		DateTime maxValue = DateTime.MaxValue;
		try
		{
			maxValue = ParseDateTime(parentWeb2, DateOptions, value, bDefaultDateToday);
		}
		catch (ArgumentException)
		{
			try
			{
				maxValue = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value, fPreserveMilliseconds: true);
			}
			catch (Exception)
			{
				DateTime date = new DateTime(2012, 2, 23, 14, 25, 0);
				if (DisplayFormat == SPDateTimeFieldFormatType.DateOnly)
				{
					throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SPFieldDateTime_ValidationErrorDateOnly"), new object[1] { SPSharedDateUtils.ComputeDateRangeString(DateOptions, date) }));
				}
				throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SPFieldDateTime_ValidationErrorDateTime"), new object[1] { parentWeb2.Request.FormatDateAsStringCore(parentWeb2.Url, date, (short)CSRFieldCalendarType, 0, bToWebLocalTime: false) }));
			}
		}
		if (maxValue != DateTime.MaxValue && item.ListItems.QueryInternal.DatesInUtc)
		{
			SPContext context = SPContext.GetContext(parentWeb2);
			maxValue = context.RegionalSettings.TimeZone.LocalTimeToUTC(maxValue);
		}
		return maxValue;
	}

	internal static DateTime ParseDateTimeValue(SPWeb web, string value, DateOptions dateOptions, SPDateTimeFieldFormatType displayFormat, SPCalendarType calType, bool bDefaultDateToday, bool bDatesInUtc)
	{
		DateTime maxValue = DateTime.MaxValue;
		try
		{
			maxValue = ParseDateTime(web, dateOptions, value, bDefaultDateToday);
		}
		catch (ArgumentException)
		{
			try
			{
				maxValue = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value, fPreserveMilliseconds: true);
			}
			catch (Exception)
			{
				DateTime date = new DateTime(2012, 2, 23, 14, 25, 0);
				if (displayFormat == SPDateTimeFieldFormatType.DateOnly)
				{
					throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SPFieldDateTime_ValidationErrorDateOnly"), new object[1] { SPSharedDateUtils.ComputeDateRangeString(dateOptions, date) }));
				}
				throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SPFieldDateTime_ValidationErrorDateTime"), new object[1] { web.Request.FormatDateAsStringCore(web.Url, date, (short)calType, 0, bToWebLocalTime: false) }));
			}
		}
		if (maxValue != DateTime.MaxValue && bDatesInUtc)
		{
			SPContext context = SPContext.GetContext(web);
			maxValue = context.RegionalSettings.TimeZone.LocalTimeToUTC(maxValue);
		}
		return maxValue;
	}

	private static DateTime ParseDateTime(SPWeb web, DateOptions spDateOptions, string value, bool bDefaultDateToday)
	{
		string text = value.Trim();
		if (text != value)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1701525300u, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException));
		}
		SPContext context = SPContext.GetContext(web);
		string text2 = null;
		string text3 = null;
		string timeSeparator = context.RegionalSettings.TimeSeparator;
		string dateSeparator = context.RegionalSettings.DateSeparator;
		if (spDateOptions == null)
		{
			spDateOptions = context.RegionalSettings.DateOptions;
		}
		int num = 0;
		DateTime dateTime2;
		if ((!string.IsNullOrEmpty(timeSeparator) && (num = value.IndexOf(timeSeparator, StringComparison.Ordinal)) >= 0) || (!string.IsNullOrEmpty(context.RegionalSettings.DateOptions.AMDesignator) && (num = value.IndexOf(context.RegionalSettings.DateOptions.AMDesignator, StringComparison.Ordinal)) >= 0) || (!string.IsNullOrEmpty(context.RegionalSettings.DateOptions.PMDesignator) && (num = value.IndexOf(context.RegionalSettings.DateOptions.PMDesignator, StringComparison.Ordinal)) >= 0))
		{
			if (!SPKillSwitch.IsActivated(new Guid("7A9FBC4F-C6FE-4981-9554-4F815A1B2D0C"), "10/26/2017", "Handle when date and time separators are the same character") && string.Equals(dateSeparator, timeSeparator, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(timeSeparator) && (num = value.IndexOf(timeSeparator, StringComparison.Ordinal)) >= 0)
			{
				for (; num >= 0 && value[num] != ' '; num++)
				{
				}
			}
			else
			{
				while (num >= 0 && value[num] != ' ')
				{
					num--;
				}
			}
			text2 = value.Substring(0, num + 1);
			if (string.IsNullOrEmpty(text2))
			{
				if (!bDefaultDateToday)
				{
					return DateTime.MaxValue;
				}
				SPTimeZone timeZone = context.RegionalSettings.TimeZone;
				DateTime dateTime = timeZone.UTCToLocalTime(DateTime.UtcNow);
				dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
			}
			else
			{
				dateTime2 = SPUtility.ParseDate(web, spDateOptions, text2, SPDateFormat.DateOnly, bToUTC: false);
			}
			text3 = value.Substring(num + 1, value.Length - num - 1);
			text3 = text3.Trim();
		}
		else
		{
			text2 = value;
			dateTime2 = SPUtility.ParseDate(web, spDateOptions, text2, SPDateFormat.DateOnly, bToUTC: false);
		}
		DateTime dtTime = dateTime2;
		if (!string.IsNullOrEmpty(text3))
		{
			bool flag = (((string.IsNullOrEmpty(context.RegionalSettings.DateOptions.AMDesignator) || text3.IndexOf(context.RegionalSettings.DateOptions.AMDesignator, StringComparison.Ordinal) < 0) && (string.IsNullOrEmpty(context.RegionalSettings.DateOptions.PMDesignator) || text3.IndexOf(context.RegionalSettings.DateOptions.PMDesignator, StringComparison.Ordinal) < 0)) ? true : false);
			string format = (flag ? context.RegionalSettings.DateOptions.TimePattern24Hour : context.RegionalSettings.DateOptions.TimePattern12Hour);
			if (!context.RegionalSettings.DateOptions.ParseTime(text3, format, ref dtTime))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1701525301u, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException));
			}
		}
		if (dtTime == DateTime.MaxValue)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1701525302u, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException));
		}
		return dtTime;
	}

	public override string GetValidatedString(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return ((!(value is string)) ? ((DateTime)value) : DateTime.Parse(value.ToString(), DateTimeFormatInfo.InvariantInfo)).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", DateTimeFormatInfo.InvariantInfo);
	}

	public override object GetFieldValue(string value)
	{
		if (base.ParentList == null || base.ParentList.ParentWeb == null)
		{
			return null;
		}
		return GetFieldValueInternal(base.ParentList.ParentWeb, value, (DisplayFormat == SPDateTimeFieldFormatType.DateOnly) ? SPDateFormat.DateOnly : SPDateFormat.DateTime, bToUtc: false);
	}

	internal static DateTime GetFieldValueInternal(SPWeb web, string value, SPDateFormat dateFormat, bool bToUtc)
	{
		DateTime result;
		try
		{
			result = SPUtility.ParseDate(web, value, dateFormat, bToUtc);
			if (result == DateTime.MaxValue || result == DateTime.MinValue)
			{
				throw new SPException();
			}
		}
		catch (Exception)
		{
			try
			{
				result = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value, fPreserveMilliseconds: true);
			}
			catch (Exception)
			{
				if (!DateTime.TryParse(value, CultureInfo.InvariantCulture, bToUtc ? DateTimeStyles.AdjustToUniversal : DateTimeStyles.None, out result))
				{
					result = DateTime.MinValue;
				}
			}
		}
		return result;
	}

	internal override int Compare(string lhs, string rhs, params object[] argsRest)
	{
		int num = 0;
		if (string.IsNullOrEmpty(lhs) || string.IsNullOrEmpty(rhs))
		{
			if (!string.IsNullOrEmpty(lhs))
			{
				return 1;
			}
			if (!string.IsNullOrEmpty(rhs))
			{
				return -1;
			}
			return 0;
		}
		SPDateFormat sPDateFormat = SPDateFormat.DateTime;
		bool bToUtc = true;
		if (argsRest.Length > 0 && argsRest[0] is SPDateFormat)
		{
			sPDateFormat = (SPDateFormat)argsRest[0];
		}
		if (argsRest.Length > 1 && argsRest[1] is bool)
		{
			bToUtc = (bool)argsRest[1];
		}
		DateTime fieldValueInternal = GetFieldValueInternal(base.ParentList.ParentWeb, lhs, SPDateFormat.DateTime, bToUtc);
		DateTime fieldValueInternal2 = GetFieldValueInternal(base.ParentList.ParentWeb, rhs, SPDateFormat.DateTime, bToUtc);
		if (sPDateFormat == SPDateFormat.DateOnly)
		{
			return fieldValueInternal.Date.CompareTo(fieldValueInternal2.Date);
		}
		return fieldValueInternal.CompareTo(fieldValueInternal2);
	}

	internal static object GetDateTimeFromObject(SPWeb web, SPDateFormat df, object objValue, bool bToUtc)
	{
		if (objValue == null || objValue is DBNull)
		{
			return null;
		}
		DateTime dateTime = ((!(objValue is DateTime)) ? GetFieldValueInternal(web, objValue as string, df, bToUtc) : ((DateTime)objValue));
		return dateTime;
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.Eq && op != SPDataCompOp.Neq && op != SPDataCompOp.Gt && op != SPDataCompOp.Lt && op != SPDataCompOp.Geq && op != SPDataCompOp.Leq && op != SPDataCompOp.IsNull)
		{
			return op == SPDataCompOp.IsNotNull;
		}
		return true;
	}

	public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
	{
		if (m_fieldSchema == null)
		{
			m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
			if (mode == SPControlMode.New || mode == SPControlMode.Edit)
			{
				m_fieldSchema["DisplayFormat"] = DisplayFormat;
				SPRegionalSettings regionalSettings = RegionalSettings;
				if (regionalSettings != null)
				{
					if (!SPKillSwitch.IsActivated(s_guidRefactorGetJsonClientFormFieldSchema, "03/16/2018", "Refactor GetJsonClientFormFieldSchema"))
					{
						PopulateSchema(regionalSettings, m_fieldSchema);
						SPCalendarType cSRFieldCalendarType = CSRFieldCalendarType;
						m_fieldSchema["CalendarType"] = cSRFieldCalendarType;
						m_fieldSchema["TimeZoneDifference"] = TimeZoneDifference;
						m_fieldSchema["DefaultValueFormatted"] = GetFormattedDateForClientRender(DefaultValueTyped, mode, alwaysIncludeTime: false);
					}
					else
					{
						SPCalendarType cSRFieldCalendarType2 = CSRFieldCalendarType;
						m_fieldSchema["CalendarType"] = cSRFieldCalendarType2;
						m_fieldSchema["ShowWeekNumber"] = regionalSettings.ShowWeeks;
						m_fieldSchema["TimeSeparator"] = regionalSettings.TimeSeparator;
						m_fieldSchema["TimeZoneDifference"] = TimeZoneDifference;
						m_fieldSchema["FirstDayOfWeek"] = regionalSettings.FirstDayOfWeek;
						m_fieldSchema["FirstWeekOfYear"] = regionalSettings.FirstWeekOfYear;
						m_fieldSchema["HijriAdjustment"] = regionalSettings.AdjustHijriDays;
						m_fieldSchema["WorkWeek"] = SPUtility.BitsToString(regionalSettings.WorkDays, 7);
						m_fieldSchema["LocaleId"] = regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture);
						m_fieldSchema["LanguageId"] = Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
						DateTime minDate = DateTime.MinValue;
						DateTime maxDate = DateTime.MaxValue;
						SPSharedDateUtils.ComputeMinMaxDateTime(ref minDate, ref maxDate, cSRFieldCalendarType2);
						m_fieldSchema["MinJDay"] = SPSharedDateUtils.LocalDateToJulianDay(minDate);
						m_fieldSchema["MaxJDay"] = SPSharedDateUtils.LocalDateToJulianDay(maxDate);
						if (DisplayFormat == SPDateTimeFieldFormatType.DateTime && DateOptions != null)
						{
							m_fieldSchema["HoursMode24"] = regionalSettings.Time24;
							m_fieldSchema["HoursOptions"] = DateOptions.GetHoursString(regionalSettings.Time24, hasMinutes: false);
						}
						m_fieldSchema["DefaultValueFormatted"] = GetFormattedDateForClientRender(DefaultValueTyped, mode, alwaysIncludeTime: false);
					}
				}
			}
		}
		return m_fieldSchema;
	}

	internal static void PopulateSchema(SPRegionalSettings settings, Dictionary<string, object> schema)
	{
		if (settings != null && schema != null)
		{
			string text = SPUtility.BitsToString(settings.WorkDays, 7);
			short calendarType = settings.CalendarType;
			string text2 = string.Empty;
			SPTimeZone timeZone = settings.TimeZone;
			if (timeZone != null)
			{
				DateTime utcNow = DateTime.UtcNow;
				text2 = (string)(schema["TimeZoneDifference"] = timeZone.UTCToLocalTime(utcNow).Subtract(utcNow).ToString());
			}
			schema["CalendarType"] = calendarType;
			schema["ShowWeekNumber"] = settings.ShowWeeks;
			schema["TimeSeparator"] = settings.TimeSeparator;
			schema["FirstDayOfWeek"] = settings.FirstDayOfWeek;
			schema["FirstWeekOfYear"] = settings.FirstWeekOfYear;
			schema["HijriAdjustment"] = settings.AdjustHijriDays;
			schema["WorkWeek"] = text;
			schema["LocaleId"] = settings.LocaleId.ToString(CultureInfo.InvariantCulture);
			schema["LanguageId"] = Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
			DateTime minDate = DateTime.MinValue;
			DateTime maxDate = DateTime.MaxValue;
			SPSharedDateUtils.ComputeMinMaxDateTime(ref minDate, ref maxDate, (SPCalendarType)calendarType);
			schema["MinJDay"] = SPSharedDateUtils.LocalDateToJulianDay(minDate);
			schema["MaxJDay"] = SPSharedDateUtils.LocalDateToJulianDay(maxDate);
			DateOptions dateOptions = new DateOptions(settings.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)calendarType, text, (settings.FirstDayOfWeek >= 0) ? settings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, settings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (settings.TimeZone.ID >= 0) ? text2 : null, null);
			if (dateOptions != null)
			{
				schema["HoursMode24"] = settings.Time24;
				schema["HoursOptions"] = dateOptions.GetHoursString(settings.Time24, hasMinutes: false);
			}
		}
	}

	public override object ValidateAndParseValue(SPListItem item, string value)
	{
		object obj = ParseValueInternal(item, value, bDefaultDateToday: false);
		if (obj == null)
		{
			if (base.Required)
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField"));
			}
			return null;
		}
		DateTime dateTime = (DateTime)obj;
		DateTime minDate = DateTime.MinValue;
		DateTime maxDate = DateTime.MaxValue;
		SPSharedDateUtils.ComputeMinMaxDateTime(ref minDate, ref maxDate, CSRFieldCalendarType);
		if (dateTime == DateTime.MaxValue)
		{
			throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ErrorMessageValidatorRange"), new object[2]
			{
				SPSharedDateUtils.ComputeDateRangeString(DateOptions, minDate),
				SPSharedDateUtils.ComputeDateRangeString(DateOptions, maxDate)
			}));
		}
		if (!(dateTime >= minDate) || (dateTime.Year >= maxDate.Year && (dateTime.Year != maxDate.Year || (dateTime.Month >= maxDate.Month && (dateTime.Month != maxDate.Month || dateTime.Day > maxDate.Day)))))
		{
			throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ErrorMessageValidatorRange"), new object[2]
			{
				SPSharedDateUtils.ComputeDateRangeString(DateOptions, minDate),
				SPSharedDateUtils.ComputeDateRangeString(DateOptions, maxDate)
			}));
		}
		return dateTime;
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		if (item == null || mode == SPControlMode.Invalid)
		{
			return string.Empty;
		}
		object value = ((mode == SPControlMode.New) ? DefaultValueTyped : item[base.InternalName]);
		DateTime dateTime = SPUtility.ComputeUniqueFieldDateTime(base.Fields.List, this, item, mode, RegionalSettings);
		if (dateTime != DateTime.MinValue)
		{
			value = TimeZone.UTCToLocalTime(dateTime);
		}
		return GetFormattedDateForClientRender(value, mode, alwaysIncludeTime: true);
	}

	private string GetFormattedDateForClientRender(object value, SPControlMode mode, bool alwaysIncludeTime)
	{
		if (value == null)
		{
			return string.Empty;
		}
		DateTime date = (DateTime)value;
		if (mode == SPControlMode.Display)
		{
			SPWeb web = base.Fields.Web;
			SPDateFormat fmtDate = ((DisplayFormat != SPDateTimeFieldFormatType.DateTime) ? SPDateFormat.DateOnly : SPDateFormat.DateTime);
			return web.Request.FormatDateAsStringCore(web.Url, date, (short)CSRFieldCalendarType, (int)fmtDate, bToWebLocalTime: false);
		}
		if (base.HasExternalDataSource && date.Kind == DateTimeKind.Utc)
		{
			date = date.ToLocalTime();
		}
		string text = string.Empty;
		SimpleDate simpleDate = SPSharedDateUtils.ConvertDateTimeToSimpleDate(RegionalSettings, DateOptions, date);
		try
		{
			text = DateOptions.GetShortDateString(simpleDate);
		}
		catch
		{
		}
		if (alwaysIncludeTime || DisplayFormat == SPDateTimeFieldFormatType.DateTime)
		{
			return text + " " + date.Hour + RegionalSettings.TimeSeparator + date.Minute;
		}
		return text;
	}
}

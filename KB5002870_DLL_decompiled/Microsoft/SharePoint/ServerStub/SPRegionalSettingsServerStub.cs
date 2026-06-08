using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ServerStub(typeof(SPRegionalSettings), TargetTypeId = "{84c424a9-a1d6-46ba-8398-c46257ecd25b}")]
internal class SPRegionalSettingsServerStub : Microsoft.SharePoint.Client.ServerStub
{
	private static string[] s_valueProperties = new string[29]
	{
		"AdjustHijriDays", "AlternateCalendarType", "AM", "CalendarType", "Collation", "CollationLCID", "DateFormat", "DateSeparator", "DecimalSeparator", "DigitGrouping",
		"FirstDayOfWeek", "FirstWeekOfYear", "IsEastAsia", "IsRightToLeft", "IsUIRightToLeft", "ListSeparator", "LocaleId", "NegativeSign", "NegNumberMode", "PM",
		"PositiveSign", "ShowWeeks", "ThousandSeparator", "Time24", "TimeMarkerPosition", "TimeSeparator", "WorkDayEndHour", "WorkDays", "WorkDayStartHour"
	};

	private static string[] s_refProperties = new string[3] { "InstalledLanguages", "TimeZone", "TimeZones" };

	private static Guid s_targetTypeId = new Guid("{84c424a9-a1d6-46ba-8398-c46257ecd25b}");

	protected override Type TargetType => typeof(SPRegionalSettings);

	protected override Guid TargetTypeId => s_targetTypeId;

	protected override string TargetTypeScriptClientFullName => "SP.RegionalSettings";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	private static void Update_MethodProxy(SPRegionalSettings target, XmlNodeList xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, XmlNodeList xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRegionalSettings val = (SPRegionalSettings)((target is SPRegionalSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Update")
		{
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRegionalSettings val = (SPRegionalSettings)((target is SPRegionalSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AdjustHijriDays":
			CheckBlockedGetProperty("AdjustHijriDays", proxyContext);
			return val.AdjustHijriDays;
		case "AlternateCalendarType":
			CheckBlockedGetProperty("AlternateCalendarType", proxyContext);
			return val.AlternateCalendarType;
		case "AM":
			CheckBlockedGetProperty("AM", proxyContext);
			return val.AM;
		case "CalendarType":
			CheckBlockedGetProperty("CalendarType", proxyContext);
			return val.CalendarType;
		case "Collation":
			CheckBlockedGetProperty("Collation", proxyContext);
			return val.Collation;
		case "CollationLCID":
			CheckBlockedGetProperty("CollationLCID", proxyContext);
			return val.CollationLCID;
		case "DateFormat":
			CheckBlockedGetProperty("DateFormat", proxyContext);
			return val.DateFormat;
		case "DateSeparator":
			CheckBlockedGetProperty("DateSeparator", proxyContext);
			return val.DateSeparator;
		case "DecimalSeparator":
			CheckBlockedGetProperty("DecimalSeparator", proxyContext);
			return val.DecimalSeparator;
		case "DigitGrouping":
			CheckBlockedGetProperty("DigitGrouping", proxyContext);
			return val.DigitGrouping;
		case "FirstDayOfWeek":
			CheckBlockedGetProperty("FirstDayOfWeek", proxyContext);
			return val.FirstDayOfWeek;
		case "FirstWeekOfYear":
			CheckBlockedGetProperty("FirstWeekOfYear", proxyContext);
			return val.FirstWeekOfYear;
		case "InstalledLanguages":
			CheckBlockedGetProperty("InstalledLanguages", proxyContext);
			return val.InstalledLanguages;
		case "IsEastAsia":
			CheckBlockedGetProperty("IsEastAsia", proxyContext);
			return val.IsEastAsia;
		case "IsRightToLeft":
			CheckBlockedGetProperty("IsRightToLeft", proxyContext);
			return val.IsRightToLeft;
		case "IsUIRightToLeft":
			CheckBlockedGetProperty("IsUIRightToLeft", proxyContext);
			return val.IsUIRightToLeft;
		case "ListSeparator":
			CheckBlockedGetProperty("ListSeparator", proxyContext);
			return val.ListSeparator;
		case "LocaleId":
			CheckBlockedGetProperty("LocaleId", proxyContext);
			return val.LocaleId;
		case "NegativeSign":
			CheckBlockedGetProperty("NegativeSign", proxyContext);
			return val.NegativeSign;
		case "NegNumberMode":
			CheckBlockedGetProperty("NegNumberMode", proxyContext);
			return val.NegNumberMode;
		case "PM":
			CheckBlockedGetProperty("PM", proxyContext);
			return val.PM;
		case "PositiveSign":
			CheckBlockedGetProperty("PositiveSign", proxyContext);
			return val.PositiveSign;
		case "ShowWeeks":
			CheckBlockedGetProperty("ShowWeeks", proxyContext);
			return val.ShowWeeks;
		case "ThousandSeparator":
			CheckBlockedGetProperty("ThousandSeparator", proxyContext);
			return val.ThousandSeparator;
		case "Time24":
			CheckBlockedGetProperty("Time24", proxyContext);
			return val.Time24;
		case "TimeMarkerPosition":
			CheckBlockedGetProperty("TimeMarkerPosition", proxyContext);
			return val.TimeMarkerPosition;
		case "TimeSeparator":
			CheckBlockedGetProperty("TimeSeparator", proxyContext);
			return val.TimeSeparator;
		case "TimeZone":
			CheckBlockedGetProperty("TimeZone", proxyContext);
			return val.TimeZone;
		case "TimeZones":
			CheckBlockedGetProperty("TimeZones", proxyContext);
			return val.TimeZones;
		case "WorkDayEndHour":
			CheckBlockedGetProperty("WorkDayEndHour", proxyContext);
			return val.WorkDayEndHour;
		case "WorkDays":
			CheckBlockedGetProperty("WorkDays", proxyContext);
			return val.WorkDays;
		case "WorkDayStartHour":
			CheckBlockedGetProperty("WorkDayStartHour", proxyContext);
			return val.WorkDayStartHour;
		default:
			return base.GetProperty(target, propName, proxyContext);
		}
	}

	protected override void SetProperty(object target, string propName, XmlNode node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRegionalSettings val = (SPRegionalSettings)((target is SPRegionalSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AdjustHijriDays":
			CheckBlockedSetProperty("AdjustHijriDays", proxyContext);
			val.AdjustHijriDays = DataConverter.ToInt16(node, proxyContext);
			break;
		case "AlternateCalendarType":
			CheckBlockedSetProperty("AlternateCalendarType", proxyContext);
			val.AlternateCalendarType = DataConverter.ToInt16(node, proxyContext);
			break;
		case "CalendarType":
			CheckBlockedSetProperty("CalendarType", proxyContext);
			val.CalendarType = DataConverter.ToInt16(node, proxyContext);
			break;
		case "Collation":
			CheckBlockedSetProperty("Collation", proxyContext);
			val.Collation = DataConverter.ToInt16(node, proxyContext);
			break;
		case "FirstDayOfWeek":
			CheckBlockedSetProperty("FirstDayOfWeek", proxyContext);
			val.FirstDayOfWeek = DataConverter.ToUInt32(node, proxyContext);
			break;
		case "FirstWeekOfYear":
			CheckBlockedSetProperty("FirstWeekOfYear", proxyContext);
			val.FirstWeekOfYear = DataConverter.ToInt16(node, proxyContext);
			break;
		case "LocaleId":
			CheckBlockedSetProperty("LocaleId", proxyContext);
			val.LocaleId = DataConverter.ToUInt32(node, proxyContext);
			break;
		case "ShowWeeks":
			CheckBlockedSetProperty("ShowWeeks", proxyContext);
			val.ShowWeeks = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "Time24":
			CheckBlockedSetProperty("Time24", proxyContext);
			val.Time24 = DataConverter.ToBoolean(node, proxyContext);
			break;
		case "TimeZone":
			CheckBlockedSetProperty("TimeZone", proxyContext);
			val.TimeZone = DataConverter.GetObject<SPTimeZone>(node, proxyContext);
			break;
		case "WorkDayEndHour":
			CheckBlockedSetProperty("WorkDayEndHour", proxyContext);
			val.WorkDayEndHour = DataConverter.ToInt16(node, proxyContext);
			break;
		case "WorkDays":
			CheckBlockedSetProperty("WorkDays", proxyContext);
			val.WorkDays = DataConverter.ToInt16(node, proxyContext);
			break;
		case "WorkDayStartHour":
			CheckBlockedSetProperty("WorkDayStartHour", proxyContext);
			val.WorkDayStartHour = DataConverter.ToInt16(node, proxyContext);
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override bool HasProperty(string propName, bool valueObject)
	{
		if (valueObject && Array.IndexOf(s_valueProperties, propName) >= 0)
		{
			return true;
		}
		if (!valueObject && Array.IndexOf(s_refProperties, propName) >= 0)
		{
			return true;
		}
		return base.HasProperty(propName, valueObject);
	}

	protected override bool WriteOnePropertyValueAsJson(JsonWriter writer, object target, ClientQueryProperty field, ProxyContext proxyContext)
	{
		bool flag = false;
		SPRegionalSettings val = (SPRegionalSettings)((target is SPRegionalSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		switch (field.Name)
		{
		case "AdjustHijriDays":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AdjustHijriDays", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, val.AdjustHijriDays, proxyContext);
			break;
		case "AlternateCalendarType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AlternateCalendarType", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, val.AlternateCalendarType, proxyContext);
			break;
		case "AM":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("AM", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.AM, proxyContext);
			break;
		case "CalendarType":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CalendarType", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, val.CalendarType, proxyContext);
			break;
		case "Collation":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Collation", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, val.Collation, proxyContext);
			break;
		case "CollationLCID":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("CollationLCID", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.CollationLCID, proxyContext);
			break;
		case "DateFormat":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DateFormat", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.DateFormat, proxyContext);
			break;
		case "DateSeparator":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DateSeparator", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DateSeparator, proxyContext);
			break;
		case "DecimalSeparator":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DecimalSeparator", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DecimalSeparator, proxyContext);
			break;
		case "DigitGrouping":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("DigitGrouping", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.DigitGrouping, proxyContext);
			break;
		case "FirstDayOfWeek":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FirstDayOfWeek", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.FirstDayOfWeek, proxyContext);
			break;
		case "FirstWeekOfYear":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("FirstWeekOfYear", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, val.FirstWeekOfYear, proxyContext);
			break;
		case "InstalledLanguages":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("InstalledLanguages", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.InstalledLanguages, field.ObjectQuery, proxyContext);
			break;
		case "IsEastAsia":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsEastAsia", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsEastAsia, proxyContext);
			break;
		case "IsRightToLeft":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsRightToLeft", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsRightToLeft, proxyContext);
			break;
		case "IsUIRightToLeft":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("IsUIRightToLeft", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.IsUIRightToLeft, proxyContext);
			break;
		case "ListSeparator":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ListSeparator", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ListSeparator, proxyContext);
			break;
		case "LocaleId":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("LocaleId", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.LocaleId, proxyContext);
			break;
		case "NegativeSign":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NegativeSign", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.NegativeSign, proxyContext);
			break;
		case "NegNumberMode":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("NegNumberMode", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.NegNumberMode, proxyContext);
			break;
		case "PM":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PM", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PM, proxyContext);
			break;
		case "PositiveSign":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("PositiveSign", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.PositiveSign, proxyContext);
			break;
		case "ShowWeeks":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ShowWeeks", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.ShowWeeks, proxyContext);
			break;
		case "ThousandSeparator":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("ThousandSeparator", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.ThousandSeparator, proxyContext);
			break;
		case "Time24":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("Time24", proxyContext);
			flag = true;
			DataConverter.WriteBoolean(writer, val.Time24, proxyContext);
			break;
		case "TimeMarkerPosition":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeMarkerPosition", proxyContext);
			flag = true;
			DataConverter.WriteUInt32(writer, val.TimeMarkerPosition, proxyContext);
			break;
		case "TimeSeparator":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeSeparator", proxyContext);
			flag = true;
			DataConverter.WriteString(writer, val.TimeSeparator, proxyContext);
			break;
		case "TimeZone":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeZone", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.TimeZone, field.ObjectQuery, proxyContext);
			break;
		case "TimeZones":
			if (field.ScalarProperty.HasValue && field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("TimeZones", proxyContext);
			flag = true;
			WriteQueryResult(writer, val.TimeZones, field.ObjectQuery, proxyContext);
			break;
		case "WorkDayEndHour":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkDayEndHour", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, val.WorkDayEndHour, proxyContext);
			break;
		case "WorkDays":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkDays", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, val.WorkDays, proxyContext);
			break;
		case "WorkDayStartHour":
			if (field.ScalarProperty.HasValue && !field.ScalarProperty.Value)
			{
				throw new InvalidClientQueryException();
			}
			CheckBlockedGetProperty("WorkDayStartHour", proxyContext);
			flag = true;
			DataConverter.WriteInt16(writer, val.WorkDayStartHour, proxyContext);
			break;
		default:
			flag = base.WriteOnePropertyValueAsJson(writer, target, field, proxyContext);
			break;
		}
		return flag;
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPRegionalSettings val = (SPRegionalSettings)((target is SPRegionalSettings) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			CheckBlockedGetProperty("AdjustHijriDays", proxyContext);
			writer.WriteName("AdjustHijriDays");
			proxyContext.BeginPerformanceMarker("AdjustHijriDays");
			DataConverter.WriteInt16(writer, val.AdjustHijriDays, proxyContext);
			proxyContext.EndPerformanceMarker("AdjustHijriDays");
			CheckBlockedGetProperty("AlternateCalendarType", proxyContext);
			writer.WriteName("AlternateCalendarType");
			proxyContext.BeginPerformanceMarker("AlternateCalendarType");
			DataConverter.WriteInt16(writer, val.AlternateCalendarType, proxyContext);
			proxyContext.EndPerformanceMarker("AlternateCalendarType");
			CheckBlockedGetProperty("AM", proxyContext);
			writer.WriteName("AM");
			proxyContext.BeginPerformanceMarker("AM");
			DataConverter.WriteString(writer, val.AM, proxyContext);
			proxyContext.EndPerformanceMarker("AM");
			CheckBlockedGetProperty("CalendarType", proxyContext);
			writer.WriteName("CalendarType");
			proxyContext.BeginPerformanceMarker("CalendarType");
			DataConverter.WriteInt16(writer, val.CalendarType, proxyContext);
			proxyContext.EndPerformanceMarker("CalendarType");
			CheckBlockedGetProperty("Collation", proxyContext);
			writer.WriteName("Collation");
			proxyContext.BeginPerformanceMarker("Collation");
			DataConverter.WriteInt16(writer, val.Collation, proxyContext);
			proxyContext.EndPerformanceMarker("Collation");
			CheckBlockedGetProperty("CollationLCID", proxyContext);
			writer.WriteName("CollationLCID");
			proxyContext.BeginPerformanceMarker("CollationLCID");
			DataConverter.WriteUInt32(writer, val.CollationLCID, proxyContext);
			proxyContext.EndPerformanceMarker("CollationLCID");
			CheckBlockedGetProperty("DateFormat", proxyContext);
			writer.WriteName("DateFormat");
			proxyContext.BeginPerformanceMarker("DateFormat");
			DataConverter.WriteUInt32(writer, val.DateFormat, proxyContext);
			proxyContext.EndPerformanceMarker("DateFormat");
			CheckBlockedGetProperty("DateSeparator", proxyContext);
			writer.WriteName("DateSeparator");
			proxyContext.BeginPerformanceMarker("DateSeparator");
			DataConverter.WriteString(writer, val.DateSeparator, proxyContext);
			proxyContext.EndPerformanceMarker("DateSeparator");
			CheckBlockedGetProperty("DecimalSeparator", proxyContext);
			writer.WriteName("DecimalSeparator");
			proxyContext.BeginPerformanceMarker("DecimalSeparator");
			DataConverter.WriteString(writer, val.DecimalSeparator, proxyContext);
			proxyContext.EndPerformanceMarker("DecimalSeparator");
			CheckBlockedGetProperty("DigitGrouping", proxyContext);
			writer.WriteName("DigitGrouping");
			proxyContext.BeginPerformanceMarker("DigitGrouping");
			DataConverter.WriteString(writer, val.DigitGrouping, proxyContext);
			proxyContext.EndPerformanceMarker("DigitGrouping");
			CheckBlockedGetProperty("FirstDayOfWeek", proxyContext);
			writer.WriteName("FirstDayOfWeek");
			proxyContext.BeginPerformanceMarker("FirstDayOfWeek");
			DataConverter.WriteUInt32(writer, val.FirstDayOfWeek, proxyContext);
			proxyContext.EndPerformanceMarker("FirstDayOfWeek");
			CheckBlockedGetProperty("FirstWeekOfYear", proxyContext);
			writer.WriteName("FirstWeekOfYear");
			proxyContext.BeginPerformanceMarker("FirstWeekOfYear");
			DataConverter.WriteInt16(writer, val.FirstWeekOfYear, proxyContext);
			proxyContext.EndPerformanceMarker("FirstWeekOfYear");
			CheckBlockedGetProperty("IsEastAsia", proxyContext);
			writer.WriteName("IsEastAsia");
			proxyContext.BeginPerformanceMarker("IsEastAsia");
			DataConverter.WriteBoolean(writer, val.IsEastAsia, proxyContext);
			proxyContext.EndPerformanceMarker("IsEastAsia");
			CheckBlockedGetProperty("IsRightToLeft", proxyContext);
			writer.WriteName("IsRightToLeft");
			proxyContext.BeginPerformanceMarker("IsRightToLeft");
			DataConverter.WriteBoolean(writer, val.IsRightToLeft, proxyContext);
			proxyContext.EndPerformanceMarker("IsRightToLeft");
			CheckBlockedGetProperty("IsUIRightToLeft", proxyContext);
			writer.WriteName("IsUIRightToLeft");
			proxyContext.BeginPerformanceMarker("IsUIRightToLeft");
			DataConverter.WriteBoolean(writer, val.IsUIRightToLeft, proxyContext);
			proxyContext.EndPerformanceMarker("IsUIRightToLeft");
			CheckBlockedGetProperty("ListSeparator", proxyContext);
			writer.WriteName("ListSeparator");
			proxyContext.BeginPerformanceMarker("ListSeparator");
			DataConverter.WriteString(writer, val.ListSeparator, proxyContext);
			proxyContext.EndPerformanceMarker("ListSeparator");
			CheckBlockedGetProperty("LocaleId", proxyContext);
			writer.WriteName("LocaleId");
			proxyContext.BeginPerformanceMarker("LocaleId");
			DataConverter.WriteUInt32(writer, val.LocaleId, proxyContext);
			proxyContext.EndPerformanceMarker("LocaleId");
			CheckBlockedGetProperty("NegativeSign", proxyContext);
			writer.WriteName("NegativeSign");
			proxyContext.BeginPerformanceMarker("NegativeSign");
			DataConverter.WriteString(writer, val.NegativeSign, proxyContext);
			proxyContext.EndPerformanceMarker("NegativeSign");
			CheckBlockedGetProperty("NegNumberMode", proxyContext);
			writer.WriteName("NegNumberMode");
			proxyContext.BeginPerformanceMarker("NegNumberMode");
			DataConverter.WriteUInt32(writer, val.NegNumberMode, proxyContext);
			proxyContext.EndPerformanceMarker("NegNumberMode");
			CheckBlockedGetProperty("PM", proxyContext);
			writer.WriteName("PM");
			proxyContext.BeginPerformanceMarker("PM");
			DataConverter.WriteString(writer, val.PM, proxyContext);
			proxyContext.EndPerformanceMarker("PM");
			CheckBlockedGetProperty("PositiveSign", proxyContext);
			writer.WriteName("PositiveSign");
			proxyContext.BeginPerformanceMarker("PositiveSign");
			DataConverter.WriteString(writer, val.PositiveSign, proxyContext);
			proxyContext.EndPerformanceMarker("PositiveSign");
			CheckBlockedGetProperty("ShowWeeks", proxyContext);
			writer.WriteName("ShowWeeks");
			proxyContext.BeginPerformanceMarker("ShowWeeks");
			DataConverter.WriteBoolean(writer, val.ShowWeeks, proxyContext);
			proxyContext.EndPerformanceMarker("ShowWeeks");
			CheckBlockedGetProperty("ThousandSeparator", proxyContext);
			writer.WriteName("ThousandSeparator");
			proxyContext.BeginPerformanceMarker("ThousandSeparator");
			DataConverter.WriteString(writer, val.ThousandSeparator, proxyContext);
			proxyContext.EndPerformanceMarker("ThousandSeparator");
			CheckBlockedGetProperty("Time24", proxyContext);
			writer.WriteName("Time24");
			proxyContext.BeginPerformanceMarker("Time24");
			DataConverter.WriteBoolean(writer, val.Time24, proxyContext);
			proxyContext.EndPerformanceMarker("Time24");
			CheckBlockedGetProperty("TimeMarkerPosition", proxyContext);
			writer.WriteName("TimeMarkerPosition");
			proxyContext.BeginPerformanceMarker("TimeMarkerPosition");
			DataConverter.WriteUInt32(writer, val.TimeMarkerPosition, proxyContext);
			proxyContext.EndPerformanceMarker("TimeMarkerPosition");
			CheckBlockedGetProperty("TimeSeparator", proxyContext);
			writer.WriteName("TimeSeparator");
			proxyContext.BeginPerformanceMarker("TimeSeparator");
			DataConverter.WriteString(writer, val.TimeSeparator, proxyContext);
			proxyContext.EndPerformanceMarker("TimeSeparator");
			CheckBlockedGetProperty("WorkDayEndHour", proxyContext);
			writer.WriteName("WorkDayEndHour");
			proxyContext.BeginPerformanceMarker("WorkDayEndHour");
			DataConverter.WriteInt16(writer, val.WorkDayEndHour, proxyContext);
			proxyContext.EndPerformanceMarker("WorkDayEndHour");
			CheckBlockedGetProperty("WorkDays", proxyContext);
			writer.WriteName("WorkDays");
			proxyContext.BeginPerformanceMarker("WorkDays");
			DataConverter.WriteInt16(writer, val.WorkDays, proxyContext);
			proxyContext.EndPerformanceMarker("WorkDays");
			CheckBlockedGetProperty("WorkDayStartHour", proxyContext);
			writer.WriteName("WorkDayStartHour");
			proxyContext.BeginPerformanceMarker("WorkDayStartHour");
			DataConverter.WriteInt16(writer, val.WorkDayStartHour, proxyContext);
			proxyContext.EndPerformanceMarker("WorkDayStartHour");
		}
	}

	protected override bool IsMethodBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsMethodBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsMethodBlocked(name, proxyContext);
	}

	protected override bool IsGetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsGetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsGetPropertyBlocked(name, proxyContext);
	}

	protected override bool IsSetPropertyBlocked(string name, ProxyContext proxyContext)
	{
		if (proxyContext.IsSetPropertyBlocked(s_targetTypeId, name))
		{
			return true;
		}
		return base.IsSetPropertyBlocked(name, proxyContext);
	}

	private static void Update_MethodProxy(SPRegionalSettings target, ClientValueCollection xmlargs, ProxyContext proxyContext)
	{
		target.Update();
	}

	protected override object InvokeMethod(object target, string methodName, ClientValueCollection xmlargs, ProxyContext proxyContext, out bool isVoid)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRegionalSettings val = (SPRegionalSettings)((target is SPRegionalSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		methodName = GetMemberName(methodName, proxyContext);
		string text;
		if ((text = methodName) != null && text == "Update")
		{
			isVoid = true;
			CheckBlockedMethod("Update", proxyContext);
			Update_MethodProxy(val, xmlargs, proxyContext);
			return null;
		}
		return base.InvokeMethod(target, methodName, xmlargs, proxyContext, out isVoid);
	}

	protected override void SetProperty(object target, string propName, ClientValue node, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRegionalSettings val = (SPRegionalSettings)((target is SPRegionalSettings) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "AdjustHijriDays":
			CheckBlockedSetProperty("AdjustHijriDays", proxyContext);
			val.AdjustHijriDays = node.ConvertTo<short>();
			break;
		case "AlternateCalendarType":
			CheckBlockedSetProperty("AlternateCalendarType", proxyContext);
			val.AlternateCalendarType = node.ConvertTo<short>();
			break;
		case "CalendarType":
			CheckBlockedSetProperty("CalendarType", proxyContext);
			val.CalendarType = node.ConvertTo<short>();
			break;
		case "Collation":
			CheckBlockedSetProperty("Collation", proxyContext);
			val.Collation = node.ConvertTo<short>();
			break;
		case "FirstDayOfWeek":
			CheckBlockedSetProperty("FirstDayOfWeek", proxyContext);
			val.FirstDayOfWeek = node.ConvertTo<uint>();
			break;
		case "FirstWeekOfYear":
			CheckBlockedSetProperty("FirstWeekOfYear", proxyContext);
			val.FirstWeekOfYear = node.ConvertTo<short>();
			break;
		case "LocaleId":
			CheckBlockedSetProperty("LocaleId", proxyContext);
			val.LocaleId = node.ConvertTo<uint>();
			break;
		case "ShowWeeks":
			CheckBlockedSetProperty("ShowWeeks", proxyContext);
			val.ShowWeeks = node.ConvertTo<bool>();
			break;
		case "Time24":
			CheckBlockedSetProperty("Time24", proxyContext);
			val.Time24 = node.ConvertTo<bool>();
			break;
		case "TimeZone":
			CheckBlockedSetProperty("TimeZone", proxyContext);
			val.TimeZone = node.ConvertTo<SPTimeZone>();
			break;
		case "WorkDayEndHour":
			CheckBlockedSetProperty("WorkDayEndHour", proxyContext);
			val.WorkDayEndHour = node.ConvertTo<short>();
			break;
		case "WorkDays":
			CheckBlockedSetProperty("WorkDays", proxyContext);
			val.WorkDays = node.ConvertTo<short>();
			break;
		case "WorkDayStartHour":
			CheckBlockedSetProperty("WorkDayStartHour", proxyContext);
			val.WorkDayStartHour = node.ConvertTo<short>();
			break;
		default:
			base.SetProperty(target, propName, node, proxyContext);
			break;
		}
	}

	protected override IEnumerable<MethodInformation> GetMethods(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (MethodInformation method in base.GetMethods(proxyContext))
		{
			yield return method;
		}
		yield return new MethodInformation
		{
			Name = "Update",
			IsStatic = false,
			OperationType = OperationType.Default,
			ClientLibraryTargets = ClientLibraryTargets.All,
			OriginalName = "Update",
			WildcardPath = false,
			ReturnType = typeof(void),
			ReturnODataType = ODataType.Invalid,
			RESTfulExtensionMethod = false,
			ResourceUsageHints = ResourceUsageHints.None,
			RequiredRight = ResourceRight.Default,
			IsBeta = false
		};
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "AdjustHijriDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "AdjustHijriDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AlternateCalendarType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "AlternateCalendarType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "AM",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "AM",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CalendarType",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "CalendarType",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Collation",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "Collation",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "CollationLCID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "CollationLCID",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DateFormat",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "DateFormat",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DateSeparator",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DateSeparator",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DecimalSeparator",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DecimalSeparator",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "DigitGrouping",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DigitGrouping",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FirstDayOfWeek",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "FirstDayOfWeek",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "FirstWeekOfYear",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "FirstWeekOfYear",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "InstalledLanguages",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPLanguageCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InstalledLanguages",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsEastAsia",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsEastAsia",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsRightToLeft",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsRightToLeft",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "IsUIRightToLeft",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "IsUIRightToLeft",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ListSeparator",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListSeparator",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "LocaleId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "LocaleId",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NegativeSign",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "NegativeSign",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "NegNumberMode",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "NegNumberMode",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PM",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PM",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "PositiveSign",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PositiveSign",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ShowWeeks",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "ShowWeeks",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "ThousandSeparator",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ThousandSeparator",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "Time24",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(bool),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = false,
			OriginalName = "Time24",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeMarkerPosition",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(uint),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = 0u,
			OriginalName = "TimeMarkerPosition",
			RESTfulPropertyType = typeof(int),
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeSeparator",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TimeSeparator",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeZone",
			IsStatic = false,
			PropertyODataType = ODataType.Entity,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPTimeZone),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TimeZone",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "TimeZones",
			IsStatic = false,
			PropertyODataType = ODataType.Feed,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(SPTimeZoneCollection),
			ReadOnly = true,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "TimeZones",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkDayEndHour",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "WorkDayEndHour",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkDays",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "WorkDays",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
		yield return new PropertyInformation
		{
			Name = "WorkDayStartHour",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(short),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = (short)0,
			OriginalName = "WorkDayStartHour",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = false
		};
	}
}

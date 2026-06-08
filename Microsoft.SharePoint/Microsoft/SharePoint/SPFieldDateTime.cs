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

namespace Microsoft.SharePoint
{
	// Token: 0x020013F3 RID: 5107
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldDateTime", ServerTypeId = "{4F9DC9B4-D900-40eb-94B9-008ABBFB22E1}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldDateTime : SPField
	{
		// Token: 0x0600CC04 RID: 52228 RVA: 0x0051A2B6 File Offset: 0x005184B6
		public SPFieldDateTime(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CC05 RID: 52229 RVA: 0x0051A2C0 File Offset: 0x005184C0
		public SPFieldDateTime(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CC06 RID: 52230 RVA: 0x0051A2CB File Offset: 0x005184CB
		internal SPFieldDateTime(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600CC07 RID: 52231 RVA: 0x0051A2D5 File Offset: 0x005184D5
		internal SPFieldDateTime(SPFieldCollection fields, int index, string typeName)
			: base(fields, index, typeName)
		{
		}

		// Token: 0x17003DA8 RID: 15784
		// (get) Token: 0x0600CC08 RID: 52232 RVA: 0x0051A2E0 File Offset: 0x005184E0
		public override Type FieldValueType
		{
			get
			{
				return typeof(DateTime);
			}
		}

		// Token: 0x17003DA9 RID: 15785
		// (get) Token: 0x0600CC09 RID: 52233 RVA: 0x0051A2EC File Offset: 0x005184EC
		public override object PreviewValueTyped
		{
			get
			{
				return DateTime.Now;
			}
		}

		// Token: 0x17003DAA RID: 15786
		// (get) Token: 0x0600CC0A RID: 52234 RVA: 0x0051A2F8 File Offset: 0x005184F8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				bool flag = base.Fields.List != null && base.Fields.List.BaseTemplate == SPListTemplateType.Whereabouts;
				BaseFieldControl baseFieldControl;
				if (flag && base.InternalName == "From")
				{
					baseFieldControl = new FromField();
				}
				else if (flag && base.InternalName == "Until")
				{
					baseFieldControl = new UntilField();
				}
				else
				{
					baseFieldControl = new DateTimeField();
				}
				baseFieldControl.FieldName = base.InternalName;
				return baseFieldControl;
			}
		}

		// Token: 0x17003DAB RID: 15787
		// (get) Token: 0x0600CC0B RID: 52235 RVA: 0x0051A37C File Offset: 0x0051857C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileDateTimeField();
			}
		}

		// Token: 0x17003DAC RID: 15788
		// (get) Token: 0x0600CC0C RID: 52236 RVA: 0x0051A383 File Offset: 0x00518583
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileDateTimeField();
			}
		}

		// Token: 0x17003DAD RID: 15789
		// (get) Token: 0x0600CC0D RID: 52237 RVA: 0x0051A38C File Offset: 0x0051858C
		// (set) Token: 0x0600CC0E RID: 52238 RVA: 0x0051A3B3 File Offset: 0x005185B3
		[ClientCallable(Name = "DateTimeCalendarType")]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.Custom, Value = "If the list has an external data source, the value MUST be CalendarType.None")]
		public SPCalendarType CalendarType
		{
			get
			{
				int num;
				if (!base.HasExternalDataSource && base.GetFieldIntValue("CalType", out num))
				{
					return (SPCalendarType)num;
				}
				return SPCalendarType.None;
			}
			set
			{
				base.SetFieldIntValue("CalType", (int)value);
			}
		}

		// Token: 0x17003DAE RID: 15790
		// (get) Token: 0x0600CC0F RID: 52239 RVA: 0x0051A3C4 File Offset: 0x005185C4
		// (set) Token: 0x0600CC10 RID: 52240 RVA: 0x0051A422 File Offset: 0x00518622
		[ClientCallable]
		public SPDateTimeFieldFormatType DisplayFormat
		{
			get
			{
				SPDateTimeFieldFormatType spdateTimeFieldFormatType = SPDateTimeFieldFormatType.DateTime;
				if (!base.HasExternalDataSource)
				{
					string fieldAttributeValue = base.GetFieldAttributeValue("Format", 16);
					if (!string.IsNullOrEmpty(fieldAttributeValue) && (fieldAttributeValue == "DateOnly" || fieldAttributeValue == "DateTime"))
					{
						spdateTimeFieldFormatType = (SPDateTimeFieldFormatType)Enum.Parse(typeof(SPDateTimeFieldFormatType), fieldAttributeValue);
					}
				}
				return spdateTimeFieldFormatType;
			}
			set
			{
				base.SetFieldAttributeValue("Format", Enum.GetName(SPDateTimeFieldFormatType.DateOnly.GetType(), value));
			}
		}

		// Token: 0x17003DAF RID: 15791
		// (get) Token: 0x0600CC11 RID: 52241 RVA: 0x0051A448 File Offset: 0x00518648
		// (set) Token: 0x0600CC12 RID: 52242 RVA: 0x0051A4B3 File Offset: 0x005186B3
		[ClientCallable]
		public SPDateTimeFieldFriendlyFormatType FriendlyDisplayFormat
		{
			get
			{
				SPDateTimeFieldFriendlyFormatType spdateTimeFieldFriendlyFormatType = SPDateTimeFieldFriendlyFormatType.Unspecified;
				if (!base.HasExternalDataSource)
				{
					string fieldAttributeValue = base.GetFieldAttributeValue("FriendlyDisplayFormat", 42);
					if (!string.IsNullOrEmpty(fieldAttributeValue) && (fieldAttributeValue == "Unspecified" || fieldAttributeValue == "Disabled" || fieldAttributeValue == "Relative"))
					{
						spdateTimeFieldFriendlyFormatType = (SPDateTimeFieldFriendlyFormatType)Enum.Parse(typeof(SPDateTimeFieldFriendlyFormatType), fieldAttributeValue);
					}
				}
				return spdateTimeFieldFriendlyFormatType;
			}
			set
			{
				base.SetFieldAttributeValue("FriendlyDisplayFormat", Enum.GetName(SPDateTimeFieldFriendlyFormatType.Unspecified.GetType(), value));
			}
		}

		// Token: 0x17003DB0 RID: 15792
		// (get) Token: 0x0600CC13 RID: 52243 RVA: 0x0051A4D8 File Offset: 0x005186D8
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
					if (this.DisplayFormat != SPDateTimeFieldFormatType.DateOnly)
					{
						dateTime = dateTime.AddHours(1.0);
					}
					DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0, new GregorianCalendar());
					return dateTime2;
				}
				object obj;
				try
				{
					DateTime dateTime3 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text);
					if (this.DefaultValue == null || this.DisplayFormat != SPDateTimeFieldFormatType.DateTime)
					{
						obj = dateTime3;
					}
					else
					{
						SPWeb web2 = base.Fields.Web;
						SPTimeZone timeZone2 = SPContext.GetContext(web2).RegionalSettings.TimeZone;
						obj = timeZone2.UTCToLocalTime(dateTime3);
					}
				}
				catch (FormatException)
				{
					obj = null;
				}
				return obj;
			}
		}

		// Token: 0x0600CC14 RID: 52244 RVA: 0x0051A5EC File Offset: 0x005187EC
		public static string GetFieldValueAsText(DateTime data, SPWeb web, SPDateFormat dateformat)
		{
			return SPUtility.FormatDate(web, data, dateformat);
		}

		// Token: 0x0600CC15 RID: 52245 RVA: 0x0051A5F8 File Offset: 0x005187F8
		public override string GetFieldValueAsText(object value)
		{
			if (value == null || value is DBNull)
			{
				return string.Empty;
			}
			DateTime dateTime = (DateTime)value;
			return SPFieldDateTime.GetFieldValueAsText(dateTime, base.Fields.Web, (this.DisplayFormat == SPDateTimeFieldFormatType.DateTime) ? SPDateFormat.DateTime : SPDateFormat.DateOnly);
		}

		// Token: 0x0600CC16 RID: 52246 RVA: 0x0051A63B File Offset: 0x0051883B
		public static string GetFieldValueAsHtml(DateTime data, SPWeb web, SPDateFormat dateformat)
		{
			return SPHttpUtility.HtmlEncode(SPFieldDateTime.GetFieldValueAsText(data, web, dateformat));
		}

		// Token: 0x0600CC17 RID: 52247 RVA: 0x0051A64A File Offset: 0x0051884A
		public override void ParseAndSetValue(SPListItem item, string value)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			item[base.InternalName] = this.ParseValue(item, value);
		}

		// Token: 0x0600CC18 RID: 52248 RVA: 0x0051A66E File Offset: 0x0051886E
		public override object ParseValue(SPListItem item, string value)
		{
			return this.ParseValueInternal(item, value, true);
		}

		// Token: 0x0600CC19 RID: 52249 RVA: 0x0051A67C File Offset: 0x0051887C
		private object ParseValueInternal(SPListItem item, string value, bool bDefaultDateToday)
		{
			this.CheckRequiredValue(value);
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (!SPKillSwitch.IsActivated(SPFieldDateTime.s_guidRefactorParseValueInternal, "03/27/2018", "Refactor ParseValueInternal"))
			{
				SPWeb parentWeb = base.ParentList.ParentWeb;
				return SPFieldDateTime.ParseDateTimeValue(parentWeb, value, this.DateOptions, this.DisplayFormat, this.CSRFieldCalendarType, bDefaultDateToday, item.ListItems.QueryInternal.DatesInUtc);
			}
			SPWeb parentWeb2 = base.ParentList.ParentWeb;
			DateTime dateTime = DateTime.MaxValue;
			try
			{
				dateTime = SPFieldDateTime.ParseDateTime(parentWeb2, this.DateOptions, value, bDefaultDateToday);
			}
			catch (ArgumentException)
			{
				try
				{
					dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value, true);
				}
				catch (Exception)
				{
					DateTime dateTime2 = new DateTime(2012, 2, 23, 14, 25, 0);
					if (this.DisplayFormat == SPDateTimeFieldFormatType.DateOnly)
					{
						throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SPFieldDateTime_ValidationErrorDateOnly", new object[0]), new object[] { SPSharedDateUtils.ComputeDateRangeString(this.DateOptions, dateTime2) }));
					}
					throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SPFieldDateTime_ValidationErrorDateTime", new object[0]), new object[] { parentWeb2.Request.FormatDateAsStringCore(parentWeb2.Url, dateTime2, (short)this.CSRFieldCalendarType, 0, false) }));
				}
			}
			if (dateTime != DateTime.MaxValue && item.ListItems.QueryInternal.DatesInUtc)
			{
				SPContext context = SPContext.GetContext(parentWeb2);
				dateTime = context.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
			}
			return dateTime;
		}

		// Token: 0x0600CC1A RID: 52250 RVA: 0x0051A838 File Offset: 0x00518A38
		internal static DateTime ParseDateTimeValue(SPWeb web, string value, DateOptions dateOptions, SPDateTimeFieldFormatType displayFormat, SPCalendarType calType, bool bDefaultDateToday, bool bDatesInUtc)
		{
			DateTime dateTime = DateTime.MaxValue;
			try
			{
				dateTime = SPFieldDateTime.ParseDateTime(web, dateOptions, value, bDefaultDateToday);
			}
			catch (ArgumentException)
			{
				try
				{
					dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value, true);
				}
				catch (Exception)
				{
					DateTime dateTime2 = new DateTime(2012, 2, 23, 14, 25, 0);
					if (displayFormat == SPDateTimeFieldFormatType.DateOnly)
					{
						throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SPFieldDateTime_ValidationErrorDateOnly", new object[0]), new object[] { SPSharedDateUtils.ComputeDateRangeString(dateOptions, dateTime2) }));
					}
					throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SPFieldDateTime_ValidationErrorDateTime", new object[0]), new object[] { web.Request.FormatDateAsStringCore(web.Url, dateTime2, (short)calType, 0, false) }));
				}
			}
			if (dateTime != DateTime.MaxValue && bDatesInUtc)
			{
				SPContext context = SPContext.GetContext(web);
				dateTime = context.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
			}
			return dateTime;
		}

		// Token: 0x0600CC1B RID: 52251 RVA: 0x0051A94C File Offset: 0x00518B4C
		private static DateTime ParseDateTime(SPWeb web, DateOptions spDateOptions, string value, bool bDefaultDateToday)
		{
			string text = value.Trim();
			if (text != value)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1701525300U, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException));
			}
			SPContext context = SPContext.GetContext(web);
			string text2 = null;
			string timeSeparator = context.RegionalSettings.TimeSeparator;
			string dateSeparator = context.RegionalSettings.DateSeparator;
			if (spDateOptions == null)
			{
				spDateOptions = context.RegionalSettings.DateOptions;
			}
			int i;
			DateTime dateTime2;
			if ((!string.IsNullOrEmpty(timeSeparator) && (i = value.IndexOf(timeSeparator, StringComparison.Ordinal)) >= 0) || (!string.IsNullOrEmpty(context.RegionalSettings.DateOptions.AMDesignator) && (i = value.IndexOf(context.RegionalSettings.DateOptions.AMDesignator, StringComparison.Ordinal)) >= 0) || (!string.IsNullOrEmpty(context.RegionalSettings.DateOptions.PMDesignator) && (i = value.IndexOf(context.RegionalSettings.DateOptions.PMDesignator, StringComparison.Ordinal)) >= 0))
			{
				if (!SPKillSwitch.IsActivated(new Guid("7A9FBC4F-C6FE-4981-9554-4F815A1B2D0C"), "10/26/2017", "Handle when date and time separators are the same character") && string.Equals(dateSeparator, timeSeparator, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(timeSeparator) && (i = value.IndexOf(timeSeparator, StringComparison.Ordinal)) >= 0)
				{
					while (i >= 0)
					{
						if (value[i] == ' ')
						{
							break;
						}
						i++;
					}
				}
				else
				{
					while (i >= 0 && value[i] != ' ')
					{
						i--;
					}
				}
				string text3 = value.Substring(0, i + 1);
				if (string.IsNullOrEmpty(text3))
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
					dateTime2 = SPUtility.ParseDate(web, spDateOptions, text3, SPDateFormat.DateOnly, false);
				}
				text2 = value.Substring(i + 1, value.Length - i - 1);
				text2 = text2.Trim();
			}
			else
			{
				dateTime2 = SPUtility.ParseDate(web, spDateOptions, value, SPDateFormat.DateOnly, false);
			}
			DateTime dateTime3 = dateTime2;
			if (!string.IsNullOrEmpty(text2))
			{
				bool flag = (string.IsNullOrEmpty(context.RegionalSettings.DateOptions.AMDesignator) || text2.IndexOf(context.RegionalSettings.DateOptions.AMDesignator, StringComparison.Ordinal) < 0) && (string.IsNullOrEmpty(context.RegionalSettings.DateOptions.PMDesignator) || text2.IndexOf(context.RegionalSettings.DateOptions.PMDesignator, StringComparison.Ordinal) < 0);
				string text4 = (flag ? context.RegionalSettings.DateOptions.TimePattern24Hour : context.RegionalSettings.DateOptions.TimePattern12Hour);
				if (!context.RegionalSettings.DateOptions.ParseTime(text2, text4, ref dateTime3))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(1701525301U, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException));
				}
			}
			if (dateTime3 == DateTime.MaxValue)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1701525302U, ULSCat.msoulscat_WSS_General, "value", typeof(ArgumentException));
			}
			return dateTime3;
		}

		// Token: 0x0600CC1C RID: 52252 RVA: 0x0051AC4C File Offset: 0x00518E4C
		public override string GetValidatedString(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			DateTime dateTime;
			if (value is string)
			{
				dateTime = DateTime.Parse(value.ToString(), DateTimeFormatInfo.InvariantInfo);
			}
			else
			{
				dateTime = (DateTime)value;
			}
			return dateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", DateTimeFormatInfo.InvariantInfo);
		}

		// Token: 0x0600CC1D RID: 52253 RVA: 0x0051AC97 File Offset: 0x00518E97
		public override object GetFieldValue(string value)
		{
			if (base.ParentList == null || base.ParentList.ParentWeb == null)
			{
				return null;
			}
			return SPFieldDateTime.GetFieldValueInternal(base.ParentList.ParentWeb, value, (this.DisplayFormat == SPDateTimeFieldFormatType.DateOnly) ? SPDateFormat.DateOnly : SPDateFormat.DateTime, false);
		}

		// Token: 0x0600CC1E RID: 52254 RVA: 0x0051ACD4 File Offset: 0x00518ED4
		internal static DateTime GetFieldValueInternal(SPWeb web, string value, SPDateFormat dateFormat, bool bToUtc)
		{
			DateTime dateTime;
			try
			{
				dateTime = SPUtility.ParseDate(web, value, dateFormat, bToUtc);
				if (dateTime == DateTime.MaxValue || dateTime == DateTime.MinValue)
				{
					throw new SPException();
				}
			}
			catch (Exception)
			{
				try
				{
					dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value, true);
				}
				catch (Exception)
				{
					if (!DateTime.TryParse(value, CultureInfo.InvariantCulture, bToUtc ? DateTimeStyles.AdjustToUniversal : DateTimeStyles.None, out dateTime))
					{
						dateTime = DateTime.MinValue;
					}
				}
			}
			return dateTime;
		}

		// Token: 0x0600CC1F RID: 52255 RVA: 0x0051AD58 File Offset: 0x00518F58
		internal override int Compare(string lhs, string rhs, params object[] argsRest)
		{
			int num;
			if (string.IsNullOrEmpty(lhs) || string.IsNullOrEmpty(rhs))
			{
				if (!string.IsNullOrEmpty(lhs))
				{
					num = 1;
				}
				else if (!string.IsNullOrEmpty(rhs))
				{
					num = -1;
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				SPDateFormat spdateFormat = SPDateFormat.DateTime;
				bool flag = true;
				if (argsRest.Length > 0 && argsRest[0] is SPDateFormat)
				{
					spdateFormat = (SPDateFormat)argsRest[0];
				}
				if (argsRest.Length > 1 && argsRest[1] is bool)
				{
					flag = (bool)argsRest[1];
				}
				DateTime fieldValueInternal = SPFieldDateTime.GetFieldValueInternal(base.ParentList.ParentWeb, lhs, SPDateFormat.DateTime, flag);
				DateTime fieldValueInternal2 = SPFieldDateTime.GetFieldValueInternal(base.ParentList.ParentWeb, rhs, SPDateFormat.DateTime, flag);
				if (spdateFormat == SPDateFormat.DateOnly)
				{
					num = fieldValueInternal.Date.CompareTo(fieldValueInternal2.Date);
				}
				else
				{
					num = fieldValueInternal.CompareTo(fieldValueInternal2);
				}
			}
			return num;
		}

		// Token: 0x0600CC20 RID: 52256 RVA: 0x0051AE24 File Offset: 0x00519024
		internal static object GetDateTimeFromObject(SPWeb web, SPDateFormat df, object objValue, bool bToUtc)
		{
			if (objValue == null || objValue is DBNull)
			{
				return null;
			}
			DateTime dateTime;
			if (objValue is DateTime)
			{
				dateTime = (DateTime)objValue;
			}
			else
			{
				dateTime = SPFieldDateTime.GetFieldValueInternal(web, objValue as string, df, bToUtc);
			}
			return dateTime;
		}

		// Token: 0x0600CC21 RID: 52257 RVA: 0x0051AE64 File Offset: 0x00519064
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.Gt || op == SPDataCompOp.Lt || op == SPDataCompOp.Geq || op == SPDataCompOp.Leq || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x17003DB1 RID: 15793
		// (get) Token: 0x0600CC22 RID: 52258 RVA: 0x0051AE94 File Offset: 0x00519094
		private SPRegionalSettings RegionalSettings
		{
			get
			{
				if (this.m_regionalSettings == null && base.Fields.Web != null)
				{
					if (base.Fields.Web.CurrentUser != null && base.Fields.Web.CurrentUser.RegionalSettings != null)
					{
						this.m_regionalSettings = base.Fields.Web.CurrentUser.RegionalSettings;
					}
					else
					{
						this.m_regionalSettings = base.Fields.Web.RegionalSettings;
					}
				}
				return this.m_regionalSettings;
			}
		}

		// Token: 0x17003DB2 RID: 15794
		// (get) Token: 0x0600CC23 RID: 52259 RVA: 0x0051AF18 File Offset: 0x00519118
		private SPTimeZone TimeZone
		{
			get
			{
				if (this.m_timeZone == null)
				{
					SPRegionalSettings regionalSettings = this.RegionalSettings;
					if (regionalSettings != null)
					{
						this.m_timeZone = regionalSettings.TimeZone;
					}
				}
				return this.m_timeZone;
			}
		}

		// Token: 0x17003DB3 RID: 15795
		// (get) Token: 0x0600CC24 RID: 52260 RVA: 0x0051AF4C File Offset: 0x0051914C
		private string TimeZoneDifference
		{
			get
			{
				SPTimeZone timeZone = this.TimeZone;
				if (timeZone != null)
				{
					DateTime utcNow = DateTime.UtcNow;
					return timeZone.UTCToLocalTime(utcNow).Subtract(utcNow).ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x17003DB4 RID: 15796
		// (get) Token: 0x0600CC25 RID: 52261 RVA: 0x0051AF90 File Offset: 0x00519190
		private SPCalendarType CSRFieldCalendarType
		{
			get
			{
				if (this.CalendarType != SPCalendarType.None)
				{
					return this.CalendarType;
				}
				SPRegionalSettings regionalSettings = this.RegionalSettings;
				if (regionalSettings == null)
				{
					return this.CalendarType;
				}
				return (SPCalendarType)regionalSettings.CalendarType;
			}
		}

		// Token: 0x17003DB5 RID: 15797
		// (get) Token: 0x0600CC26 RID: 52262 RVA: 0x0051AFC4 File Offset: 0x005191C4
		private DateOptions DateOptions
		{
			get
			{
				if (this.m_dateOptions == null)
				{
					SPRegionalSettings regionalSettings = this.RegionalSettings;
					if (regionalSettings != null)
					{
						this.m_dateOptions = new DateOptions(regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), this.CSRFieldCalendarType, SPUtility.BitsToString(regionalSettings.WorkDays, 7), (regionalSettings.FirstDayOfWeek >= 0U) ? regionalSettings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, regionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (regionalSettings.TimeZone.ID >= 0) ? this.TimeZoneDifference : null, null);
					}
				}
				return this.m_dateOptions;
			}
		}

		// Token: 0x0600CC27 RID: 52263 RVA: 0x0051B068 File Offset: 0x00519268
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				if (mode == SPControlMode.New || mode == SPControlMode.Edit)
				{
					this.m_fieldSchema["DisplayFormat"] = this.DisplayFormat;
					SPRegionalSettings regionalSettings = this.RegionalSettings;
					if (regionalSettings != null)
					{
						if (!SPKillSwitch.IsActivated(SPFieldDateTime.s_guidRefactorGetJsonClientFormFieldSchema, "03/16/2018", "Refactor GetJsonClientFormFieldSchema"))
						{
							SPFieldDateTime.PopulateSchema(regionalSettings, this.m_fieldSchema);
							SPCalendarType csrfieldCalendarType = this.CSRFieldCalendarType;
							this.m_fieldSchema["CalendarType"] = csrfieldCalendarType;
							this.m_fieldSchema["TimeZoneDifference"] = this.TimeZoneDifference;
							this.m_fieldSchema["DefaultValueFormatted"] = this.GetFormattedDateForClientRender(this.DefaultValueTyped, mode, false);
						}
						else
						{
							SPCalendarType csrfieldCalendarType2 = this.CSRFieldCalendarType;
							this.m_fieldSchema["CalendarType"] = csrfieldCalendarType2;
							this.m_fieldSchema["ShowWeekNumber"] = regionalSettings.ShowWeeks;
							this.m_fieldSchema["TimeSeparator"] = regionalSettings.TimeSeparator;
							this.m_fieldSchema["TimeZoneDifference"] = this.TimeZoneDifference;
							this.m_fieldSchema["FirstDayOfWeek"] = regionalSettings.FirstDayOfWeek;
							this.m_fieldSchema["FirstWeekOfYear"] = regionalSettings.FirstWeekOfYear;
							this.m_fieldSchema["HijriAdjustment"] = regionalSettings.AdjustHijriDays;
							this.m_fieldSchema["WorkWeek"] = SPUtility.BitsToString(regionalSettings.WorkDays, 7);
							this.m_fieldSchema["LocaleId"] = regionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture);
							this.m_fieldSchema["LanguageId"] = Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
							DateTime minValue = DateTime.MinValue;
							DateTime maxValue = DateTime.MaxValue;
							SPSharedDateUtils.ComputeMinMaxDateTime(ref minValue, ref maxValue, csrfieldCalendarType2);
							this.m_fieldSchema["MinJDay"] = SPSharedDateUtils.LocalDateToJulianDay(minValue);
							this.m_fieldSchema["MaxJDay"] = SPSharedDateUtils.LocalDateToJulianDay(maxValue);
							if (this.DisplayFormat == SPDateTimeFieldFormatType.DateTime && this.DateOptions != null)
							{
								this.m_fieldSchema["HoursMode24"] = regionalSettings.Time24;
								this.m_fieldSchema["HoursOptions"] = this.DateOptions.GetHoursString(regionalSettings.Time24, false);
							}
							this.m_fieldSchema["DefaultValueFormatted"] = this.GetFormattedDateForClientRender(this.DefaultValueTyped, mode, false);
						}
					}
				}
			}
			return this.m_fieldSchema;
		}

		// Token: 0x0600CC28 RID: 52264 RVA: 0x0051B31C File Offset: 0x0051951C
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
					text2 = timeZone.UTCToLocalTime(utcNow).Subtract(utcNow).ToString();
					schema["TimeZoneDifference"] = text2;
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
				DateTime minValue = DateTime.MinValue;
				DateTime maxValue = DateTime.MaxValue;
				SPSharedDateUtils.ComputeMinMaxDateTime(ref minValue, ref maxValue, (SPCalendarType)calendarType);
				schema["MinJDay"] = SPSharedDateUtils.LocalDateToJulianDay(minValue);
				schema["MaxJDay"] = SPSharedDateUtils.LocalDateToJulianDay(maxValue);
				DateOptions dateOptions = new DateOptions(settings.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)calendarType, text, (settings.FirstDayOfWeek >= 0U) ? settings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, settings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), (settings.TimeZone.ID >= 0) ? text2 : null, null);
				if (dateOptions != null)
				{
					schema["HoursMode24"] = settings.Time24;
					schema["HoursOptions"] = dateOptions.GetHoursString(settings.Time24, false);
				}
			}
		}

		// Token: 0x0600CC29 RID: 52265 RVA: 0x0051B53C File Offset: 0x0051973C
		public override object ValidateAndParseValue(SPListItem item, string value)
		{
			object obj = this.ParseValueInternal(item, value, false);
			if (obj == null)
			{
				if (base.Required)
				{
					throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]));
				}
				return null;
			}
			else
			{
				DateTime dateTime = (DateTime)obj;
				DateTime minValue = DateTime.MinValue;
				DateTime maxValue = DateTime.MaxValue;
				SPSharedDateUtils.ComputeMinMaxDateTime(ref minValue, ref maxValue, this.CSRFieldCalendarType);
				if (dateTime == DateTime.MaxValue)
				{
					throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ErrorMessageValidatorRange", new object[0]), new object[]
					{
						SPSharedDateUtils.ComputeDateRangeString(this.DateOptions, minValue),
						SPSharedDateUtils.ComputeDateRangeString(this.DateOptions, maxValue)
					}));
				}
				if (!(dateTime >= minValue) || (dateTime.Year >= maxValue.Year && (dateTime.Year != maxValue.Year || (dateTime.Month >= maxValue.Month && (dateTime.Month != maxValue.Month || dateTime.Day > maxValue.Day)))))
				{
					throw new SPFieldValidationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ErrorMessageValidatorRange", new object[0]), new object[]
					{
						SPSharedDateUtils.ComputeDateRangeString(this.DateOptions, minValue),
						SPSharedDateUtils.ComputeDateRangeString(this.DateOptions, maxValue)
					}));
				}
				return dateTime;
			}
		}

		// Token: 0x17003DB6 RID: 15798
		// (get) Token: 0x0600CC2A RID: 52266 RVA: 0x0051B6AC File Offset: 0x005198AC
		// (set) Token: 0x0600CC2B RID: 52267 RVA: 0x0051B708 File Offset: 0x00519908
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldDateTime) && this.FieldRenderingControl.GetType() == typeof(DateTimeField))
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

		// Token: 0x0600CC2C RID: 52268 RVA: 0x0051B714 File Offset: 0x00519914
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			object obj = ((mode == SPControlMode.New) ? this.DefaultValueTyped : item[base.InternalName]);
			DateTime dateTime = SPUtility.ComputeUniqueFieldDateTime(base.Fields.List, this, item, mode, this.RegionalSettings);
			if (dateTime != DateTime.MinValue)
			{
				obj = this.TimeZone.UTCToLocalTime(dateTime);
			}
			return this.GetFormattedDateForClientRender(obj, mode, true);
		}

		// Token: 0x0600CC2D RID: 52269 RVA: 0x0051B788 File Offset: 0x00519988
		private string GetFormattedDateForClientRender(object value, SPControlMode mode, bool alwaysIncludeTime)
		{
			if (value == null)
			{
				return string.Empty;
			}
			DateTime dateTime = (DateTime)value;
			if (mode == SPControlMode.Display)
			{
				SPWeb web = base.Fields.Web;
				SPDateFormat spdateFormat = ((this.DisplayFormat == SPDateTimeFieldFormatType.DateTime) ? SPDateFormat.DateTime : SPDateFormat.DateOnly);
				return web.Request.FormatDateAsStringCore(web.Url, dateTime, (short)this.CSRFieldCalendarType, (int)spdateFormat, false);
			}
			if (base.HasExternalDataSource && dateTime.Kind == DateTimeKind.Utc)
			{
				dateTime = dateTime.ToLocalTime();
			}
			string text = string.Empty;
			SimpleDate simpleDate = SPSharedDateUtils.ConvertDateTimeToSimpleDate(this.RegionalSettings, this.DateOptions, dateTime);
			try
			{
				text = this.DateOptions.GetShortDateString(simpleDate);
			}
			catch
			{
			}
			if (alwaysIncludeTime || this.DisplayFormat == SPDateTimeFieldFormatType.DateTime)
			{
				return string.Concat(new object[]
				{
					text,
					" ",
					dateTime.Hour,
					this.RegionalSettings.TimeSeparator,
					dateTime.Minute
				});
			}
			return text;
		}

		// Token: 0x0400834A RID: 33610
		private const string FromFieldName = "From";

		// Token: 0x0400834B RID: 33611
		private const string UntilFieldName = "Until";

		// Token: 0x0400834C RID: 33612
		private static readonly Guid s_guidRefactorParseValueInternal = new Guid("68FE2CCF-9CA7-43CF-B507-016D451DE94C");

		// Token: 0x0400834D RID: 33613
		private SPRegionalSettings m_regionalSettings;

		// Token: 0x0400834E RID: 33614
		private SPTimeZone m_timeZone;

		// Token: 0x0400834F RID: 33615
		private DateOptions m_dateOptions;

		// Token: 0x04008350 RID: 33616
		private Dictionary<string, object> m_fieldSchema;

		// Token: 0x04008351 RID: 33617
		private static readonly Guid s_guidRefactorGetJsonClientFormFieldSchema = new Guid("8502B764-21E1-4DA3-8086-5EA27CC14BBB");
	}
}

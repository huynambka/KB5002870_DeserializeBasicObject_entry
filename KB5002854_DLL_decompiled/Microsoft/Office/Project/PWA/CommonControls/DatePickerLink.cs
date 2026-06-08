using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DatePickerLink : WebControl
{
	private string _TargetElement;

	private string _TargetAttribute;

	private int _OffsetTop;

	private int _OffsetLeft;

	private bool _SetFocusToTarget;

	private static readonly Guid ariaExpandedKillSwitch = new Guid("166bebe5-d521-449c-b48b-36130b5ae3da");

	internal string _SelectedDate;

	internal int _LocaleId;

	internal TimeSpan _TimeZone;

	internal SPCalendarType _Calendar;

	internal string _WorkWeek;

	internal int _FirstDayOfWeek;

	internal short _HijriAdjustment;

	internal short _FirstWeekOfYear;

	internal bool _ShowFooter;

	internal bool _ShowNotThisMonthDays;

	internal bool _ShowWeekNumber;

	internal int _TwoDigitYearMax;

	private PJContext _PjContext;

	public string TargetElement
	{
		get
		{
			return _TargetElement;
		}
		set
		{
			_TargetElement = value;
		}
	}

	public string TargetAttribute
	{
		get
		{
			return _TargetAttribute;
		}
		set
		{
			_TargetAttribute = value;
		}
	}

	public int OffsetTop
	{
		get
		{
			return _OffsetTop;
		}
		set
		{
			_OffsetTop = value;
		}
	}

	public int OffsetLeft
	{
		get
		{
			return _OffsetLeft;
		}
		set
		{
			_OffsetLeft = value;
		}
	}

	public bool SetFocusToTarget
	{
		get
		{
			return _SetFocusToTarget;
		}
		set
		{
			_SetFocusToTarget = value;
		}
	}

	public string SelectedDate
	{
		get
		{
			return _SelectedDate;
		}
		set
		{
			_SelectedDate = value;
		}
	}

	public int LocaleId
	{
		get
		{
			return _LocaleId;
		}
		set
		{
			_LocaleId = value;
		}
	}

	public TimeSpan TimeZone
	{
		get
		{
			return _TimeZone;
		}
		set
		{
			_TimeZone = value;
		}
	}

	public SPCalendarType Calendar
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _Calendar;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_Calendar = value;
		}
	}

	public string WorkWeek
	{
		get
		{
			return _WorkWeek;
		}
		set
		{
			_WorkWeek = value;
		}
	}

	public int FirstDayOfWeek
	{
		get
		{
			return _FirstDayOfWeek;
		}
		set
		{
			_FirstDayOfWeek = value;
		}
	}

	public short HijriAdjustment
	{
		get
		{
			return _HijriAdjustment;
		}
		set
		{
			_HijriAdjustment = value;
		}
	}

	public short FirstWeekOfYear
	{
		get
		{
			return _FirstWeekOfYear;
		}
		set
		{
			_FirstWeekOfYear = value;
		}
	}

	public bool ShowNotThisMonthDays
	{
		get
		{
			return _ShowNotThisMonthDays;
		}
		set
		{
			_ShowNotThisMonthDays = value;
		}
	}

	public bool ShowFooter
	{
		get
		{
			return _ShowFooter;
		}
		set
		{
			_ShowFooter = value;
		}
	}

	public bool ShowWeekNumber
	{
		get
		{
			return _ShowWeekNumber;
		}
		set
		{
			_ShowWeekNumber = value;
		}
	}

	public int TwoDigitYearMax
	{
		get
		{
			return _TwoDigitYearMax;
		}
		set
		{
			_TwoDigitYearMax = value;
		}
	}

	public DatePickerLink(string targetElement, string targetAttribute, int offsetTop, int offsetLeft, bool setFocusToTarget, PJContext pjContext)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		_PjContext = pjContext;
		_TargetElement = targetElement;
		_TargetAttribute = targetAttribute;
		_SetFocusToTarget = setFocusToTarget;
		_OffsetTop = offsetTop;
		_OffsetLeft = offsetLeft;
		SPRegionalSettings regionalSettings = pjContext.RegionalSettings;
		_Calendar = (SPCalendarType)regionalSettings.CalendarType;
		_FirstWeekOfYear = regionalSettings.FirstWeekOfYear;
		_FirstDayOfWeek = (int)regionalSettings.FirstDayOfWeek;
		_HijriAdjustment = regionalSettings.AdjustHijriDays;
		_LocaleId = (int)regionalSettings.LocaleId;
		_ShowWeekNumber = regionalSettings.ShowWeeks;
		_TimeZone = SPUtility.GetTimeSpanFromTimeZone(regionalSettings.TimeZone);
		_WorkWeek = PJUtility.BitsToString(regionalSettings.WorkDays, 7);
		_TwoDigitYearMax = pjContext.LocaleCulture.DateTimeFormat.Calendar.TwoDigitYearMax;
		_ShowFooter = true;
		_ShowNotThisMonthDays = false;
		_SelectedDate = string.Empty;
	}

	public DatePickerLink(string targetElement, string targetAttribute, PJContext pjContext)
		: this(targetElement, targetAttribute, 0, 0, setFocusToTarget: true, pjContext)
	{
	}

	public DatePickerLink(string targetElement, string targetAttribute, bool setFocusToTarget, PJContext pjContext)
		: this(targetElement, targetAttribute, 0, 0, setFocusToTarget, pjContext)
	{
	}

	public DatePickerLink(PJContext pjContext)
		: this(string.Empty, string.Empty, 0, 0, setFocusToTarget: true, pjContext)
	{
	}

	public DatePickerLink()
		: this(string.Empty, string.Empty, 0, 0, setFocusToTarget: true, PJContext.Current)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "DATEPICKER_QUERY_STRING_KEY", GetDatePickerQueryString());
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPPageContentManager.RegisterClientScriptBlock((Control)this, GetType(), "DatePickerClientRenderMethodKey", GetClientSideDatePickerRenderMethod());
		SPPageContentManager.RegisterClientScriptBlock((Control)this, GetType(), "DatePicker_SetEnabledStateKey", "\r\nfunction DatePicker_SetEnabledState(pickerElement, bIsEnabled)\r\n{\r\n    var imgElem = XUI.Html.DomUtils.GetFirstChild(pickerElement);\r\n    imgElem.style.cursor = bIsEnabled ? 'pointer' : 'default';\r\n    imgElem.disabled = !bIsEnabled;\r\n    if (bIsEnabled) XUI.Html.RemoveOpacity(imgElem); else XUI.Html.SetOpacity(imgElem, 0.5);\r\n    pickerElement.disabled = !bIsEnabled;\r\n}\r\n");
		SPPageContentManager.RegisterClientScriptBlock((Control)this, GetType(), "DatePicker_GetTargetAttribute", "\r\nfunction DatePicker_GetTargetAttribute(targetElementClientID, targetAttribute)\r\n{\r\n    var r = targetAttribute;\r\n    if (r == null || r.length == 0)\r\n    {\r\n        var targetElement = $get(targetElementClientID);\r\n        if (targetElement != null)\r\n        {\r\n            var targetElementTagName = targetElement.tagName.toUpperCase();\r\n            if (targetElementTagName == 'INPUT')\r\n            {\r\n                r = 'value';\r\n            }\r\n            else if (targetElementTagName == 'A')\r\n            {\r\n                r = ('innerText' in targetElement) ? 'innerText' : 'textContent';\r\n            }\r\n        }\r\n    }\r\n    return r;\r\n}\r\n");
		string text = $"/{PsSharePointUtils.GetWssLayoutsFolder(_PjContext.Web)}/datepicker.js";
		Page.ClientScript.RegisterClientScriptBlock(typeof(DateTimeControl), "datepicker_js", "<script type=\"text/javascript\" src='" + SPHttpUtility.HtmlUrlAttributeEncode(text) + "'></script>");
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(DateTimeControl), "_DATETIMECONTROLID_", "var g_strDateTimeControlIDs = new Array();");
		Page.ClientScript.RegisterClientScriptBlock(typeof(DateTimeControl), "DatePicker_CSS", GetDatePickerCSS());
		base.OnPreRender(e);
	}

	private string GetDatePickerCSS()
	{
		return "\r\n<style>\r\n.dpc IMG\r\n{\r\n   cursor:pointer; \r\n   border:0;\r\n   vertical-align: middle;\r\n}\r\n\r\n.dpc IFRAME\r\n{\r\n   display: none; \r\n   z-index: 101; \r\n   width: 200px; \r\n   position: absolute;\r\n}\r\n</style>\r\n";
	}

	private string GetClientSideDatePickerRenderMethod()
	{
		string text = "if (this.disabled) return false; clickDatePickerExtended(\"%0%\",dpqs,\"\",event,\"%1%\",%2%,%3%); return false;";
		return PJUtility.FormatString("         \r\n   var g_nDatePickerCounter = 0;\r\n   \r\n   function GetDatePickerHTML(sTargetElement, sTargetAttribute, nOffsetTop, nOffsetLeft, bIsHidden, sDatePickerID)\r\n   {{\r\n      var str  = \"\";\r\n      str += '<span id=\"%5%\" class=dpc>';\r\n      str += '<img onclick=\\'{2}\\' onkeydown=\\'if (event.keyCode == 13) {{ {2} }}\\' id=%0%DatePickerImage src=\"/{1}/images/calendar.gif\" alt=\"{0}\" %4% accesskey=$ />';\r\n      str += '<iframe id=%0%DatePickerFrame src=\"/{1}/images/blank.gif\" frameborder=0 scrolling=no style=\"width:200px;\"></iframe>';\r\n      str += '<script defer>g_strDateTimeControlIDs[\"%0%\"]=\"%0%\";</scr' + 'ipt></span>'\r\n      \r\n      var oRegExTargetElement      = /%0%/g;\r\n      var oRegExTargetAttribute    = /%1%/g;\r\n      var oRegExOffsetTop          = /%2%/g;\r\n      var oRegExOffsetLeft         = /%3%/g;\r\n      var oRegExIsHidden           = /%4%/g;\r\n      var oRegExDivID              = /%5%/g;\r\n      \r\n      str = str.replace(oRegExTargetElement,     sTargetElement);\r\n      str = str.replace(oRegExTargetAttribute,   sTargetAttribute);\r\n      str = str.replace(oRegExOffsetTop,        (isNaN(nOffsetTop)  ? 0 : parseInt(nOffsetTop)));\r\n      str = str.replace(oRegExOffsetLeft,       (isNaN(nOffsetLeft) ? 0 : parseInt(nOffsetLeft)));\r\n      str = str.replace(oRegExIsHidden,         (bIsHidden) ? \"style='visibility:hidden;'\" : \"\");\r\n      \r\n      if (typeof(sDatePickerID) != 'undefined')\r\n      {{\r\n         str = str.replace(oRegExDivID, sDatePickerID);\r\n      }}\r\n      else\r\n      {{\r\n         str = str.replace(oRegExDivID, \"idDatePicker_\" + g_nDatePickerCounter++);\r\n      }}\r\n      \r\n      return str;\r\n   }}\r\n   ", SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("DATE_PICKER_TITLE")), PsSharePointUtils.GetWssLayoutsFolder(_PjContext.Web), text);
	}

	private string GetDatePickerQueryString()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		string format = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? "var dpqs = '{10}iframe.aspx?&cal={0}&lcid={1}&langid={9}&tz={2}&ww={3}&fdow={4}&fwoy={5}&hj={6}&swn={7}&tdym={8}&minjday={11}&maxjday={12}&date=';" : "var dpqs = unescape(\"{10}iframe.aspx?&cal={0}&lcid={1}&langid={9}&tz={2}&ww={3}&fdow={4}&fwoy={5}&hj={6}&swn={7}&tdym={8}&minjday={11}&maxjday={12}&date=\");");
		string text = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? SPUtility.GetWebLayoutsFolder(SPContext.Current.Web) : PJUtility.PJEscape(SPUtility.GetWebLayoutsFolder(SPContext.Current.Web)));
		return PJUtility.FormatString(format, (int)_Calendar, _LocaleId, _TimeZone, _WorkWeek, _FirstDayOfWeek, _FirstWeekOfYear, _HijriAdjustment, _ShowWeekNumber, _TwoDigitYearMax, _PjContext.PageLCID, text, GetMinJDay(), GetMaxJDay());
	}

	private string GetMinJDay()
	{
		return GetJDay(PJUtility.ProjectMinDate).ToString(CultureInfo.InvariantCulture);
	}

	private string GetMaxJDay()
	{
		return GetJDay(PJUtility.ProjectMaxDate).ToString(CultureInfo.InvariantCulture);
	}

	private int GetJDay(DateTime date)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		SimpleDate val = new SimpleDate(date.Year, date.Month, date.Day);
		return SPIntlCal.LocalToJulianDay((SPCalendarType)1, ref val);
	}

	private string GetTargetElementClientID()
	{
		Control control = NamingContainer.FindControl(_TargetElement);
		if (control != null)
		{
			return control.ClientID;
		}
		return _TargetElement;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (!Enabled)
		{
			base.Style.Add(HtmlTextWriterStyle.Visibility, "none");
		}
		string targetElementClientID = GetTargetElementClientID();
		if (!SPKillSwitch.IsActivated(ariaExpandedKillSwitch, "2/13/2018", "calendarExpandedAccessibility"))
		{
			string text = PJUtility.FormatString("if (this.disabled) return false; var value = event.target.getAttribute(\"aria-expanded\"); event.target.setAttribute(\"aria-expanded\",value == \"true\" ? \"false\":\"true\"); clickDatePickerExtended(\"{0}\",dpqs,\"\",event,DatePicker_GetTargetAttribute(\"{0}\", \"{1}\"),{2},{3}); if (document.getElementById(\"{0}\").onchange != null) document.getElementById(\"{0}\").onchange(); return false;", targetElementClientID, string.IsNullOrWhiteSpace(_TargetAttribute) ? string.Empty : _TargetAttribute, _OffsetTop, _OffsetLeft);
			string text2 = PJUtility.FormatString("if (this.disabled) return false; if(document.getElementById(\"{0}\").style.display == \"block\") event.target.setAttribute(\"aria-expanded\",\"true\"); else event.target.setAttribute(\"aria-expanded\",\"false\");", targetElementClientID + "DatePickerFrame");
			string value = PJUtility.FormatString("<span id=\"{0}\" class=dpc><img id={1} aria-expanded='false' onfocus='{11}' onclick='{2}' onkeydown='if (event.keyCode == 13) {{ {2} }};' tabindex=0 role=button src=\"/{10}/images/calendar.gif\" alt=\"{8}\"{3}{4}{9} /><iframe id={5} src=\"/{10}/inc/pwa/images/blank.gif\" frameborder=0 scrolling=no style=\"width:200px;\"></iframe><script defer>g_strDateTimeControlIDs[\"{6}\"]=\"{7}\";</script></span>", ID, targetElementClientID + "DatePickerImage", text, (AccessKey != string.Empty) ? (" accesskey=" + AccessKey) : "", Enabled ? "" : " disabled", targetElementClientID + "DatePickerFrame", _TargetElement, targetElementClientID, SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("DATE_PICKER_TITLE")), (base.Style.Value != string.Empty) ? (" style='" + base.Style.Value + "'") : "", PsSharePointUtils.GetWssLayoutsFolder(_PjContext.Site), text2);
			writer.Write(value);
		}
		else
		{
			string text3 = PJUtility.FormatString("if (this.disabled) return false; clickDatePickerExtended(\"{0}\",dpqs,\"\",event,DatePicker_GetTargetAttribute(\"{0}\", \"{1}\"),{2},{3}); if (document.getElementById(\"{0}\").onchange != null) document.getElementById(\"{0}\").onchange(); return false;", targetElementClientID, string.IsNullOrWhiteSpace(_TargetAttribute) ? string.Empty : _TargetAttribute, _OffsetTop, _OffsetLeft);
			string value2 = PJUtility.FormatString("<span id=\"{0}\" class=dpc><img id={1} onclick='{2}' onkeydown='if (event.keyCode == 13) {{ {2} }};' tabindex=0 role=button src=\"/{10}/images/calendar.gif\" alt=\"{8}\"{3}{4}{9} /><iframe id={5} src=\"/{10}/inc/pwa/images/blank.gif\" frameborder=0 scrolling=no style=\"width:200px;\"></iframe><script defer>g_strDateTimeControlIDs[\"{6}\"]=\"{7}\";</script></span>", ID, targetElementClientID + "DatePickerImage", text3, (AccessKey != string.Empty) ? (" accesskey=" + AccessKey) : "", Enabled ? "" : " disabled", targetElementClientID + "DatePickerFrame", _TargetElement, targetElementClientID, SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("DATE_PICKER_TITLE")), (base.Style.Value != string.Empty) ? (" style='" + base.Style.Value + "'") : "", PsSharePointUtils.GetWssLayoutsFolder(_PjContext.Site));
			writer.Write(value2);
		}
	}
}

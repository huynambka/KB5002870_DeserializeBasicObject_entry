using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DatePickerFrame : Page, IRequiresCultureInfo
{
	protected SPDatePickerControl DatePickerWebCustomControl;

	private int m_langID = SPGlobal.ServerCulture.LCID;

	private int m_localeID = SPGlobal.ServerCulture.LCID;

	public int LangID
	{
		get
		{
			return m_langID;
		}
		set
		{
			m_langID = value;
		}
	}

	public int LocaleID
	{
		get
		{
			return m_localeID;
		}
		set
		{
			m_localeID = value;
		}
	}

	bool IRequiresCultureInfo.RequiresCultureInfo => false;

	protected override void InitializeCulture()
	{
		int? num = SPRequestParameterUtility.TryGetValue<int?>(base.Request, "lcid");
		int? num2 = SPRequestParameterUtility.TryGetValue<int?>(base.Request, "langid");
		if (num.HasValue)
		{
			LocaleID = num.Value;
		}
		Thread.CurrentThread.CurrentCulture = new CultureInfo(LocaleID);
		if (num2.HasValue)
		{
			LangID = num2.Value;
		}
		Thread.CurrentThread.CurrentUICulture = new CultureInfo(LangID);
	}

	private void Page_Load(object sender, EventArgs e)
	{
		string text = SPRequestParameterUtility.TryGetValueCheckType<int>(base.Request, "cal");
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "ww");
		string text2 = SPRequestParameterUtility.TryGetValueCheckType<int>(base.Request, "fdow");
		string text3 = SPRequestParameterUtility.TryGetValueCheckType<int>(base.Request, "hj");
		string text4 = SPRequestParameterUtility.TryGetValueCheckType<int>(base.Request, "fwoy");
		string value2 = SPRequestParameterUtility.GetValue<string>(base.Request, "date");
		string value3 = SPRequestParameterUtility.GetValue<string>(base.Request, "idate");
		string value4 = SPRequestParameterUtility.GetValue<string>(base.Request, "tz");
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<int>(base.Request, "smo");
		string text5 = SPRequestParameterUtility.TryGetValueCheckType<int>(base.Request, "emo");
		string text6 = SPRequestParameterUtility.TryGetValueCheckType<int>(base.Request, "tdym");
		string text7 = SPRequestParameterUtility.TryGetValueCheckType<int>(base.Request, "minjday");
		string text8 = SPRequestParameterUtility.TryGetValueCheckType<int>(base.Request, "maxjday");
		DatePickerWebCustomControl.LocaleId = LocaleID;
		DatePickerWebCustomControl.LangId = LangID;
		if (SPRequestParameterUtility.HasParameter(base.Request, "dateonly"))
		{
			bool dateOnly = true;
			if (SPRequestParameterUtility.QueryStringEquals(base.Request, "dateonly", "false", StringComparison.OrdinalIgnoreCase))
			{
				dateOnly = false;
			}
			try
			{
				DatePickerWebCustomControl.DateOnly = dateOnly;
			}
			catch (OverflowException)
			{
			}
		}
		if (text2 != null && text2 != string.Empty && SPUtility.IsValidStringInput("^\\d+$", text2))
		{
			try
			{
				DatePickerWebCustomControl.FirstDayOfWeek = int.Parse(text2);
			}
			catch (OverflowException)
			{
			}
		}
		if (text4 != null && text4 != string.Empty && SPUtility.IsValidStringInput("^\\d+$", text4))
		{
			try
			{
				DatePickerWebCustomControl.FirstWeekOfYear = (short)int.Parse(text4);
			}
			catch (OverflowException)
			{
			}
		}
		if (text3 != null && text3 != string.Empty && SPUtility.IsValidStringInput("^-?\\d+$", text3))
		{
			try
			{
				DatePickerWebCustomControl.HijriAdjustment = int.Parse(text3);
			}
			catch (OverflowException)
			{
			}
		}
		if (value4 != null && value4 != string.Empty)
		{
			try
			{
				DatePickerWebCustomControl.TimeZone = TimeSpan.Parse(value4);
			}
			catch (OverflowException)
			{
			}
		}
		if (valueCheckType != null && valueCheckType != string.Empty && SPUtility.IsValidStringInput("^-?\\d+$", valueCheckType))
		{
			try
			{
				DatePickerWebCustomControl.StartOffset = int.Parse(valueCheckType);
			}
			catch (OverflowException)
			{
			}
		}
		if (text5 != null && text5 != string.Empty && SPUtility.IsValidStringInput("^\\d+$", text5))
		{
			try
			{
				DatePickerWebCustomControl.EndOffset = int.Parse(text5);
			}
			catch (OverflowException)
			{
			}
		}
		if (text != null && text != string.Empty && SPUtility.IsValidStringInput("^\\d+$", text))
		{
			try
			{
				DatePickerWebCustomControl.Calendar = (SPCalendarType)int.Parse(text);
			}
			catch (OverflowException)
			{
			}
		}
		if (text6 != null && text6 != string.Empty && SPUtility.IsValidStringInput("^\\d+$", text6))
		{
			try
			{
				DatePickerWebCustomControl.TwoDigitYearMax = int.Parse(text6);
			}
			catch (OverflowException)
			{
			}
		}
		if (value != null && value != string.Empty)
		{
			DatePickerWebCustomControl.WorkWeek = value;
		}
		if (value2 != null && value2 != string.Empty)
		{
			DatePickerWebCustomControl.SelectedDate = value2;
		}
		else if (value3 != null)
		{
			if (value3 != string.Empty)
			{
				DatePickerWebCustomControl.SelectedDate = value3;
			}
			DatePickerWebCustomControl.DateFormat = "iso";
		}
		if (SPRequestParameterUtility.QueryStringEquals(base.Request, "swn", "true", StringComparison.OrdinalIgnoreCase))
		{
			DatePickerWebCustomControl.ShowWeekNumber = true;
		}
		if (text7 != null && text7 != string.Empty && SPUtility.IsValidStringInput("^\\d+$", text7))
		{
			try
			{
				DatePickerWebCustomControl.MinJDay = int.Parse(text7);
			}
			catch (OverflowException)
			{
			}
		}
		if (text8 != null && text8 != string.Empty && SPUtility.IsValidStringInput("^\\d+$", text8))
		{
			try
			{
				DatePickerWebCustomControl.MaxJDay = int.Parse(text8);
			}
			catch (OverflowException)
			{
			}
		}
		if (SPRequestParameterUtility.QueryStringEquals(base.Request, "time24", "TRUE", StringComparison.OrdinalIgnoreCase))
		{
			DatePickerWebCustomControl.Time24 = true;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		base.OnInit(e);
	}

	private void InitializeComponent()
	{
		base.Load += Page_Load;
	}
}

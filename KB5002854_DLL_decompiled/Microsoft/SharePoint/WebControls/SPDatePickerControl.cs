using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("SelectedDate")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDatePickerControl : Control
{
	protected DateOptions _dateOptions;

	internal DatePicker _datePicker;

	private int _lcid = 1033;

	private TimeSpan _timezone = TimeSpan.MinValue;

	private SPCalendarType _calendar = SPCalendarType.Gregorian;

	private string _ww = "0111110";

	private int _fdow;

	private int _hj;

	private short _firstWeekOfYear;

	private int _tdym = -1;

	private string _dateFormat;

	private Uri _imageDirName;

	private int _langid = Thread.CurrentThread.CurrentUICulture.LCID;

	private bool _dateOnly = true;

	private string _strCssFileName => "datepickerv4.css";

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("true")]
	[Description("Valid values:true, false")]
	public bool DateOnly
	{
		get
		{
			return _dateOnly;
		}
		set
		{
			_dateOnly = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description(" Use short format of DateTime")]
	public string SelectedDate
	{
		get
		{
			object obj = ViewState["SelectedDate"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			ViewState["SelectedDate"] = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	public string DateFormat
	{
		get
		{
			return _dateFormat;
		}
		set
		{
			_dateFormat = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(1033)]
	public int LocaleId
	{
		get
		{
			return _lcid;
		}
		set
		{
			_lcid = value;
		}
	}

	public int LangId
	{
		get
		{
			return _langid;
		}
		set
		{
			_langid = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[Description("Difference between UTC and local time")]
	public TimeSpan TimeZone
	{
		get
		{
			return _timezone;
		}
		set
		{
			_timezone = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("1")]
	public SPCalendarType Calendar
	{
		get
		{
			return _calendar;
		}
		set
		{
			_calendar = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("0111110")]
	public string WorkWeek
	{
		get
		{
			return _ww;
		}
		set
		{
			if (SPUtility.IsValidStringInput("[01]{7}", value))
			{
				_ww = value;
			}
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("0")]
	[Description("Valid values: from 0 to 6.")]
	public int FirstDayOfWeek
	{
		get
		{
			return _fdow;
		}
		set
		{
			if (value >= 0 && value < 7)
			{
				_fdow = value;
			}
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("0")]
	[Description("Valid values: from -3 to 3.")]
	public int HijriAdjustment
	{
		get
		{
			return _hj;
		}
		set
		{
			if (value > -3 && value < 3)
			{
				_hj = value;
			}
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("0")]
	[Description("Valid values: from 0 to 2.")]
	public short FirstWeekOfYear
	{
		get
		{
			return _firstWeekOfYear;
		}
		set
		{
			if (value > -1 && value < 3)
			{
				_firstWeekOfYear = value;
			}
		}
	}

	[Bindable(true)]
	[Category("Visibility")]
	[DefaultValue(true)]
	public bool ShowNotThisMonthDays
	{
		get
		{
			InitDatePicker();
			return _datePicker.ShowNotThisMonthDays;
		}
		set
		{
			InitDatePicker();
			_datePicker.ShowNotThisMonthDays = value;
		}
	}

	[Bindable(true)]
	[Category("Visibility")]
	[DefaultValue(true)]
	public bool ShowFooter
	{
		get
		{
			InitDatePicker();
			return _datePicker.ShowFooter;
		}
		set
		{
			InitDatePicker();
			_datePicker.ShowFooter = value;
		}
	}

	[Bindable(true)]
	[Category("Visibility")]
	[DefaultValue(false)]
	public bool ShowWeekNumber
	{
		get
		{
			InitDatePicker();
			return _datePicker.ShowWeekNumber;
		}
		set
		{
			InitDatePicker();
			_datePicker.ShowWeekNumber = value;
		}
	}

	[Bindable(true)]
	[Category("Visibility")]
	[DefaultValue(true)]
	public bool ShowNextPrevNavigation
	{
		get
		{
			InitDatePicker();
			return _datePicker.ShowNextPrevNavigation;
		}
		set
		{
			InitDatePicker();
			_datePicker.ShowNextPrevNavigation = value;
		}
	}

	[Bindable(true)]
	[Category("Picker")]
	[DefaultValue(-1)]
	[Description("Value betweeen -12 and 0")]
	public int StartOffset
	{
		get
		{
			InitDatePicker();
			return _datePicker.StartMonthOffset;
		}
		set
		{
			InitDatePicker();
			if (value > -13 && value <= 0)
			{
				_datePicker.StartMonthOffset = value;
			}
		}
	}

	[Bindable(true)]
	[Category("Picker")]
	[DefaultValue(3)]
	[Description("Value betweeen 0 and 12")]
	public int EndOffset
	{
		get
		{
			InitDatePicker();
			return _datePicker.EndMonthOffset;
		}
		set
		{
			InitDatePicker();
			if (value >= 0 && value < 13)
			{
				_datePicker.EndMonthOffset = value;
			}
		}
	}

	[Bindable(true)]
	[Category("Picker")]
	[DefaultValue(-1)]
	[Description("")]
	public int TwoDigitYearMax
	{
		get
		{
			return _tdym;
		}
		set
		{
			if (value >= 0)
			{
				_tdym = value;
			}
		}
	}

	[Bindable(true)]
	[Category("Picker")]
	[DefaultValue(0)]
	[Description("Full or web relative path to images location. ")]
	public Uri ImageUrl
	{
		get
		{
			if (!(_imageDirName == null) && !string.IsNullOrEmpty(_imageDirName.ToString()))
			{
				return _imageDirName;
			}
			return new Uri("/" + SPUtility.ContextLayoutsFolder + "/images/");
		}
		set
		{
			_imageDirName = value;
		}
	}

	[Bindable(true)]
	[Category("Picker")]
	[DefaultValue("")]
	[Description("Name of javascipt function used as onClick event handler. ")]
	public string OnClickScriptHandler
	{
		get
		{
			return _datePicker.OnClickScriptHandler;
		}
		set
		{
			_datePicker.OnClickScriptHandler = value;
		}
	}

	public int MinJDay
	{
		get
		{
			InitDatePicker();
			return _datePicker.MinJDay;
		}
		set
		{
			InitDatePicker();
			_datePicker.MinJDay = value;
		}
	}

	public int MaxJDay
	{
		get
		{
			InitDatePicker();
			return _datePicker.MaxJDay;
		}
		set
		{
			InitDatePicker();
			_datePicker.MaxJDay = value;
		}
	}

	[DefaultValue(false)]
	public bool Time24
	{
		get
		{
			InitDatePicker();
			return _datePicker.Time24;
		}
		set
		{
			InitDatePicker();
			_datePicker.Time24 = value;
		}
	}

	protected virtual void InitDatePicker()
	{
		if (_datePicker == null)
		{
			_datePicker = new DatePicker(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			CssRegistration.Register(this, _strCssFileName);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		InitDatePicker();
		_datePicker.PreRender();
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		SPContext sPContext = null;
		try
		{
			sPContext = SPContext.Current;
		}
		catch
		{
		}
		_dateOptions = new DateOptions(_lcid.ToString(CultureInfo.InvariantCulture), _calendar, _ww, _fdow.ToString(CultureInfo.InvariantCulture), _hj.ToString(CultureInfo.InvariantCulture), (_timezone != TimeSpan.MinValue) ? _timezone.ToString() : null, (_tdym == -1) ? null : _tdym.ToString(CultureInfo.InvariantCulture), DateFormat == "iso", SelectedDate);
		InitDatePicker();
		_datePicker.DateTimeOptions = _dateOptions;
		_datePicker.LangId = LangId;
		_datePicker.DateOnly = DateOnly;
		if (!DateOnly)
		{
			SPWeb web = SPContext.Current.Web;
			if (web != null)
			{
				_datePicker.DateTime = SPFieldDateTime.GetFieldValueInternal(web, SelectedDate, SPDateFormat.DateTime, bToUtc: false);
			}
		}
		if (sPContext != null && sPContext.IsDesignTime)
		{
			CssLink.RenderSingleCssLinkFromCssRef(output, null, _strCssFileName, bInDesign: true);
		}
		_datePicker.ImageDirName = ((_imageDirName == null || string.IsNullOrEmpty(_imageDirName.ToString())) ? ("/" + SPUtility.ContextLayoutsFolder + "/images/") : _imageDirName.ToString());
		_datePicker.FirstWeekOfYear = _firstWeekOfYear;
		StringBuilder stringBuilder = new StringBuilder();
		_datePicker.RenderAsHtml(stringBuilder);
		output.Write(stringBuilder.ToString());
	}
}

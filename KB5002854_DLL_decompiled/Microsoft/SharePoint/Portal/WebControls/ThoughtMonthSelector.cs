using System;
using System.Data.SqlTypes;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ThoughtMonthSelector : WebControl
{
	private const string C_FMT_DISPLAY = "MMMM yyyy";

	private DateTime _selectedYM = DateTime.MinValue;

	private LinkButton _lnkPrevM;

	private LinkButton _lnkNextM;

	private Label _lblText;

	private Label _lblDate;

	private UpdatePanel _upd;

	private PlaceHolder _pnlMain;

	private string m_monthText = string.Empty;

	private EventHandler _selectedChanged;

	internal string AlternateTagName
	{
		get
		{
			return _lblText.Text;
		}
		set
		{
			_lblText.Text = SPHttpUtility.NoEncode(value);
		}
	}

	internal bool PanelVisible
	{
		get
		{
			return _pnlMain.Visible;
		}
		set
		{
			_pnlMain.Visible = value;
		}
	}

	internal string OnClientClickScript
	{
		set
		{
			_lnkPrevM.OnClientClick = value;
			_lnkNextM.OnClientClick = value;
		}
	}

	internal string MonthText
	{
		get
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			if (string.IsNullOrEmpty(m_monthText))
			{
				if (SPContext.Current != null)
				{
					DateOptions val = BuildDateOptions(SPContext.Current.RegionalSettings, null);
					SimpleDate val2 = ConvertToLocalSimpleDate(_selectedYM, SPContext.Current.RegionalSettings);
					m_monthText = val.GetMonthYearString(val2);
				}
				else
				{
					m_monthText = _selectedYM.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
				}
			}
			return m_monthText;
		}
	}

	internal DateTime SelectedMonth
	{
		get
		{
			return _selectedYM;
		}
		set
		{
			_selectedYM = value;
		}
	}

	internal DateTime SelectedMonthUTC
	{
		get
		{
			DateTime dateTime = SPContext.Current.Web.RegionalSettings.TimeZone.LocalTimeToUTC(_selectedYM);
			if (!(dateTime > SqlDateTime.MinValue.Value))
			{
				return SqlDateTime.MinValue.Value;
			}
			return dateTime;
		}
	}

	internal event EventHandler SelectedChanged
	{
		add
		{
			_selectedChanged = (EventHandler)Delegate.Combine(_selectedChanged, value);
		}
		remove
		{
			_selectedChanged = (EventHandler)Delegate.Remove(_selectedChanged, value);
		}
	}

	public ThoughtMonthSelector()
	{
		_pnlMain = new PlaceHolder();
		_pnlMain.Visible = true;
		_upd = new UpdatePanel();
		_upd.RenderMode = UpdatePanelRenderMode.Inline;
		_upd.UpdateMode = UpdatePanelUpdateMode.Conditional;
		_lblDate = new Label();
		_lblDate.CssClass = "month";
		_lblText = new Label();
		_lblText.CssClass = "tag";
		_lnkPrevM = new LinkButton();
		_lnkNextM = new LinkButton();
		string text;
		string text2;
		if (SiteInfo.IsUICultureRTL)
		{
			text = "SocialItemNext.png";
			text2 = "SocialItemPrevious.png";
		}
		else
		{
			text = "SocialItemPrevious.png";
			text2 = "SocialItemNext.png";
		}
		string text3 = HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7798));
		string text4 = HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7799));
		_lnkPrevM.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<img alt=\"{0}\" title=\"{0}\" src=\"/_layouts/images/" + text + "\" align=\"absmiddle\" border=\"0\"/>", new object[1] { text3 })));
		_lnkNextM.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, "<img alt=\"{0}\" title=\"{0}\" src=\"/_layouts/images/" + text2 + "\" align=\"absmiddle\" border=\"0\" />", new object[1] { text4 })));
		_lnkPrevM.ToolTip = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7798));
		_lnkNextM.ToolTip = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7799));
		_lnkPrevM.Click += _lnk_Click;
		_lnkNextM.Click += _lnk_Click;
	}

	private static DateOptions BuildDateOptions(SPRegionalSettings settings, string selectedDate)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		SPCalendarType val = (SPCalendarType)settings.CalendarType;
		string text = settings.LocaleId.ToString(CultureInfo.InvariantCulture);
		string text2 = DateUtility.BitsToString(settings.WorkDays, 7);
		string text3 = settings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture);
		string text4 = settings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture);
		string text5 = SPUtility.GetTimeSpanFromTimeZone(settings.TimeZone).ToString();
		return new DateOptions(text, val, text2, text3, text4, text5, selectedDate);
	}

	private static SimpleDate ConvertToLocalSimpleDate(DateTime dt, SPRegionalSettings settings)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		SimpleDate result = new SimpleDate(dt.Year, dt.Month, dt.Day);
		int num = SPIntlCal.LocalToJulianDay((SPCalendarType)1, ref result);
		SPIntlCal.JulianDayToLocal((SPCalendarType)settings.CalendarType, num, ref result, (int)settings.AdjustHijriDays);
		return result;
	}

	protected override void OnInit(EventArgs e)
	{
		_lnkPrevM.ID = ClientID + "_Prev";
		AsyncPostBackTrigger asyncPostBackTrigger = new AsyncPostBackTrigger();
		asyncPostBackTrigger.ControlID = _lnkPrevM.ID;
		asyncPostBackTrigger.EventName = "Click";
		_lnkNextM.ID = ClientID + "_Next";
		AsyncPostBackTrigger asyncPostBackTrigger2 = new AsyncPostBackTrigger();
		asyncPostBackTrigger2.ControlID = _lnkNextM.ID;
		asyncPostBackTrigger2.EventName = "Click";
		_upd.Triggers.Add(asyncPostBackTrigger);
		_upd.Triggers.Add(asyncPostBackTrigger2);
		_pnlMain.Controls.Add(_lnkPrevM);
		_pnlMain.Controls.Add(_lblDate);
		_pnlMain.Controls.Add(_lnkNextM);
		_upd.ContentTemplateContainer.Controls.Add(_lblText);
		_upd.ContentTemplateContainer.Controls.Add(_pnlMain);
		Controls.Add(_upd);
		base.OnInit(e);
	}

	internal void UpdateManually()
	{
		validateControl();
		_lblDate.Text = SPHttpUtility.HtmlEncode(MonthText);
		_upd.Update();
	}

	private void _lnk_Click(object sender, EventArgs e)
	{
		LinkButton linkButton = (LinkButton)sender;
		DateTime selectedYM = ((linkButton == _lnkPrevM) ? _selectedYM.AddMonths(-1) : ((linkButton != _lnkNextM) ? DateTime.Now : _selectedYM.AddMonths(1)));
		_selectedYM = selectedYM;
		_lblDate.Text = SPHttpUtility.HtmlEncode(MonthText);
		validateControl();
		OnSelectedChanged(e);
	}

	private void validateControl()
	{
		DateTime selectedMonthUTC = SelectedMonthUTC;
		if (selectedMonthUTC != SqlDateTime.MinValue.Value)
		{
			_lnkPrevM.Enabled = true;
		}
		else
		{
			_lnkPrevM.Controls.Clear();
			string text = (SiteInfo.IsUICultureRTL ? "SocialItemNextDisabled.png" : "SocialItemPreviousDisabled.png");
			_lnkPrevM.Controls.Add(new LiteralControl("<img alt=\"\" title=\"\" src=\"/_layouts/images/" + text + "\" align=\"absmiddle\" border=\"0\"/>"));
			_lnkPrevM.Enabled = false;
		}
		DateTime dateTime = ThoughtViewerControl.CalcOneMonthLaterUTC(_selectedYM);
		if (dateTime != SqlDateTime.MaxValue.Value)
		{
			_lnkNextM.Enabled = true;
			return;
		}
		_lnkNextM.Controls.Clear();
		string text2 = (SiteInfo.IsUICultureRTL ? "SocialItemPreviousDisabled.png" : "SocialItemNextDisabled.png");
		_lnkNextM.Controls.Add(new LiteralControl("<img alt=\"\" title=\"\" src=\"/_layouts/images/" + text2 + "\" align=\"absmiddle\" border=\"0\"/>"));
		_lnkNextM.Enabled = false;
	}

	private void OnSelectedChanged(EventArgs e)
	{
		if (_selectedChanged != null)
		{
			_selectedChanged(this, e);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!Page.IsPostBack)
		{
			_lblDate.Text = SPHttpUtility.HtmlEncode(MonthText);
			validateControl();
		}
		base.OnLoad(e);
	}

	protected override object SaveViewState()
	{
		object obj = base.SaveViewState();
		return new object[2] { obj, _selectedYM };
	}

	protected override void LoadViewState(object savedState)
	{
		if (savedState != null)
		{
			object[] array = (object[])savedState;
			if (array[0] != null)
			{
				base.LoadViewState(array[0]);
			}
			if (array[1] != null)
			{
				_selectedYM = (DateTime)array[1];
			}
		}
	}
}

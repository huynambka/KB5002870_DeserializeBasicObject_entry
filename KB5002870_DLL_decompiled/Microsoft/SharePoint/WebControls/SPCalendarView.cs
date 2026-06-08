using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPCalendarView : DataBoundControl, IDesignTimeHtmlProvider, INamingContainer
{
	private const string strAsynchronousTemplate = "CalendarViewAsynchronousChrome";

	private const string strAsynchronousV3Template = "CalendarViewV3AsynchronousChrome";

	private const string strAsynchronousCustomTemplate = "CalendarViewV4CustomChrome";

	private const string m_strCssFileName = "calendar.css";

	private const string m_strCssFileNameV4 = "calendarv4.css";

	private Array m_ChromeTemplates;

	private bool m_bDownLevelRendering;

	private bool? m_enableV4Rendering;

	private string m_ViewTypeString = "month";

	private SPCalendarViewType m_ViewType;

	private string m_ViewGuid;

	private string m_ListName;

	private string m_SelectedDate;

	private string m_newFormUrl = string.Empty;

	private string m_editFormUrl = string.Empty;

	private string m_displayFormUrl = string.Empty;

	private string m_chromeWidth;

	private string m_chromeHeight;

	private SPCalendarContainer container;

	private SPRegionalSettings m_spRegionalSettings;

	public override ControlCollection Controls
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureChildControls();
			return base.Controls;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(SPCalendarContainer))]
	public ITemplate MonthlyChromeTemplate
	{
		get
		{
			EnsureChildControls();
			return (ITemplate)m_ChromeTemplates.GetValue(0);
		}
		set
		{
			InitChromeTemplateArray();
			m_ChromeTemplates.SetValue(value, 0);
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(SPCalendarContainer))]
	public ITemplate WeeklyChromeTemplate
	{
		get
		{
			EnsureChildControls();
			return (ITemplate)m_ChromeTemplates.GetValue(1);
		}
		set
		{
			InitChromeTemplateArray();
			m_ChromeTemplates.SetValue(value, 1);
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(SPCalendarContainer))]
	public ITemplate DailyChromeTemplate
	{
		get
		{
			EnsureChildControls();
			return (ITemplate)m_ChromeTemplates.GetValue(2);
		}
		set
		{
			InitChromeTemplateArray();
			m_ChromeTemplates.SetValue(value, 2);
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(SPCalendarContainer))]
	public ITemplate CustomChromeTemplate
	{
		get
		{
			EnsureChildControls();
			return (ITemplate)m_ChromeTemplates.GetValue(3);
		}
		set
		{
			InitChromeTemplateArray();
			m_ChromeTemplates.SetValue(value, 3);
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("Month")]
	[Description("View type of Calendar. Can be on of follow strings: 'Month', 'Week','Day','TimeLine','Custom'.")]
	public string ViewType
	{
		get
		{
			return m_ViewTypeString;
		}
		set
		{
			m_ViewType = GetCalendarViewType(value);
			base.ChildControlsCreated = false;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description("View GUID as string.")]
	public string ViewGuid
	{
		get
		{
			return m_ViewGuid;
		}
		set
		{
			m_ViewGuid = value;
			base.ChildControlsCreated = false;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description("List Name.")]
	public string ListName
	{
		get
		{
			return m_ListName;
		}
		set
		{
			m_ListName = value;
			base.ChildControlsCreated = false;
		}
	}

	[Bindable(true)]
	[Category("Behaivor")]
	[DefaultValue(false)]
	[Description("Inicates that browser doesn't support DHML.")]
	public bool DownLevelRendering
	{
		get
		{
			return m_bDownLevelRendering;
		}
		set
		{
			m_bDownLevelRendering = value;
			base.ChildControlsCreated = false;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description("DateTime as string for rendering point in Local Time, Langauge and Calendar. ")]
	public string SelectedDate
	{
		get
		{
			return m_SelectedDate;
		}
		set
		{
			m_SelectedDate = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description("Name for custom New Form Name.")]
	public string NewItemFormUrl
	{
		get
		{
			return m_newFormUrl;
		}
		set
		{
			if (SPUrlUtility.IsUrlRelative(value))
			{
				m_newFormUrl = value;
				return;
			}
			throw new ArgumentException(SPResource.GetString("UrlIsNotSafe"));
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description("Name for custom Edit Form Name.")]
	public string EditItemFormUrl
	{
		get
		{
			return m_editFormUrl;
		}
		set
		{
			if (SPUrlUtility.IsUrlRelative(value))
			{
				m_editFormUrl = value;
				return;
			}
			throw new ArgumentException(SPResource.GetString("UrlIsNotSafe"));
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description("Name for custom Display Form Name.")]
	public string DisplayItemFormUrl
	{
		get
		{
			return m_displayFormUrl;
		}
		set
		{
			if (SPUrlUtility.IsUrlRelative(value))
			{
				m_displayFormUrl = value;
				return;
			}
			throw new ArgumentException(SPResource.GetString("UrlIsNotSafe"));
		}
	}

	public string ChromeWidth
	{
		get
		{
			return m_chromeWidth;
		}
		set
		{
			m_chromeWidth = value;
		}
	}

	public string ChromeHeight
	{
		get
		{
			return m_chromeHeight;
		}
		set
		{
			m_chromeHeight = value;
		}
	}

	public SPRegionalSettings RegionalSettings
	{
		get
		{
			return m_spRegionalSettings;
		}
		set
		{
			m_spRegionalSettings = value;
		}
	}

	public bool EnableV4Rendering
	{
		get
		{
			if (!m_enableV4Rendering.HasValue)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null && web.UIVersion > 3)
				{
					m_enableV4Rendering = true;
				}
				else
				{
					m_enableV4Rendering = false;
				}
			}
			return m_enableV4Rendering.Value;
		}
		set
		{
			m_enableV4Rendering = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		EnableViewState = false;
		base.OnInit(e);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			CssRegistration.Register(this, "calendarv4.css");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		InitChromeTemplateArray();
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPList sPList = null;
		SPView view = null;
		bool enableGroup = false;
		if (ListName != null && ViewGuid != null)
		{
			try
			{
				sPList = contextWeb.Lists.ItemByInternalName(ListName);
				view = sPList.GetView(new Guid(ViewGuid));
				enableGroup = sPList.EnablePeopleSelector || sPList.EnableResourceSelector;
			}
			catch
			{
			}
		}
		if (m_bDownLevelRendering)
		{
			SetDownLevelRenderingControl(contextWeb);
			return;
		}
		ITemplate template = RetrieveCurrentTemplate(contextWeb, view, enableGroup);
		if (template != null)
		{
			container = new SPCalendarContainer(contextWeb);
			SetSettigns(container, contextWeb);
			template.InstantiateIn(container);
			Controls.Add(container);
		}
		else
		{
			SetDownLevelRenderingControl(contextWeb);
		}
	}

	private ITemplate RetrieveCurrentTemplate(SPWeb web, SPView view, bool enableGroup)
	{
		if (EnableV4Rendering)
		{
			if (ViewGuid == null || ListName == null)
			{
				return SPControlTemplateManager.GetTemplateByName("CalendarViewV4CustomChrome");
			}
			if (web.UIVersion < 4)
			{
				return SPControlTemplateManager.GetTemplateByName("CalendarViewV3AsynchronousChrome");
			}
			return SPControlTemplateManager.GetTemplateByName("CalendarViewAsynchronousChrome");
		}
		ITemplate template = (ITemplate)m_ChromeTemplates.GetValue((int)m_ViewType);
		if (template == null)
		{
			SPCalendarViewStyleCollection sPCalendarViewStyleCollection = new SPCalendarViewStyleCollection(web, view, enableGroup);
			SPCalendarViewStyle sPCalendarViewStyle = null;
			try
			{
				sPCalendarViewStyle = sPCalendarViewStyleCollection.CalendarViewStyleByType(m_ViewTypeString);
			}
			catch
			{
				sPCalendarViewStyle = sPCalendarViewStyleCollection.DefaultViewStyle;
			}
			try
			{
				if (sPCalendarViewStyle != null && sPCalendarViewStyle.Template != null)
				{
					template = SPControlTemplateManager.GetTemplateByName(sPCalendarViewStyle.Template);
				}
			}
			catch (ArgumentException)
			{
			}
		}
		return template;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		if (container != null)
		{
			container.ChromeWidth = m_chromeWidth;
			container.ChromeHeight = m_chromeHeight;
			try
			{
				container.DataBind();
			}
			catch (ArgumentNullException)
			{
			}
		}
		base.OnPreRender(e);
	}

	private SPCalendarViewType GetCalendarViewType(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return m_ViewType;
		}
		m_ViewTypeString = str;
		return str switch
		{
			"month" => SPCalendarViewType.Month, 
			"week" => SPCalendarViewType.Week, 
			"day" => SPCalendarViewType.Day, 
			"weekgroup" => SPCalendarViewType.WeekGroup, 
			"daygroup" => SPCalendarViewType.DayGroup, 
			_ => SPCalendarViewType.Custom, 
		};
	}

	private void InitChromeTemplateArray()
	{
		if (m_ChromeTemplates == null)
		{
			m_ChromeTemplates = Array.CreateInstance(typeof(ITemplate), Enum.GetValues(typeof(SPCalendarViewType)).Length);
		}
	}

	private void SetSettigns(SPCalendarContainer container, SPWeb web)
	{
		container.ListName = m_ListName;
		container.ViewName = m_ViewGuid;
		if (SelectedDate == null || SelectedDate == string.Empty)
		{
			SelectedDate = SPUtility.GetSelectedDate(Context.Request, web);
		}
		container.SelectedDate = SelectedDate;
		container.ViewType = m_ViewTypeString;
		container.NewItemFormUrl = m_newFormUrl;
		container.EditItemFormUrl = m_editFormUrl;
		container.DisplayItemFormUrl = m_displayFormUrl;
		container.ChromeWidth = m_chromeWidth;
		container.ChromeHeight = m_chromeHeight;
		string text = null;
		Control parent = Parent;
		while (parent != null && !(parent is HtmlForm))
		{
			if (parent is WebPart webPart)
			{
				text = webPart._wpq;
				break;
			}
			parent = parent.Parent;
		}
		if (text != null)
		{
			container.Qualifier = text;
		}
		else
		{
			container.Qualifier = ClientID;
		}
	}

	private void SetDownLevelRenderingControl(SPWeb web)
	{
		MonthlyCalendarView monthlyCalendarView = new MonthlyCalendarView();
		monthlyCalendarView.DownLevelRendering = true;
		monthlyCalendarView.DataSource = DataSource;
		monthlyCalendarView.SelectedDate = m_SelectedDate;
		monthlyCalendarView.ViewName = ViewGuid;
		SetContextSettigns(monthlyCalendarView);
		monthlyCalendarView.NewItemFormUrl = m_newFormUrl;
		monthlyCalendarView.EditItemFormUrl = m_editFormUrl;
		monthlyCalendarView.DisplayItemFormUrl = m_displayFormUrl;
		Controls.Add(monthlyCalendarView);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		EnableV4Rendering = false;
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb != null && m_ListName != null && m_ViewGuid != null)
		{
			if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
			{
				CssLink.RenderSingleCssLinkFromCssRef(htmlTextWriter, contextWeb, "calendar.css", bInDesign: true);
			}
			EnsureChildControls();
			RenderChildren(htmlTextWriter);
		}
		else
		{
			if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
			{
				CssLink.RenderSingleCssLinkFromCssRef(htmlTextWriter, null, "calendar.css", bInDesign: true);
			}
			MonthlyCalendarView monthlyCalendarView = new MonthlyCalendarView();
			SetContextSettigns(monthlyCalendarView);
			monthlyCalendarView.RenderControl(htmlTextWriter);
		}
		return stringWriter.ToString();
	}

	private void SetContextSettigns(SPCalendarBase view)
	{
		SPContext sPContext = null;
		try
		{
			sPContext = SPContext.GetContext(Context);
		}
		catch
		{
		}
		if (sPContext != null || m_spRegionalSettings != null)
		{
			if (m_spRegionalSettings == null)
			{
				m_spRegionalSettings = sPContext.RegionalSettings;
			}
			view.InitRegionalSettings((int)m_spRegionalSettings.LocaleId, (SPCalendarType)m_spRegionalSettings.CalendarType, (SPCalendarType)m_spRegionalSettings.AlternateCalendarType, m_spRegionalSettings.Time24, m_spRegionalSettings.AdjustHijriDays, (int)m_spRegionalSettings.FirstDayOfWeek, m_spRegionalSettings.WorkDays, m_spRegionalSettings.WorkDayStartHour, m_spRegionalSettings.WorkDayEndHour, SPUtility.GetTimeSpanFromTimeZone(m_spRegionalSettings.TimeZone));
		}
	}
}

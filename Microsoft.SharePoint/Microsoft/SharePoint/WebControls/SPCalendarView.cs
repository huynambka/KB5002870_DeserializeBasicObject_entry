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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023B6 RID: 9142
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPCalendarView : DataBoundControl, IDesignTimeHtmlProvider, INamingContainer
	{
		// Token: 0x17006B63 RID: 27491
		// (get) Token: 0x060166D0 RID: 91856 RVA: 0x00895039 File Offset: 0x00893239
		public override ControlCollection Controls
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		// Token: 0x17006B64 RID: 27492
		// (get) Token: 0x060166D1 RID: 91857 RVA: 0x00895047 File Offset: 0x00893247
		// (set) Token: 0x060166D2 RID: 91858 RVA: 0x00895060 File Offset: 0x00893260
		[TemplateContainer(typeof(SPCalendarContainer))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate MonthlyChromeTemplate
		{
			get
			{
				this.EnsureChildControls();
				return (ITemplate)this.m_ChromeTemplates.GetValue(0);
			}
			set
			{
				this.InitChromeTemplateArray();
				this.m_ChromeTemplates.SetValue(value, 0);
			}
		}

		// Token: 0x17006B65 RID: 27493
		// (get) Token: 0x060166D3 RID: 91859 RVA: 0x00895075 File Offset: 0x00893275
		// (set) Token: 0x060166D4 RID: 91860 RVA: 0x0089508E File Offset: 0x0089328E
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(SPCalendarContainer))]
		public ITemplate WeeklyChromeTemplate
		{
			get
			{
				this.EnsureChildControls();
				return (ITemplate)this.m_ChromeTemplates.GetValue(1);
			}
			set
			{
				this.InitChromeTemplateArray();
				this.m_ChromeTemplates.SetValue(value, 1);
			}
		}

		// Token: 0x17006B66 RID: 27494
		// (get) Token: 0x060166D5 RID: 91861 RVA: 0x008950A3 File Offset: 0x008932A3
		// (set) Token: 0x060166D6 RID: 91862 RVA: 0x008950BC File Offset: 0x008932BC
		[TemplateContainer(typeof(SPCalendarContainer))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate DailyChromeTemplate
		{
			get
			{
				this.EnsureChildControls();
				return (ITemplate)this.m_ChromeTemplates.GetValue(2);
			}
			set
			{
				this.InitChromeTemplateArray();
				this.m_ChromeTemplates.SetValue(value, 2);
			}
		}

		// Token: 0x17006B67 RID: 27495
		// (get) Token: 0x060166D7 RID: 91863 RVA: 0x008950D1 File Offset: 0x008932D1
		// (set) Token: 0x060166D8 RID: 91864 RVA: 0x008950EA File Offset: 0x008932EA
		[TemplateContainer(typeof(SPCalendarContainer))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate CustomChromeTemplate
		{
			get
			{
				this.EnsureChildControls();
				return (ITemplate)this.m_ChromeTemplates.GetValue(3);
			}
			set
			{
				this.InitChromeTemplateArray();
				this.m_ChromeTemplates.SetValue(value, 3);
			}
		}

		// Token: 0x17006B68 RID: 27496
		// (get) Token: 0x060166D9 RID: 91865 RVA: 0x008950FF File Offset: 0x008932FF
		// (set) Token: 0x060166DA RID: 91866 RVA: 0x00895107 File Offset: 0x00893307
		[DefaultValue("Month")]
		[Description("View type of Calendar. Can be on of follow strings: 'Month', 'Week','Day','TimeLine','Custom'.")]
		[Bindable(true)]
		[Category("Data")]
		public string ViewType
		{
			get
			{
				return this.m_ViewTypeString;
			}
			set
			{
				this.m_ViewType = this.GetCalendarViewType(value);
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x17006B69 RID: 27497
		// (get) Token: 0x060166DB RID: 91867 RVA: 0x0089511D File Offset: 0x0089331D
		// (set) Token: 0x060166DC RID: 91868 RVA: 0x00895125 File Offset: 0x00893325
		[Description("View GUID as string.")]
		[Bindable(true)]
		[DefaultValue("")]
		[Category("Data")]
		public string ViewGuid
		{
			get
			{
				return this.m_ViewGuid;
			}
			set
			{
				this.m_ViewGuid = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x17006B6A RID: 27498
		// (get) Token: 0x060166DD RID: 91869 RVA: 0x00895135 File Offset: 0x00893335
		// (set) Token: 0x060166DE RID: 91870 RVA: 0x0089513D File Offset: 0x0089333D
		[Description("List Name.")]
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue("")]
		public string ListName
		{
			get
			{
				return this.m_ListName;
			}
			set
			{
				this.m_ListName = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x17006B6B RID: 27499
		// (get) Token: 0x060166DF RID: 91871 RVA: 0x0089514D File Offset: 0x0089334D
		// (set) Token: 0x060166E0 RID: 91872 RVA: 0x00895155 File Offset: 0x00893355
		[Bindable(true)]
		[Category("Behaivor")]
		[Description("Inicates that browser doesn't support DHML.")]
		[DefaultValue(false)]
		public bool DownLevelRendering
		{
			get
			{
				return this.m_bDownLevelRendering;
			}
			set
			{
				this.m_bDownLevelRendering = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x17006B6C RID: 27500
		// (get) Token: 0x060166E1 RID: 91873 RVA: 0x00895165 File Offset: 0x00893365
		// (set) Token: 0x060166E2 RID: 91874 RVA: 0x0089516D File Offset: 0x0089336D
		[DefaultValue("")]
		[Bindable(true)]
		[Description("DateTime as string for rendering point in Local Time, Langauge and Calendar. ")]
		[Category("Data")]
		public string SelectedDate
		{
			get
			{
				return this.m_SelectedDate;
			}
			set
			{
				this.m_SelectedDate = value;
			}
		}

		// Token: 0x17006B6D RID: 27501
		// (get) Token: 0x060166E3 RID: 91875 RVA: 0x00895176 File Offset: 0x00893376
		// (set) Token: 0x060166E4 RID: 91876 RVA: 0x0089517E File Offset: 0x0089337E
		[Bindable(true)]
		[Category("Data")]
		[Description("Name for custom New Form Name.")]
		[DefaultValue("")]
		public string NewItemFormUrl
		{
			get
			{
				return this.m_newFormUrl;
			}
			set
			{
				if (SPUrlUtility.IsUrlRelative(value))
				{
					this.m_newFormUrl = value;
					return;
				}
				throw new ArgumentException(SPResource.GetString("UrlIsNotSafe", new object[0]));
			}
		}

		// Token: 0x17006B6E RID: 27502
		// (get) Token: 0x060166E5 RID: 91877 RVA: 0x008951A5 File Offset: 0x008933A5
		// (set) Token: 0x060166E6 RID: 91878 RVA: 0x008951AD File Offset: 0x008933AD
		[Category("Data")]
		[Bindable(true)]
		[Description("Name for custom Edit Form Name.")]
		[DefaultValue("")]
		public string EditItemFormUrl
		{
			get
			{
				return this.m_editFormUrl;
			}
			set
			{
				if (SPUrlUtility.IsUrlRelative(value))
				{
					this.m_editFormUrl = value;
					return;
				}
				throw new ArgumentException(SPResource.GetString("UrlIsNotSafe", new object[0]));
			}
		}

		// Token: 0x17006B6F RID: 27503
		// (get) Token: 0x060166E7 RID: 91879 RVA: 0x008951D4 File Offset: 0x008933D4
		// (set) Token: 0x060166E8 RID: 91880 RVA: 0x008951DC File Offset: 0x008933DC
		[Bindable(true)]
		[Description("Name for custom Display Form Name.")]
		[DefaultValue("")]
		[Category("Data")]
		public string DisplayItemFormUrl
		{
			get
			{
				return this.m_displayFormUrl;
			}
			set
			{
				if (SPUrlUtility.IsUrlRelative(value))
				{
					this.m_displayFormUrl = value;
					return;
				}
				throw new ArgumentException(SPResource.GetString("UrlIsNotSafe", new object[0]));
			}
		}

		// Token: 0x17006B70 RID: 27504
		// (get) Token: 0x060166E9 RID: 91881 RVA: 0x00895203 File Offset: 0x00893403
		// (set) Token: 0x060166EA RID: 91882 RVA: 0x0089520B File Offset: 0x0089340B
		public string ChromeWidth
		{
			get
			{
				return this.m_chromeWidth;
			}
			set
			{
				this.m_chromeWidth = value;
			}
		}

		// Token: 0x17006B71 RID: 27505
		// (get) Token: 0x060166EB RID: 91883 RVA: 0x00895214 File Offset: 0x00893414
		// (set) Token: 0x060166EC RID: 91884 RVA: 0x0089521C File Offset: 0x0089341C
		public string ChromeHeight
		{
			get
			{
				return this.m_chromeHeight;
			}
			set
			{
				this.m_chromeHeight = value;
			}
		}

		// Token: 0x17006B72 RID: 27506
		// (get) Token: 0x060166ED RID: 91885 RVA: 0x00895225 File Offset: 0x00893425
		// (set) Token: 0x060166EE RID: 91886 RVA: 0x0089522D File Offset: 0x0089342D
		public SPRegionalSettings RegionalSettings
		{
			get
			{
				return this.m_spRegionalSettings;
			}
			set
			{
				this.m_spRegionalSettings = value;
			}
		}

		// Token: 0x17006B73 RID: 27507
		// (get) Token: 0x060166EF RID: 91887 RVA: 0x00895238 File Offset: 0x00893438
		// (set) Token: 0x060166F0 RID: 91888 RVA: 0x0089528E File Offset: 0x0089348E
		public bool EnableV4Rendering
		{
			get
			{
				if (this.m_enableV4Rendering == null)
				{
					SPWeb web = SPContext.Current.Web;
					if (web != null && web.UIVersion > 3)
					{
						this.m_enableV4Rendering = new bool?(true);
					}
					else
					{
						this.m_enableV4Rendering = new bool?(false);
					}
				}
				return this.m_enableV4Rendering.Value;
			}
			set
			{
				this.m_enableV4Rendering = new bool?(value);
			}
		}

		// Token: 0x060166F1 RID: 91889 RVA: 0x0089529C File Offset: 0x0089349C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.EnableViewState = false;
			base.OnInit(e);
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				CssRegistration.Register(this, "calendarv4.css");
			}
		}

		// Token: 0x060166F2 RID: 91890 RVA: 0x008952BE File Offset: 0x008934BE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
		}

		// Token: 0x060166F3 RID: 91891 RVA: 0x008952E4 File Offset: 0x008934E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.InitChromeTemplateArray();
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			SPView spview = null;
			bool flag = false;
			if (this.ListName != null && this.ViewGuid != null)
			{
				try
				{
					SPList splist = contextWeb.Lists.ItemByInternalName(this.ListName);
					spview = splist.GetView(new Guid(this.ViewGuid));
					flag = splist.EnablePeopleSelector || splist.EnableResourceSelector;
				}
				catch
				{
				}
			}
			if (this.m_bDownLevelRendering)
			{
				this.SetDownLevelRenderingControl(contextWeb);
				return;
			}
			ITemplate template = this.RetrieveCurrentTemplate(contextWeb, spview, flag);
			if (template != null)
			{
				this.container = new SPCalendarContainer(contextWeb);
				this.SetSettigns(this.container, contextWeb);
				template.InstantiateIn(this.container);
				this.Controls.Add(this.container);
				return;
			}
			this.SetDownLevelRenderingControl(contextWeb);
		}

		// Token: 0x060166F4 RID: 91892 RVA: 0x008953D0 File Offset: 0x008935D0
		private ITemplate RetrieveCurrentTemplate(SPWeb web, SPView view, bool enableGroup)
		{
			if (!this.EnableV4Rendering)
			{
				ITemplate template = (ITemplate)this.m_ChromeTemplates.GetValue((int)this.m_ViewType);
				if (template == null)
				{
					SPCalendarViewStyleCollection spcalendarViewStyleCollection = new SPCalendarViewStyleCollection(web, view, enableGroup);
					SPCalendarViewStyle spcalendarViewStyle = null;
					try
					{
						spcalendarViewStyle = spcalendarViewStyleCollection.CalendarViewStyleByType(this.m_ViewTypeString);
					}
					catch
					{
						spcalendarViewStyle = spcalendarViewStyleCollection.DefaultViewStyle;
					}
					try
					{
						if (spcalendarViewStyle != null && spcalendarViewStyle.Template != null)
						{
							template = SPControlTemplateManager.GetTemplateByName(spcalendarViewStyle.Template);
						}
					}
					catch (ArgumentException)
					{
					}
				}
				return template;
			}
			if (this.ViewGuid == null || this.ListName == null)
			{
				return SPControlTemplateManager.GetTemplateByName("CalendarViewV4CustomChrome");
			}
			if (web.UIVersion < 4)
			{
				return SPControlTemplateManager.GetTemplateByName("CalendarViewV3AsynchronousChrome");
			}
			return SPControlTemplateManager.GetTemplateByName("CalendarViewAsynchronousChrome");
		}

		// Token: 0x060166F5 RID: 91893 RVA: 0x00895498 File Offset: 0x00893698
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.EnsureChildControls();
			if (this.container != null)
			{
				this.container.ChromeWidth = this.m_chromeWidth;
				this.container.ChromeHeight = this.m_chromeHeight;
				try
				{
					this.container.DataBind();
				}
				catch (ArgumentNullException)
				{
				}
			}
			base.OnPreRender(e);
		}

		// Token: 0x060166F6 RID: 91894 RVA: 0x008954FC File Offset: 0x008936FC
		private SPCalendarViewType GetCalendarViewType(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return this.m_ViewType;
			}
			this.m_ViewTypeString = str;
			if (str != null)
			{
				if (str == "month")
				{
					return SPCalendarViewType.Month;
				}
				if (str == "week")
				{
					return SPCalendarViewType.Week;
				}
				if (str == "day")
				{
					return SPCalendarViewType.Day;
				}
				if (str == "weekgroup")
				{
					return SPCalendarViewType.WeekGroup;
				}
				if (str == "daygroup")
				{
					return SPCalendarViewType.DayGroup;
				}
			}
			return SPCalendarViewType.Custom;
		}

		// Token: 0x060166F7 RID: 91895 RVA: 0x00895572 File Offset: 0x00893772
		private void InitChromeTemplateArray()
		{
			if (this.m_ChromeTemplates != null)
			{
				return;
			}
			this.m_ChromeTemplates = Array.CreateInstance(typeof(ITemplate), Enum.GetValues(typeof(SPCalendarViewType)).Length);
		}

		// Token: 0x060166F8 RID: 91896 RVA: 0x008955A8 File Offset: 0x008937A8
		private void SetSettigns(SPCalendarContainer container, SPWeb web)
		{
			container.ListName = this.m_ListName;
			container.ViewName = this.m_ViewGuid;
			if (this.SelectedDate == null || this.SelectedDate == string.Empty)
			{
				this.SelectedDate = SPUtility.GetSelectedDate(this.Context.Request, web);
			}
			container.SelectedDate = this.SelectedDate;
			container.ViewType = this.m_ViewTypeString;
			container.NewItemFormUrl = this.m_newFormUrl;
			container.EditItemFormUrl = this.m_editFormUrl;
			container.DisplayItemFormUrl = this.m_displayFormUrl;
			container.ChromeWidth = this.m_chromeWidth;
			container.ChromeHeight = this.m_chromeHeight;
			string text = null;
			Control control = this.Parent;
			while (control != null && !(control is HtmlForm))
			{
				WebPart webPart = control as WebPart;
				if (webPart != null)
				{
					text = webPart._wpq;
					break;
				}
				control = control.Parent;
			}
			if (text != null)
			{
				container.Qualifier = text;
				return;
			}
			container.Qualifier = this.ClientID;
		}

		// Token: 0x060166F9 RID: 91897 RVA: 0x0089569C File Offset: 0x0089389C
		private void SetDownLevelRenderingControl(SPWeb web)
		{
			MonthlyCalendarView monthlyCalendarView = new MonthlyCalendarView();
			monthlyCalendarView.DownLevelRendering = true;
			monthlyCalendarView.DataSource = this.DataSource;
			monthlyCalendarView.SelectedDate = this.m_SelectedDate;
			monthlyCalendarView.ViewName = this.ViewGuid;
			this.SetContextSettigns(monthlyCalendarView);
			monthlyCalendarView.NewItemFormUrl = this.m_newFormUrl;
			monthlyCalendarView.EditItemFormUrl = this.m_editFormUrl;
			monthlyCalendarView.DisplayItemFormUrl = this.m_displayFormUrl;
			this.Controls.Add(monthlyCalendarView);
		}

		// Token: 0x060166FA RID: 91898 RVA: 0x00895714 File Offset: 0x00893914
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			this.EnableV4Rendering = false;
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb != null && this.m_ListName != null && this.m_ViewGuid != null)
			{
				if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
				{
					CssLink.RenderSingleCssLinkFromCssRef(htmlTextWriter, contextWeb, "calendar.css", true);
				}
				this.EnsureChildControls();
				this.RenderChildren(htmlTextWriter);
			}
			else
			{
				if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
				{
					CssLink.RenderSingleCssLinkFromCssRef(htmlTextWriter, null, "calendar.css", true);
				}
				MonthlyCalendarView monthlyCalendarView = new MonthlyCalendarView();
				this.SetContextSettigns(monthlyCalendarView);
				monthlyCalendarView.RenderControl(htmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x060166FB RID: 91899 RVA: 0x008957FC File Offset: 0x008939FC
		private void SetContextSettigns(SPCalendarBase view)
		{
			SPContext spcontext = null;
			try
			{
				spcontext = SPContext.GetContext(this.Context);
			}
			catch
			{
			}
			if (spcontext == null && this.m_spRegionalSettings == null)
			{
				return;
			}
			if (this.m_spRegionalSettings == null)
			{
				this.m_spRegionalSettings = spcontext.RegionalSettings;
			}
			view.InitRegionalSettings((int)this.m_spRegionalSettings.LocaleId, (SPCalendarType)this.m_spRegionalSettings.CalendarType, (SPCalendarType)this.m_spRegionalSettings.AlternateCalendarType, this.m_spRegionalSettings.Time24, (int)this.m_spRegionalSettings.AdjustHijriDays, (int)this.m_spRegionalSettings.FirstDayOfWeek, this.m_spRegionalSettings.WorkDays, this.m_spRegionalSettings.WorkDayStartHour, this.m_spRegionalSettings.WorkDayEndHour, SPUtility.GetTimeSpanFromTimeZone(this.m_spRegionalSettings.TimeZone));
		}

		// Token: 0x0400E58C RID: 58764
		private const string strAsynchronousTemplate = "CalendarViewAsynchronousChrome";

		// Token: 0x0400E58D RID: 58765
		private const string strAsynchronousV3Template = "CalendarViewV3AsynchronousChrome";

		// Token: 0x0400E58E RID: 58766
		private const string strAsynchronousCustomTemplate = "CalendarViewV4CustomChrome";

		// Token: 0x0400E58F RID: 58767
		private const string m_strCssFileName = "calendar.css";

		// Token: 0x0400E590 RID: 58768
		private const string m_strCssFileNameV4 = "calendarv4.css";

		// Token: 0x0400E591 RID: 58769
		private Array m_ChromeTemplates;

		// Token: 0x0400E592 RID: 58770
		private bool m_bDownLevelRendering;

		// Token: 0x0400E593 RID: 58771
		private bool? m_enableV4Rendering;

		// Token: 0x0400E594 RID: 58772
		private string m_ViewTypeString = "month";

		// Token: 0x0400E595 RID: 58773
		private SPCalendarViewType m_ViewType;

		// Token: 0x0400E596 RID: 58774
		private string m_ViewGuid;

		// Token: 0x0400E597 RID: 58775
		private string m_ListName;

		// Token: 0x0400E598 RID: 58776
		private string m_SelectedDate;

		// Token: 0x0400E599 RID: 58777
		private string m_newFormUrl = string.Empty;

		// Token: 0x0400E59A RID: 58778
		private string m_editFormUrl = string.Empty;

		// Token: 0x0400E59B RID: 58779
		private string m_displayFormUrl = string.Empty;

		// Token: 0x0400E59C RID: 58780
		private string m_chromeWidth;

		// Token: 0x0400E59D RID: 58781
		private string m_chromeHeight;

		// Token: 0x0400E59E RID: 58782
		private SPCalendarContainer container;

		// Token: 0x0400E59F RID: 58783
		private SPRegionalSettings m_spRegionalSettings;
	}
}

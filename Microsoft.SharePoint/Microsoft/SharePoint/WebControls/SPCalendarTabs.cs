using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023C2 RID: 9154
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPCalendarTabs : DataBoundControl, IDesignTimeHtmlProvider, INamingContainer
	{
		// Token: 0x17006BB9 RID: 27577
		// (get) Token: 0x060167C3 RID: 92099 RVA: 0x0089B2DD File Offset: 0x008994DD
		// (set) Token: 0x060167C4 RID: 92100 RVA: 0x0089B2E5 File Offset: 0x008994E5
		[Description("View type of Calendar.")]
		[DefaultValue("Month")]
		[Category("Data")]
		[Bindable(true)]
		public string SelectedViewTab
		{
			get
			{
				return this.m_ViewType;
			}
			set
			{
				this.m_ViewType = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x17006BBA RID: 27578
		// (get) Token: 0x060167C5 RID: 92101 RVA: 0x0089B2F5 File Offset: 0x008994F5
		// (set) Token: 0x060167C6 RID: 92102 RVA: 0x0089B2FD File Offset: 0x008994FD
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(SPCalendarTabContainer))]
		public virtual ITemplate TabTemplate
		{
			get
			{
				return this.m_TabTemplate;
			}
			set
			{
				this.m_TabTemplate = value;
			}
		}

		// Token: 0x17006BBB RID: 27579
		// (get) Token: 0x060167C7 RID: 92103 RVA: 0x0089B306 File Offset: 0x00899506
		// (set) Token: 0x060167C8 RID: 92104 RVA: 0x0089B30E File Offset: 0x0089950E
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(SPCalendarTabContainer))]
		public virtual ITemplate TabSelectedTemplate
		{
			get
			{
				return this.m_TabSelectedTemplate;
			}
			set
			{
				this.m_TabSelectedTemplate = value;
			}
		}

		// Token: 0x17006BBC RID: 27580
		// (get) Token: 0x060167C9 RID: 92105 RVA: 0x0089B317 File Offset: 0x00899517
		// (set) Token: 0x060167CA RID: 92106 RVA: 0x0089B31F File Offset: 0x0089951F
		[DefaultValue("CalendarViewTabTemplate")]
		[Bindable(true)]
		[Category("Data")]
		[Description("Name for custom TabTemplate.")]
		public string TabTemplateName
		{
			get
			{
				return this.m_TabTemplateName;
			}
			set
			{
				this.m_TabTemplateName = value;
			}
		}

		// Token: 0x17006BBD RID: 27581
		// (get) Token: 0x060167CB RID: 92107 RVA: 0x0089B328 File Offset: 0x00899528
		// (set) Token: 0x060167CC RID: 92108 RVA: 0x0089B330 File Offset: 0x00899530
		[DefaultValue("CalendarViewTabSelectedTemplate")]
		[Bindable(true)]
		[Category("Data")]
		[Description("Name for custom TabSelectedTemplate.")]
		public string TabSelectedTemplateName
		{
			get
			{
				return this.m_TabSelectedTemplateName;
			}
			set
			{
				this.m_TabSelectedTemplateName = value;
			}
		}

		// Token: 0x17006BBE RID: 27582
		// (get) Token: 0x060167CD RID: 92109 RVA: 0x0089B339 File Offset: 0x00899539
		// (set) Token: 0x060167CE RID: 92110 RVA: 0x0089B341 File Offset: 0x00899541
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue("true")]
		[Description("Enable or disable default Tabs")]
		public bool DefaultTabsEnabled
		{
			get
			{
				return this.m_bDefaultTabsEnabled;
			}
			set
			{
				this.m_bDefaultTabsEnabled = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x17006BBF RID: 27583
		// (get) Token: 0x060167CF RID: 92111 RVA: 0x0089B351 File Offset: 0x00899551
		// (set) Token: 0x060167D0 RID: 92112 RVA: 0x0089B359 File Offset: 0x00899559
		[Bindable(true)]
		[DefaultValue("")]
		[Category("Data")]
		[Description("View GUID as string.")]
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

		// Token: 0x17006BC0 RID: 27584
		// (get) Token: 0x060167D1 RID: 92113 RVA: 0x0089B369 File Offset: 0x00899569
		// (set) Token: 0x060167D2 RID: 92114 RVA: 0x0089B371 File Offset: 0x00899571
		[Category("Data")]
		[Bindable(true)]
		[Description("List Name.")]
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

		// Token: 0x060167D3 RID: 92115 RVA: 0x0089B384 File Offset: 0x00899584
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.m_Web = SPControl.GetContextWeb(this.Context);
			if (this.m_Web == null)
			{
				return;
			}
			bool flag = false;
			if (!string.IsNullOrEmpty(this.m_ListName) && !string.IsNullOrEmpty(this.m_ViewGuid))
			{
				try
				{
					SPList splist = this.m_Web.Lists.ItemByInternalName(this.m_ListName);
					this.m_View = splist.GetView(new Guid(this.m_ViewGuid));
					flag = splist.EnablePeopleSelector || splist.EnableResourceSelector;
				}
				catch
				{
				}
			}
			if (this.m_View == null)
			{
				try
				{
					this.m_View = this.m_Web.GetViewFromUrl(SPAlternateUrl.ContextUri.ToString());
				}
				catch
				{
				}
			}
			if (this.m_TabTemplate == null)
			{
				try
				{
					this.m_TabTemplate = SPControlTemplateManager.GetTemplateByName(this.m_TabTemplateName);
				}
				catch (Exception)
				{
					throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate", new object[0]), this.m_TabTemplateName));
				}
			}
			if (this.m_TabSelectedTemplate == null)
			{
				try
				{
					this.m_TabSelectedTemplate = SPControlTemplateManager.GetTemplateByName(this.m_TabSelectedTemplateName);
				}
				catch (Exception)
				{
					throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate", new object[0]), this.m_TabSelectedTemplateName));
				}
			}
			if (this.m_TabTemplate == null || this.m_TabSelectedTemplate == null)
			{
				return;
			}
			if (this.Context.Items["CalendarViewPresentOnPage"] == null || (int)this.Context.Items["CalendarViewPresentOnPage"] != 1)
			{
				return;
			}
			if (string.IsNullOrEmpty(this.m_ViewType))
			{
				this.m_ViewType = SPUtility.GetViewType(this.Context.Request);
			}
			SPCalendarViewStyleCollection spcalendarViewStyleCollection = new SPCalendarViewStyleCollection(this.m_Web, this.m_View, flag);
			spcalendarViewStyleCollection.DefaultViewStylesEnabled = this.m_bDefaultTabsEnabled;
			if (string.IsNullOrEmpty(this.m_ViewType) && spcalendarViewStyleCollection.DefaultViewStyle != null)
			{
				this.m_ViewType = spcalendarViewStyleCollection.DefaultViewStyle.Type;
			}
			for (int i = 0; i < spcalendarViewStyleCollection.Count; i++)
			{
				SPCalendarViewStyle spcalendarViewStyle = spcalendarViewStyleCollection[i];
				if (flag || (!(spcalendarViewStyle.Type == "weekgroup") && !(spcalendarViewStyle.Type == "daygroup")))
				{
					SPCalendarTabContainer spcalendarTabContainer = new SPCalendarTabContainer(spcalendarViewStyle);
					this.Controls.Add(spcalendarTabContainer);
					if (string.Compare(this.m_ViewType, spcalendarViewStyle.Type, true, CultureInfo.InvariantCulture) == 0)
					{
						this.m_TabSelectedTemplate.InstantiateIn(spcalendarTabContainer);
					}
					else
					{
						this.m_TabTemplate.InstantiateIn(spcalendarTabContainer);
					}
					try
					{
						spcalendarTabContainer.DataBind();
					}
					catch (ArgumentNullException)
					{
					}
				}
			}
		}

		// Token: 0x060167D4 RID: 92116 RVA: 0x0089B648 File Offset: 0x00899848
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			this.Render(htmlTextWriter);
			return stringWriter.ToString();
		}

		// Token: 0x060167D5 RID: 92117 RVA: 0x0089B674 File Offset: 0x00899874
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.EnsureChildControls();
			base.Render(output);
		}

		// Token: 0x0400E636 RID: 58934
		private string m_ViewType;

		// Token: 0x0400E637 RID: 58935
		private SPWeb m_Web;

		// Token: 0x0400E638 RID: 58936
		private SPView m_View;

		// Token: 0x0400E639 RID: 58937
		private string m_ViewGuid;

		// Token: 0x0400E63A RID: 58938
		private string m_ListName;

		// Token: 0x0400E63B RID: 58939
		private string m_TabTemplateName = "CalendarViewTabTemplate";

		// Token: 0x0400E63C RID: 58940
		private string m_TabSelectedTemplateName = "CalendarViewTabSelectedTemplate";

		// Token: 0x0400E63D RID: 58941
		private ITemplate m_TabTemplate;

		// Token: 0x0400E63E RID: 58942
		private ITemplate m_TabSelectedTemplate;

		// Token: 0x0400E63F RID: 58943
		private bool m_bDefaultTabsEnabled = true;
	}
}

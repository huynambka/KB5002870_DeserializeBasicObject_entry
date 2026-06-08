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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPCalendarTabs : DataBoundControl, IDesignTimeHtmlProvider, INamingContainer
{
	private string m_ViewType;

	private SPWeb m_Web;

	private SPView m_View;

	private string m_ViewGuid;

	private string m_ListName;

	private string m_TabTemplateName = "CalendarViewTabTemplate";

	private string m_TabSelectedTemplateName = "CalendarViewTabSelectedTemplate";

	private ITemplate m_TabTemplate;

	private ITemplate m_TabSelectedTemplate;

	private bool m_bDefaultTabsEnabled = true;

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("Month")]
	[Description("View type of Calendar.")]
	public string SelectedViewTab
	{
		get
		{
			return m_ViewType;
		}
		set
		{
			m_ViewType = value;
			base.ChildControlsCreated = false;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(SPCalendarTabContainer))]
	public virtual ITemplate TabTemplate
	{
		get
		{
			return m_TabTemplate;
		}
		set
		{
			m_TabTemplate = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(SPCalendarTabContainer))]
	public virtual ITemplate TabSelectedTemplate
	{
		get
		{
			return m_TabSelectedTemplate;
		}
		set
		{
			m_TabSelectedTemplate = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("CalendarViewTabTemplate")]
	[Description("Name for custom TabTemplate.")]
	public string TabTemplateName
	{
		get
		{
			return m_TabTemplateName;
		}
		set
		{
			m_TabTemplateName = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("CalendarViewTabSelectedTemplate")]
	[Description("Name for custom TabSelectedTemplate.")]
	public string TabSelectedTemplateName
	{
		get
		{
			return m_TabSelectedTemplateName;
		}
		set
		{
			m_TabSelectedTemplateName = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("true")]
	[Description("Enable or disable default Tabs")]
	public bool DefaultTabsEnabled
	{
		get
		{
			return m_bDefaultTabsEnabled;
		}
		set
		{
			m_bDefaultTabsEnabled = value;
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		m_Web = SPControl.GetContextWeb(Context);
		if (m_Web == null)
		{
			return;
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(m_ListName) && !string.IsNullOrEmpty(m_ViewGuid))
		{
			try
			{
				SPList sPList = m_Web.Lists.ItemByInternalName(m_ListName);
				m_View = sPList.GetView(new Guid(m_ViewGuid));
				flag = sPList.EnablePeopleSelector || sPList.EnableResourceSelector;
			}
			catch
			{
			}
		}
		if (m_View == null)
		{
			try
			{
				m_View = m_Web.GetViewFromUrl(SPAlternateUrl.ContextUri.ToString());
			}
			catch
			{
			}
		}
		if (m_TabTemplate == null)
		{
			try
			{
				m_TabTemplate = SPControlTemplateManager.GetTemplateByName(m_TabTemplateName);
			}
			catch (Exception)
			{
				throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate"), m_TabTemplateName));
			}
		}
		if (m_TabSelectedTemplate == null)
		{
			try
			{
				m_TabSelectedTemplate = SPControlTemplateManager.GetTemplateByName(m_TabSelectedTemplateName);
			}
			catch (Exception)
			{
				throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate"), m_TabSelectedTemplateName));
			}
		}
		if (m_TabTemplate == null || m_TabSelectedTemplate == null || Context.Items["CalendarViewPresentOnPage"] == null || (int)Context.Items["CalendarViewPresentOnPage"] != 1)
		{
			return;
		}
		if (string.IsNullOrEmpty(m_ViewType))
		{
			m_ViewType = SPUtility.GetViewType(Context.Request);
		}
		SPCalendarViewStyleCollection sPCalendarViewStyleCollection = new SPCalendarViewStyleCollection(m_Web, m_View, flag);
		sPCalendarViewStyleCollection.DefaultViewStylesEnabled = m_bDefaultTabsEnabled;
		if (string.IsNullOrEmpty(m_ViewType) && sPCalendarViewStyleCollection.DefaultViewStyle != null)
		{
			m_ViewType = sPCalendarViewStyleCollection.DefaultViewStyle.Type;
		}
		for (int i = 0; i < sPCalendarViewStyleCollection.Count; i++)
		{
			SPCalendarViewStyle sPCalendarViewStyle = sPCalendarViewStyleCollection[i];
			if (flag || (!(sPCalendarViewStyle.Type == "weekgroup") && !(sPCalendarViewStyle.Type == "daygroup")))
			{
				SPCalendarTabContainer sPCalendarTabContainer = new SPCalendarTabContainer(sPCalendarViewStyle);
				Controls.Add(sPCalendarTabContainer);
				if (string.Compare(m_ViewType, sPCalendarViewStyle.Type, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					m_TabSelectedTemplate.InstantiateIn(sPCalendarTabContainer);
				}
				else
				{
					m_TabTemplate.InstantiateIn(sPCalendarTabContainer);
				}
				try
				{
					sPCalendarTabContainer.DataBind();
				}
				catch (ArgumentNullException)
				{
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Render(writer);
		return stringWriter.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		EnsureChildControls();
		base.Render(output);
	}
}

using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MyTimeCardControl : WebControl
{
	private TimeCardContext m_context;

	private string m_templateName = "GroupBoardMyTimeCardTemplate";

	private ITemplate m_Template;

	private TemplateContainer m_templateContainer;

	internal TimeCardContext TCContext
	{
		get
		{
			if (m_context == null)
			{
				m_context = new TimeCardContext(SPAlternateUrl.ContextUri.AbsolutePath, HttpContext.Current.Request.QueryString);
			}
			return m_context;
		}
		set
		{
			m_context = value;
		}
	}

	public bool IsDataSheetView => TCContext.IsDataSheetView;

	public string TemplateName
	{
		get
		{
			return m_templateName;
		}
		set
		{
			m_templateName = value;
		}
	}

	public ITemplate Template
	{
		get
		{
			if (m_Template == null)
			{
				m_Template = SPControlTemplateManager.GetTemplateByName(TemplateName);
			}
			return m_Template;
		}
		set
		{
			m_Template = value;
		}
	}

	public TemplateContainer TemplateContainer
	{
		get
		{
			if (m_templateContainer == null)
			{
				m_templateContainer = new TemplateContainer();
			}
			return m_templateContainer;
		}
		set
		{
			m_templateContainer = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (!IsDataSheetView)
		{
			Template.InstantiateIn(TemplateContainer);
			Controls.Add(TemplateContainer);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!IsDataSheetView && !SPPageContentManager.IsClientScriptBlockRegistered(Page, "__GbwTimeCardControl__" + ClientID))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "__GbwTimeCardControl__" + ClientID, "_spBodyOnLoadFunctionNames.push(\"InitTimeCard\");");
		}
	}
}

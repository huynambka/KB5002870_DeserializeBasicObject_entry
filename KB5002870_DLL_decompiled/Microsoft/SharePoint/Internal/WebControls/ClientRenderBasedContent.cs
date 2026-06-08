using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Internal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ClientRenderBasedContent : WebControl, INamingContainer
{
	private ITemplate m_enabledClientRenderContent;

	private ITemplate m_disabledClientRenderContent;

	private bool? m_shouldRender = null;

	[TemplateContainer(typeof(ClientRenderBasedContent))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate ClientRenderEnabledContent
	{
		get
		{
			return m_enabledClientRenderContent;
		}
		set
		{
			m_enabledClientRenderContent = value;
		}
	}

	[TemplateContainer(typeof(ClientRenderBasedContent))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate ClientRenderDisabledContent
	{
		get
		{
			return m_disabledClientRenderContent;
		}
		set
		{
			m_disabledClientRenderContent = value;
		}
	}

	public string ExpFeature { get; set; }

	public string KillSwitchId { get; set; }

	public string KillSwitchLastModifiedDate { get; set; }

	public string KillSwitchLabel { get; set; }

	public override ControlCollection Controls
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureChildControls();
			return base.Controls;
		}
	}

	private bool ShouldRenderEnabledContent
	{
		get
		{
			if (!m_shouldRender.HasValue)
			{
				m_shouldRender = CheckKillSwitchNotActivated() && CheckIsClientRender();
			}
			return m_shouldRender.Value;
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
		Controls.Clear();
		if (m_enabledClientRenderContent != null && ShouldRenderEnabledContent)
		{
			m_enabledClientRenderContent.InstantiateIn(this);
			ULS.SendTraceTag(19219412u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ClientRenderBasedContent: EnableContents Render");
		}
		if (m_disabledClientRenderContent != null && !ShouldRenderEnabledContent)
		{
			m_disabledClientRenderContent.InstantiateIn(this);
			ULS.SendTraceTag(19219413u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ClientRenderBasedContent: DisableContents Render");
		}
	}

	private bool CheckIsClientRender()
	{
		SPWOPIAction sPWopiAction = SPWOPIHost.GetSPWopiAction(HttpContext.Current);
		string text = string.Empty;
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			text = HttpContext.Current.Request.Params["QUERY_STRING"];
		}
		if (!string.IsNullOrEmpty(text) && SPWOPIHost.IsClientRenderEnabled(text))
		{
			if (sPWopiAction != SPWOPIAction.EmbedView)
			{
				return sPWopiAction == SPWOPIAction.EmbedEdit;
			}
			return true;
		}
		return false;
	}

	private bool CheckKillSwitchNotActivated()
	{
		Guid guid = Guid.Empty;
		bool result = false;
		if (!string.IsNullOrEmpty(KillSwitchId))
		{
			guid = new Guid(KillSwitchId);
		}
		if (Guid.Empty != guid)
		{
			ULS.SendTraceTag(19219414u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ClientRenderBasedContent: Last modified date provided with KillSwitchId: {0}, Label provided with KillSwitchId: {1}", KillSwitchLastModifiedDate, KillSwitchLabel);
		}
		if (Guid.Empty == guid || !SPKillSwitch.IsActivated(guid, KillSwitchLastModifiedDate, KillSwitchLabel))
		{
			result = true;
		}
		return result;
	}
}

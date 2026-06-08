using System;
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
[Obsolete("This class is obsolete.")]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProxyControlBlock : WebControl
{
	private string m_strCmdName;

	private WebControl m_ControlActiveProxy;

	protected override void Render(HtmlTextWriter output)
	{
		if (m_ControlActiveProxy != null)
		{
			m_ControlActiveProxy.RenderControl(output);
		}
	}

	protected override void OnInit(EventArgs ea)
	{
		m_strCmdName = SPRequestParameterUtility.GetValue<string>(Page.Request, "ProxyCmd");
		if (m_strCmdName == null)
		{
			return;
		}
		foreach (Control control in Controls)
		{
			if (control is ProxyControl { CmdName: { } cmdName } proxyControl && StringSupport.StringCompareInvariantCulture(cmdName, m_strCmdName, ignoreCase: true) == 0)
			{
				m_ControlActiveProxy = proxyControl;
				m_ControlActiveProxy.Enabled = true;
				break;
			}
		}
		base.OnInit(ea);
	}
}

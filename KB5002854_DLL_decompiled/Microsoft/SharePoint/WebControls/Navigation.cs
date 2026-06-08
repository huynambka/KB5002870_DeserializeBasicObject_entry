using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Navigation : SPControl
{
	private int m_iLinkBarId;

	public int LinkBarId
	{
		get
		{
			return m_iLinkBarId;
		}
		set
		{
			m_iLinkBarId = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("Navigation Control Render"))
		{
			if (Context != null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(Context);
				SPRequest request = contextWeb.Request;
				SPStringCallback sPStringCallback = new SPStringCallback();
				request.RenderNavigationBar(contextWeb.Url, LinkBarId, (ISPDataCallback)(object)sPStringCallback);
				if (sPStringCallback.StringResult.Length > 0)
				{
					output.Write(sPStringCallback.StringResult);
				}
			}
		}
	}
}

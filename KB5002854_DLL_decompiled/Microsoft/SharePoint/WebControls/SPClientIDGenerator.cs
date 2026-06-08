using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClientIDGenerator : SPControl
{
	private string m_serverControlID;

	public string ServerControlID
	{
		get
		{
			return m_serverControlID;
		}
		set
		{
			m_serverControlID = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("SPClientIDGenerator Control Render"))
		{
			if (base.InDesign)
			{
				return;
			}
			string[] array = ServerControlID.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries);
			StringBuilder stringBuilder = new StringBuilder();
			string[] array2 = array;
			foreach (string text in array2)
			{
				Control control = Page.Master.FindControl(text);
				if (control != null)
				{
					stringBuilder.AppendLine("var g_clientId" + text + " = \"" + control.ClientID + "\";");
				}
			}
			SPPageContentManager.RegisterStartupScript(this, typeof(SPClientIDGenerator), "SPClientIDGenerator", stringBuilder.ToString());
		}
	}
}

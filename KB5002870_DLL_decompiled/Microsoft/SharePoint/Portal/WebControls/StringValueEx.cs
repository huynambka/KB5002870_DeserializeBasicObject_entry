using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class StringValueEx : WebControl, IDesignTimeHtmlProvider
{
	private string m_strEncodedText;

	private string m_strResourceFile;

	public string ResourceFile
	{
		get
		{
			return m_strResourceFile;
		}
		set
		{
			m_strResourceFile = value;
		}
	}

	public string LocId
	{
		set
		{
			if (!string.IsNullOrEmpty(m_strResourceFile))
			{
				m_strEncodedText = SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:" + value, m_strResourceFile, checked((uint)Thread.CurrentThread.CurrentUICulture.LCID)));
			}
			else
			{
				ULS.SendTraceTag(1731360054u, ULSCat.msoulscat_SPS_People, ULSTraceLevel.Medium, "My Site: StringValueEx: ResourceFile not provided.");
			}
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		if (string.IsNullOrEmpty(m_strEncodedText))
		{
			return string.Empty;
		}
		return m_strEncodedText;
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (m_strEncodedText != null)
		{
			output.Write(m_strEncodedText);
		}
	}
}

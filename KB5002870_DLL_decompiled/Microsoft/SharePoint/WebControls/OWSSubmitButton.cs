using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class has been deprecated.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OWSSubmitButton : OWSControl
{
	private string m_strDisplayName = "";

	private int m_iTabIndex;

	public string DisplayName
	{
		get
		{
			return m_strDisplayName;
		}
		set
		{
			m_strDisplayName = value;
		}
	}

	public int TabIndex
	{
		get
		{
			return m_iTabIndex;
		}
		set
		{
			m_iTabIndex = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("OWSSubmitButton Control Render"))
		{
			output.WriteLine("<input type=\"Submit\" value=\"" + SPHttpUtility.HtmlEncode(DisplayName) + "\" id=\"" + UniqueID + "\" tabindex=\"" + TabIndex + "\" onclick=\"" + SPHttpUtility.NoEncode(base.ParentOWSForm.Name) + ".ValidateAndSubmit(true);\">");
		}
	}
}

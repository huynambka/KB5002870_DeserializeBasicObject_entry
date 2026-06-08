using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileChtmlFormAdapter : ChtmlFormAdapter, ISPMobileHead
{
	private StringBuilder m_extraHeadElements;

	public void AddHeadElementMarkup(string headElement)
	{
		if (!string.IsNullOrEmpty(headElement))
		{
			if (m_extraHeadElements == null)
			{
				m_extraHeadElements = new StringBuilder();
			}
			m_extraHeadElements.Append(headElement);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RenderExtraHeadElements(HtmlMobileTextWriter writer)
	{
		base.RenderExtraHeadElements(writer);
		if (writer != null && m_extraHeadElements != null)
		{
			writer.WriteLine(m_extraHeadElements.ToString());
		}
		return true;
	}
}

using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls.Adapters.XhtmlAdapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileXhtmlTextViewAdapter : XhtmlTextViewAdapter
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Render(XhtmlMobileTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (base.Control is SPMobileTextView { Direction: var sPMobileTextDirection } && sPMobileTextDirection != SPMobileTextDirection.None)
		{
			writer.WriteBeginTag("span");
			if (sPMobileTextDirection == SPMobileTextDirection.Page)
			{
				sPMobileTextDirection = SPMobileUtility.GetPageDirection();
			}
			writer.WriteAttribute("dir", sPMobileTextDirection.ToString().ToLowerInvariant());
			writer.Write(">");
			base.Render(writer);
			writer.Write("</span>");
		}
		else
		{
			base.Render(writer);
		}
	}
}

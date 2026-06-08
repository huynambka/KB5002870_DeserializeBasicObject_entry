using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls.Adapters.XhtmlAdapters;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileXhtmlPageAdapter : XhtmlPageAdapter
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Render(XhtmlMobileTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			SPXhtmlMobileTextWriter writer2 = new SPXhtmlMobileTextWriter(writer.InnerWriter, Page.Device);
			base.Render((XhtmlMobileTextWriter)writer2);
		}
		else
		{
			base.Render(writer);
		}
	}
}

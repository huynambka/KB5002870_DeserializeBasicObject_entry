using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileHtmlPageAdapter : HtmlPageAdapter
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderForm(HtmlMobileTextWriter writer, Form form)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			SPHtmlMobileTextWriter writer2 = new SPHtmlMobileTextWriter(writer.InnerWriter, Page.Device);
			base.RenderForm(writer2, form);
		}
		else
		{
			base.RenderForm(writer, form);
		}
	}
}

using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls.Adapters.XhtmlAdapters;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002655 RID: 9813
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileXhtmlPageAdapter : XhtmlPageAdapter
	{
		// Token: 0x06017CC3 RID: 97475 RVA: 0x009063EC File Offset: 0x009045EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Render(XhtmlMobileTextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				SPXhtmlMobileTextWriter spxhtmlMobileTextWriter = new SPXhtmlMobileTextWriter(writer.InnerWriter, this.Page.Device);
				base.Render(spxhtmlMobileTextWriter);
				return;
			}
			base.Render(writer);
		}
	}
}

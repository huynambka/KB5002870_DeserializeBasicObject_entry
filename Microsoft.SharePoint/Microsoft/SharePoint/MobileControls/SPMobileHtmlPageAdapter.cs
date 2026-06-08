using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002653 RID: 9811
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileHtmlPageAdapter : HtmlPageAdapter
	{
		// Token: 0x06017CBF RID: 97471 RVA: 0x00906360 File Offset: 0x00904560
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderForm(HtmlMobileTextWriter writer, Form form)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				SPHtmlMobileTextWriter sphtmlMobileTextWriter = new SPHtmlMobileTextWriter(writer.InnerWriter, this.Page.Device);
				base.RenderForm(sphtmlMobileTextWriter, form);
				return;
			}
			base.RenderForm(writer, form);
		}
	}
}

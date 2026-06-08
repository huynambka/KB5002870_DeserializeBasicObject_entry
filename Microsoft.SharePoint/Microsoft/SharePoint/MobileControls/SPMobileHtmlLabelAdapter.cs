using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002634 RID: 9780
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileHtmlLabelAdapter : HtmlLabelAdapter
	{
		// Token: 0x06017C53 RID: 97363 RVA: 0x00904A50 File Offset: 0x00902C50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Render(HtmlMobileTextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			SPMobileLabel spmobileLabel = base.Control as SPMobileLabel;
			if (spmobileLabel != null)
			{
				SPMobileTextDirection spmobileTextDirection = spmobileLabel.Direction;
				if (spmobileTextDirection != SPMobileTextDirection.None)
				{
					writer.WriteBeginTag("span");
					if (spmobileTextDirection == SPMobileTextDirection.Page)
					{
						spmobileTextDirection = SPMobileUtility.GetPageDirection();
					}
					writer.WriteAttribute("dir", spmobileTextDirection.ToString().ToLowerInvariant());
					writer.Write(">");
					base.Render(writer);
					writer.Write("</span>");
					return;
				}
			}
			base.Render(writer);
		}
	}
}

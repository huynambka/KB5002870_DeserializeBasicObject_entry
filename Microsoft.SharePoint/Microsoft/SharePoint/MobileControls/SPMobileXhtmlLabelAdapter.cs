using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls.Adapters.XhtmlAdapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002635 RID: 9781
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileXhtmlLabelAdapter : XhtmlLabelAdapter
	{
		// Token: 0x06017C55 RID: 97365 RVA: 0x00904AE4 File Offset: 0x00902CE4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Render(XhtmlMobileTextWriter writer)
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

using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls.Adapters.XhtmlAdapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002644 RID: 9796
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileXhtmlPanelAdapter : XhtmlPanelAdapter
	{
		// Token: 0x06017C82 RID: 97410 RVA: 0x00905190 File Offset: 0x00903390
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Render(XhtmlMobileTextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			SPMobileControlContainer spmobileControlContainer = base.Control as SPMobileControlContainer;
			if (spmobileControlContainer != null)
			{
				SPMobileTextDirection spmobileTextDirection = spmobileControlContainer.Direction;
				if (spmobileTextDirection != SPMobileTextDirection.None)
				{
					writer.WriteBeginTag("div");
					if (spmobileTextDirection == SPMobileTextDirection.Page)
					{
						spmobileTextDirection = SPMobileUtility.GetPageDirection();
					}
					writer.WriteAttribute("dir", spmobileTextDirection.ToString().ToLowerInvariant());
					writer.Write(">");
					base.Render(writer);
					writer.Write("</div>");
					return;
				}
			}
			base.Render(writer);
		}
	}
}

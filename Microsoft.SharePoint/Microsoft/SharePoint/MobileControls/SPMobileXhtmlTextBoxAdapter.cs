using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls.Adapters.XhtmlAdapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025FC RID: 9724
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileXhtmlTextBoxAdapter : XhtmlTextBoxAdapter
	{
		// Token: 0x06017AEA RID: 97002 RVA: 0x008FF2A8 File Offset: 0x008FD4A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void ConditionalRenderCustomAttribute(XhtmlMobileTextWriter writer, string attributeName)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			SPMobileTextBox spmobileTextBox = base.Control as SPMobileTextBox;
			if (spmobileTextBox != null)
			{
				SPMobileTextDirection spmobileTextDirection = spmobileTextBox.Direction;
				if (spmobileTextDirection != SPMobileTextDirection.None)
				{
					if (spmobileTextDirection == SPMobileTextDirection.Page)
					{
						spmobileTextDirection = SPMobileUtility.GetPageDirection();
					}
					writer.WriteAttribute("dir", spmobileTextDirection.ToString().ToLowerInvariant());
				}
			}
			base.ConditionalRenderCustomAttribute(writer, attributeName);
		}
	}
}

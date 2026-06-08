using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls.Adapters;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025FB RID: 9723
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileHtmlTextBoxAdapter : HtmlTextBoxAdapter
	{
		// Token: 0x06017AE8 RID: 97000 RVA: 0x008FF240 File Offset: 0x008FD440
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void AddAttributes(HtmlMobileTextWriter writer)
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
			base.AddAttributes(writer);
		}
	}
}

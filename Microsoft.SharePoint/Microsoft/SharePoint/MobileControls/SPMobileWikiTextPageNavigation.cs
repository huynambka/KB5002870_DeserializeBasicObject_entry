using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026AE RID: 9902
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileWikiTextPageNavigation : SPMobileLinkNavigation
	{
		// Token: 0x06017E85 RID: 97925 RVA: 0x0090C16A File Offset: 0x0090A36A
		protected override string GenerateUrl()
		{
			return SPMobileUtility.GetMobileUrlForTextOnlyWiki(this.ListItem);
		}

		// Token: 0x17007392 RID: 29586
		// (get) Token: 0x06017E86 RID: 97926 RVA: 0x0090C178 File Offset: 0x0090A378
		protected override bool DisplayNavigation
		{
			get
			{
				WebPartMobilePage webPartMobilePage = base.MobilePage as WebPartMobilePage;
				if (webPartMobilePage == null)
				{
					return false;
				}
				try
				{
					this.ListItem = webPartMobilePage.TargetItem;
				}
				catch (FileNotFoundException)
				{
					return false;
				}
				if (this.ListItem != null && this.AllowView(this.ListItem))
				{
					SPList parentList = this.ListItem.ParentList;
					if (parentList.BaseTemplate == SPListTemplateType.WebPageLibrary)
					{
						return SPMobileUtility.ContainsWikiText(this.ListItem);
					}
				}
				return false;
			}
		}
	}
}

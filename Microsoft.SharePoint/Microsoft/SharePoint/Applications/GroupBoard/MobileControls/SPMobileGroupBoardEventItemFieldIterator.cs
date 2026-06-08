using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034F1 RID: 13553
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x0601F98C RID: 129420 RVA: 0x00AF76C4 File Offset: 0x00AF58C4
		protected override bool IsFormFieldExcluded(SPField field)
		{
			return field == null || field.InternalName == null || ((field.InternalName == "Overbook" && field.TypeAsString == "Overbook") || (field.InternalName == "FreeBusy" && field.TypeAsString == "FreeBusy")) || base.IsFormFieldExcluded(field);
		}
	}
}

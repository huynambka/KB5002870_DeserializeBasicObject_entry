using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002626 RID: 9766
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileDiscussionFieldIterator : SPMobileFolderFieldIterator
	{
		// Token: 0x06017C14 RID: 97300 RVA: 0x00903D6C File Offset: 0x00901F6C
		protected override bool IsFormFieldExcluded(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			bool flag = field.InternalName == "Title";
			bool flag2 = field.InternalName == "Body";
			return !flag && !flag2;
		}
	}
}

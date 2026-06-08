using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200257C RID: 9596
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileDiscussionFieldIterator : SPMobileFolderFieldIterator
	{
		// Token: 0x060177F7 RID: 96247 RVA: 0x008F3E38 File Offset: 0x008F2038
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

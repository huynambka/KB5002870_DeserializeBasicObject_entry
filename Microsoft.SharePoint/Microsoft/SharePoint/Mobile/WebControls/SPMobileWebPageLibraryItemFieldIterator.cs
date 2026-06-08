using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200257D RID: 9597
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileWebPageLibraryItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x060177F9 RID: 96249 RVA: 0x008F3E88 File Offset: 0x008F2088
		protected override bool IsFormFieldExcluded(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			bool flag = field.InternalName.Equals("WikiField") && field.Type == SPFieldType.Note;
			bool flag2 = field.InternalName.Equals("FileLeafRef") && field.Type == SPFieldType.File;
			return flag || flag2 || base.IsFormFieldExcluded(field);
		}
	}
}

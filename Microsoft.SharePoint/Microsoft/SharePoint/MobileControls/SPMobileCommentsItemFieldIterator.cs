using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200265B RID: 9819
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileCommentsItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x06017CD3 RID: 97491 RVA: 0x00906880 File Offset: 0x00904A80
		protected override bool IsFormFieldExcluded(SPField field)
		{
			if (field == null || field.InternalName == null)
			{
				return true;
			}
			bool flag = base.IsFormFieldExcluded(field);
			bool flag2 = field.Type == SPFieldType.Lookup && field.InternalName.Equals("PostTitle");
			return flag || flag2;
		}
	}
}

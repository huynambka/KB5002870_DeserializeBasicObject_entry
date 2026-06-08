using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002627 RID: 9767
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileWebPageLibraryItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x06017C16 RID: 97302 RVA: 0x00903DBC File Offset: 0x00901FBC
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

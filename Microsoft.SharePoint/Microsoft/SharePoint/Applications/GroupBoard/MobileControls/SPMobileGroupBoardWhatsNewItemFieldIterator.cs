using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x0200350C RID: 13580
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardWhatsNewItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x0601FA0F RID: 129551 RVA: 0x00AF8F00 File Offset: 0x00AF7100
		protected override bool IsFormFieldExcluded(SPField field)
		{
			if (field == null || field.InternalName == null)
			{
				return true;
			}
			string text = "Content";
			bool flag = base.IsFormFieldExcluded(field);
			bool flag2 = field.Type == SPFieldType.URL && field.InternalName.Equals(text);
			return flag || flag2;
		}
	}
}

using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002624 RID: 9764
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileFolderFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x1700728E RID: 29326
		// (get) Token: 0x06017C0E RID: 97294 RVA: 0x00903CF8 File Offset: 0x00901EF8
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileFolderFieldIterator";
			}
		}

		// Token: 0x06017C0F RID: 97295 RVA: 0x00903CFF File Offset: 0x00901EFF
		protected override bool IsFormFieldExcluded(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			return !field.InternalName.Equals("FileLeafRef");
		}
	}
}

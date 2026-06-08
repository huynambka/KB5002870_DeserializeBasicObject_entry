using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002625 RID: 9765
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSimpleViewFolderFieldIterator : SPMobileSimpleViewItemFieldIterator
	{
		// Token: 0x1700728F RID: 29327
		// (get) Token: 0x06017C11 RID: 97297 RVA: 0x00903D2A File Offset: 0x00901F2A
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileSimpleViewFolderFieldIterator";
			}
		}

		// Token: 0x06017C12 RID: 97298 RVA: 0x00903D34 File Offset: 0x00901F34
		protected override void CreateChildControlsForListView()
		{
			SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName("FileLeafRef", false);
			if (fieldByInternalName != null)
			{
				base.InstantiateFormField(fieldByInternalName);
			}
		}
	}
}

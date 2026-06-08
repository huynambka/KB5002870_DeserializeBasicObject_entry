using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002620 RID: 9760
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileThumbnailViewItemFieldIterator : SPMobileItemFieldIterator
	{
		// Token: 0x17007287 RID: 29319
		// (get) Token: 0x06017BFC RID: 97276 RVA: 0x0090369C File Offset: 0x0090189C
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileThumbnailViewItemFieldIterator";
			}
		}

		// Token: 0x06017BFD RID: 97277 RVA: 0x009036A4 File Offset: 0x009018A4
		protected override void CreateChildControlsForListView()
		{
			SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName("EncodedAbsThumbnailUrl", false);
			base.InstantiateFormField(fieldByInternalName);
		}
	}
}

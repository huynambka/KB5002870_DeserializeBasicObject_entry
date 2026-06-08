using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002666 RID: 9830
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCommentsDeletePageNavigation : SPMobileDeletePageNavigation
	{
		// Token: 0x06017D15 RID: 97557 RVA: 0x00907334 File Offset: 0x00905534
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = base.GenerateUrl();
			if (!string.IsNullOrEmpty(text))
			{
				return MoblogUtility.AppendPostId(text);
			}
			return string.Empty;
		}

		// Token: 0x170072EC RID: 29420
		// (get) Token: 0x06017D16 RID: 97558 RVA: 0x0090735C File Offset: 0x0090555C
		protected override bool DisplayNavigation
		{
			get
			{
				int num = -1;
				string text = this.ListItem["Author"] as string;
				SPField fieldByInternalName = this.ListItem.Fields.GetFieldByInternalName("Author", false);
				SPFieldLookupValue spfieldLookupValue = fieldByInternalName.GetFieldValue(text) as SPFieldLookupValue;
				if (spfieldLookupValue != null)
				{
					num = spfieldLookupValue.LookupId;
				}
				return this.List.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems) && (this.List.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists) || (this.List.WriteSecurity == 2 && num == this.Web.CurrentUser.ID) || this.List.WriteSecurity != 2);
			}
		}
	}
}

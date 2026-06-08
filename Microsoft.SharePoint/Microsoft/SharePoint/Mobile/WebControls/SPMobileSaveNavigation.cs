using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025BF RID: 9663
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileSaveNavigation : SPMobileCancelNavigation
	{
		// Token: 0x06017941 RID: 96577 RVA: 0x008F949B File Offset: 0x008F769B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnClick(object sender, EventArgs e)
		{
			this.Page.Validate();
			if (!this.Page.IsValid)
			{
				return;
			}
			if (this.TrySaveItem())
			{
				SPMobileUtility.Redirect(this.RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
			}
		}

		// Token: 0x06017942 RID: 96578 RVA: 0x008F94D4 File Offset: 0x008F76D4
		public virtual bool TrySaveItem()
		{
			uint num = 0U;
			for (int i = 0; i < this.FieldControlCollection.Count; i++)
			{
				try
				{
					SPMobileBaseFieldControl spmobileBaseFieldControl = this.FieldControlCollection[i] as SPMobileBaseFieldControl;
					num += 1U;
					if (spmobileBaseFieldControl != null)
					{
						spmobileBaseFieldControl.TrySaveFieldValue();
					}
				}
				catch (FormatException)
				{
				}
			}
			if (this.ListItem.Fields.ContainsField("ParentID"))
			{
				int num2 = 0;
				if (int.TryParse(SPMobileUtility.GetParentIdQueryString(), out num2))
				{
					this.ListItem["ParentID"] = num2;
				}
			}
			return SaveButton.SaveItem(this.SharePointContext, false, string.Empty);
		}
	}
}

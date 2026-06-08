using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002533 RID: 9523
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePhoneCallSpecificField : SPMobileBaseTextField
	{
		// Token: 0x06017646 RID: 95814 RVA: 0x008ED19C File Offset: 0x008EB39C
		protected override Control CreateControlForView()
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string text = Convert.ToString(this.ItemFieldValue, invariantCulture);
			if (!string.IsNullOrEmpty(text))
			{
				return new SPMobileLabel
				{
					Text = SPMobileUtility.GetEllipsisString(text, this.TextLengthLimit)
				};
			}
			return base.CreateControlForView();
		}
	}
}

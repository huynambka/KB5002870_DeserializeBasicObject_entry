using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSaveNavigation : SPMobileCancelNavigation
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnClick(object sender, EventArgs e)
	{
		Page.Validate();
		if (Page.IsValid && TrySaveItem())
		{
			SPMobileUtility.Redirect(RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
		}
	}

	public virtual bool TrySaveItem()
	{
		uint num = 0u;
		for (int i = 0; i < FieldControlCollection.Count; i++)
		{
			try
			{
				SPMobileBaseFieldControl sPMobileBaseFieldControl = FieldControlCollection[i] as SPMobileBaseFieldControl;
				num++;
				sPMobileBaseFieldControl?.TrySaveFieldValue();
			}
			catch (FormatException)
			{
			}
		}
		if (ListItem.Fields.ContainsField("ParentID"))
		{
			int result = 0;
			if (int.TryParse(SPMobileUtility.GetParentIdQueryString(), out result))
			{
				ListItem["ParentID"] = result;
			}
		}
		return SaveButton.SaveItem(SharePointContext, uploadMode: false, string.Empty);
	}
}

using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Holds.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ReleaseHoldUI : LayoutsPageBase
{
	protected TextBox tbxComments;

	protected override void OnLoad(EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		int num = Convert.ToInt32(((Page)this).Request.QueryString["ID"], NumberFormatInfo.InvariantInfo);
		SPList holdsList = Hold.GetHoldsList(contextWeb);
		SPListItem itemById = holdsList.GetItemById(num);
		((SPSecurableObject)itemById).CheckPermissions((SPBasePermissions)2048);
	}

	public void OKBtn_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPList holdsList = Hold.GetHoldsList(contextWeb);
		Hold.ReleaseHold(Convert.ToInt32(((Page)this).Request.QueryString["ID"], NumberFormatInfo.InvariantInfo), contextWeb, tbxComments.Text);
		SPUtility.Redirect(holdsList.DefaultViewUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
	}
}

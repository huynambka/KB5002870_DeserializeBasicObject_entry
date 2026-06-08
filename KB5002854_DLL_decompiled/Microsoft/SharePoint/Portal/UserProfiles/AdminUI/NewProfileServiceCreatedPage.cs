using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class NewProfileServiceCreatedPage : Page
{
	protected StringValue PageTitle1;

	protected StringValue PageHeader1;

	protected StringValue PageDesc;

	private PageEditMode PageMode
	{
		get
		{
			if (string.IsNullOrEmpty(Page.Request["EditPage"]))
			{
				return PageEditMode.Create;
			}
			return PageEditMode.Edit;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit(e);
		((DialogMaster)Page.Master).OkButton.Visible = false;
		if (PageMode == PageEditMode.Edit)
		{
			PageTitle1.LocId = (LocStringId)1879;
			PageHeader1.LocId = (LocStringId)1887;
			PageDesc.LocId = (LocStringId)1886;
		}
	}
}

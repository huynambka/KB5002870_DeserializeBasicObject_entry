using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CreateProfileDialog : LayoutsPageBase
{
	protected MultiView multiView;

	protected System.Web.UI.WebControls.View viewResults;

	protected Button okButton;

	protected Button cancelButton;

	private string serviceAppId;

	private IList<string> entityNameList;

	private IList<string> entityNameSpaceList;

	protected string ServiceAppId
	{
		get
		{
			if (string.IsNullOrEmpty(serviceAppId))
			{
				serviceAppId = ((Control)(object)this).Page.Request["AppId"];
				if (!string.IsNullOrEmpty(serviceAppId))
				{
					serviceAppId = serviceAppId.Trim();
				}
			}
			return serviceAppId;
		}
	}

	public CreateProfileDialog()
	{
		entityNameList = new List<string>();
		entityNameSpaceList = new List<string>();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		okButton.Click += OkButton_Click;
		okButton.Focus();
		CreateProfileDialogHelper.InitializePage((Page)(object)this, entityNameList, entityNameSpaceList, multiView, viewResults, okButton, cancelButton, ServiceAppId);
	}

	private void OkButton_Click(object sender, EventArgs e)
	{
		CreateProfileDialogHelper.HandlePageSubmit((Page)(object)this, entityNameList, entityNameSpaceList, ServiceAppId);
	}
}

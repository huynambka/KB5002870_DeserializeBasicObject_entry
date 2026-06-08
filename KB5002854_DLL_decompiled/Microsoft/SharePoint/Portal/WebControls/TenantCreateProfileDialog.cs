using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TenantCreateProfileDialog : LayoutsPageBase
{
	private const string ProfileDialogRelativeUrl = "_layouts/bdc/TA_CreateProfileDialog.aspx";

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

	public TenantCreateProfileDialog()
	{
		entityNameList = new List<string>();
		entityNameSpaceList = new List<string>();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		okButton.Click += OkButton_Click;
		okButton.Focus();
		ProfileProvisioner profileProvisioner = new ProfileProvisioner(SPServiceContext.Current);
		Uri hostSiteUri = profileProvisioner.GetHostSiteUri();
		bool flag = false;
		if (hostSiteUri == null)
		{
			throw new ProfileProvisionHostSiteException(StringResourceManager.GetString((LocStringId)24));
		}
		string text = hostSiteUri.ToString();
		profileProvisioner.ValidateHost(text);
		SPSite val = new SPSite(text);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				if (val2.ID != SPContext.Current.Web.ID)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(SPUrlUtility.CombineUrl(text, "_layouts/bdc/TA_CreateProfileDialog.aspx"));
					stringBuilder.Append(SPAlternateUrl.ContextUri.Query);
					SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)1, ((Control)(object)this).Context);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!flag)
		{
			CreateProfileDialogHelper.InitializePage((Page)(object)this, entityNameList, entityNameSpaceList, multiView, viewResults, okButton, cancelButton, ServiceAppId);
		}
	}

	private void OkButton_Click(object sender, EventArgs e)
	{
		CreateProfileDialogHelper.HandlePageSubmit((Page)(object)this, entityNameList, entityNameSpaceList, ServiceAppId);
	}
}

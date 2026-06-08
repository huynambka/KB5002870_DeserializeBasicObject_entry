using System;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.SharePoint.ClientExtensions.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class ManageSSSvcApplicationCredentials : SSSAdminBasePage
{
	protected PageLevelError pageLevelError;

	protected CredentialPageSection CredentialPageSection;

	protected Button OkButton;

	protected string ApplicationTypeForTitle => CredentialPageSection.ApplicationTypeForTitle;

	public override string PageToRedirectOnCancel => "ManageSSSvcApplication.aspx?AppId=" + base.ServiceAppId;

	protected override bool AccessibleByDelegatedAdminGroup => true;

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			base.DefaultControlName = OkButton.UniqueID;
			base.OnLoad(e);
			if (base.TargetAppId.Length == 0)
			{
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_NoTargetAppId");
				return;
			}
			CredentialPageSection.CurrentProxy = base.CurrentProxy;
			if (!((Control)(object)this).Page.IsPostBack)
			{
				CredentialPageSection.TargetAppId = base.TargetAppId;
				InitializePage();
			}
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", base.ServiceAppId, ex.ToString());
			pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			OkButton.Enabled = false;
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		try
		{
			if (((Control)(object)this).Page.IsValid && SPUtility.ValidateFormDigest())
			{
				if (CredentialPageSection.SetCredentails(out var errorText))
				{
					if (SPContext.Current.IsPopUI)
					{
						SSSAdminHelper.RegisterScriptToCloseDialog(((Control)(object)this).Page);
					}
					else
					{
						SPUtility.Redirect("ManageSSSvcApplication.aspx?AppId=" + base.ServiceAppId, (SPRedirectFlags)1, HttpContext.Current);
					}
				}
				else
				{
					pageLevelError.ErrorText = errorText;
					OkButton.Enabled = false;
				}
			}
			else
			{
				InitializePage();
			}
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", base.ServiceAppId, ex.ToString());
			pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			OkButton.Enabled = false;
		}
	}

	private void InitializePage()
	{
		if (!CredentialPageSection.InitializePage(out var errorText))
		{
			pageLevelError.ErrorText = errorText;
			OkButton.Enabled = false;
		}
	}
}

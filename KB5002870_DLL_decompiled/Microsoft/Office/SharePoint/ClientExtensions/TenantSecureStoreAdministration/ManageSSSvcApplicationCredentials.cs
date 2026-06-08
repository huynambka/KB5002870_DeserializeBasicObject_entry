using System;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;
using Microsoft.Office.SharePoint.ClientExtensions.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.TenantSecureStoreAdministration;

public class ManageSSSvcApplicationCredentials : SSSAdminBasePage
{
	protected PageLevelError pageLevelError;

	protected Label pageLevelErrorLabel;

	protected CredentialPageSection CredentialPageSection;

	protected Button OkButton;

	protected string ApplicationTypeForTitle => CredentialPageSection.ApplicationTypeForTitle;

	public override string PageToRedirectOnCancel => "ManageSSSvcApplication.aspx?AppId=";

	protected string TargetAppId
	{
		get
		{
			string para = ((Control)(object)this).Page.Request["TargetAppId"];
			if (SSSAdminHelper.ValidateStringParameter(ref para))
			{
				return para;
			}
			return string.Empty;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (SPUtility.ContextCompatibilityLevel == 14)
		{
			((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OkButton_Click;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		bool flag = SPUtility.ContextCompatibilityLevel == 14;
		try
		{
			if (!flag)
			{
				base.DefaultControlName = OkButton.UniqueID;
			}
			base.OnLoad(e);
			if (TargetAppId.Length == 0)
			{
				if (flag)
				{
					pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_NoTargetAppId");
				}
				else
				{
					pageLevelErrorLabel.Text = Resources.ResourceManager.GetString("SSSAdmin_NoTargetAppId");
				}
				return;
			}
			CredentialPageSection.CurrentProxy = base.CurrentProxy;
			if (((Control)(object)this).Page.IsPostBack)
			{
				return;
			}
			CredentialPageSection.TargetAppId = TargetAppId;
			if (flag)
			{
				((Control)(object)this).Page.Form.DefaultButton = ((DialogMaster)((Control)(object)this).Page.Master).OkButton.UniqueID;
			}
			if (!CredentialPageSection.InitializePage(out var errorMessage))
			{
				if (flag)
				{
					((DialogMaster)((Control)(object)this).Page.Master).OkButton.Enabled = false;
					pageLevelError.ErrorText = errorMessage;
				}
				else
				{
					pageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(errorMessage);
					OkButton.Enabled = false;
				}
			}
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured in Secure Store. Error message: {0}.", ex.ToString());
			if (flag)
			{
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
				((DialogMaster)((Control)(object)this).Page.Master).OkButton.Enabled = false;
			}
			else
			{
				pageLevelErrorLabel.Text = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
				OkButton.Enabled = false;
			}
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (((Control)(object)this).Page.IsValid && SPUtility.ValidateFormDigest())
			{
				if (CredentialPageSection.SetCredentails(out var errorMessage))
				{
					if (SPContext.Current.IsPopUI)
					{
						SSSAdminHelper.RegisterScriptToCloseDialog(((Control)(object)this).Page);
					}
					else
					{
						SPUtility.Redirect("ManageSSSvcApplication.aspx?AppId=", (SPRedirectFlags)1, HttpContext.Current);
					}
				}
				else if (SPUtility.ContextCompatibilityLevel == 14)
				{
					((DialogMaster)((Control)(object)this).Page.Master).OkButton.Enabled = false;
					pageLevelError.ErrorText = errorMessage;
				}
				else
				{
					pageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(errorMessage);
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
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while setting credentials in Secure Store. Error message: {0}.", ex.ToString());
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			else
			{
				pageLevelErrorLabel.Text = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			OkButton.Enabled = false;
		}
	}

	private void InitializePage()
	{
		if (!CredentialPageSection.InitializePage(out var errorMessage))
		{
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = errorMessage;
			}
			else
			{
				pageLevelErrorLabel.Text = SPHttpUtility.HtmlEncode(errorMessage);
			}
			OkButton.Enabled = false;
		}
	}
}

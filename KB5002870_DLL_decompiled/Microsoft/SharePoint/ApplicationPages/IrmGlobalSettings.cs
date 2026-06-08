using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class IrmGlobalSettings : OperationsPage
{
	protected InputFormRadioButton RbNone;

	protected InputFormRadioButton RbDefault;

	protected InputFormRadioButton RbSpecify;

	protected TextBox TxtCertServ;

	protected PlaceHolder PlaceHolderNoClient;

	protected PlaceHolder PlaceHolderUnknownFailure;

	protected PlaceHolder PlaceHolderServerNotFound;

	protected PlaceHolder PlaceHolderNoPermissionOnServer;

	protected PlaceHolder PlaceHolderNoPermissionOnServerAs;

	protected PlaceHolder PlaceHolderNoTrustRelationship;

	protected PlaceHolder PlaceHolderInvalidDomain;

	protected PlaceHolder PlaceHolderNoCertServ;

	protected PlaceHolder PlaceHolderWrongClient;

	protected Label LabelMachineName;

	public override void Validate()
	{
		PlaceHolderNoClient.Visible = false;
		base.Validate();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Page.IsPostBack)
		{
			return;
		}
		PlaceHolderNoClient.Visible = false;
		PlaceHolderUnknownFailure.Visible = false;
		PlaceHolderServerNotFound.Visible = false;
		PlaceHolderNoPermissionOnServer.Visible = false;
		PlaceHolderNoPermissionOnServerAs.Visible = false;
		PlaceHolderNoTrustRelationship.Visible = false;
		PlaceHolderInvalidDomain.Visible = false;
		PlaceHolderNoCertServ.Visible = false;
		PlaceHolderWrongClient.Visible = false;
		try
		{
			SPIrmSettings irmSettings = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>().IrmSettings;
			bool irmRMSEnabled = irmSettings.IrmRMSEnabled;
			bool irmRMSUseAD = irmSettings.IrmRMSUseAD;
			string text = (irmRMSUseAD ? "" : irmSettings.IrmRMSCertServer);
			_ = irmSettings.IrmSubscriptionScopeSettingsEnabled;
			((CheckBox)(object)RbNone).Checked = !irmRMSEnabled;
			((CheckBox)(object)RbDefault).Checked = irmRMSEnabled && irmRMSUseAD;
			((CheckBox)(object)RbSpecify).Checked = irmRMSEnabled && !irmRMSUseAD;
			TxtCertServ.Text = SPHttpUtility.NoEncode(text);
			if (!((CheckBox)(object)RbSpecify).Checked)
			{
				TxtCertServ.Enabled = false;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if (!contextWeb.Request.IrmClientPresent())
			{
				PlaceHolderNoClient.Visible = true;
			}
			else
			{
				if (!irmRMSEnabled)
				{
					return;
				}
				string text2 = "";
				switch (contextWeb.Request.IrmClientReady(irmRMSUseAD, text, ref text2))
				{
				case 1:
					PlaceHolderUnknownFailure.Visible = true;
					break;
				case 2:
					PlaceHolderServerNotFound.Visible = true;
					break;
				case 3:
					PlaceHolderNoPermissionOnServer.Visible = true;
					if (text2 != "")
					{
						LabelMachineName.Text = text2;
						PlaceHolderNoPermissionOnServerAs.Visible = true;
					}
					break;
				case 4:
					PlaceHolderNoTrustRelationship.Visible = true;
					break;
				case 5:
					PlaceHolderInvalidDomain.Visible = true;
					break;
				case 6:
					PlaceHolderWrongClient.Visible = true;
					break;
				default:
					PlaceHolderUnknownFailure.Visible = true;
					break;
				case 0:
					break;
				}
			}
		}
		catch (Exception)
		{
			((CheckBox)(object)RbNone).Checked = true;
			((CheckBox)(object)RbDefault).Checked = false;
			((CheckBox)(object)RbSpecify).Checked = false;
			TxtCertServ.Text = "";
		}
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		if (!base.IsValid)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool irmSubscriptionScopeSettingsEnabled = false;
		string text = "";
		if (((CheckBox)(object)RbNone).Checked)
		{
			flag = false;
			flag2 = false;
			text = "";
			irmSubscriptionScopeSettingsEnabled = false;
		}
		else if (((CheckBox)(object)RbDefault).Checked)
		{
			flag = true;
			flag2 = true;
			text = "";
		}
		else
		{
			flag = true;
			flag2 = false;
			text = TxtCertServ.Text;
			if (text.Equals(""))
			{
				PlaceHolderNoCertServ.Visible = true;
				return;
			}
		}
		if (flag)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if (!contextWeb.Request.IrmClientPresent())
			{
				PlaceHolderNoClient.Visible = true;
				return;
			}
			PlaceHolderNoClient.Visible = false;
			PlaceHolderUnknownFailure.Visible = false;
			PlaceHolderServerNotFound.Visible = false;
			PlaceHolderNoPermissionOnServer.Visible = false;
			PlaceHolderNoPermissionOnServerAs.Visible = false;
			PlaceHolderNoTrustRelationship.Visible = false;
			PlaceHolderInvalidDomain.Visible = false;
			PlaceHolderNoCertServ.Visible = false;
			PlaceHolderWrongClient.Visible = false;
			string text2 = "";
			switch (contextWeb.Request.IrmClientReady(flag2, text, ref text2))
			{
			case 1:
				PlaceHolderUnknownFailure.Visible = true;
				return;
			case 2:
				PlaceHolderServerNotFound.Visible = true;
				return;
			case 3:
				PlaceHolderNoPermissionOnServer.Visible = true;
				if (text2 != "")
				{
					LabelMachineName.Text = text2;
					PlaceHolderNoPermissionOnServerAs.Visible = true;
				}
				return;
			case 4:
				PlaceHolderNoTrustRelationship.Visible = true;
				return;
			case 5:
				PlaceHolderInvalidDomain.Visible = true;
				return;
			case 6:
				PlaceHolderWrongClient.Visible = true;
				return;
			default:
				PlaceHolderUnknownFailure.Visible = true;
				return;
			case 0:
				break;
			}
		}
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
		SPIrmSettings irmSettings = value.IrmSettings;
		irmSettings.IrmRMSEnabled = flag;
		irmSettings.IrmRMSUseAD = flag2;
		irmSettings.IrmRMSCertServer = text;
		irmSettings.IrmSubscriptionScopeSettingsEnabled = irmSubscriptionScopeSettingsEnabled;
		irmSettings.IrmChanges += 1;
		((SPPersistedObject)value).Update();
		RedirectToOperationsPage();
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(PageToRedirectOnCancel, (SPRedirectFlags)1, Context);
	}
}

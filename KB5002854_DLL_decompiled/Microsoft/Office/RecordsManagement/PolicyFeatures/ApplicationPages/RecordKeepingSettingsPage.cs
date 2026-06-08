using System;
using System.Collections.Specialized;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class RecordKeepingSettingsPage : LayoutsPageBase
{
	protected RadioButton recordFyiRadioButton;

	protected RadioButton recordBlockDeleteRadioButton;

	protected RadioButton recordBlockEditAndDeleteRadioButton;

	protected RadioButton manualYesRadioButton;

	protected RadioButton manualNoRadioButton;

	protected RadioButton declareByContribRadioButton;

	protected RadioButton declareByAdminRadioButton;

	protected RadioButton declareByPolicyRadioButton;

	protected RadioButton undeclareByContribRadioButton;

	protected RadioButton undeclareByAdminRadioButton;

	protected RadioButton undeclareByPolicyRadioButton;

	protected override void OnInit(EventArgs e)
	{
		if (!SPContext.Current.Site.RootWeb.CurrentUser.IsSiteAdmin)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		SPPropertyBag properties = rootWeb.Properties;
		RecordDeclarationPermissions declareByPermissionsForSiteOnPropertyBag = Records.GetDeclareByPermissionsForSiteOnPropertyBag(properties);
		RecordDeclarationPermissions undeclareByPermissionsForSiteOnPropertyBag = Records.GetUndeclareByPermissionsForSiteOnPropertyBag(properties);
		RecordRestrictions recordDefinitionForSiteOnPropertyBag = Records.GetRecordDefinitionForSiteOnPropertyBag(properties);
		bool allowManualDeclarationForSiteOnPropertyBag = Records.GetAllowManualDeclarationForSiteOnPropertyBag(properties);
		switch (recordDefinitionForSiteOnPropertyBag)
		{
		case RecordRestrictions.None:
			recordFyiRadioButton.Checked = true;
			recordBlockDeleteRadioButton.Checked = false;
			recordBlockEditAndDeleteRadioButton.Checked = false;
			break;
		case RecordRestrictions.BlockDelete:
			recordFyiRadioButton.Checked = false;
			recordBlockDeleteRadioButton.Checked = true;
			recordBlockEditAndDeleteRadioButton.Checked = false;
			break;
		default:
			recordFyiRadioButton.Checked = false;
			recordBlockDeleteRadioButton.Checked = false;
			recordBlockEditAndDeleteRadioButton.Checked = true;
			break;
		}
		switch (declareByPermissionsForSiteOnPropertyBag)
		{
		case RecordDeclarationPermissions.OnlyAdmins:
			declareByContribRadioButton.Checked = false;
			declareByAdminRadioButton.Checked = true;
			declareByPolicyRadioButton.Checked = false;
			break;
		case RecordDeclarationPermissions.OnlyPolicy:
			declareByContribRadioButton.Checked = false;
			declareByAdminRadioButton.Checked = false;
			declareByPolicyRadioButton.Checked = true;
			break;
		default:
			declareByContribRadioButton.Checked = true;
			declareByAdminRadioButton.Checked = false;
			declareByPolicyRadioButton.Checked = false;
			break;
		}
		switch (undeclareByPermissionsForSiteOnPropertyBag)
		{
		case RecordDeclarationPermissions.OnlyPolicy:
			undeclareByContribRadioButton.Checked = false;
			undeclareByAdminRadioButton.Checked = false;
			undeclareByPolicyRadioButton.Checked = true;
			break;
		case RecordDeclarationPermissions.AllListContributors:
			undeclareByContribRadioButton.Checked = true;
			undeclareByAdminRadioButton.Checked = false;
			undeclareByPolicyRadioButton.Checked = false;
			break;
		default:
			undeclareByContribRadioButton.Checked = false;
			undeclareByAdminRadioButton.Checked = true;
			undeclareByPolicyRadioButton.Checked = false;
			break;
		}
		if (allowManualDeclarationForSiteOnPropertyBag)
		{
			manualYesRadioButton.Checked = true;
			manualNoRadioButton.Checked = false;
		}
		else
		{
			manualYesRadioButton.Checked = false;
			manualNoRadioButton.Checked = true;
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected void ButtonOkUpdateSettings_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		if (((Page)this).IsValid)
		{
			SPWeb rootWeb = SPContext.Current.Site.RootWeb;
			SPPropertyBag properties = rootWeb.Properties;
			if (recordFyiRadioButton.Checked)
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordRestrictions"] = RecordRestrictions.None.ToString();
			}
			else if (recordBlockDeleteRadioButton.Checked)
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordRestrictions"] = RecordRestrictions.BlockDelete.ToString();
			}
			else
			{
				RecordRestrictions recordRestrictions = RecordRestrictions.BlockDelete | RecordRestrictions.BlockEdit;
				((StringDictionary)(object)properties)["ecm_SiteRecordRestrictions"] = recordRestrictions.ToString();
			}
			if (manualYesRadioButton.Checked)
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordDeclarationDefault"] = true.ToString();
			}
			else
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordDeclarationDefault"] = false.ToString();
			}
			if (declareByContribRadioButton.Checked)
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordDeclarationBy"] = RecordDeclarationPermissions.AllListContributors.ToString();
			}
			else if (declareByAdminRadioButton.Checked)
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordDeclarationBy"] = RecordDeclarationPermissions.OnlyAdmins.ToString();
			}
			else
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordDeclarationBy"] = RecordDeclarationPermissions.OnlyPolicy.ToString();
			}
			if (undeclareByContribRadioButton.Checked)
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordUndeclarationBy"] = RecordDeclarationPermissions.AllListContributors.ToString();
			}
			else if (undeclareByAdminRadioButton.Checked)
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordUndeclarationBy"] = RecordDeclarationPermissions.OnlyAdmins.ToString();
			}
			else
			{
				((StringDictionary)(object)properties)["ecm_SiteRecordUndeclarationBy"] = RecordDeclarationPermissions.OnlyPolicy.ToString();
			}
			properties.Update();
			SPUtility.Redirect("Settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}
}

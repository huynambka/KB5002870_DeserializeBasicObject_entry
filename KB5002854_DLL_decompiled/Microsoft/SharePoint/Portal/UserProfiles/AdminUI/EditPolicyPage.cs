using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditPolicyPage : ProfileAdminPage
{
	protected InputForm InputForm1;

	protected InputFormTextBox txtboxName;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected PageLevelError PageLevelError1;

	protected InputFormDropDownList drpPolicy;

	protected InputFormDropDownList drpDefaultPrivacy;

	protected InputFormCheckBox chkboxUserOverridePrivacy;

	private PrivacyPolicyItem m_PolicyItem;

	protected override void OnLoad(EventArgs e)
	{
		Guid empty = Guid.Empty;
		try
		{
			empty = SPRequestParameterUtility.GetValue<Guid?>(HttpContext.Current.Request, "Id").Value;
			UserProfileManager currentUserProfileManager = ProfileAdminPage.CurrentUserProfileManager;
			PrivacyPolicyManager privacyPolicy = currentUserProfileManager.GetPrivacyPolicy();
			m_PolicyItem = (PrivacyPolicyItem)privacyPolicy[empty];
			if (m_PolicyItem.Id == PrivacyPolicyIdConstants.MyColleaguesRecommendations)
			{
				drpDefaultPrivacy.Visible = false;
				chkboxUserOverridePrivacy.Visible = false;
			}
		}
		catch
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3891;
		}
		try
		{
			btnOK.Click += ButtonOK_Click;
			btnCancel.Click += ButtonCancel_Click;
			if (!((Control)(object)this).Page.IsPostBack)
			{
				FillForm();
			}
		}
		catch (Exception ex)
		{
			btnOK.Visible = false;
			PageLevelError1.ErrorTextLocId = (LocStringId)3561;
			ULS.SendTraceTag(929593465u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditPolicy.OnLoad(): {0}.", ex);
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
			}
			m_PolicyItem.DefaultPrivacy = (Privacy)int.Parse(drpDefaultPrivacy.SelectedValue, CultureInfo.InvariantCulture.NumberFormat);
			m_PolicyItem.PrivacyPolicy = (PrivacyPolicy)int.Parse(drpPolicy.SelectedValue, CultureInfo.InvariantCulture.NumberFormat);
			m_PolicyItem.UserOverridePrivacy = chkboxUserOverridePrivacy.Checked;
			m_PolicyItem.Commit();
			SPUtility.Redirect(GetRedirectUrl(), (SPRedirectFlags)64, HttpContext.Current);
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3572;
		}
		catch (Exception ex2)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3562;
			ULS.SendTraceTag(929593466u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditPolicy.ButtonOK_Click(): {0}.", ex2);
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(GetRedirectUrl(), (SPRedirectFlags)64, HttpContext.Current);
	}

	private string GetRedirectUrl()
	{
		string text = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "ManagePrivacyPolicy.aspx");
		if (m_PolicyItem != null)
		{
			text = text + "?Id=" + SPHttpUtility.UrlKeyValueEncode(m_PolicyItem.Id.ToString());
		}
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		return text + ((m_PolicyItem != null) ? "&" : "?") + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
	}

	private void FillForm()
	{
		_InitPrivacy();
		_InitPolicy();
		txtboxName.Text = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.GetString(m_PolicyItem.DisplayName, fHttpEncode: false);
		txtboxName.Enabled = false;
		drpPolicy.SelectedValue = ((int)m_PolicyItem.PrivacyPolicy).ToString(CultureInfo.InvariantCulture.NumberFormat);
		drpDefaultPrivacy.SelectedValue = UserProfileGlobal.GetPublicOrPrivateAsString(m_PolicyItem.DefaultPrivacy);
		if (m_PolicyItem.Id == PrivacyPolicyIdConstants.MyColleaguesOnMySite)
		{
			drpPolicy.Enabled = false;
		}
		chkboxUserOverridePrivacy.Checked = m_PolicyItem.UserOverridePrivacy;
	}

	private void _InitPrivacy()
	{
		drpDefaultPrivacy.Items.Add(new ListItem(UserProfileGlobal.GetPublicOrPrivateLocalizedString(Privacy.Private), 16.ToString(CultureInfo.InvariantCulture.NumberFormat)));
		drpDefaultPrivacy.Items.Add(new ListItem(UserProfileGlobal.GetPublicOrPrivateLocalizedString(Privacy.Public), 1.ToString(CultureInfo.InvariantCulture.NumberFormat)));
	}

	private void _InitPolicy()
	{
		if (string.IsNullOrEmpty(m_PolicyItem.DisplayName))
		{
			drpPolicy.Items.Add(new ListItem(Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPrivacyPolicyLocalizedStringForProperty(PrivacyPolicy.Mandatory), 1.ToString(CultureInfo.InvariantCulture.NumberFormat)));
			drpPolicy.Items.Add(new ListItem(Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPrivacyPolicyLocalizedStringForProperty(PrivacyPolicy.OptIn), 2.ToString(CultureInfo.InvariantCulture.NumberFormat)));
			drpPolicy.Items.Add(new ListItem(Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPrivacyPolicyLocalizedStringForProperty(PrivacyPolicy.OptOut), 4.ToString(CultureInfo.InvariantCulture.NumberFormat)));
			drpPolicy.Items.Add(new ListItem(Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPrivacyPolicyLocalizedStringForProperty(PrivacyPolicy.Disabled), 8.ToString(CultureInfo.InvariantCulture.NumberFormat)));
		}
		else
		{
			drpPolicy.Items.Add(new ListItem(Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPrivacyPolicyLocalizedStringNonProperty(PrivacyPolicy.Mandatory), 1.ToString(CultureInfo.InvariantCulture.NumberFormat)));
			drpPolicy.Items.Add(new ListItem(Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPrivacyPolicyLocalizedStringNonProperty(PrivacyPolicy.Disabled), 8.ToString(CultureInfo.InvariantCulture.NumberFormat)));
		}
	}
}

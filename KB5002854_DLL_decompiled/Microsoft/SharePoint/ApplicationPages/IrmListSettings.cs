using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class IrmListSettings : WebAdminPageBase
{
	private const int maxDocAccessExpireDays = 365;

	private const int minDocAccessExpireDays = 1;

	protected SPWeb spWeb;

	protected SPList spList;

	protected CheckBox ChkProtect;

	protected TextBox TxtTitle;

	protected TextBox TxtDescription;

	protected CheckBox ChkLicenseCacheExpire;

	protected TextBox TxtLicenseCacheExpire;

	protected CheckBox ChkReject;

	protected CheckBox ChkWac;

	protected CheckBox ChkPrint;

	protected CheckBox ChkVBA;

	protected CheckBox ChkWriteCopy;

	protected CheckBox ChkOffline;

	protected TextBox TxtOffline;

	protected CheckBox ChkGroupProtection;

	protected ClientPeoplePicker PickerGroupName;

	protected CheckBox ChkExpire;

	protected DateTimeControl DtcExpire;

	protected CustomValidator ValidateContentOfPolicyTitle;

	protected CheckBox ChkShowMoreOptions;

	protected PlaceHolder PlaceHolderAnon;

	protected PlaceHolder PlaceHolderNotEnabled;

	private bool isDocumentAccessExpireDaysInvalid;

	private bool isLicenseCacheInvalid;

	private bool isProtectionExpireInvalid;

	private bool isGroupNameInvalid;

	private int documentAccessExpireDays;

	private int licenseCacheExpireDays;

	private string groupName;

	public override string PageToRedirectOnCancel => "listedit.aspx?List=" + spList.InternalName;

	protected override void OnLoad(EventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		ListPageBase.ThrowIfNoListQueryString();
		Guid value;
		try
		{
			value = SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, "List", (SPRequestParameterSource)2).Value;
		}
		catch (Exception)
		{
			string text = "MissingRequiredQueryString";
			string text2 = SPResource.GetString(text, new object[1] { "List" });
			throw new SPException(text2);
		}
		spWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		spList = spWeb.Lists.GetList(value, true);
		((SPSecurableObject)spList).CheckPermissions((SPBasePermissions)33554432);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)spList;
		SPContext context = SPContext.GetContext(((Control)(object)this).Context);
		DtcExpire.LocaleId = (int)context.RegionalSettings.LocaleId;
		DtcExpire.TimeZoneID = context.RegionalSettings.TimeZone.ID;
		DtcExpire.HijriAdjustment = context.RegionalSettings.AdjustHijriDays;
		DtcExpire.FirstDayOfWeek = (int)context.RegionalSettings.FirstDayOfWeek;
		DtcExpire.FirstWeekOfYear = context.RegionalSettings.FirstWeekOfYear;
		DtcExpire.ShowWeekNumber = context.RegionalSettings.ShowWeeks;
		DtcExpire.Calendar = (SPCalendarType)context.RegionalSettings.CalendarType;
		DtcExpire.MinDate = DateTime.Today;
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		if (SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(((UnsecuredLayoutsPageBase)this).Site))
		{
			PlaceHolderNotEnabled.Visible = false;
		}
		else
		{
			PlaceHolderNotEnabled.Visible = true;
		}
		SPInformationRightsManagementSettings informationRightsManagementSettings = spList.InformationRightsManagementSettings;
		bool flag = spList.IrmEnabled;
		bool irmExpire = spList.IrmExpire;
		DateTime documentLibraryProtectionExpireDate = informationRightsManagementSettings.DocumentLibraryProtectionExpireDate;
		if (flag && irmExpire)
		{
			DateTime today = DateTime.Today;
			if (today > documentLibraryProtectionExpireDate)
			{
				flag = false;
			}
		}
		DtcExpire.DatePickerJavaScriptUrl = "/" + SPUtility.ContextLayoutsFolder + "/DatePicker.js";
		DtcExpire.SelectedDate = documentLibraryProtectionExpireDate;
		ChkProtect.Checked = flag;
		ChkExpire.Checked = irmExpire;
		ChkReject.Checked = spList.IrmReject;
		ChkPrint.Checked = informationRightsManagementSettings.AllowPrint;
		ChkVBA.Checked = informationRightsManagementSettings.AllowScript;
		TxtTitle.Text = informationRightsManagementSettings.PolicyTitle;
		TxtDescription.Text = informationRightsManagementSettings.PolicyDescription;
		if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
		{
			ChkWac.Checked = informationRightsManagementSettings.DisableDocumentBrowserView;
			ChkWriteCopy.Checked = informationRightsManagementSettings.AllowWriteCopy;
			ChkGroupProtection.Checked = informationRightsManagementSettings.EnableGroupProtection;
			PickerGroupName.InitialUserAccounts = informationRightsManagementSettings.GroupName;
			ChkLicenseCacheExpire.Checked = informationRightsManagementSettings.EnableLicenseCacheExpire;
			TxtLicenseCacheExpire.Text = informationRightsManagementSettings.LicenseCacheExpireDays.ToString();
		}
		ChkOffline.Checked = informationRightsManagementSettings.EnableDocumentAccessExpire;
		TxtOffline.Text = informationRightsManagementSettings.DocumentAccessExpireDays.ToString();
		if (((UnsecuredLayoutsPageBase)this).Web.Site.IISAllowsAnonymous && (int)((UnsecuredLayoutsPageBase)this).Web.AnonymousState != 0)
		{
			PlaceHolderAnon.Visible = true;
		}
		else
		{
			PlaceHolderAnon.Visible = false;
		}
	}

	protected void OnValidatePolicyTitle(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		if (ChkProtect.Checked)
		{
			e.IsValid = SPInformationRightsManagementSettingsCommon.IsTitleCharacterValid(TxtTitle.Text);
		}
	}

	protected void OnValidatePolicyTitleNotEmpty(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		if (ChkProtect.Checked)
		{
			e.IsValid = !string.IsNullOrEmpty(TxtTitle.Text.Trim());
		}
	}

	protected void OnValidatePolicyDescriptionNotEmpty(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		if (ChkProtect.Checked)
		{
			e.IsValid = !string.IsNullOrEmpty(TxtDescription.Text.Trim());
		}
	}

	protected void OnValidatePolicyDescription(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		if (ChkProtect.Checked)
		{
			e.IsValid = SPInformationRightsManagementSettingsCommon.IsDescriptionCharacterValid(TxtDescription.Text);
		}
	}

	protected void OnValidateDocumentAccessExpireDays(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		isDocumentAccessExpireDaysInvalid = false;
		bool flag = ChkProtect.Checked;
		bool flag2 = ChkOffline.Checked;
		if (flag && flag2)
		{
			e.IsValid = IsDocumentAccessExpireDaysValid();
			isDocumentAccessExpireDaysInvalid = !e.IsValid;
		}
	}

	protected void OnValidateLicenseCacheDays(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		isLicenseCacheInvalid = false;
		bool flag = ChkProtect.Checked;
		bool flag2 = ChkLicenseCacheExpire.Checked;
		if (flag && flag2)
		{
			e.IsValid = IsLicenseCacheExpireDaysValid();
			isLicenseCacheInvalid = !e.IsValid;
		}
	}

	protected void OnValidateGroupName(object sender, ServerValidateEventArgs e)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		e.IsValid = true;
		isGroupNameInvalid = false;
		bool flag = ChkProtect.Checked;
		bool flag2 = ChkGroupProtection.Checked;
		if (!flag || !flag2 || !PickerGroupName.IsValid)
		{
			isGroupNameInvalid = !PickerGroupName.IsValid;
			return;
		}
		if (PickerGroupName.ResolvedEntities.Count == 1)
		{
			PickerEntity val = (PickerEntity)PickerGroupName.ResolvedEntities[0];
			groupName = (string)val.EntityData[PeopleInfo.Email];
			if (string.IsNullOrEmpty(groupName) || !SPInformationRightsManagementSettingsCommon.IsGroupNameValid(groupName))
			{
				e.IsValid = false;
			}
		}
		else
		{
			e.IsValid = false;
		}
		isGroupNameInvalid = !e.IsValid;
	}

	protected void OnValidateProtectionExpire(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		isProtectionExpireInvalid = false;
		bool flag = ChkProtect.Checked;
		bool flag2 = ChkExpire.Checked;
		if (!flag || !flag2 || !DtcExpire.IsValid)
		{
			isProtectionExpireInvalid = !DtcExpire.IsValid;
			return;
		}
		e.IsValid = DtcExpire.HasSelectedDate;
		isProtectionExpireInvalid = !e.IsValid;
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		if (!((Page)(object)this).IsValid)
		{
			if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
			{
				ChkShowMoreOptions.Checked = ChkShowMoreOptions.Checked || isDocumentAccessExpireDaysInvalid || isLicenseCacheInvalid || isGroupNameInvalid || isProtectionExpireInvalid;
			}
		}
		else if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel >= 15)
		{
			SubBtnSubmit();
		}
		else
		{
			SubBtnSubmit_Compatibility();
		}
	}

	private void SubBtnSubmit_Compatibility()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		SPInformationRightsManagementSettings informationRightsManagementSettings = spList.InformationRightsManagementSettings;
		bool flag = ChkProtect.Checked;
		if (!flag)
		{
			ResetAllIrmSettings(informationRightsManagementSettings);
		}
		else
		{
			string text = TxtTitle.Text;
			string text2 = TxtDescription.Text;
			if (text.IndexOfAny(new char[2] { ';', ':' }) >= 0 || text2.IndexOfAny(new char[2] { ';', ':' }) >= 0)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "InvalidTitleDesc", new object[0]));
			}
			bool flag2 = ChkOffline.Checked;
			int validatedInputDays = informationRightsManagementSettings.DocumentAccessExpireDays;
			if (flag2)
			{
				validatedInputDays = GetValidatedInputDays(validatedInputDays, TxtOffline.Text, 1, 365, SPResource.GetString(CultureInfo.CurrentCulture, "DocAccessExpireTimeOutOfRange", new object[2] { 1, 365 }));
			}
			bool flag3 = ChkExpire.Checked;
			DateTime documentLibraryProtectionExpireDate = informationRightsManagementSettings.DocumentLibraryProtectionExpireDate;
			if (flag3)
			{
				SPContext context = SPContext.GetContext(((Control)(object)this).Context);
				DateTime selectedDate = DtcExpire.SelectedDate;
				DateTime dateTime = context.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).AddDays(-1.0);
				if (selectedDate < dateTime)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "ExpireDateInPast", new object[0]));
				}
				documentLibraryProtectionExpireDate = selectedDate;
			}
			spList.IrmEnabled = flag;
			spList.IrmExpire = flag3;
			spList.IrmReject = ChkReject.Checked;
			informationRightsManagementSettings.Reset();
			informationRightsManagementSettings.PolicyTitle = text;
			informationRightsManagementSettings.PolicyDescription = text2;
			informationRightsManagementSettings.AllowPrint = ChkPrint.Checked;
			informationRightsManagementSettings.AllowScript = ChkVBA.Checked;
			informationRightsManagementSettings.EnableDocumentAccessExpire = flag2;
			if (flag2)
			{
				informationRightsManagementSettings.DocumentAccessExpireDays = validatedInputDays;
			}
			if (flag3)
			{
				informationRightsManagementSettings.DocumentLibraryProtectionExpireDate = documentLibraryProtectionExpireDate;
			}
		}
		informationRightsManagementSettings.Update();
		spList.SearchVersion += 1;
		spList.Update();
		string text3 = SPUtility.GetWebLayoutsFolder(spWeb) + "listedit.aspx?List={" + spList.ID.ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
		SPUtility.Redirect(text3, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	private void SubBtnSubmit()
	{
		SPInformationRightsManagementSettings informationRightsManagementSettings = spList.InformationRightsManagementSettings;
		bool flag = ChkProtect.Checked;
		if (!flag)
		{
			ResetAllIrmSettings(informationRightsManagementSettings);
		}
		else
		{
			bool flag2 = ChkExpire.Checked;
			spList.IrmEnabled = flag;
			spList.IrmExpire = flag2;
			spList.IrmReject = ChkReject.Checked;
			informationRightsManagementSettings.Reset();
			informationRightsManagementSettings.PolicyTitle = TxtTitle.Text;
			informationRightsManagementSettings.PolicyDescription = TxtDescription.Text;
			informationRightsManagementSettings.DisableDocumentBrowserView = ChkWac.Checked;
			informationRightsManagementSettings.AllowPrint = ChkPrint.Checked;
			informationRightsManagementSettings.AllowScript = ChkVBA.Checked;
			informationRightsManagementSettings.AllowWriteCopy = ChkWriteCopy.Checked;
			if (informationRightsManagementSettings.EnableDocumentAccessExpire = ChkOffline.Checked)
			{
				informationRightsManagementSettings.DocumentAccessExpireDays = documentAccessExpireDays;
			}
			if (informationRightsManagementSettings.EnableLicenseCacheExpire = ChkLicenseCacheExpire.Checked)
			{
				informationRightsManagementSettings.LicenseCacheExpireDays = licenseCacheExpireDays;
			}
			if (informationRightsManagementSettings.EnableGroupProtection = ChkGroupProtection.Checked)
			{
				informationRightsManagementSettings.GroupName = groupName;
			}
			if (flag2)
			{
				informationRightsManagementSettings.DocumentLibraryProtectionExpireDate = DtcExpire.SelectedDate;
			}
		}
		informationRightsManagementSettings.Update();
		spList.SearchVersion += 1;
		spList.Update();
		string text = SPUtility.GetWebLayoutsFolder(spWeb) + "listedit.aspx?List={" + spList.ID.ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
		SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	private bool IsDocumentAccessExpireDaysValid()
	{
		string text = TxtOffline.Text;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		int result = 0;
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			return false;
		}
		if (!SPInformationRightsManagementSettingsCommon.IsDocumentAccessExpireDaysValid(result))
		{
			return false;
		}
		documentAccessExpireDays = result;
		return true;
	}

	private bool IsLicenseCacheExpireDaysValid()
	{
		string text = TxtLicenseCacheExpire.Text;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		int result = 0;
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			return false;
		}
		if (!SPInformationRightsManagementSettingsCommon.IsLicenseCacheExpireDaysValid(result))
		{
			return false;
		}
		licenseCacheExpireDays = result;
		return true;
	}

	private int GetValidatedInputDays(int originalDays, string inputText, int minDays, int maxDays, string errorMessage)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int num = originalDays;
		try
		{
			num = int.Parse(inputText, CultureInfo.InvariantCulture);
		}
		catch (FormatException ex)
		{
			throw new SPException(errorMessage, (Exception)ex);
		}
		if (num < minDays || num > maxDays)
		{
			throw new SPException(errorMessage);
		}
		return num;
	}

	private void ResetAllIrmSettings(SPInformationRightsManagementSettings docLibIrmSettings)
	{
		spList.IrmEnabled = false;
		spList.IrmExpire = false;
		spList.IrmReject = false;
		docLibIrmSettings.Reset();
	}
}

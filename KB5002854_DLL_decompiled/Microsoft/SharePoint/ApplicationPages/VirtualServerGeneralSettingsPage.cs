using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class VirtualServerGeneralSettingsPage : DialogAdminPageBase
{
	protected EncodedLiteral GeneralSettingPageTitle;

	protected DropDownList DdlTimeZone;

	protected DropDownList DdlUserSettingsProvider;

	protected TextBox TxtListMaximum;

	protected RequiredFieldValidator ReqValMaxListItems;

	protected RequiredFieldValidator ReqValMaxListItemsOverride;

	protected CustomValidator MaxListItemsCustomValidator;

	protected CustomValidator MaxListItemsOverrideCustomValidator;

	protected TextBox TxtListScopesMaximum;

	protected TextBox TxtListMaximumOverride;

	protected TextBox TxtListLookupsMaximum;

	protected CheckBox CbEnableUnThrottleWindow;

	protected DropDownList DblDailyUnThrottleStartHour;

	protected DropDownList DblDailyUnThrottleStartMinute;

	protected DropDownList DblDailyUnThrottleDuration;

	protected RadioButton RadAllowOMOverrideOn;

	protected RadioButton RadAllowOMOverrideOff;

	protected DropDownList DdlQuotaTemplate;

	protected Label LabelQTStorageLimit;

	protected Label LabelQTUserLimit;

	protected RadioButton RadPresenceOn;

	protected RadioButton RadPresenceOff;

	protected TextBox TxtMaxFilePostSize;

	protected HtmlInputRadioButton RadAlertsOn;

	protected HtmlInputRadioButton RadAlertsOff;

	protected HtmlInputRadioButton RadAlertsUnlimited;

	protected HtmlInputRadioButton RadAlertsLimited;

	protected TextBox TxtAlertsMaximum;

	protected InputFormRangeValidator RangeTxtAlertsMaximum;

	protected RadioButton RssFeedsOn;

	protected RadioButton RssFeedsOff;

	protected RadioButton MetaWeblogOn;

	protected RadioButton MetaWeblogOff;

	protected RadioButton MetaWeblogAuthOn;

	protected RadioButton MetaWeblogAuthOff;

	protected RadioButton MasterPageReferenceOn;

	protected RadioButton MasterPageReferenceOff;

	protected RadioButton BrowserFileHandlingPermissive;

	protected RadioButton BrowserFileHandlingStrict;

	protected RadioButton SecurityValidationOn;

	protected RadioButton SecurityValidationOff;

	protected RadioButton SecurityValidationExpireAfter;

	protected RadioButton SecurityValidationExpireNever;

	protected TextBox TxtTimeoutPeriod;

	protected RequiredFieldValidator TimeoutPeriodRequiredValidator;

	protected RangeValidator TimeoutPeriodValidator;

	protected RadioButton SendEmailOn;

	protected RadioButton SendEmailOff;

	protected BrowserCeipSection BrowserCeipSection;

	protected RadioButton RadUsageCookieEnabledOn;

	protected RadioButton RadUsageCookieEnabledOff;

	protected RadioButton RadEventHandlersOn;

	protected RadioButton RadEventHandlersOff;

	protected RadioButton RadThrottleOn;

	protected RadioButton RadThrottleOff;

	protected RadioButton RadChangeLogExpirationOn;

	protected RadioButton RadChangeLogExpirationOff;

	protected TextBox TxtChangeLogRetentionPeriod;

	protected HtmlInputRadioButton RadRecycleBinOn;

	protected HtmlInputRadioButton RadRecycleBinOff;

	protected HtmlInputRadioButton RadRecycleBinCleanupOn;

	protected HtmlInputRadioButton RadRecycleBinCleanupOff;

	protected TextBox TxtRecycleBinRetentionPeriod;

	protected HtmlInputRadioButton RadSecondStageRecycleBinOn;

	protected HtmlInputRadioButton RadSecondStageRecycleBinOff;

	protected TextBox TxtSecondStageRecycleBinQuota;

	protected Panel general_settings;

	protected Panel resource_throttling;

	protected Literal QuotaHiddenInputValues;

	protected Button BtnSubmit;

	protected Button BtnSubmitTop;

	protected WebApplicationSelector Selector;

	public override void Validate()
	{
		bool enabled = SecurityValidationExpireAfter.Checked;
		TimeoutPeriodRequiredValidator.Enabled = enabled;
		TimeoutPeriodValidator.Enabled = enabled;
		base.Validate();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		general_settings.Visible = true;
		resource_throttling.Visible = true;
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "type")))
		{
			resource_throttling.Visible = SPRequestParameterUtility.QueryStringEquals(base.Request, "type", "res", StringComparison.OrdinalIgnoreCase);
			general_settings.Visible = !resource_throttling.Visible;
			if (resource_throttling.Visible)
			{
				((Literal)(object)GeneralSettingPageTitle).Text = SPHttpUtility.NoEncode(AdminUtil.GetResource("vsgeneralsettings_pagetitle_resourcethrottling"));
			}
		}
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Expected O, but got Unknown
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Invalid comparison between Unknown and I4
		Button btnSubmit = BtnSubmit;
		bool enabled = (BtnSubmitTop.Enabled = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null);
		btnSubmit.Enabled = enabled;
		if (!((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null))
		{
			return;
		}
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		int defaultTimeZone = currentItem.DefaultTimeZone;
		SPTimeZoneCollection timeZones = base.Web.RegionalSettings.TimeZones;
		DdlTimeZone.Items.Clear();
		if (defaultTimeZone == -1)
		{
			DdlTimeZone.Items.Add(new ListItem("", SPHttpUtility.NoEncode((object)defaultTimeZone)));
		}
		int count = ((SPBaseCollection)timeZones).Count;
		for (int i = 0; i < count; i++)
		{
			int iD = timeZones[i].ID;
			string description = timeZones[i].Description;
			ListItem listItem = new ListItem(SPHttpUtility.NoEncode(description), SPHttpUtility.NoEncode((object)iD));
			listItem.Selected = iD == defaultTimeZone;
			DdlTimeZone.Items.Add(listItem);
		}
		if ((SPPersistedObject)null != (SPPersistedObject)(object)SPUserSettingsProviderManager.Local && SPUserSettingsProviderManager.Local.UserSettingsProviders != null)
		{
			DdlUserSettingsProvider.Items.Clear();
			if (SPUserSettingsProviderManager.Local.UserSettingsProviders.Any())
			{
				DdlUserSettingsProvider.Items.Add(new ListItem("", ""));
				foreach (SPUserSettingsProvider userSettingsProvider in SPUserSettingsProviderManager.Local.UserSettingsProviders)
				{
					ListItem listItem2 = new ListItem(userSettingsProvider.DisplayName, userSettingsProvider.ProviderIdentifier.ToString());
					if (currentItem.UserSettingsProvider != null && currentItem.UserSettingsProvider.ProviderIdentifier == userSettingsProvider.ProviderIdentifier)
					{
						listItem2.Selected = true;
					}
					DdlUserSettingsProvider.Items.Add(listItem2);
				}
			}
			else
			{
				DdlUserSettingsProvider.Items.Add(AdminUtil.GetResource("vsgeneralsettings_usersettingsprovider_nousersettingsprovider"));
			}
		}
		TxtListMaximum.Text = SPHttpUtility.NoEncode((object)currentItem.MaxItemsPerThrottledOperation);
		string errorMessage = SPHttpUtility.NoEncode(string.Format(AdminUtil.GetResource("vsgeneralsettings_throttlelimit_inputerror"), 2000, int.MaxValue));
		ReqValMaxListItems.ErrorMessage = errorMessage;
		ReqValMaxListItemsOverride.ErrorMessage = errorMessage;
		TxtListScopesMaximum.Text = SPHttpUtility.NoEncode((object)currentItem.MaxUniquePermScopesPerList);
		TxtListMaximumOverride.Text = SPHttpUtility.NoEncode((object)currentItem.MaxItemsPerThrottledOperationOverride);
		TxtListLookupsMaximum.Text = SPHttpUtility.NoEncode((object)currentItem.MaxQueryLookupFields);
		MaxListItemsCustomValidator.ErrorMessage = errorMessage;
		MaxListItemsOverrideCustomValidator.ErrorMessage = errorMessage;
		CbEnableUnThrottleWindow.Checked = currentItem.UnthrottledPrivilegedOperationWindowEnabled;
		DblDailyUnThrottleStartHour.Enabled = CbEnableUnThrottleWindow.Checked;
		DblDailyUnThrottleStartHour.SelectedIndex = (int)currentItem.DailyStartUnthrottledPrivilegedOperationsHour;
		DblDailyUnThrottleStartMinute.Enabled = CbEnableUnThrottleWindow.Checked;
		DblDailyUnThrottleStartMinute.SelectedIndex = (int)currentItem.DailyStartUnthrottledPrivilegedOperationsMinute / 15;
		DblDailyUnThrottleDuration.Enabled = CbEnableUnThrottleWindow.Checked;
		DblDailyUnThrottleDuration.SelectedIndex = (int)currentItem.DailyUnthrottledPrivilegedOperationsDuration;
		RadAllowOMOverrideOn.Checked = currentItem.AllowOMCodeOverrideThrottleSettings;
		RadAllowOMOverrideOff.Checked = !RadAllowOMOverrideOn.Checked;
		string text = SPResource.GetString("NoQuota", new object[0]);
		string text2 = SPResource.GetString("NotApplicable", new object[0]);
		string text3 = SPResource.GetString("MegaBytes", new object[0]);
		DdlQuotaTemplate.Items.Clear();
		int selectedIndex = 0;
		int num = 1;
		string defaultQuotaTemplate = currentItem.DefaultQuotaTemplate;
		DdlQuotaTemplate.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPResource.GetString("NoQuota", new object[0])), SPHttpUtility.NoEncode(text)));
		string text4 = "<input type=\"hidden\" id=\"HidQTMaxStorage" + SPHttpUtility.HtmlEncode(text) + "\" value=\"\">";
		text4 = text4 + "<input type=\"hidden\" id=\"HidQTMaxUsers" + SPHttpUtility.HtmlEncode(text) + "\" value=\"\">";
		foreach (SPQuotaTemplate item in (SPBaseCollection)base.GlobalAdmin.Config.QuotaTemplates)
		{
			SPQuotaTemplate val = item;
			DdlQuotaTemplate.Items.Add(new ListItem(SPHttpUtility.NoEncode(val.Name), SPHttpUtility.NoEncode(val.Name)));
			if (defaultQuotaTemplate == val.Name)
			{
				selectedIndex = num;
			}
			num++;
			string text5 = ((((SPQuota)val).StorageMaximumLevel == 0) ? text2 : (((SPQuota)val).StorageMaximumLevel / 1048576 + text3));
			string text6 = ((((SPQuota)val).InvitedUserMaximumLevel == 0) ? text2 : ((SPQuota)val).InvitedUserMaximumLevel.ToString());
			text = SPHttpUtility.HtmlEncode(val.Name);
			string text7 = text4;
			text4 = text7 + "<input type=\"hidden\" id=\"HidQTMaxStorage" + SPHttpUtility.HtmlEncode(text) + "\" value=\"" + SPHttpUtility.HtmlEncode(text5);
			string text8 = text4;
			text4 = text8 + "\"><input type=\"hidden\" id=\"HidQTMaxUsers" + SPHttpUtility.HtmlEncode(text) + "\" value=\"" + SPHttpUtility.HtmlEncode(text6);
			text4 += "\">";
		}
		QuotaHiddenInputValues.Text = SPHttpUtility.NoEncode(text4);
		DdlQuotaTemplate.SelectedIndex = selectedIndex;
		RadPresenceOn.Checked = currentItem.PresenceEnabled;
		RadPresenceOff.Checked = !RadPresenceOn.Checked;
		TxtMaxFilePostSize.Text = SPHttpUtility.NoEncode((object)currentItem.MaximumFileSize);
		RadAlertsOn.Checked = currentItem.AlertsEnabled;
		RadAlertsOff.Checked = !RadAlertsOn.Checked;
		RadAlertsLimited.Checked = currentItem.AlertsLimited;
		RadAlertsUnlimited.Checked = !RadAlertsLimited.Checked;
		TxtAlertsMaximum.Text = SPHttpUtility.NoEncode((object)currentItem.AlertsMaximum);
		TxtAlertsMaximum.Enabled = RadAlertsOn.Checked && RadAlertsLimited.Checked;
		RssFeedsOn.Checked = currentItem.SyndicationEnabled;
		RssFeedsOff.Checked = !RssFeedsOn.Checked;
		MetaWeblogOn.Checked = currentItem.MetaWeblogEnabled;
		MetaWeblogOff.Checked = !MetaWeblogOn.Checked;
		MetaWeblogAuthOn.Checked = currentItem.MetaWeblogAuthenticationEnabled;
		MetaWeblogAuthOff.Checked = !MetaWeblogAuthOn.Checked;
		MasterPageReferenceOn.Checked = currentItem.MasterPageReferenceEnabled;
		MasterPageReferenceOff.Checked = !MasterPageReferenceOn.Checked;
		BrowserFileHandlingPermissive.Checked = (int)currentItem.BrowserFileHandling == 0;
		BrowserFileHandlingStrict.Checked = !BrowserFileHandlingPermissive.Checked;
		SecurityValidationOn.Checked = currentItem.FormDigestSettings.Enabled;
		SecurityValidationOff.Checked = !SecurityValidationOn.Checked;
		SecurityValidationExpireAfter.Checked = currentItem.FormDigestSettings.Expires;
		SecurityValidationExpireNever.Checked = !SecurityValidationExpireAfter.Checked;
		TxtTimeoutPeriod.Text = SPHttpUtility.NoEncode((object)currentItem.FormDigestSettings.Timeout.TotalMinutes);
		SendEmailOn.Checked = currentItem.SendLoginCredentialsByEmail;
		SendEmailOff.Checked = !SendEmailOn.Checked;
		BrowserCeipSection.InitFromExistingWebApplication(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem);
		RadUsageCookieEnabledOn.Checked = currentItem.AllowAnalyticsCookieForAnonymousUsers;
		RadUsageCookieEnabledOff.Checked = !RadUsageCookieEnabledOn.Checked;
		RadEventHandlersOn.Checked = currentItem.EventHandlersEnabled;
		RadEventHandlersOff.Checked = !RadEventHandlersOn.Checked;
		if (currentItem is SPAdministrationWebApplication)
		{
			RadioButton radThrottleOn = RadThrottleOn;
			bool enabled2 = (RadThrottleOff.Enabled = false);
			radThrottleOn.Enabled = enabled2;
			RadThrottleOn.Checked = false;
			RadThrottleOff.Checked = true;
		}
		else
		{
			SPHttpThrottleSettings httpThrottleSettings = currentItem.HttpThrottleSettings;
			RadThrottleOn.Checked = httpThrottleSettings.PerformThrottle;
			RadThrottleOff.Checked = !httpThrottleSettings.PerformThrottle;
		}
		RadChangeLogExpirationOn.Checked = currentItem.ChangeLogExpirationEnabled;
		RadChangeLogExpirationOff.Checked = !RadChangeLogExpirationOn.Checked;
		TxtChangeLogRetentionPeriod.Text = SPHttpUtility.NoEncode((object)currentItem.ChangeLogRetentionPeriod.Days);
		RadRecycleBinOn.Checked = currentItem.RecycleBinEnabled;
		RadRecycleBinOff.Checked = !currentItem.RecycleBinEnabled;
		if (currentItem.RecycleBinEnabled)
		{
			RadRecycleBinCleanupOn.Checked = currentItem.RecycleBinCleanupEnabled;
			RadRecycleBinCleanupOff.Checked = !currentItem.RecycleBinCleanupEnabled;
			TxtRecycleBinRetentionPeriod.Text = SPHttpUtility.NoEncode((object)currentItem.RecycleBinRetentionPeriod);
			int secondStageRecycleBinQuota = currentItem.SecondStageRecycleBinQuota;
			RadSecondStageRecycleBinOn.Checked = secondStageRecycleBinQuota > 0;
			RadSecondStageRecycleBinOff.Checked = secondStageRecycleBinQuota <= 0;
			if (secondStageRecycleBinQuota > 0)
			{
				TxtSecondStageRecycleBinQuota.Text = SPHttpUtility.NoEncode((object)secondStageRecycleBinQuota);
			}
			else
			{
				TxtSecondStageRecycleBinQuota.Text = "50";
			}
		}
		else
		{
			RadRecycleBinCleanupOn.Checked = true;
			TxtRecycleBinRetentionPeriod.Text = SPHttpUtility.NoEncode((object)currentItem.RecycleBinRetentionPeriod);
			RadSecondStageRecycleBinOn.Checked = true;
			TxtSecondStageRecycleBinQuota.Text = "50";
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected O, but got Unknown
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected O, but got Unknown
		if (!base.IsValid)
		{
			return;
		}
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		int result;
		if ((result = Convert.ToInt32(DdlTimeZone.SelectedItem.Value)) != 0)
		{
			currentItem.DefaultTimeZone = result;
		}
		string value = DdlUserSettingsProvider.SelectedItem.Value;
		if (string.IsNullOrEmpty(value) || value.Equals(AdminUtil.GetResource("vsgeneralsettings_usersettingsprovider_nousersettingsprovider"), StringComparison.OrdinalIgnoreCase))
		{
			currentItem.UserSettingsProvider = null;
		}
		else
		{
			currentItem.UserSettingsProvider = SPUserSettingsProviderManager.Local.GetUserSettingsProvider(new Guid(value));
		}
		currentItem.MaxItemsPerThrottledOperation = uint.Parse(TxtListMaximum.Text);
		currentItem.MaxUniquePermScopesPerList = uint.Parse(TxtListScopesMaximum.Text);
		currentItem.MaxItemsPerThrottledOperationOverride = uint.Parse(TxtListMaximumOverride.Text);
		currentItem.MaxQueryLookupFields = uint.Parse(TxtListLookupsMaximum.Text);
		currentItem.UnthrottledPrivilegedOperationWindowEnabled = CbEnableUnThrottleWindow.Checked;
		if (currentItem.UnthrottledPrivilegedOperationWindowEnabled)
		{
			currentItem.SetDailyUnthrottledPrivilegedOperationWindow((uint)DblDailyUnThrottleStartHour.SelectedIndex, (uint)(DblDailyUnThrottleStartMinute.SelectedIndex * 15), (uint)DblDailyUnThrottleDuration.SelectedIndex);
		}
		currentItem.AllowOMCodeOverrideThrottleSettings = RadAllowOMOverrideOn.Checked;
		currentItem.DefaultQuotaTemplate = DdlQuotaTemplate.SelectedItem.Value;
		currentItem.PresenceEnabled = RadPresenceOn.Checked;
		if (int.TryParse(TxtMaxFilePostSize.Text, out result))
		{
			currentItem.MaximumFileSize = result;
		}
		currentItem.AlertsEnabled = RadAlertsOn.Checked;
		currentItem.AlertsLimited = RadAlertsLimited.Checked;
		if (!string.IsNullOrEmpty(TxtAlertsMaximum.Text) && int.TryParse(TxtAlertsMaximum.Text, out result))
		{
			currentItem.AlertsMaximum = result;
		}
		currentItem.SyndicationEnabled = RssFeedsOn.Checked;
		currentItem.MetaWeblogEnabled = MetaWeblogOn.Checked;
		currentItem.MetaWeblogAuthenticationEnabled = MetaWeblogAuthOn.Checked;
		currentItem.MasterPageReferenceEnabled = MasterPageReferenceOn.Checked;
		currentItem.BrowserFileHandling = (SPBrowserFileHandling)(!BrowserFileHandlingPermissive.Checked);
		bool flag = SecurityValidationExpireAfter.Checked;
		currentItem.FormDigestSettings.Enabled = SecurityValidationOn.Checked;
		currentItem.FormDigestSettings.Expires = flag;
		if (flag && (result = Convert.ToInt32(TxtTimeoutPeriod.Text)) != 0)
		{
			currentItem.FormDigestSettings.Timeout = new TimeSpan(0, result, 0);
		}
		currentItem.SendLoginCredentialsByEmail = SendEmailOn.Checked;
		currentItem.BrowserCEIPEnabled = BrowserCeipSection.Enabled;
		currentItem.AllowAnalyticsCookieForAnonymousUsers = RadUsageCookieEnabledOn.Checked;
		currentItem.EventHandlersEnabled = RadEventHandlersOn.Checked;
		if (!(currentItem is SPAdministrationWebApplication))
		{
			currentItem.HttpThrottleSettings.PerformThrottle = RadThrottleOn.Checked;
			((SPPersistedObject)currentItem.HttpThrottleSettings).Update();
		}
		currentItem.ChangeLogExpirationEnabled = RadChangeLogExpirationOn.Checked;
		if (currentItem.ChangeLogExpirationEnabled)
		{
			string text = TxtChangeLogRetentionPeriod.Text.Trim();
			if (text.Length > 0 && (result = Convert.ToInt32(text)) != 0)
			{
				currentItem.ChangeLogRetentionPeriod = new TimeSpan(result, 0, 0, 0);
			}
		}
		SPLongOperation val = null;
		if (currentItem.RecycleBinEnabled && !RadRecycleBinOn.Checked)
		{
			val = new SPLongOperation((Page)this);
			val.Begin();
			currentItem.RecycleBinEnabled = RadRecycleBinOn.Checked;
		}
		else if (!currentItem.RecycleBinEnabled && RadRecycleBinOn.Checked)
		{
			currentItem.RecycleBinEnabled = RadRecycleBinOn.Checked;
		}
		if (currentItem.RecycleBinEnabled)
		{
			currentItem.RecycleBinCleanupEnabled = RadRecycleBinCleanupOn.Checked;
			string text2 = TxtRecycleBinRetentionPeriod.Text.Trim();
			if (text2.Length > 0 && int.TryParse(text2, out result))
			{
				currentItem.RecycleBinRetentionPeriod = result;
			}
			if (RadSecondStageRecycleBinOn.Checked)
			{
				text2 = TxtSecondStageRecycleBinQuota.Text.Trim();
				if (text2.Length > 0 && int.TryParse(text2, out result))
				{
					currentItem.SecondStageRecycleBinQuota = result;
				}
			}
			else
			{
				if (val == null)
				{
					val = new SPLongOperation((Page)this);
					val.Begin();
				}
				currentItem.SecondStageRecycleBinQuota = 0;
			}
		}
		else
		{
			currentItem.RecycleBinCleanupEnabled = false;
		}
		((SPPersistedObject)currentItem).Update();
		if (val != null)
		{
			val.EndScript("window.frameElement.commitPopup();");
		}
		else
		{
			EndOperation();
		}
	}

	protected void CBCheckedChanged(object sender, EventArgs e)
	{
		DblDailyUnThrottleStartHour.Enabled = CbEnableUnThrottleWindow.Checked;
		DblDailyUnThrottleStartMinute.Enabled = CbEnableUnThrottleWindow.Checked;
		DblDailyUnThrottleDuration.Enabled = CbEnableUnThrottleWindow.Checked;
	}

	protected void MaxResultSetItems_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		uint result = 0u;
		bool isValid = uint.TryParse(TxtListMaximum.Text, out result) && result >= 2000 && result <= int.MaxValue;
		e.IsValid = isValid;
	}

	protected void MaxListScopes_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		uint result = 0u;
		bool isValid = uint.TryParse(TxtListScopesMaximum.Text, out result) && result != 0 && result <= int.MaxValue;
		e.IsValid = isValid;
	}

	protected void MaxResultSetItemsOverride_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		uint result = 0u;
		bool isValid = uint.TryParse(TxtListMaximumOverride.Text, out result) && result >= 2000 && result <= int.MaxValue;
		if (e != null)
		{
			e.IsValid = isValid;
		}
	}
}

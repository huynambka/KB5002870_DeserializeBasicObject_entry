using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles.Hybrid;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ConfigSscPage : DialogAdminPageBase
{
	protected Button BtnSubmit;

	protected CheckBox CreateOnlineCheckBox;

	protected RadioButton RadOn;

	protected RadioButton RadOff;

	protected RadioButton RadHide;

	protected RadioButton RadShow;

	protected RadioButton RadModeModern;

	protected RadioButton RadModeCurrentApp;

	protected RadioButton RadModeExternalApp;

	protected RadioButton RadModeClassic;

	protected RadioButton RadModeGroup;

	protected RadioButton RadModeSPWeb;

	protected RadioButton RadModeSPSite;

	protected RadioButton RadCustomForm;

	protected CheckBox ChkCustomForm;

	protected RadioButton RadNotHavePolicy;

	protected RadioButton RadCanHavePolicy;

	protected RadioButton RadMustHavePolicy;

	protected RadioButton RadSecondaryOff;

	protected RadioButton RadSecondaryOn;

	protected Label LabelErrorMessage;

	protected Label LabelWebAppUrl;

	protected Label LabelWebAppUrlModern;

	protected DropDownList DdlQuotaTemplate;

	protected HyperLink DefaultFormLink;

	protected HyperLink SiteCreationLearnMoreLink;

	protected InputFormTextBox TxtParentSiteUrl;

	protected InputFormCustomValidator CusValTxtParentSiteUrl;

	protected DropDownList DdlModernManagedPaths;

	protected DropDownList DdlModernAlternateAccessMap;

	protected InputFormTextBox TxtCustomFormUrl;

	protected InputFormRequiredFieldValidator ReqTxtCustomFormUrl;

	protected InputFormCustomValidator CusValTxtCustomFormUrl;

	protected WebApplicationSelector Selector;

	protected InputFormSection configsscSection;

	protected EncodedLiteral configsscSectionDescription;

	protected SPO365LinkSettings hybridPersonalSiteLinkConfiguration;

	private bool IsCompatibilityLevel15Up = SPUtility.IsCompatibilityLevel15Up;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		hybridPersonalSiteLinkConfiguration = null;
		try
		{
			HybridSettingsManager hybridSettingsManager = new HybridSettingsManager(SPServiceContext.Current);
			hybridPersonalSiteLinkConfiguration = hybridSettingsManager.PersonalSiteLinkConfiguration;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33660952u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, ex.Message);
		}
		if (hybridPersonalSiteLinkConfiguration == null || string.IsNullOrEmpty(hybridPersonalSiteLinkConfiguration.MySiteHostUrl))
		{
			CreateOnlineCheckBox.Visible = false;
			SiteCreationLearnMoreLink.Visible = false;
		}
		else
		{
			CreateOnlineCheckBox.Visible = true;
			SiteCreationLearnMoreLink.Visible = true;
		}
	}

	private void EnableRadioButton(RadioButton radButton, bool bEnabled)
	{
		if (!bEnabled)
		{
			radButton.Attributes.Add("disabled", "disabled");
			radButton.LabelAttributes.Add("disabled", "disabled");
		}
		else
		{
			radButton.Attributes.Remove("disabled");
			radButton.LabelAttributes.Remove("disabled");
		}
	}

	private string GetAbsoluteUrl(string inputUrl)
	{
		if (inputUrl != null && inputUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return ((ContextSelector<SPWebApplication>)(object)Selector).CurrentName + inputUrl.Substring(1);
		}
		return inputUrl;
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Invalid comparison between Unknown and I4
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Invalid comparison between Unknown and I4
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Invalid comparison between Unknown and I4
		BtnSubmit.Enabled = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null;
		LabelErrorMessage.Text = string.Empty;
		Page.SetFocus((Control)(object)Selector);
		if (!((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null))
		{
			return;
		}
		if (((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Farm.Services).GetValue<SPWebService>().CreateActiveDirectoryAccounts)
		{
			throw new SPException(SPResource.GetString("PageDisabledInADModeNoStsAdm", new object[0]));
		}
		CreateOnlineCheckBox.Checked = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceSiteCreationOnlineEnabled;
		bool selfServiceSiteCreationEnabled = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceSiteCreationEnabled;
		RadOff.Checked = !selfServiceSiteCreationEnabled;
		RadOn.Checked = selfServiceSiteCreationEnabled;
		DefaultFormLink.Text = SPUrlUtility.CombineUrl(((ContextSelector<SPWebApplication>)(object)Selector).CurrentName, "/_layouts/15/scsignup.aspx");
		DefaultFormLink.NavigateUrl = SPUrlUtility.CombineUrl(((ContextSelector<SPWebApplication>)(object)Selector).CurrentName, "/_layouts/15/scsignup.aspx");
		LabelWebAppUrl.Text = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentName + ((!((ContextSelector<SPWebApplication>)(object)Selector).CurrentName.EndsWith("/", StringComparison.CurrentCultureIgnoreCase)) ? "/" : "");
		if (IsCompatibilityLevel15Up)
		{
			LabelWebAppUrlModern.Text = LabelWebAppUrl.Text;
		}
		string selfServiceCreationQuotaTemplate = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationQuotaTemplate;
		string text = ((!string.IsNullOrEmpty(selfServiceCreationQuotaTemplate)) ? selfServiceCreationQuotaTemplate : ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.DefaultQuotaTemplate);
		string text2 = SPResource.GetString("NoQuota", new object[0]);
		int selectedIndex = 0;
		int num = 1;
		DdlQuotaTemplate.Items.Clear();
		DdlQuotaTemplate.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPResource.GetString("NoQuota", new object[0])), SPHttpUtility.NoEncode(text2)));
		foreach (SPQuotaTemplate item in (SPBaseCollection)base.GlobalAdmin.Config.QuotaTemplates)
		{
			SPQuotaTemplate val = item;
			DdlQuotaTemplate.Items.Add(new ListItem(SPHttpUtility.NoEncode(val.Name), SPHttpUtility.NoEncode(val.Name)));
			if (text == val.Name)
			{
				selectedIndex = num;
			}
			num++;
		}
		DdlQuotaTemplate.SelectedIndex = selectedIndex;
		DdlQuotaTemplate.Enabled = selfServiceSiteCreationEnabled;
		bool showStartASiteMenuItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ShowStartASiteMenuItem;
		string selfServiceSiteCustomFormUrl = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceSiteCustomFormUrl;
		bool flag = !string.IsNullOrEmpty(selfServiceSiteCustomFormUrl);
		if (IsCompatibilityLevel15Up)
		{
			RadShow.Checked = showStartASiteMenuItem;
			RadHide.Checked = !showStartASiteMenuItem || RadOff.Checked;
			SiteCreationUserExperienceVersion siteCreationUserExperienceVersion = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SiteCreationUserExperienceVersion;
			RadModeModern.Checked = (int)siteCreationUserExperienceVersion == 2 || (int)siteCreationUserExperienceVersion == 0;
			RadModeClassic.Checked = (int)siteCreationUserExperienceVersion == 1;
		}
		else
		{
			RadHide.Checked = !showStartASiteMenuItem;
		}
		bool selfServiceCreateIndividualSite = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreateIndividualSite;
		if (IsCompatibilityLevel15Up)
		{
			RadModeSPWeb.Checked = selfServiceCreateIndividualSite;
			RadModeSPSite.Checked = !selfServiceCreateIndividualSite;
		}
		else
		{
			RadModeSPWeb.Checked = selfServiceCreateIndividualSite && !RadHide.Checked;
			RadModeSPSite.Checked = !selfServiceCreateIndividualSite && !RadHide.Checked;
		}
		if (IsCompatibilityLevel15Up)
		{
			RadModeExternalApp.Checked = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationAlternateUrl != null;
			RadModeCurrentApp.Checked = !RadModeExternalApp.Checked;
			PopulateManagedPaths();
			PopulateAlternateAccessMap();
		}
		string selfServiceCreationParentSiteUrl = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationParentSiteUrl;
		if (selfServiceCreationParentSiteUrl != null)
		{
			selfServiceCreationParentSiteUrl = selfServiceCreationParentSiteUrl.TrimStart('/');
			((TextBox)(object)TxtParentSiteUrl).Text = selfServiceCreationParentSiteUrl;
		}
		if (IsCompatibilityLevel15Up)
		{
			ChkCustomForm.Checked = flag && !RadHide.Checked;
		}
		else
		{
			RadCustomForm.Checked = flag && !RadHide.Checked;
		}
		((TextBox)(object)TxtCustomFormUrl).Text = GetAbsoluteUrl(selfServiceSiteCustomFormUrl);
		bool requireContactForSelfServiceSiteCreation = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.RequireContactForSelfServiceSiteCreation;
		RadSecondaryOn.Checked = requireContactForSelfServiceSiteCreation;
		RadSecondaryOff.Checked = !requireContactForSelfServiceSiteCreation;
		if (!IsCompatibilityLevel15Up)
		{
			EnableRadioButton(RadHide, RadOn.Checked);
			if (RadOff.Checked)
			{
				DdlQuotaTemplate.Enabled = false;
				RadHide.Checked = true;
				EnableRadioButton(RadHide, bEnabled: false);
				EnableRadioButton(RadModeGroup, bEnabled: false);
				EnableRadioButton(RadModeSPWeb, bEnabled: false);
				EnableRadioButton(RadModeSPSite, bEnabled: false);
				EnableRadioButton(RadCustomForm, bEnabled: false);
			}
			if (RadHide.Checked || RadModeGroup.Checked || RadCustomForm.Checked)
			{
				EnableRadioButton(RadSecondaryOff, bEnabled: false);
				EnableRadioButton(RadSecondaryOn, bEnabled: false);
			}
			if (!RadModeGroup.Checked)
			{
				if (!RadModeSPWeb.Checked)
				{
					((WebControl)(object)TxtParentSiteUrl).Enabled = false;
				}
				if (!RadCustomForm.Checked)
				{
					((WebControl)(object)TxtCustomFormUrl).Enabled = false;
				}
			}
		}
		PopulateProjectClassificationSection();
		((WebControl)(object)CusValTxtParentSiteUrl).Enabled = false;
		((WebControl)(object)CusValTxtCustomFormUrl).Enabled = false;
		((WebControl)(object)ReqTxtCustomFormUrl).Enabled = false;
	}

	private void PopulateProjectClassificationSection()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		ProjectPolicyOption projectPolicyOption = ProjectPolicyUtility.GetProjectPolicyOption(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem);
		if ((int)projectPolicyOption == 1)
		{
			RadCanHavePolicy.Checked = true;
			RadMustHavePolicy.Checked = false;
			RadNotHavePolicy.Checked = false;
		}
		else if ((int)projectPolicyOption == 2)
		{
			RadCanHavePolicy.Checked = false;
			RadMustHavePolicy.Checked = true;
			RadNotHavePolicy.Checked = false;
		}
		else
		{
			RadCanHavePolicy.Checked = false;
			RadMustHavePolicy.Checked = false;
			RadNotHavePolicy.Checked = true;
		}
		if (!IsCompatibilityLevel15Up && !RadModeSPWeb.Checked && !RadModeSPSite.Checked)
		{
			EnableRadioButton(RadNotHavePolicy, bEnabled: false);
			EnableRadioButton(RadCanHavePolicy, bEnabled: false);
			EnableRadioButton(RadMustHavePolicy, bEnabled: false);
		}
	}

	private void PopulateManagedPaths()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		if (IsCompatibilityLevel15Up)
		{
			Dictionary<string, SPPrefix> dictionary = new Dictionary<string, SPPrefix>(StringComparer.OrdinalIgnoreCase);
			SPPrefixCollection prefixes = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.Prefixes;
			int count = ((SPBaseCollection)prefixes).Count;
			for (int i = 0; i < count; i++)
			{
				SPPrefix val = prefixes[i];
				if ((int)val.PrefixType == 1)
				{
					dictionary.Add(val.Name, val);
				}
			}
			foreach (SPPrefix value in dictionary.Values)
			{
				DdlModernManagedPaths.Items.Add(new ListItem(SPHttpUtility.NoEncode(value.Name)));
			}
			string selfServiceCreationManagedPath = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationManagedPath;
			if (selfServiceCreationManagedPath != null)
			{
				ListItem item = DdlModernManagedPaths.Items.FindByValue(SPHttpUtility.NoEncode(selfServiceCreationManagedPath));
				DdlModernManagedPaths.SelectedIndex = DdlModernManagedPaths.Items.IndexOf(item);
			}
			else
			{
				DdlModernManagedPaths.SelectedIndex = 0;
			}
			return;
		}
		throw new InvalidOperationException("PopulateManagedPaths() is not a valid operation. It is only valid when IsCompatibilityLevel15Up is true");
	}

	private void PopulateAlternateAccessMap()
	{
		if (IsCompatibilityLevel15Up)
		{
			SPAlternateUrlCollectionManager alternateUrlCollections = SPFarm.Local.AlternateUrlCollections;
			Uri responseUri = ((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0);
			foreach (SPAlternateUrlCollection item2 in (SPPersistedObjectCollection<SPAlternateUrlCollection>)(object)alternateUrlCollections)
			{
				SPAlternateUrl responseUrl = item2.GetResponseUrl((SPUrlZone)0, true);
				if (responseUri != responseUrl.Uri)
				{
					DdlModernAlternateAccessMap.Items.Add(new ListItem(SPHttpUtility.NoEncode(responseUrl.IncomingUrl)));
				}
			}
			string selfServiceCreationAlternateUrl = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationAlternateUrl;
			if (selfServiceCreationAlternateUrl != null)
			{
				ListItem item = DdlModernAlternateAccessMap.Items.FindByValue(SPHttpUtility.NoEncode(selfServiceCreationAlternateUrl));
				DdlModernAlternateAccessMap.SelectedIndex = DdlModernAlternateAccessMap.Items.IndexOf(item);
			}
			else
			{
				DdlModernAlternateAccessMap.SelectedIndex = 0;
			}
			return;
		}
		throw new InvalidOperationException("PopulateAlternateAccessMap() is not a valid operation. It is only valid when IsCompatibilityLevel15Up is true");
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		if (CreateOnlineCheckBox.Visible)
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceSiteCreationOnlineEnabled = CreateOnlineCheckBox.Checked;
			if (CreateOnlineCheckBox.Checked && hybridPersonalSiteLinkConfiguration != null)
			{
				hybridPersonalSiteLinkConfiguration.SiteCreationOnlineTooltipEnabled = false;
				hybridPersonalSiteLinkConfiguration.Save();
			}
		}
		if (((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceSiteCreationEnabled != RadOn.Checked)
		{
			if (RadOn.Checked && ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.Sites["/"] == null)
			{
				throw new SPException(SPResource.GetString("NoRootSiteToEnableSsc", new object[0]));
			}
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceSiteCreationEnabled = RadOn.Checked;
		}
		if (RadOn.Checked)
		{
			string value = SPResource.GetString("NoQuota", new object[0]);
			string text = DdlQuotaTemplate.SelectedItem.Text;
			if (!text.Equals(value))
			{
				((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationQuotaTemplate = DdlQuotaTemplate.SelectedItem.Text;
			}
			else
			{
				((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationQuotaTemplate = null;
			}
		}
		if (RadHide.Checked)
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ShowStartASiteMenuItem = false;
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ShowNewGroupMenuItem = false;
		}
		else if (!IsCompatibilityLevel15Up && RadModeGroup.Checked)
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ShowStartASiteMenuItem = false;
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ShowNewGroupMenuItem = true;
		}
		else
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ShowStartASiteMenuItem = true;
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.ShowNewGroupMenuItem = false;
		}
		if (IsCompatibilityLevel15Up)
		{
			if (RadModeClassic.Checked)
			{
				((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SiteCreationUserExperienceVersion = (SiteCreationUserExperienceVersion)1;
			}
			else if (RadModeModern.Checked)
			{
				((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SiteCreationUserExperienceVersion = (SiteCreationUserExperienceVersion)2;
			}
			else
			{
				((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SiteCreationUserExperienceVersion = (SiteCreationUserExperienceVersion)0;
			}
		}
		if (IsCompatibilityLevel15Up)
		{
			string selfServiceCreationAlternateUrl = null;
			if (RadModeModern.Checked)
			{
				if (RadModeCurrentApp.Checked)
				{
					((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationManagedPath = DdlModernManagedPaths.SelectedValue;
				}
				else if (RadModeExternalApp.Checked)
				{
					selfServiceCreationAlternateUrl = DdlModernAlternateAccessMap.SelectedValue;
				}
			}
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationAlternateUrl = selfServiceCreationAlternateUrl;
		}
		if (RadModeSPWeb.Checked)
		{
			string text2 = ((TextBox)(object)TxtParentSiteUrl).Text.Trim();
			if (!text2.StartsWith("/", StringComparison.CurrentCultureIgnoreCase))
			{
				text2 = text2.Insert(0, "/");
			}
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationParentSiteUrl = text2.Trim();
		}
		else
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreationParentSiteUrl = null;
		}
		if (((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreateIndividualSite != RadModeSPWeb.Checked)
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceCreateIndividualSite = RadModeSPWeb.Checked;
		}
		if (IsCompatibilityLevel15Up ? ChkCustomForm.Checked : RadCustomForm.Checked)
		{
			string text3 = ((TextBox)(object)TxtCustomFormUrl).Text.Trim();
			if (text3.StartsWith(((ContextSelector<SPWebApplication>)(object)Selector).CurrentName, StringComparison.CurrentCultureIgnoreCase))
			{
				text3 = text3.Substring(((ContextSelector<SPWebApplication>)(object)Selector).CurrentName.TrimEnd('/').Length);
			}
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceSiteCustomFormUrl = text3;
		}
		else
		{
			((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.SelfServiceSiteCustomFormUrl = null;
		}
		bool num;
		if (!IsCompatibilityLevel15Up)
		{
			if (RadModeSPWeb.Checked)
			{
				goto IL_03f6;
			}
			num = RadModeSPSite.Checked;
		}
		else
		{
			num = RadModeClassic.Checked;
		}
		if (num)
		{
			goto IL_03f6;
		}
		((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Properties.Remove("PolicyOption");
		((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.RequireContactForSelfServiceSiteCreation = false;
		goto IL_049d;
		IL_049d:
		((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Update();
		EndOperation(0);
		return;
		IL_03f6:
		ProjectPolicyOption val = (ProjectPolicyOption)0;
		val = (RadCanHavePolicy.Checked ? ((ProjectPolicyOption)1) : ((!RadMustHavePolicy.Checked) ? ((ProjectPolicyOption)0) : ((ProjectPolicyOption)2)));
		((SPPersistedObject)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem).Properties["PolicyOption"] = Enum.Format(typeof(ProjectPolicyOption), val, "g");
		((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.RequireContactForSelfServiceSiteCreation = RadSecondaryOn.Checked;
		goto IL_049d;
	}
}

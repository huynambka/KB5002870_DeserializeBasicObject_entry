using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RmsSettings : WebAdminPageBase
{
	private const int maxDocAccessExpireDays = 365;

	private const int minDocAccessExpireDays = 1;

	protected SPWeb spWeb;

	protected SPList spList;

	protected SPListItem spListItem;

	protected SPFile spFile;

	protected InputFormTextBox TxtTitle;

	protected InputFormTextBox TxtDescription;

	protected InputFormCheckBox ChkLicenseCacheExpire;

	protected InputFormTextBox TxtLicenseCacheExpire;

	protected InputFormControl RMSTitleText;

	protected InputFormControl RMSDescriptionText;

	protected InputFormCheckBox ChkWac;

	protected InputFormCheckBox ChkPrint;

	protected InputFormCheckBox ChkVBA;

	protected InputFormCheckBox ChkWriteCopy;

	protected InputFormCheckBox ChkOffline;

	protected InputFormTextBox TxtOffline;

	protected InputFormCheckBox ChkGroupProtection;

	protected ClientPeoplePicker PickerGroupName;

	protected InputFormCheckBox ChkExpire;

	protected DateTimeControl DtcExpire;

	protected CustomValidator ValidateContentOfPolicyTitle;

	protected InputFormCheckBox ChkReject;

	protected Literal LiteralPageTitle;

	protected HtmlGenericControl IRMHeaderDiv;

	protected HtmlGenericControl IRMExpireDIV;

	protected PlaceHolder PlaceHolderAnon;

	protected PlaceHolder PlaceHolderNotEnabled;

	protected PlaceHolder PlaceHolderFileProtectedByLibraryTemplate;

	protected PlaceHolder PlaceHolderFileProtectedByLibraryCustomSettings;

	protected PlaceHolder PlaceHolderFileProtectedByDLPTemplate;

	protected PlaceHolder PlaceHolderFileProtectedByDLPCustom;

	protected RadioButton RadIRMNone;

	protected RadioButton RadIRMTemplate;

	protected RadioButton RadIRMCustom;

	protected Panel TemplateSettingPanel;

	protected Panel CustomSettingsPanel;

	protected ButtonSection ButtonSectionOKCancel;

	protected ButtonSection ButtonSectionClose;

	protected DropDownList TemplateDropDown;

	protected Label TemplateDescription;

	protected InputFormCheckBox ChkRejectTemplate;

	protected InputFormCheckBox ChkWacTemplate;

	private bool isFileLevel;

	private int documentAccessExpireDays;

	private int licenseCacheExpireDays;

	private string groupName;

	private Collection<TemplateInfo> listOfTemplates;

	public override string PageToRedirectOnCancel => "listedit.aspx?List=" + spList.InternalName;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Expected O, but got Unknown
		//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Expected O, but got Unknown
		base.OnLoad(e);
		ListPageBase.ThrowIfNoListQueryString();
		((Control)(object)ButtonSectionClose).Visible = false;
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
		Guid guid = Guid.Empty;
		if (spWeb.Site.SiteSubscription != null)
		{
			guid = spWeb.Site.SiteSubscription.Id.Id;
		}
		if (!SPIrmSettingsHelper.IsRMSSettingsUIEnabled(guid))
		{
			string text3 = SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFoundExceptionMessage", new object[1] { ((Page)(object)this).Request.FilePath });
			ULS.SendTraceTag(8999372u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_IRM, (ULSTraceLevel)10, "rms.aspx:  Requesting rms.aspx but the SPFileIrmSettingsUI flight is disabled.");
			throw new SPException(text3);
		}
		if (SPRequestParameterUtility.HasParameter(((Page)(object)this).Request, "FileLevel"))
		{
			isFileLevel = true;
			ULS.SendTraceTag(8999373u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_IRM, (ULSTraceLevel)100, "rms.aspx:  Requesting rms setting page for file");
		}
		else
		{
			isFileLevel = false;
			ULS.SendTraceTag(8999374u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_IRM, (ULSTraceLevel)100, "rms.aspx:  Requesting rms setting page for library");
		}
		if (isFileLevel)
		{
			int value2;
			try
			{
				value2 = SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "ID", (SPRequestParameterSource)2).Value;
			}
			catch (Exception)
			{
				string text4 = "MissingRequiredQueryString";
				string text5 = SPResource.GetString(text4, new object[1] { "ID" });
				throw new SPException(text5);
			}
			spListItem = spList.GetItemById(value2);
			((SPSecurableObject)spListItem).CheckPermissions((SPBasePermissions)4);
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)spListItem;
			spFile = spListItem.File;
		}
		else
		{
			((SPSecurableObject)spList).CheckPermissions((SPBasePermissions)33554432);
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)spList;
		}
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
		if (((UnsecuredLayoutsPageBase)this).Web.Site.IISAllowsAnonymous && (int)((UnsecuredLayoutsPageBase)this).Web.AnonymousState != 0)
		{
			PlaceHolderAnon.Visible = true;
		}
		else
		{
			PlaceHolderAnon.Visible = false;
		}
		PlaceHolderFileProtectedByDLPTemplate.Visible = false;
		PlaceHolderFileProtectedByDLPCustom.Visible = false;
		PlaceHolderFileProtectedByLibraryTemplate.Visible = false;
		PlaceHolderFileProtectedByLibraryCustomSettings.Visible = false;
		bool flag = false;
		bool flag2 = false;
		if (SPIrmSettingsHelper.GetRMSTemplates(spWeb, ref listOfTemplates))
		{
			if (listOfTemplates.Count == 0)
			{
				ULS.SendTraceTag(16848207u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_IRM, (ULSTraceLevel)100, "rms.aspx:  Org does not have any RMS templates.");
				ListItem listItem = new ListItem(SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_template_no_templates_option", new object[0])), "0");
				listItem.Attributes.Add("description", SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_template_list_empty_description", new object[0])));
				listItem.Attributes.Add("disabled", "disabled");
				TemplateDropDown.Items.Insert(0, listItem);
				TemplateDropDown.SelectedIndex = 0;
			}
			else
			{
				ULS.SendTraceTag(16848208u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_IRM, (ULSTraceLevel)100, "rms.aspx:  Successfully got a list of RMS templates.");
				flag2 = true;
				ListItem listItem2 = new ListItem(SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_template_select_a_template_option", new object[0])), "0");
				listItem2.Attributes.Add("disabled", "disabled");
				TemplateDropDown.Items.Insert(0, listItem2);
				TemplateDropDown.SelectedIndex = 0;
				foreach (TemplateInfo listOfTemplate in listOfTemplates)
				{
					ListItem listItem3 = new ListItem(listOfTemplate.Name, listOfTemplate.TemplateId);
					listItem3.Attributes.Add("description", listOfTemplate.Description);
					TemplateDropDown.Items.Add(listItem3);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(16848209u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_IRM, (ULSTraceLevel)100, "rms.aspx:  Cannot get templates from MSIPC.");
			ListItem listItem4 = new ListItem(SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_template_no_templates_error_option", new object[0])), "0");
			listItem4.Attributes.Add("description", SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_template_cannot_get_template_list_description", new object[0])));
			listItem4.Attributes.Add("disabled", "disabled");
			TemplateDropDown.Items.Insert(0, listItem4);
			TemplateDropDown.SelectedIndex = 0;
		}
		SPEffectiveInformationRightsManagementSettings val;
		bool flag3;
		if (isFileLevel)
		{
			IRMHeaderDiv.Visible = false;
			PrepareUIForFile(spFile);
			val = spFile.EffectiveInformationRightsManagementSettings;
			if (val == null)
			{
				val = new SPEffectiveInformationRightsManagementSettings(spFile, false);
			}
			flag3 = val.IrmEnabled;
		}
		else
		{
			val = new SPEffectiveInformationRightsManagementSettings(spList);
			flag3 = val.IrmEnabled;
			bool irmExpire = spList.IrmExpire;
			DateTime documentLibraryProtectionExpireDate = val.DocumentLibraryProtectionExpireDate;
			if (flag3 && irmExpire)
			{
				DateTime today = DateTime.Today;
				if (today > documentLibraryProtectionExpireDate)
				{
					flag3 = false;
				}
			}
			DtcExpire.DatePickerJavaScriptUrl = "/" + SPUtility.ContextLayoutsFolder + "/DatePicker.js";
			DtcExpire.SelectedDate = documentLibraryProtectionExpireDate;
			((CheckBox)(object)ChkExpire).Checked = irmExpire;
		}
		((CheckBox)(object)ChkWacTemplate).Checked = true;
		((CheckBox)(object)ChkWac).Checked = true;
		((CheckBox)(object)ChkRejectTemplate).Checked = true;
		((CheckBox)(object)ChkReject).Checked = true;
		if (!flag3)
		{
			RadIRMNone.Checked = true;
			return;
		}
		string templateId = val.TemplateId;
		if (!string.IsNullOrEmpty(templateId))
		{
			RadIRMTemplate.Checked = true;
			if (flag2)
			{
				TemplateDropDown.ClearSelection();
				ListItem listItem5 = TemplateDropDown.Items.FindByValue(templateId);
				if (listItem5 != null)
				{
					TemplateDropDown.Items.FindByValue(templateId).Selected = true;
				}
				else
				{
					ULS.SendTraceTag(16848210u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_IRM, (ULSTraceLevel)100, "rms.aspx:  Cannot find an existing template.");
					TemplateDropDown.Items[0].Attributes.Add("description", SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_template_not_found_description", new object[0])));
					TemplateDropDown.SelectedIndex = 0;
				}
			}
			if (!isFileLevel)
			{
				((CheckBox)(object)ChkRejectTemplate).Checked = !spList.IrmReject;
			}
			((CheckBox)(object)ChkWacTemplate).Checked = !val.DisableDocumentBrowserView;
			return;
		}
		RadIRMCustom.Checked = true;
		((CheckBox)(object)ChkPrint).Checked = val.AllowPrint;
		((CheckBox)(object)ChkVBA).Checked = val.AllowScript;
		((TextBox)(object)TxtTitle).Text = val.PolicyTitle;
		((TextBox)(object)TxtDescription).Text = val.PolicyDescription;
		if (!isFileLevel)
		{
			((CheckBox)(object)ChkReject).Checked = !spList.IrmReject;
		}
		((CheckBox)(object)ChkWac).Checked = !val.DisableDocumentBrowserView;
		((CheckBox)(object)ChkWriteCopy).Checked = val.AllowWriteCopy;
		((CheckBox)(object)ChkGroupProtection).Checked = val.EnableGroupProtection;
		PickerGroupName.InitialUserAccounts = val.GroupName;
		((CheckBox)(object)ChkLicenseCacheExpire).Checked = val.EnableLicenseCacheExpire;
		((TextBox)(object)TxtLicenseCacheExpire).Text = val.LicenseCacheExpireDays.ToString();
		((CheckBox)(object)ChkOffline).Checked = val.EnableDocumentAccessExpire;
		((TextBox)(object)TxtOffline).Text = val.DocumentAccessExpireDays.ToString();
	}

	protected void OnValidateTemplateID(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		if (RadIRMTemplate.Checked)
		{
			string selectedValue = TemplateDropDown.SelectedValue;
			ListItem listItem = TemplateDropDown.Items.FindByValue(selectedValue);
			if (listItem == null)
			{
				e.IsValid = false;
			}
		}
	}

	protected void OnValidatePolicyTitle(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		if (RadIRMCustom.Checked)
		{
			e.IsValid = SPInformationRightsManagementSettingsCommon.IsTitleCharacterValid(((TextBox)(object)TxtTitle).Text);
		}
	}

	protected void OnValidatePolicyTitleNotEmpty(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		if (RadIRMCustom.Checked)
		{
			e.IsValid = !string.IsNullOrEmpty(((TextBox)(object)TxtTitle).Text.Trim());
		}
	}

	protected void OnValidatePolicyDescriptionNotEmpty(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		if (RadIRMCustom.Checked)
		{
			e.IsValid = !string.IsNullOrEmpty(((TextBox)(object)TxtDescription).Text.Trim());
		}
	}

	protected void OnValidatePolicyDescription(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		if (RadIRMCustom.Checked)
		{
			e.IsValid = SPInformationRightsManagementSettingsCommon.IsDescriptionCharacterValid(((TextBox)(object)TxtDescription).Text);
		}
	}

	protected void OnValidateDocumentAccessExpireDays(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		bool flag = RadIRMCustom.Checked;
		bool flag2 = ((CheckBox)(object)ChkOffline).Checked;
		if (flag && flag2)
		{
			e.IsValid = IsDocumentAccessExpireDaysValid();
		}
	}

	protected void OnValidateLicenseCacheDays(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		bool flag = RadIRMCustom.Checked;
		bool flag2 = ((CheckBox)(object)ChkLicenseCacheExpire).Checked;
		if (flag && flag2)
		{
			e.IsValid = IsLicenseCacheExpireDaysValid();
		}
	}

	protected void OnValidateGroupName(object sender, ServerValidateEventArgs e)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		e.IsValid = true;
		bool flag = RadIRMCustom.Checked;
		bool flag2 = ((CheckBox)(object)ChkGroupProtection).Checked;
		if (!flag || !flag2)
		{
			return;
		}
		PickerGroupName.ValidationEnabled = true;
		PickerGroupName.Validate();
		if (!PickerGroupName.IsValid)
		{
			e.IsValid = false;
		}
		else if (PickerGroupName.ResolvedEntities.Count == 1)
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
	}

	protected void OnValidateProtectionExpire(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = true;
		bool flag = RadIRMCustom.Checked;
		bool flag2 = ((CheckBox)(object)ChkExpire).Checked;
		if (flag && flag2 && DtcExpire.IsValid)
		{
			e.IsValid = DtcExpire.HasSelectedDate;
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		if (((Page)(object)this).IsValid)
		{
			SubBtnSubmit();
		}
	}

	private void SubBtnSubmit()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPInformationRightsManagementSettingsCommon val = ((!isFileLevel) ? new SPInformationRightsManagementSettingsCommon(spList) : new SPInformationRightsManagementSettingsCommon(spFile, false));
		bool flag = RadIRMCustom.Checked || RadIRMTemplate.Checked;
		if (!flag)
		{
			ResetAllIrmSettings(val);
		}
		else
		{
			val.Reset();
			if (RadIRMTemplate.Checked)
			{
				if (isFileLevel)
				{
					spFile.IrmEnabled = flag;
				}
				else
				{
					spList.IrmEnabled = flag;
					spList.IrmReject = !((CheckBox)(object)ChkRejectTemplate).Checked;
				}
				val.TemplateId = TemplateDropDown.SelectedValue;
				val.DisableDocumentBrowserView = !((CheckBox)(object)ChkWacTemplate).Checked;
			}
			else
			{
				if (isFileLevel)
				{
					spFile.IrmEnabled = flag;
				}
				else
				{
					bool flag2 = ((CheckBox)(object)ChkExpire).Checked;
					spList.IrmEnabled = flag;
					spList.IrmExpire = flag2;
					spList.IrmReject = !((CheckBox)(object)ChkReject).Checked;
					if (flag2)
					{
						val.DocumentLibraryProtectionExpireDate = DtcExpire.SelectedDate;
					}
				}
				val.PolicyTitle = ((TextBox)(object)TxtTitle).Text;
				val.PolicyDescription = ((TextBox)(object)TxtDescription).Text;
				val.DisableDocumentBrowserView = !((CheckBox)(object)ChkWac).Checked;
				val.AllowPrint = ((CheckBox)(object)ChkPrint).Checked;
				val.AllowScript = ((CheckBox)(object)ChkVBA).Checked;
				val.AllowWriteCopy = ((CheckBox)(object)ChkWriteCopy).Checked;
				if (val.EnableDocumentAccessExpire = ((CheckBox)(object)ChkOffline).Checked)
				{
					val.DocumentAccessExpireDays = documentAccessExpireDays;
				}
				if (val.EnableLicenseCacheExpire = ((CheckBox)(object)ChkLicenseCacheExpire).Checked)
				{
					val.LicenseCacheExpireDays = licenseCacheExpireDays;
				}
				if (val.EnableGroupProtection = ((CheckBox)(object)ChkGroupProtection).Checked)
				{
					val.GroupName = groupName;
				}
			}
		}
		val.Update();
		if (isFileLevel)
		{
			spFile.Update();
		}
		else
		{
			spList.SearchVersion += 1;
			spList.Update();
		}
		if (SPContext.Current != null && SPContext.Current.IsPopUI)
		{
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			string text = SPUtility.GetWebLayoutsFolder(spWeb) + "listedit.aspx?List={" + spList.ID.ToString().ToUpper(CultureInfo.InvariantCulture) + "}";
			SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}

	private bool IsDocumentAccessExpireDaysValid()
	{
		string text = ((TextBox)(object)TxtOffline).Text;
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
		string text = ((TextBox)(object)TxtLicenseCacheExpire).Text;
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

	private void ResetAllIrmSettings(SPInformationRightsManagementSettingsCommon irmSettingsCommon)
	{
		if (isFileLevel)
		{
			spFile.IrmEnabled = false;
		}
		else
		{
			spList.IrmEnabled = false;
			spList.IrmExpire = false;
			spList.IrmReject = false;
		}
		irmSettingsCommon.Reset();
	}

	private void TurnOffEditing()
	{
		RadIRMNone.Visible = false;
		RadIRMTemplate.Visible = false;
		RadIRMCustom.Visible = false;
		((Control)(object)ButtonSectionOKCancel).Visible = false;
		((Control)(object)ButtonSectionClose).Visible = true;
		CustomSettingsPanel.Enabled = false;
		TemplateSettingPanel.Enabled = false;
	}

	private void PrepareUIForFile(SPFile file)
	{
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Invalid comparison between Unknown and I4
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Invalid comparison between Unknown and I4
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Invalid comparison between Unknown and I4
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Invalid comparison between Unknown and I4
		((Control)(object)ChkReject).Visible = false;
		((Control)(object)ChkRejectTemplate).Visible = false;
		IRMExpireDIV.Visible = false;
		LiteralPageTitle.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_file_dialog_title", new object[0]));
		RMSTitleText.LabelText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_policy_title_label_file", new object[0]));
		RMSDescriptionText.LabelText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_policy_description_label_file", new object[0]));
		ChkWac.LabelText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_wac_file", new object[0]));
		ChkWacTemplate.LabelText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_wac_file", new object[0]));
		ChkPrint.LabelText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_print_file", new object[0]));
		ChkWriteCopy.LabelText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_writecopy_file", new object[0]));
		ChkOffline.LabelText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_offline_file", new object[0]));
		ChkGroupProtection.LabelText = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_group_protection_file", new object[0]));
		((WebControl)(object)TxtTitle).ToolTip = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_policy_title_tooltip_file", new object[0]));
		((WebControl)(object)TxtDescription).ToolTip = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_policy_description_tooltip_file", new object[0]));
		((WebControl)(object)TxtLicenseCacheExpire).ToolTip = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_license_cache_expire_tooltip_file", new object[0]));
		((WebControl)(object)TxtLicenseCacheExpire).ToolTip = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("rms_group_protection_tooltip_file", new object[0]));
		SPEffectiveInformationRightsManagementSettings effectiveInformationRightsManagementSettings = file.EffectiveInformationRightsManagementSettings;
		if (effectiveInformationRightsManagementSettings == null)
		{
			return;
		}
		SPEffectiveInformationRightsManagementSettingsSource settingSource = effectiveInformationRightsManagementSettings.SettingSource;
		if ((int)settingSource != 3 && (int)settingSource != 2)
		{
			return;
		}
		TurnOffEditing();
		if ((int)settingSource == 3)
		{
			if (!string.IsNullOrEmpty(effectiveInformationRightsManagementSettings.TemplateId))
			{
				PlaceHolderFileProtectedByDLPTemplate.Visible = true;
				TemplateSettingPanel.Style["display"] = "";
			}
			else
			{
				PlaceHolderFileProtectedByDLPCustom.Visible = true;
				CustomSettingsPanel.Style["display"] = "";
			}
		}
		else if ((int)settingSource == 2)
		{
			if (!string.IsNullOrEmpty(effectiveInformationRightsManagementSettings.TemplateId))
			{
				PlaceHolderFileProtectedByLibraryTemplate.Visible = true;
				TemplateSettingPanel.Style["display"] = "";
			}
			else
			{
				PlaceHolderFileProtectedByLibraryCustomSettings.Visible = true;
				CustomSettingsPanel.Style["display"] = "";
			}
		}
	}
}

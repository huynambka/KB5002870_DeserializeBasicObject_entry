using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

public class DocumentRouterSettingsPage : LayoutsPageBase
{
	protected RadioButton sharepointVersioningRadioButton;

	protected RadioButton appendUniqueCharsRadioButton;

	protected PeopleEditor routerOwnerSelector;

	protected CheckBox emailForProblemsCheckBox;

	protected CheckBox emailForStaleContentCheckBox;

	protected CheckBox savePropsCheckBox;

	protected CheckBox crossRoutingCheckBox;

	protected Literal webServiceUrlLiteral;

	protected Literal emailAddressLiteral;

	protected Literal emailSettingsLiteral;

	protected Literal pageDescriptionLiteral;

	protected TextBox daysToWaitTextBox;

	protected CheckBox cbEnableAutoFolder;

	protected TextBox textboxMaxItemsCount;

	protected TextBox textboxAutoFolderNameFormat;

	protected HtmlGenericControl folderNameFormatValidation;

	protected HtmlGenericControl daysValidation;

	protected CheckBox enforceRoutingCheckBox;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1073741824;

	protected override void OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			cbEnableAutoFolder.Attributes.Add("onclick", "ToggleAutoPartition()");
			textboxAutoFolderNameFormat.Text = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRouterSettings_AutoFolder_DefaultFolderName, CultureInfo.CurrentUICulture);
			folderNameFormatValidation.InnerText = string.Empty;
			routerOwnerSelector.SelectionSet = "User,SecGroup,SPGroup";
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(SPContext.Current.Web);
			if (ecmDocumentRoutingWeb.Versioning == EcmDocumentRoutingWeb.EcmDocumentRouterVersioningOptions.UseSharePointVersioning)
			{
				sharepointVersioningRadioButton.Checked = true;
			}
			else
			{
				appendUniqueCharsRadioButton.Checked = true;
			}
			DocumentRouterAutoFolderSettings autoFolderSettings = ecmDocumentRoutingWeb.AutoFolderSettings;
			routerOwnerSelector.CommaSeparatedAccounts = ecmDocumentRoutingWeb.RouterOwners;
			SPWebApplication webApplication = SPContext.Current.Site.WebApplication;
			bool enabled = (SPPersistedObject)(object)webApplication.OutboundMailServiceInstance != (SPPersistedObject)null;
			emailForProblemsCheckBox.Enabled = enabled;
			emailForStaleContentCheckBox.Enabled = enabled;
			daysToWaitTextBox.Enabled = enabled;
			emailForProblemsCheckBox.Checked = ecmDocumentRoutingWeb.EmailOwnerWhenProblemsExist;
			emailForStaleContentCheckBox.Checked = ecmDocumentRoutingWeb.EmailOwnerWhenContentStale;
			webServiceUrlLiteral.Text = SPHttpUtility.HtmlEncode(ecmDocumentRoutingWeb.WebServiceUrl);
			emailAddressLiteral.Text = SPHttpUtility.HtmlEncode(ecmDocumentRoutingWeb.RoutingWebEmailAddress);
			string empty = string.Empty;
			if (ecmDocumentRoutingWeb.SubmittedEmailRecordsList != null)
			{
				empty = SPUrlUtility.CombineUrl(SPContext.Current.Web.ServerRelativeUrl, SPUtility.ContextLayoutsFolder) + string.Format(CultureInfo.InvariantCulture, "/EmailSettings.aspx?List={0}&Source={1}", new object[2]
				{
					SPHttpUtility.UrlKeyValueEncode(ecmDocumentRoutingWeb.SubmittedEmailRecordsList.ID),
					SPHttpUtility.UrlKeyValueEncode("Documentroutersettings.aspx" + CommonUtility.CurrentUri.Query)
				});
				emailSettingsLiteral.Text = SPHttpUtility.NoEncode("<a href=\"" + empty + "\">" + SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RouterSettings_ConfigureIncomingEmail, CultureInfo.CurrentUICulture)) + "</a>");
			}
			else
			{
				emailSettingsLiteral.Visible = false;
			}
			string serverRelativeUrl = EcmCommonUrls.GetServerRelativeUrl(SPContext.Current.Web, EcmCommonUrls.Id.RoutingRules);
			string format = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.RouterSettings_PageDescriptionWithLink, CultureInfo.CurrentUICulture));
			pageDescriptionLiteral.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, format, new object[2]
			{
				"<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(serverRelativeUrl, false)) + "\">",
				"</a>"
			}));
			daysToWaitTextBox.Text = ecmDocumentRoutingWeb.StaleContentTimeLimitInDays.ToString(CultureInfo.InvariantCulture);
			savePropsCheckBox.Checked = ecmDocumentRoutingWeb.SaveAuditLogs;
			crossRoutingCheckBox.Checked = ecmDocumentRoutingWeb.EnableCrossSiteRouting;
			cbEnableAutoFolder.Checked = autoFolderSettings.Enabled;
			enforceRoutingCheckBox.Checked = ecmDocumentRoutingWeb.EnforceRouting;
			if (!string.IsNullOrEmpty(autoFolderSettings.AutoFolderFolderNameFormat))
			{
				textboxAutoFolderNameFormat.Text = autoFolderSettings.AutoFolderFolderNameFormat;
			}
			textboxMaxItemsCount.Text = autoFolderSettings.MaxFolderItems.ToString(CultureInfo.CurrentCulture);
		}
		daysValidation.InnerText = string.Empty;
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void ButtonOkUpdateSettings_Click(object sender, EventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "ErrorSecurityValidationFailed"));
		}
		if (!((Page)this).IsValid)
		{
			return;
		}
		bool allFieldsValid = true;
		CommonUtilities.RunWithElevatedSiteAndWebEx(SPContext.Current.Site, SPContext.Current.Web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewUserToken)
		{
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(elevatedWeb);
			string routerOwners = ecmDocumentRoutingWeb.RouterOwners;
			if (sharepointVersioningRadioButton.Checked)
			{
				ecmDocumentRoutingWeb.Versioning = EcmDocumentRoutingWeb.EcmDocumentRouterVersioningOptions.UseSharePointVersioning;
			}
			else
			{
				ecmDocumentRoutingWeb.Versioning = EcmDocumentRoutingWeb.EcmDocumentRouterVersioningOptions.AppendUniqueSuffixes;
			}
			ecmDocumentRoutingWeb.RouterOwners = routerOwnerSelector.CommaSeparatedAccounts;
			if (string.Compare(routerOwners, ecmDocumentRoutingWeb.RouterOwners, StringComparison.OrdinalIgnoreCase) != 0)
			{
				UpdateRulesListOwners(routerOwners, ((EntityEditor)routerOwnerSelector).ResolvedEntities, ecmDocumentRoutingWeb.RoutingRuleList, elevatedWeb);
			}
			ecmDocumentRoutingWeb.EmailOwnerWhenProblemsExist = emailForProblemsCheckBox.Checked;
			ecmDocumentRoutingWeb.EmailOwnerWhenContentStale = emailForStaleContentCheckBox.Checked;
			ecmDocumentRoutingWeb.EnableCrossSiteRouting = crossRoutingCheckBox.Checked;
			ecmDocumentRoutingWeb.EnforceRouting = enforceRoutingCheckBox.Checked;
			ecmDocumentRoutingWeb.SaveAuditLogs = savePropsCheckBox.Checked;
			if (int.TryParse(daysToWaitTextBox.Text, out var result))
			{
				if (result < 1)
				{
					allFieldsValid = false;
					daysValidation.InnerText = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingSettings_ErrorMessage_InvalidInteger, CultureInfo.CurrentUICulture);
				}
				else
				{
					ecmDocumentRoutingWeb.StaleContentTimeLimitInDays = result;
				}
			}
			else
			{
				allFieldsValid = false;
				daysValidation.InnerText = PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingSettings_ErrorMessage_InvalidInteger, CultureInfo.CurrentUICulture);
			}
			DocumentRouterAutoFolderSettings autoFolderSettings = ecmDocumentRoutingWeb.AutoFolderSettings;
			folderNameFormatValidation.InnerText = string.Empty;
			if (cbEnableAutoFolder.Checked)
			{
				if (int.TryParse(textboxMaxItemsCount.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var result2) && result2 > 0)
				{
					autoFolderSettings.MaxFolderItems = result2;
					string autoFolderFolderNameFormat = textboxAutoFolderNameFormat.Text.Trim();
					string text = IsValidFolderName();
					if (string.IsNullOrEmpty(text))
					{
						autoFolderSettings.AutoFolderFolderNameFormat = autoFolderFolderNameFormat;
					}
					else
					{
						allFieldsValid = false;
						folderNameFormatValidation.InnerHtml = "<br/>" + text;
					}
				}
				else
				{
					allFieldsValid = false;
					folderNameFormatValidation.InnerHtml = "<br/>" + SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingSettings_ErrorMessage_InvalidInteger, CultureInfo.CurrentUICulture));
				}
			}
			autoFolderSettings.Enabled = cbEnableAutoFolder.Checked;
			if (allFieldsValid)
			{
				ecmDocumentRoutingWeb.Update();
				SPUtility.Redirect("Settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
			}
		});
	}

	private static void UpdateRulesListOwners(string commaSeparatedPreviousOwners, ArrayList resolvedEntities, SPList rulesList, SPWeb routingWeb)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		if (rulesList == null || routingWeb == null)
		{
			return;
		}
		SPRoleDefinition byType = routingWeb.RoleDefinitions.GetByType((SPRoleType)5);
		Dictionary<string, SPRoleAssignment> dictionary = new Dictionary<string, SPRoleAssignment>();
		int num = ((routingWeb.AssociatedOwnerGroup != null) ? ((SPMember)routingWeb.AssociatedOwnerGroup).ID : (-1));
		List<string> list = (string.IsNullOrEmpty(commaSeparatedPreviousOwners) ? null : new List<string>(commaSeparatedPreviousOwners.Split(',')));
		foreach (SPRoleAssignment item in (SPBaseCollection)((SPSecurableObject)rulesList).RoleAssignments)
		{
			SPRoleAssignment val = item;
			string empty = string.Empty;
			SPPrincipal member = val.Member;
			SPUser val2 = (SPUser)(object)((member is SPUser) ? member : null);
			if (val2 == null)
			{
				SPPrincipal member2 = val.Member;
				SPGroup val3 = (SPGroup)(object)((member2 is SPGroup) ? member2 : null);
				empty = ((SPPrincipal)val3).Name;
			}
			else
			{
				empty = ((SPPrincipal)val2).LoginName;
			}
			if (!string.IsNullOrEmpty(empty) && !dictionary.ContainsKey(empty))
			{
				dictionary.Add(empty, val);
			}
		}
		if (resolvedEntities != null && resolvedEntities.Count > 0)
		{
			foreach (PickerEntity resolvedEntity in resolvedEntities)
			{
				PickerEntity val4 = resolvedEntity;
				if (string.IsNullOrEmpty(val4.Key))
				{
					continue;
				}
				if (!dictionary.ContainsKey(val4.Key))
				{
					AddOwnerToRulesList(val4, byType, rulesList, routingWeb);
					continue;
				}
				SPRoleAssignment val5 = dictionary[val4.Key];
				if (!val5.RoleDefinitionBindings.Contains(byType))
				{
					val5.RoleDefinitionBindings.Add(byType);
					val5.Update();
				}
				if (list != null && list.Count > 0)
				{
					list.Remove(val4.Key);
				}
			}
		}
		if (list == null || list.Count <= 0)
		{
			return;
		}
		foreach (string item2 in list)
		{
			if (dictionary.ContainsKey(item2))
			{
				SPPrincipal member3 = dictionary[item2].Member;
				if (((SPMember)member3).ID != num)
				{
					((SPSecurableObject)rulesList).RoleAssignments.Remove(member3);
				}
			}
		}
	}

	private static void AddOwnerToRulesList(PickerEntity ro, SPRoleDefinition roleDef, SPList rulesList, SPWeb routingWeb)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		if (ro != null && roleDef != null && rulesList != null && routingWeb != null)
		{
			SPRoleAssignment val = null;
			val = (ro.EntityData.ContainsKey(PeopleEditorEntityDataKeys.SharePointGroupId) ? new SPRoleAssignment((SPPrincipal)(object)routingWeb.SiteGroups[ro.Key]) : ((!ro.EntityData.ContainsKey(PeopleEditorEntityDataKeys.UserId)) ? new SPRoleAssignment(ro.Key, (string)ro.EntityData[PeopleEditorEntityDataKeys.Email], ro.DisplayText, string.Empty) : new SPRoleAssignment((SPPrincipal)(object)routingWeb.SiteUsers[ro.Key])));
			Utility.SetSecurablePermissions((SPSecurableObject)(object)rulesList, val, roleDef, inheritPerms: false);
		}
	}

	private string IsValidFolderName()
	{
		if (!cbEnableAutoFolder.Checked)
		{
			return string.Empty;
		}
		string result = string.Empty;
		string text = textboxAutoFolderNameFormat.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			result = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingRules_ErrorMessage_FolderFormatBlank, CultureInfo.CurrentUICulture));
		}
		else if (text.IndexOf("%1", StringComparison.OrdinalIgnoreCase) < 0)
		{
			result = SPHttpUtility.HtmlEncode(PolicyResourceManager.GetString(PolicyResourceManager.Ids.DocumentRoutingSettings_ErrorMessage_InvalidFolderNameFormat, CultureInfo.CurrentUICulture));
		}
		else
		{
			string folderName = text.Replace("%1", "VALID");
			if (!Utility.IsValidFolderName(folderName, allowPoundPercent: false))
			{
				result = SPHttpUtility.HtmlEncode(Utility.GetSharePointResourceString("InvalidFileOrFolderName", text));
			}
		}
		return result;
	}
}

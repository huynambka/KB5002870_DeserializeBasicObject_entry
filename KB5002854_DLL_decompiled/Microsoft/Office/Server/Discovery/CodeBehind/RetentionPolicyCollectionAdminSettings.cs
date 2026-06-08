using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.SiteRetention.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class RetentionPolicyCollectionAdminSettings : RetentionPolicyAdminSettingsBase
{
	protected const string SelectedRowClass = "retention-settingsActiveRow";

	protected const string RowClass = "retention-settingsRow";

	protected const string PolicyClickedEvent = "PolicyClicked";

	protected HtmlGenericControl policyTitle;

	protected HtmlGenericControl retentionMainContainer;

	protected HtmlTable policyTable;

	protected HtmlTable tasksTable;

	protected HtmlTableCell policyDetails;

	protected Button btnSave;

	protected Button btnCancel;

	protected Label errorMessage;

	protected Literal rulesListHeader;

	protected override Control Container => retentionMainContainer;

	protected override void OnPolicyStoreProxyLoaded()
	{
		policyDetails.Visible = true;
		PolicyDefinitionConfig policyDefinitionConfig = policyDefinitions.First();
		if (((Page)(object)this).Request["__EVENTTARGET"] == "PolicyClicked")
		{
			string clickedPolicyId = ((Page)(object)this).Request["__EVENTARGUMENT"];
			policyDefinitionConfig = policyDefinitions.First((PolicyDefinitionConfig pd) => pd.Identity.ToString() == clickedPolicyId);
		}
		foreach (PolicyDefinitionConfig policyDefinition in policyDefinitions)
		{
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			Guid identity = policyDefinition.Identity;
			Guid? defaultPolicyDefinitionConfigId = policyAssociation.DefaultPolicyDefinitionConfigId;
			bool flag = identity == defaultPolicyDefinitionConfigId;
			if (policyDefinition != policyDefinitionConfig)
			{
				htmlTableRow.Attributes["onclick"] = string.Concat("__doPostBack(\"PolicyClicked\", \"", policyDefinition.Identity, "\")");
			}
			htmlTableRow.Attributes["class"] = ((policyDefinition.Identity == policyDefinitionConfig.Identity) ? "retention-settingsActiveRow" : "retention-settingsRow");
			htmlTableRow.Cells.Add(CreatePolicyCell(policyDefinition.Name));
			htmlTableRow.Cells.Add(CreatePolicyCell(policyDefinition.Description));
			htmlTableRow.Cells.Add(CreatePolicyCell(policyDefinition.WhenChangedUTC.HasValue ? policyDefinition.WhenChangedUTC.Value.ToString("g", CultureInfo.CurrentCulture) : "", noBreak: true));
			htmlTableRow.Cells.Add(CreatePolicyCell(flag ? RetentionTableViewerData.YesText : ""));
			policyTable.Rows.Add(htmlTableRow);
		}
		policyTitle.InnerText = policyDefinitionConfig.Name;
		FillTasks(policyDefinitionConfig);
		if (!policyAssociation.AllowOverride)
		{
			errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsPolicyIsMandatory;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
	}

	private static HtmlTableCell CreatePolicyCell(string text, bool noBreak = false)
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.Attributes["class"] = "ms-vb2" + (noBreak ? " ms-noWrap" : "");
		htmlTableCell.InnerText = SPHttpUtility.HtmlEncode(text);
		return htmlTableCell;
	}

	private void FillTasks(PolicyDefinitionConfig selectedPolicy)
	{
		IEnumerable<SPPolicyRule> policyRules = policyStoreProxy.GetPolicyRules(selectedPolicy.Identity);
		if (policyRules == null || !policyRules.Any())
		{
			rulesListHeader.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsPolicyNoRules;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			return;
		}
		foreach (SPPolicyRule item in policyRules)
		{
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			htmlTableRow.Cells.Add(CreateRuleCell(item.Rule.Name));
			htmlTableRow.Cells.Add(CreateRuleCell(RetentionTableViewerData.GetDisplayActionName(item.Rule)));
			htmlTableRow.Cells.Add(CreateRuleCell(RetentionTableViewerData.GetDisplayTriggerName(item.Rule)));
			tasksTable.Rows.Add(htmlTableRow);
		}
	}

	private static HtmlTableCell CreateRuleCell(string text)
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerText = SPHttpUtility.HtmlEncode(text);
		HtmlTableCell htmlTableCell2 = htmlTableCell;
		htmlTableCell2.Attributes["class"] = "ms-vb2";
		return htmlTableCell2;
	}
}

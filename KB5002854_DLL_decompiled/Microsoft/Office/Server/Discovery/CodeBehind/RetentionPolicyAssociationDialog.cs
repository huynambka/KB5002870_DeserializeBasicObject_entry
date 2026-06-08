using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class RetentionPolicyAssociationDialog : LayoutsPageBase
{
	private const string DefaultRadioGroupName = "DefaultGroup";

	private const string PolicyDefintionIdAttributeId = "Pd_ID";

	private const string PolicyDefinitionNameAttributeId = "Pd_Name";

	private const string PolicyDefinitionDescriptionAttributeId = "Pd_Description";

	private const string PolicyDefinitionQueryStringIdsSelected = "Ids";

	private const string PolicyDefinitionQueryStringDefaultId = "Def";

	private const char PolicyDefinitionIdsDelimiter = ',';

	protected PlaceHolder policyDefinitions;

	protected Button saveButton;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		string text = ((Page)this).Request.QueryString["Ids"];
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(',');
			string[] array2 = array;
			foreach (string key in array2)
			{
				dictionary[key] = true;
			}
		}
		string text2 = ((Page)this).Request.QueryString["Def"];
		Table table = new Table();
		table.CssClass = "retention-associationTable";
		policyDefinitions.Controls.Add(table);
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		table.Controls.Add(tableHeaderRow);
		AddHeaderCell(tableHeaderRow, SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationSelectHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		AddHeaderCell(tableHeaderRow, SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationNameHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		AddHeaderCell(tableHeaderRow, SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationDescriptionHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		AddHeaderCell(tableHeaderRow, SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationDefaultHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		SPPolicyStore sPPolicyStore = new SPPolicyStore(SPContext.Current.Web);
		List<SPPolicyDefinition> list = sPPolicyStore.GetPolicyDefinitions(PolicyScenario.Retention, PolicySource.Local);
		if (list != null && list.Count > 0)
		{
			foreach (SPPolicyDefinition item in list)
			{
				TableRow tableRow = new TableRow();
				tableRow.Attributes["Pd_ID"] = item.Identity.ToString();
				tableRow.Attributes["Pd_Name"] = SPHttpUtility.HtmlEncode(item.Name);
				tableRow.Attributes["Pd_Description"] = SPHttpUtility.HtmlEncode(item.Description);
				table.Controls.Add(tableRow);
				TableCell tableCell = CreateCell();
				tableRow.Controls.Add(tableCell);
				CheckBox checkBox = new CheckBox();
				if (dictionary.ContainsKey(item.Identity.ToString()))
				{
					checkBox.Checked = true;
				}
				tableCell.Controls.Add(checkBox);
				TableCell tableCell2 = CreateCell();
				tableRow.Controls.Add(tableCell2);
				Label label = new Label();
				label.Text = SPHttpUtility.HtmlEncode(item.Name);
				tableCell2.Controls.Add(label);
				TableCell tableCell3 = CreateCell();
				tableRow.Controls.Add(tableCell3);
				Label label2 = new Label();
				label2.Text = SPHttpUtility.HtmlEncode(item.Description);
				tableCell3.Controls.Add(label2);
				TableCell tableCell4 = CreateCell();
				tableRow.Controls.Add(tableCell4);
				RadioButton radioButton = new RadioButton();
				if (text2.Equals(item.Identity.ToString()))
				{
					radioButton.Checked = true;
				}
				radioButton.GroupName = "DefaultGroup";
				tableCell4.Controls.Add(radioButton);
				radioButton.Attributes["onclick"] = "document.getElementById('" + checkBox.ClientID + "').checked = 'true'";
				checkBox.Attributes["onclick"] = "SiteRetention.RetentionPolicyDefinition.handlePolicySelectionClick(this, '" + radioButton.ClientID + "')";
			}
		}
		else
		{
			policyDefinitions.Controls.Add(new HtmlGenericControl("p")
			{
				InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationNoPolicies;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)
			});
		}
		saveButton.OnClientClick = "SiteRetention.RetentionPolicyDefinition.saveAndClosePolicyAssociationDialog('" + table.ClientID + "'); return false;";
		saveButton.UseSubmitBehavior = false;
	}

	private static TableCell CreateCell()
	{
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-vb2";
		return tableCell;
	}

	private static void AddHeaderCell(TableRow headerRow, string text)
	{
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.Text = text;
		tableHeaderCell.CssClass = "ms-vh2";
		headerRow.Controls.Add(tableHeaderCell);
	}
}

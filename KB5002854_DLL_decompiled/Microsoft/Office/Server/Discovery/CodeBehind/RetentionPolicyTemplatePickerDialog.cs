using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class RetentionPolicyTemplatePickerDialog : LayoutsPageBase
{
	private const string MySiteTemplateName = "SPSMSITEHOST#0";

	protected HtmlButton saveButton;

	protected TemplatePicker templatePickerControl;

	protected string dialogResult = "";

	protected Label errorMessage;

	protected RadioButton radioChooseTemplate;

	public static readonly string MySiteTemplateTitle = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionTemplatePickerMySiteTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	public static readonly string MySiteTemplateDescription = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionTemplatePickerMySiteDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		saveButton.ServerClick += saveButton_Click;
	}

	private void saveButton_Click(object sender, EventArgs e)
	{
		ScopeDescription selectedTemplate = GetSelectedTemplate();
		if (selectedTemplate.name == "SPSMSITEHOST#0")
		{
			errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionTemplatePickerBadTemplateSelectedError;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
		else if (!IsNewAssignment(selectedTemplate.name))
		{
			errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionTemplatePickerAlreadyHasAssignmentError;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
		else
		{
			CloseDialogAndReturnTemlate(CommonUtilities.ToJson<ScopeDescription>(selectedTemplate));
		}
	}

	private ScopeDescription GetSelectedTemplate()
	{
		if (!radioChooseTemplate.Checked)
		{
			ScopeDescription scopeDescription = new ScopeDescription();
			scopeDescription.description = MySiteTemplateDescription;
			scopeDescription.name = "All";
			scopeDescription.title = MySiteTemplateTitle;
			return scopeDescription;
		}
		string selectedWebTemplate = templatePickerControl.SelectedWebTemplate;
		SPWebTemplate val = SPContext.Current.Web.Site.GetWebTemplates(SPContext.Current.Web.Language)[selectedWebTemplate];
		if (val == null)
		{
			throw new InvalidOperationException("Template not found: " + selectedWebTemplate);
		}
		ScopeDescription scopeDescription2 = new ScopeDescription();
		scopeDescription2.description = val.Description;
		scopeDescription2.name = selectedWebTemplate;
		scopeDescription2.title = val.Title;
		return scopeDescription2;
	}

	private static bool IsNewAssignment(string templateKey)
	{
		using SPPolicyStore sPPolicyStore = new SPPolicyStore(SPContext.Current.Web);
		if (templateKey == "All")
		{
			List<PolicyAssociationConfig> associationsForScope = sPPolicyStore.GetAssociationsForScope(templateKey);
			if (associationsForScope != null)
			{
				return !associationsForScope.Exists((PolicyAssociationConfig association) => association.Workload == Workload.OneDriveForBusiness);
			}
			return true;
		}
		return sPPolicyStore.GetAssociationForContainer(templateKey) == null;
	}

	private void CloseDialogAndReturnTemlate(string templateObject)
	{
		((Page)this).Response.Clear();
		((Page)this).Response.Write("<script type=\"text/javascript\">frameElement.commonModalDialogClose(1, " + templateObject + ");</script>");
		((Page)this).Response.End();
	}
}

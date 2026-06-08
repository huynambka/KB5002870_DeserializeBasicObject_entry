using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.SiteRetention.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class DLPPolicyBinding : LayoutsPageBase
{
	protected TextBox descriptionTextBox;

	protected Literal dlgTitleLiteral;

	protected Literal windowTitleLiteral;

	protected Literal labelTitle;

	protected HtmlAnchor selectTemplateLink;

	protected HtmlGenericControl selectedTemplateDescription;

	protected HtmlGenericControl selectedTemplateTitle;

	protected HtmlInputHidden selectedTemplateName;

	protected HtmlInputHidden selectedTemplateTitleValue;

	protected HtmlInputHidden selectedTemplateDescriptionValue;

	protected Label errorMessage;

	protected Button btnSave;

	protected Button btnCancel;

	protected TableViewerControl tableViewer;

	private SPPolicyBinding m_policyBinding;

	private SPPolicyStore m_policyStore;

	private SPPolicyStore PolicyStore
	{
		get
		{
			if (m_policyStore == null)
			{
				m_policyStore = new SPPolicyStore(SPContext.Current.Web);
			}
			return m_policyStore;
		}
	}

	private SPPolicyBinding PolicyBinding
	{
		get
		{
			if (m_policyBinding == null)
			{
				if (int.TryParse(((Page)this).Request.QueryString["ID"], out var result))
				{
					m_policyBinding = (SPPolicyBinding)PolicyStore.GetPolicyBinding(result);
				}
				else
				{
					m_policyBinding = SPPolicyStore.CreatePolicyBinding();
				}
			}
			return m_policyBinding;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SetStaticLabels();
			if (!string.IsNullOrEmpty(PolicyBinding.Name))
			{
				Literal literal = dlgTitleLiteral;
				string text = (windowTitleLiteral.Text = SPHttpUtility.HtmlEncode(PolicyBinding.Name));
				literal.Text = text;
				SetTemplateData(PolicyBinding.Scope);
			}
		}
		selectedTemplateTitle.InnerText = SPHttpUtility.HtmlEncode(selectedTemplateTitleValue.Value);
		selectedTemplateDescription.InnerText = SPHttpUtility.HtmlEncode(selectedTemplateDescriptionValue.Value);
		selectTemplateLink.Visible = string.IsNullOrEmpty(selectedTemplateName.Value);
		btnSave.Click += btnSave_Click;
		btnCancel.Click += btnCancel_Click;
		tableViewer.Data = new DLPBindingTableViewerData(PolicyStore, PolicyBinding);
	}

	private void SetStaticLabels()
	{
		Literal literal = dlgTitleLiteral;
		string text = (windowTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionNewSiteCollectionAssociation;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		literal.Text = text;
		labelTitle.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteCollectionAssociationTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		selectedTemplateTitleValue.Value = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteCollectionAssociationNothingSelected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		selectTemplateLink.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteCollectionAssociationChooseCaption;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		selectTemplateLink.Attributes["onclick"] = "SiteRetention.DLPPolicyDefinition.selectSite(); return false;";
	}

	private void SetTemplateData(string scope)
	{
		if (string.IsNullOrEmpty(scope))
		{
			return;
		}
		if (scope == "All")
		{
			selectedTemplateTitleValue.Value = SPUtility.GetLocalizedString("$Resources:dlccore,AllSitesAssociation;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			selectedTemplateDescriptionValue.Value = SPUtility.GetLocalizedString("$Resources:dlccore,AllSitesAssociation;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			selectedTemplateName.Value = scope;
			return;
		}
		Uri siteUrl = SPContainerId.Create(scope).SiteUrl;
		if (siteUrl == null)
		{
			throw new InvalidOperationException(SPUtility.GetLocalizedString("$Resources:dlccore,DLPPolicyBindingSiteUrlExpected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + scope);
		}
		SPSite val = SPContext.Current.Site.WebApplication.Sites[siteUrl.ToString()];
		if (val == null)
		{
			throw new InvalidOperationException(SPUtility.GetLocalizedString("$Resources:dlccore,DLPPolicyBindingSiteNameNotFound;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + scope);
		}
		selectedTemplateTitleValue.Value = val.RootWeb.Title;
		selectedTemplateDescriptionValue.Value = val.Url;
		selectedTemplateName.Value = val.Url;
	}

	private string GetBindingScope()
	{
		if (selectedTemplateName.Value == "All")
		{
			return selectedTemplateName.Value;
		}
		SPSite val = SPContext.Current.Site.WebApplication.Sites[selectedTemplateName.Value];
		if (val == null)
		{
			return "";
		}
		return SPContainerId.CreateFromSite(val).ToString();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		CloseForm();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_0133: Expected O, but got Unknown
		PolicyBinding.Scope = GetBindingScope();
		if (string.IsNullOrEmpty(PolicyBinding.Scope))
		{
			errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationSiteScopeFieldRequired;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			return;
		}
		if (string.IsNullOrEmpty(selectedTemplateTitleValue.Value))
		{
			throw new InvalidOperationException(SPUtility.GetLocalizedString("$Resources:dlccore,DLPPolicyBindingSiteScopeNameAbsent;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		}
		DLPBindingTableViewerData dLPBindingTableViewerData = (DLPBindingTableViewerData)tableViewer.Data;
		if (!dLPBindingTableViewerData.PolicyDefinitionId.HasValue)
		{
			errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationNoPoliciesSelected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			return;
		}
		PolicyBinding.Name = selectedTemplateTitleValue.Value;
		PolicyBinding.PolicyDefinitionConfigId = dLPBindingTableViewerData.PolicyDefinitionId.Value;
		PolicyBinding.BindingType = PolicyBindingTypes.IndividualResource;
		PolicyBinding.IsExempt = false;
		PolicyBinding.Source = PolicySource.Local;
		PolicyBinding.Workload = Workload.SharePointOnPremises;
		PolicyBinding.Mode = Mode.Enforce;
		try
		{
			PolicyStore.UpdatePolicyBinding(PolicyBinding);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			errorMessage.Text = ((((Exception)(object)ex2).InnerException is SPException) ? ((Exception)(object)ex2).InnerException.Message : ((Exception)(object)ex2).Message);
			return;
		}
		CloseForm();
	}

	private void CloseForm()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    { SP.UI.ModalDialog.commonModalDialogClose(1, null); } \r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
		}
		else
		{
			SPUtility.Redirect(SPContext.Current.Web.Url, (SPRedirectFlags)17, ((Control)(object)this).Context);
		}
	}
}

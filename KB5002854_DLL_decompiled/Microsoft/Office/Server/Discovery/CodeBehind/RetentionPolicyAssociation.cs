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

public class RetentionPolicyAssociation : LayoutsPageBase
{
	private const int MaxPolicies = 50;

	protected TextBox descriptionTextBox;

	protected Literal dlgTitleLiteral;

	protected Literal windowTitleLiteral;

	protected Literal labelTitle;

	protected Literal literalIsMandatory;

	protected HtmlAnchor selectTemplateLink;

	protected HtmlGenericControl selectedTemplateDescription;

	protected HtmlGenericControl selectedTemplateTitle;

	protected HtmlInputHidden selectedTemplateName;

	protected HtmlInputHidden currentScope;

	protected HtmlInputHidden selectedTemplateTitleValue;

	protected HtmlInputHidden selectedTemplateDescriptionValue;

	protected Label errorMessage;

	protected CheckBox checkBoxMarkMandatory;

	protected Button btnSave;

	protected Button btnCancel;

	protected TableViewerControl tableViewer;

	private SPPolicyAssociation m_policyAssociation;

	private SPPolicyStore m_policyStore;

	private bool isNewAssociation;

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

	private SPPolicyAssociation PolicyAssociation
	{
		get
		{
			if (m_policyAssociation == null)
			{
				if (int.TryParse(((Page)this).Request.QueryString["ID"], out var result))
				{
					m_policyAssociation = PolicyStore.GetPolicyAssociation(result);
				}
				else
				{
					m_policyAssociation = SPPolicyStore.CreatePolicyAssociation();
					m_policyAssociation.AssociationType = GetAssociationTypeFromReferrer();
					m_policyAssociation.AllowOverride = true;
					m_policyAssociation.WhenCreatedUTC = DateTime.UtcNow;
					currentScope.Value = m_policyAssociation.AssociationType.ToString();
					isNewAssociation = true;
				}
			}
			return m_policyAssociation;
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
			checkBoxMarkMandatory.Checked = !PolicyAssociation.AllowOverride;
			if (!string.IsNullOrEmpty(PolicyAssociation.Name))
			{
				Literal literal = dlgTitleLiteral;
				string text = (windowTitleLiteral.Text = SPHttpUtility.HtmlEncode(PolicyAssociation.Name));
				literal.Text = text;
				SetTemplateData(PolicyAssociation.Scope);
			}
		}
		selectedTemplateTitle.InnerText = SPHttpUtility.HtmlEncode(selectedTemplateTitleValue.Value);
		selectedTemplateDescription.InnerText = SPHttpUtility.HtmlEncode(selectedTemplateDescriptionValue.Value);
		selectTemplateLink.Visible = string.IsNullOrEmpty(selectedTemplateName.Value);
		btnSave.Click += btnSave_Click;
		btnCancel.Click += btnCancel_Click;
		tableViewer.Data = new RetentionAssociationTableViewerData(PolicyStore, PolicyAssociation);
	}

	private void SetStaticLabels()
	{
		if (PolicyAssociation.AssociationType == AssociationType.SPTemplate)
		{
			Literal literal = dlgTitleLiteral;
			string text = (windowTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionNewTemplateAssociation;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			literal.Text = text;
			labelTitle.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionTemplateAssociationTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			selectedTemplateTitleValue.Value = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionTemplateAssociationNothingSelected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			selectTemplateLink.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionTemplateAssociationChooseCaption;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			selectTemplateLink.Attributes["onclick"] = "SiteRetention.RetentionPolicyDefinition.selectTemplate(); return false;";
		}
		else
		{
			Literal literal2 = dlgTitleLiteral;
			string text2 = (windowTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionNewSiteCollectionAssociation;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			literal2.Text = text2;
			labelTitle.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteCollectionAssociationTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			selectedTemplateTitleValue.Value = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteCollectionAssociationNothingSelected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			selectTemplateLink.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionSiteCollectionAssociationChooseCaption;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			selectTemplateLink.Attributes["onclick"] = "SiteRetention.RetentionPolicyDefinition.selectSite(); return false;";
		}
	}

	private void SetTemplateData(string scope)
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		if (string.IsNullOrEmpty(scope))
		{
			return;
		}
		if (PolicyAssociation.AssociationType == AssociationType.SPTemplate)
		{
			if (scope == "All")
			{
				selectedTemplateTitleValue.Value = RetentionPolicyTemplatePickerDialog.MySiteTemplateTitle;
				selectedTemplateDescriptionValue.Value = RetentionPolicyTemplatePickerDialog.MySiteTemplateDescription;
			}
			else
			{
				SPWebTemplate val = SPContext.Current.Web.Site.GetWebTemplates(SPContext.Current.Web.Language)[scope];
				if (val == null)
				{
					throw new InvalidOperationException("Cannot find template with such name: " + scope);
				}
				selectedTemplateTitleValue.Value = SPHttpUtility.HtmlEncode(val.Title);
				selectedTemplateDescriptionValue.Value = SPHttpUtility.HtmlEncode(val.Description);
			}
			selectedTemplateName.Value = scope;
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
			throw new InvalidOperationException("Site url expected on SPContainerId: " + scope);
		}
		SPSite val2 = SPContext.Current.Site.WebApplication.Sites[SPContainerId.Create(scope).SiteUrl.ToString()];
		bool flag = false;
		if (val2 == null)
		{
			try
			{
				Guid siteId = SPContainerId.Create(scope).SiteId;
				val2 = new SPSite(siteId);
				if (val2 == null)
				{
					throw new InvalidOperationException("Cannot find site with such name: " + scope);
				}
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("Cannot find site with such name: " + scope + ". Error: " + ex.Message);
			}
			flag = true;
		}
		selectedTemplateTitleValue.Value = val2.RootWeb.Title;
		selectedTemplateDescriptionValue.Value = val2.Url;
		selectedTemplateName.Value = val2.Url;
		if (flag)
		{
			val2.Dispose();
		}
	}

	private string GetAssociationScope(out Workload workLoad)
	{
		workLoad = Workload.SharePoint;
		if (PolicyAssociation.AssociationType == AssociationType.SPTemplate || selectedTemplateName.Value == "All" || string.IsNullOrEmpty(selectedTemplateName.Value))
		{
			if (selectedTemplateName.Value == "All" && PolicyAssociation.AssociationType == AssociationType.SPTemplate)
			{
				workLoad = Workload.OneDriveForBusiness;
			}
			return selectedTemplateName.Value;
		}
		SPSite site = SPContext.Current.Site.WebApplication.Sites[selectedTemplateName.Value];
		workLoad = SPComplianceUtility.GetWorkLoadFromSite(site);
		return SPContainerId.CreateFromSite(site).ToString();
	}

	private AssociationType GetAssociationTypeFromReferrer()
	{
		if (!string.IsNullOrEmpty(currentScope.Value))
		{
			return (AssociationType)Enum.Parse(typeof(AssociationType), currentScope.Value);
		}
		string value = "FilterValue1=" + AssociationType.SPSiteCollection;
		if ((((Page)this).Request.UrlReferrer != null && ((Page)this).Request.UrlReferrer.Query != null && ((Page)this).Request.UrlReferrer.Query.Contains(value)) || ((Page)this).Request.RawUrl.Contains(value))
		{
			return AssociationType.SPSiteCollection;
		}
		return AssociationType.SPTemplate;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		CloseForm();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_01ee: Expected O, but got Unknown
		if (isNewAssociation && SPComplianceUtility.IsIPUnifiedRetentionSubstrateFlightEnabled(SPContext.Current.Site))
		{
			errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationNoLongerSupported;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			return;
		}
		Workload workLoad = Workload.SharePoint;
		PolicyAssociation.Scope = GetAssociationScope(out workLoad);
		if (string.IsNullOrEmpty(PolicyAssociation.Scope))
		{
			if (PolicyAssociation.AssociationType == AssociationType.SPTemplate)
			{
				errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationTemplateScopeFieldRequired;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			else
			{
				errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationSiteScopeFieldRequired;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			return;
		}
		if (string.IsNullOrEmpty(selectedTemplateTitleValue.Value))
		{
			throw new InvalidOperationException("scope set, but name is absent");
		}
		RetentionAssociationTableViewerData retentionAssociationTableViewerData = (RetentionAssociationTableViewerData)tableViewer.Data;
		if (retentionAssociationTableViewerData.PolicyDefinitionIds == null || retentionAssociationTableViewerData.PolicyDefinitionIds.Count < 1)
		{
			errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionAssociationNoPoliciesSelected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			return;
		}
		if (retentionAssociationTableViewerData.PolicyDefinitionIds.Count > 50)
		{
			errorMessage.Text = string.Format(CultureInfo.InvariantCulture, SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyTooManyPoliciesSelected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[1] { 50 });
			return;
		}
		PolicyAssociation.Workload = workLoad;
		PolicyAssociation.WhenChangedUTC = PolicyAssociation.WhenCreatedUTC;
		PolicyAssociation.PolicyDefinitionConfigIds = retentionAssociationTableViewerData.PolicyDefinitionIds.ToArray();
		PolicyAssociation.DefaultPolicyDefinitionConfigId = retentionAssociationTableViewerData.DefaultPolicyDefinitionId;
		PolicyAssociation.AllowOverride = !checkBoxMarkMandatory.Checked;
		PolicyAssociation.Name = selectedTemplateTitleValue.Value;
		try
		{
			PolicyStore.UpdatePolicyAssociation(PolicyAssociation);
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

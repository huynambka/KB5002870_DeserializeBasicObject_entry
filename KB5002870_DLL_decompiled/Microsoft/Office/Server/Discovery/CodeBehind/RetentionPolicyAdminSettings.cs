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
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class RetentionPolicyAdminSettings : RetentionPolicyAdminSettingsBase
{
	private const string PolicyDisplayFormat = "{0}";

	private const string DefaultPolicyDisplayFormat = "{0} ({1})";

	private const string RuleDisplayFormat = "{0}: {1} {2}";

	private const string DefaultRuleDisplayFormat = "{0}: {1} {2} ({3})";

	protected DropDownList policySelector;

	protected DropDownList taskSelector;

	protected Label errorMessage;

	protected Label policyDescription;

	protected Button btnCancel;

	protected Button btnSave;

	protected HtmlGenericControl retentionMainContainer;

	private string DefaultRuleOrPolicyMark = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyDefaultRuleOrPolicyMark;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	private string OptOut = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsOptOut;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	private string EmptyPolicySelection = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsNoSelection;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	private string EmptyTaskSelection = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsTaskEmptySelection;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);

	protected override Control Container => retentionMainContainer;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		btnCancel.Click += btnCancel_Click;
		btnSave.Click += btnSave_Click;
		policySelector.SelectedIndexChanged += policySelector_SelectedIndexChanged;
		taskSelector.SelectedIndexChanged += taskSelector_SelectedIndexChanged;
	}

	protected override void OnPolicyStoreProxyLoaded()
	{
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		foreach (PolicyDefinitionConfig policyDefinition in policyDefinitions)
		{
			Guid identity = policyDefinition.Identity;
			Guid? defaultPolicyDefinitionConfigId = policyAssociation.DefaultPolicyDefinitionConfigId;
			string text = ((identity != defaultPolicyDefinitionConfigId) ? string.Format(CultureInfo.CurrentUICulture, "{0}", new object[1] { policyDefinition.Name }) : string.Format(CultureInfo.CurrentUICulture, "{0} ({1})", new object[2] { policyDefinition.Name, DefaultRuleOrPolicyMark }));
			policySelector.Items.Add(new ListItem(text, policyDefinition.Identity.ToString()));
		}
		policySelector.Items.Add(OptOut);
		SPPolicyBinding binding = GetWebBinding(checkParents: true);
		string text2 = null;
		if (binding == null || (!binding.IsExempt && !policyDefinitions.Exists((PolicyDefinitionConfig pd) => pd.Identity == binding.PolicyDefinitionConfigId)))
		{
			PolicyDefinitionConfig defaultPolicyDefinition = policyDefinitions.Find(delegate(PolicyDefinitionConfig pd)
			{
				Guid identity2 = pd.Identity;
				Guid? defaultPolicyDefinitionConfigId2 = policyAssociation.DefaultPolicyDefinitionConfigId;
				return identity2 == defaultPolicyDefinitionConfigId2;
			});
			SPPolicyRule sPPolicyRule = GetPolicyRules(defaultPolicyDefinition).Find(delegate(SPPolicyRule pr)
			{
				Guid identity2 = pr.Identity;
				Guid? defaultPolicyRuleConfigId = defaultPolicyDefinition.DefaultPolicyRuleConfigId;
				return identity2 == defaultPolicyRuleConfigId;
			});
			if (defaultPolicyDefinition != null && sPPolicyRule != null)
			{
				policySelector.SelectedValue = policyAssociation.DefaultPolicyDefinitionConfigId.ToString();
			}
			else
			{
				policySelector.Items.Insert(0, EmptyPolicySelection);
				policySelector.SelectedIndex = 0;
			}
		}
		else if (!binding.IsExempt)
		{
			policySelector.SelectedValue = binding.PolicyDefinitionConfigId.ToString();
			text2 = binding.PolicyRuleConfigId.ToString();
		}
		else
		{
			policySelector.SelectedIndex = policySelector.Items.Count - 1;
		}
		UpdateTaskSelection();
		if (text2 != null)
		{
			taskSelector.SelectedValue = text2;
		}
		if (!policyAssociation.AllowOverride)
		{
			DropDownList dropDownList = policySelector;
			bool enabled = (taskSelector.Enabled = false);
			dropDownList.Enabled = enabled;
			errorMessage.Text = SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsPolicyIsMandatory;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
		btnSave.Enabled = false;
	}

	private void policySelector_SelectedIndexChanged(object sender, EventArgs e)
	{
		UpdateTaskSelection();
		btnSave.Enabled = true;
		if (SPComplianceUtility.IsIPUnifiedRetentionFlightEnabled(SPContext.Current.Site))
		{
			errorMessage.Text = string.Empty;
		}
	}

	private void taskSelector_SelectedIndexChanged(object sender, EventArgs e)
	{
		btnSave.Enabled = true;
		if (SPComplianceUtility.IsIPUnifiedRetentionFlightEnabled(SPContext.Current.Site))
		{
			errorMessage.Text = string.Empty;
		}
	}

	private List<SPPolicyRule> GetPolicyRules(PolicyDefinitionConfig policy)
	{
		List<SPPolicyRule> result = new List<SPPolicyRule>();
		if (policy != null)
		{
			List<SPPolicyRule> policyRules = policyStoreProxy.GetPolicyRules(policy.Identity);
			if (policyRules != null)
			{
				result = policyRules;
			}
		}
		return result;
	}

	private void UpdateTaskSelection()
	{
		taskSelector.Items.Clear();
		PolicyDefinitionConfig currentPolicy = GetCurrentPolicy();
		ListItem item = new ListItem(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsPolicyNoRules;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), null);
		if (currentPolicy != null)
		{
			policyDescription.Text = SPHttpUtility.HtmlEncode(currentPolicy.Description);
			foreach (SPPolicyRule policyRule in GetPolicyRules(GetCurrentPolicy()))
			{
				string displayActionName = RetentionTableViewerData.GetDisplayActionName(policyRule.Rule);
				string displayTriggerName = RetentionTableViewerData.GetDisplayTriggerName(policyRule.Rule);
				Guid identity = policyRule.Identity;
				Guid? defaultPolicyRuleConfigId = currentPolicy.DefaultPolicyRuleConfigId;
				string text = ((identity != defaultPolicyRuleConfigId) ? string.Format(CultureInfo.CurrentUICulture, "{0}: {1} {2}", new object[3] { policyRule.Name, displayActionName, displayTriggerName }) : string.Format(CultureInfo.CurrentUICulture, "{0}: {1} {2} ({3})", policyRule.Name, displayActionName, displayTriggerName, DefaultRuleOrPolicyMark));
				taskSelector.Items.Add(new ListItem(text, policyRule.Identity.ToString()));
			}
			if (currentPolicy.DefaultPolicyRuleConfigId.GetValueOrDefault() != Guid.Empty)
			{
				taskSelector.SelectedValue = currentPolicy.DefaultPolicyRuleConfigId.ToString();
			}
			if (taskSelector.Items.Count == 0)
			{
				taskSelector.Items.Add(item);
			}
		}
		else
		{
			policyDescription.Text = "";
			if (policySelector.SelectedValue == OptOut)
			{
				taskSelector.Items.Add(item);
			}
			else
			{
				taskSelector.Items.Add(EmptyTaskSelection);
			}
		}
	}

	private PolicyDefinitionConfig GetCurrentPolicy()
	{
		if (policySelector.SelectedValue == OptOut || policySelector.SelectedValue == EmptyPolicySelection)
		{
			return null;
		}
		if (Guid.TryParse(policySelector.SelectedValue, out var result))
		{
			return policyStoreProxy.GetPolicyDefinition(result);
		}
		throw new InvalidOperationException("Policy id expected: " + policySelector.SelectedValue);
	}

	private SPPolicyRule GetCurrentTask(PolicyDefinitionConfig policy)
	{
		if (policy != null && Guid.TryParse(taskSelector.SelectedValue, out var guid))
		{
			return GetPolicyRules(GetCurrentPolicy()).FirstOrDefault((SPPolicyRule rule) => rule.Identity == guid);
		}
		return null;
	}

	private SPPolicyBinding GetWebBinding(bool checkParents)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPSite val = new SPSite(SPContext.Current.Site.ID);
		try
		{
			using SPSiteComplianceItemContainer parentSite = new SPSiteComplianceItemContainer(val);
			SPWeb val2 = val.OpenWeb(SPContext.Current.Web.ID);
			try
			{
				using SPWebComplianceItemContainer container = new SPWebComplianceItemContainer(parentSite, val2);
				SPPolicyBinding sPPolicyBinding = policyStoreProxy.GetEffectiveRetentionBinding(container) as SPPolicyBinding;
				if (sPPolicyBinding != null && !checkParents && SPContainerId.Create(sPPolicyBinding.Scope).WebId != SPContext.Current.Web.ID)
				{
					return null;
				}
				return sPPolicyBinding;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		//IL_000f: Expected O, but got Unknown
		try
		{
			Save();
			Close();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			errorMessage.Text = ((Exception)(object)ex2).Message;
		}
	}

	private void Save()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (!policyAssociation.AllowOverride)
		{
			throw new InvalidOperationException("no changes allowed for mandatory policy association");
		}
		if (policySelector.SelectedValue == EmptyPolicySelection)
		{
			throw new SPException(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsPolicyNotSelected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		}
		PolicyDefinitionConfig currentPolicy = GetCurrentPolicy();
		if (currentPolicy == null && policySelector.SelectedValue != OptOut)
		{
			throw new InvalidOperationException("policy not selected");
		}
		SPPolicyRule currentTask = GetCurrentTask(currentPolicy);
		if (currentPolicy != null && currentTask == null)
		{
			throw new SPException(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsTaskNotSelected;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		}
		SPPolicyBinding sPPolicyBinding = GetWebBinding(checkParents: false);
		if (sPPolicyBinding == null)
		{
			if (SPComplianceUtility.IsIPUnifiedRetentionFlightEnabled(SPContext.Current.Site))
			{
				throw new SPException(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyAdminSettingsPolicyNotSupported;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			}
			sPPolicyBinding = SPPolicyStore.CreatePolicyBinding();
			sPPolicyBinding.Scope = SPContainerId.CreateFromWeb(SPContext.Current.Web).ToString();
			sPPolicyBinding.WhenCreatedUTC = DateTime.UtcNow;
			sPPolicyBinding.Identity = Guid.NewGuid();
		}
		sPPolicyBinding.PolicyAssociationConfigId = policyAssociation.Identity;
		if (currentPolicy != null)
		{
			sPPolicyBinding.PolicyDefinitionConfigId = currentPolicy.Identity;
			sPPolicyBinding.PolicyRuleConfigId = currentTask.Identity;
			sPPolicyBinding.IsExempt = false;
		}
		else
		{
			sPPolicyBinding.PolicyDefinitionConfigId = Guid.Empty;
			sPPolicyBinding.PolicyRuleConfigId = null;
			sPPolicyBinding.IsExempt = true;
		}
		sPPolicyBinding.Workload = SPComplianceUtility.GetWorkLoadFromSite(SPContext.Current.Site);
		policyStoreProxy.UpdatePolicyBinding(sPPolicyBinding);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Close()
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}

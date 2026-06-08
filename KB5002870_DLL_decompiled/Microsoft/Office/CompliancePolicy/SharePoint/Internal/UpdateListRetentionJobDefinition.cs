using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("CE17398B-4F94-48F4-8E01-983FA9224938")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class UpdateListRetentionJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string JobName = "UpdateListRetentionJob";

	private ContentIterator contentIterator = new ContentIterator();

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.ListRetentionUpdateJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.ListRetentionUpdateJobDescription);

	public UpdateListRetentionJobDefinition()
	{
	}

	public UpdateListRetentionJobDefinition(SPWebApplication webApp)
		: base("UpdateListRetentionJob", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (ExpirationTask.ShouldDisableLegacyRetentionKillSwitch())
		{
			ULS.SendTraceTag(23117841u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UpdateListRetentionJob] Update list retention policy processing job skips running. Its action is handled by expiration job.");
			return;
		}
		ULS.SendTraceTag(18953427u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UpdateListRetentionJob] Update list retention policy processing job has started.");
		if (!SPComplianceUtility.IsIPUpdateListRetentionJobFlightEnabled())
		{
			ULS.SendTraceTag(19175372u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UpdateListRetentionJob] Skip running update list retention policy processing job because the flight is not enabled.");
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(18953428u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UpdateListRetentionJob] SPContentDatabase [Id={0}, Name={1}, Status={2}, IsReadonly={3}] cannot be processed. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
		}
		else
		{
			IEnumerable<SPSiteInfo> policySites = SPComplianceUtility.GetPolicySites(contentDatabase);
			SPComplianceUtility.ProcessPolicySites(policySites, "UpdateListRetentionJob", UpdateListRetentionPolicy);
			ULS.SendTraceTag(18953429u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UpdateListRetentionJob] Retention policy processing job has finished. Time Spent: {0}.", DateTime.UtcNow.Subtract(utcNow).ToString());
		}
	}

	internal void UpdateListRetentionPolicy(SPSite policySite)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		if (!SPComplianceUtility.IsIPUnifiedRetentionFlightEnabled(policySite))
		{
			ULS.SendTraceTag(18953430u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UpdateListRetentionJob] Unified retention flight is not enabled on site {0}.", policySite.Url);
			return;
		}
		SPComplianceServiceProvider provider = new SPComplianceServiceProvider(policySite.ContentDatabase);
		SPPolicyStore policyStore = new SPPolicyStore(policySite.Url);
		Guid tenantId = ((policySite.SiteSubscription == null) ? Guid.Empty : SPSiteSubscriptionIdentifier.op_Implicit(policySite.SiteSubscription.Id));
		if (SPGlobal.IsSPO)
		{
			SPSiteSubscription siteSubscription = policySite.SiteSubscription;
			{
				foreach (SPSite item in (SPBaseCollection)siteSubscription.Sites)
				{
					SPSite sc = item;
					DisableListPolicyInSite(provider, policyStore, tenantId, sc);
				}
				return;
			}
		}
		foreach (SPSite item2 in (SPBaseCollection)policySite.WebApplication.Sites)
		{
			SPSite sc2 = item2;
			DisableListPolicyInSite(provider, policyStore, tenantId, sc2);
		}
	}

	private void DisableListPolicyInSite(SPComplianceServiceProvider provider, SPPolicyStore policyStore, Guid tenantId, SPSite sc)
	{
		try
		{
			if (SPComplianceConstants.ExcludedSiteTemplates.Exists((string template) => string.Compare(template, SPComplianceUtility.GetTemplatePrefix(sc), StringComparison.CurrentCultureIgnoreCase) == 0))
			{
				return;
			}
			ULS.SendTraceTag(19175373u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UpdateListRetentionJob] Start processing site {0}.", sc.Url);
			string scope = SPContainerId.CreateFromSite(sc).ToString();
			SPSiteComplianceItemContainer sPSiteComplianceItemContainer = provider.GetComplianceItemContainer(tenantId.ToString(), scope) as SPSiteComplianceItemContainer;
			SPPolicyRule sPPolicyRule = null;
			if (sPSiteComplianceItemContainer != null)
			{
				Dictionary<int, IEnumerable<PolicyBindingConfig>> dictionary = policyStore.FindPolicyBindingConfigsByContainer(sPSiteComplianceItemContainer);
				foreach (IEnumerable<PolicyBindingConfig> value in dictionary.Values)
				{
					if (value == null)
					{
						continue;
					}
					foreach (PolicyBindingConfig item in value)
					{
						if (item == null || item.IsExempt || item.Mode != Mode.Enforce)
						{
							continue;
						}
						if (item.PolicyRuleConfigId.HasValue)
						{
							SPPolicyRule sPPolicyRule2 = policyStore.FindByIdentity<PolicyRuleConfig>(item.PolicyRuleConfigId.Value) as SPPolicyRule;
							if (SPComplianceUtility.IsActiveRetentionRule(sPPolicyRule2))
							{
								sPPolicyRule = sPPolicyRule2;
								break;
							}
							continue;
						}
						SPPolicyDefinition sPPolicyDefinition = (SPPolicyDefinition)policyStore.GetPolicyDefinition(item.PolicyDefinitionConfigId);
						if (sPPolicyDefinition.Scenario != PolicyScenario.Hold || sPPolicyDefinition.Mode != Mode.Enforce || !sPPolicyDefinition.Enabled)
						{
							continue;
						}
						if (sPPolicyDefinition.DefaultPolicyRuleConfigId.HasValue)
						{
							SPPolicyRule policyRule = policyStore.GetPolicyRule(sPPolicyDefinition.DefaultPolicyRuleConfigId.Value);
							if (SPComplianceUtility.IsActiveRetentionRule(policyRule))
							{
								sPPolicyRule = policyRule;
								break;
							}
							continue;
						}
						List<SPPolicyRule> policyRules = policyStore.GetPolicyRules(item.PolicyDefinitionConfigId);
						foreach (SPPolicyRule item2 in policyRules)
						{
							if (SPComplianceUtility.IsActiveRetentionRule(item2))
							{
								sPPolicyRule = item2;
								break;
							}
						}
					}
				}
				if (sPPolicyRule == null && sPSiteComplianceItemContainer.SupportsAssociation)
				{
					PolicyAssociationConfig policyAssociationConfig = policyStore.FindPolicyAssociationConfigByContainer(sPSiteComplianceItemContainer);
					if (policyAssociationConfig != null && policyAssociationConfig.DefaultPolicyDefinitionConfigId.HasValue)
					{
						PolicyDefinitionConfig policyDefinitionConfig = policyStore.FindByIdentity<PolicyDefinitionConfig>(policyAssociationConfig.DefaultPolicyDefinitionConfigId.Value);
						if (policyDefinitionConfig.DefaultPolicyRuleConfigId.HasValue)
						{
							SPPolicyRule sPPolicyRule3 = policyStore.FindByIdentity<SPPolicyRule>(policyDefinitionConfig.DefaultPolicyRuleConfigId.Value);
							if (SPComplianceUtility.IsRetentionRule(sPPolicyRule3))
							{
								sPPolicyRule = sPPolicyRule3;
							}
						}
					}
				}
			}
			if (sPPolicyRule != null)
			{
				ULS.SendTraceTag(22689170u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UpdateListRetentionJob] Find retention rule {0} on site {1}.", sPPolicyRule.Identity.ToString(), sc.Url);
				ProcessSite(sc, sPPolicyRule);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19175374u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[UpdateListRetentionJob] Fail to process site {0}. Exception: {1}.", sc.Url, ex.ToString());
		}
	}

	private void ProcessSite(SPSite site, SPPolicyRule rule)
	{
		contentIterator.ProcessSite(site, delegate(SPWeb web)
		{
			ProcessWeb(web, rule);
		}, null);
	}

	private void ProcessWeb(SPWeb web, SPPolicyRule rule)
	{
		contentIterator.ProcessLists(web.Lists, delegate(SPList list)
		{
			ProcessList(list, rule);
		}, null);
	}

	private void ProcessList(SPList list, SPPolicyRule rule)
	{
		if (SPListComplianceItemContainer.IsListEligibleForSiteLevelPolicy(list))
		{
			SPListComplianceItemContainer.SetStampedProperty(list, "ip_listPolicyDefinitionId", rule.PolicyDefinitionConfigId.ToString());
			SPListComplianceItemContainer.SetStampedProperty(list, "ip_listRetentionRuleId", rule.Identity.ToString());
		}
	}
}

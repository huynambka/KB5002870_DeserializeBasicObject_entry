using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public static class PolicyConfigLoadingHelper
{
	[Flags]
	public enum PolicyLoadingDetails
	{
		Success = 0,
		NoApplicablePolicyFound = 1,
		NoApplicableRuleFound = 2,
		NoApplicableBindingFound = 4
	}

	public class PolicyLoadingResult
	{
		public IList<PolicyConfigurationEntry> PolicyConfigurations { get; private set; }

		public PolicyLoadingDetails DetailInfo { get; private set; }

		public bool PartiallySuccessful { get; private set; }

		public PolicyLoadingResult(IList<PolicyConfigurationEntry> configurations, PolicyLoadingDetails detailInfo, bool partiallySuccessful)
		{
			PolicyConfigurations = configurations;
			DetailInfo = detailInfo;
			PartiallySuccessful = partiallySuccessful;
		}
	}

	public static PolicyLoadingResult LoadPolicyConfigurations(PolicyConfigProvider crudMgr, PolicyScenario scenario)
	{
		return LoadPolicyConfigurations(crudMgr, scenario, null, null, loadBinding: true);
	}

	public static PolicyLoadingResult LoadPolicyConfigurations(PolicyConfigProvider crudMgr, PolicyScenario scenario, RuleParser ruleParser, RuleCreator ruleCreator)
	{
		return LoadPolicyConfigurations(crudMgr, scenario, ruleParser, ruleCreator, loadBinding: true);
	}

	public static PolicyLoadingResult LoadPolicyConfigurations(PolicyConfigProvider crudMgr, PolicyScenario scenario, RuleParser ruleParser, RuleCreator ruleCreator, bool loadBinding)
	{
		IList<PolicyConfigurationEntry> list = new List<PolicyConfigurationEntry>(4);
		PolicyLoadingDetails policyLoadingDetails = PolicyLoadingDetails.NoApplicablePolicyFound;
		bool flag = ruleParser != null || ruleCreator != null;
		if (flag)
		{
			policyLoadingDetails |= PolicyLoadingDetails.NoApplicableRuleFound;
		}
		if (loadBinding)
		{
			policyLoadingDetails |= PolicyLoadingDetails.NoApplicableBindingFound;
		}
		bool flag2 = false;
		IEnumerable<PolicyConfigBase> enumerable = crudMgr.FindByName<PolicyDefinitionConfig>("*", scenario);
		if (enumerable != null && enumerable.Any())
		{
			IEnumerable<PolicyDefinitionConfig> enumerable2 = from p in enumerable.Select((PolicyConfigBase p) => (PolicyDefinitionConfig)p).ToList().FindAll((PolicyDefinitionConfig p) => p.Scenario == scenario && !IsDeleted(p.Mode) && p.Enabled)
				orderby p.Priority
				select p;
			RuleCreatorContext ruleCreatorContext = new RuleCreatorContext();
			ruleCreatorContext.PolicyOwner = crudMgr.GetLocalOrganizationId() ?? string.Empty;
			RuleCreatorContext ruleCreatorContext2 = ruleCreatorContext;
			foreach (PolicyDefinitionConfig policy in enumerable2)
			{
				policyLoadingDetails &= ~PolicyLoadingDetails.NoApplicablePolicyFound;
				List<PolicyConfigurationEntry.PolicyRuleWrapper> list2 = new List<PolicyConfigurationEntry.PolicyRuleWrapper>();
				List<PolicyBindingConfig> list3 = new List<PolicyBindingConfig>();
				if (flag)
				{
					IEnumerable<PolicyConfigBase> unsortedRules = null;
					flag2 |= SkipConfigProviderException(delegate
					{
						unsortedRules = crudMgr.FindByPolicyDefinitionConfigId<PolicyRuleConfig>(policy.Identity);
					});
					if (unsortedRules == null || !unsortedRules.Any())
					{
						continue;
					}
					IEnumerable<PolicyRuleConfig> enumerable3 = from r in unsortedRules.Select((PolicyConfigBase r) => (PolicyRuleConfig)r).ToList().FindAll((PolicyRuleConfig r) => !IsDeleted(r.Mode) && r.Enabled)
						orderby r.Priority
						select r;
					Policy policy2 = new Policy();
					policy2.PolicyId = policy.Identity;
					Policy policy3 = policy2;
					foreach (PolicyRuleConfig item in enumerable3)
					{
						PolicyRule policyRule = null;
						PolicyRule policyRule2 = null;
						try
						{
							if (ruleParser != null)
							{
								policyRule = PolicyUtils.ConvertStorageRuleToUpeRule(item, ruleParser, policy);
							}
							if (ruleCreator != null)
							{
								policy3.Rules = new List<Rule>
								{
									new Rule
									{
										RuleXmlBlob = item.RuleBlob,
										StorageId = item.Identity
									}
								};
								policyRule2 = ruleCreator.ConstructRules(ruleCreatorContext2, new List<Policy> { policy3 }).FirstOrDefault();
								policy3.Rules = null;
								if (policyRule2 != null)
								{
									PolicyUtils.StampStoragePropertiesOnUpeRule(policyRule2, item, policy);
								}
								if (policyRule == null && policyRule2 == null)
								{
									flag2 = true;
									list2.Clear();
									break;
								}
							}
							list2.Add(new PolicyConfigurationEntry.PolicyRuleWrapper(policyRule2, policyRule));
						}
						catch (PolicyEvaluationExceptionBase)
						{
							flag2 = true;
							list2.Clear();
							break;
						}
					}
					if (list2.Count == 0)
					{
						continue;
					}
					policyLoadingDetails &= ~PolicyLoadingDetails.NoApplicableRuleFound;
				}
				if (loadBinding)
				{
					IEnumerable<PolicyConfigBase> bindingSets = null;
					flag2 |= SkipConfigProviderException(delegate
					{
						bindingSets = crudMgr.FindByPolicyDefinitionConfigId<PolicyBindingSetConfig>(policy.Identity);
					});
					if (bindingSets == null || !bindingSets.Any())
					{
						continue;
					}
					foreach (PolicyConfigBase item2 in bindingSets)
					{
						PolicyBindingSetConfig policyBindingSetConfig = (PolicyBindingSetConfig)item2;
						IEnumerable<PolicyBindingConfig> appliedScopes = policyBindingSetConfig.AppliedScopes;
						if (appliedScopes == null || !appliedScopes.Any())
						{
							continue;
						}
						foreach (PolicyBindingConfig item3 in appliedScopes)
						{
							if (!IsDeleted(item3.Mode))
							{
								list3.Add(item3);
							}
						}
					}
					if (list3.Count == 0)
					{
						continue;
					}
					policyLoadingDetails &= ~PolicyLoadingDetails.NoApplicableBindingFound;
				}
				list.Add(new PolicyConfigurationEntry
				{
					PolicyRules = list2,
					BindingConfigs = list3,
					PolicyDefinitionConfig = policy
				});
			}
		}
		return new PolicyLoadingResult(list, policyLoadingDetails, flag2);
	}

	private static bool IsDeleted(Mode mode)
	{
		if (mode != Mode.PendingDeletion)
		{
			return mode == Mode.Deleted;
		}
		return true;
	}

	private static bool SkipConfigProviderException(System.Action doWork)
	{
		try
		{
			doWork();
			return false;
		}
		catch (PolicyConfigProviderTransientException)
		{
		}
		catch (PolicyConfigProviderPermanentException)
		{
		}
		return true;
	}
}

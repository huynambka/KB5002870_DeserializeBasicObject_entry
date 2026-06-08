using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public abstract class BindingEvaluatorBase
{
	private IList<PolicyConfigurationEntry> policyConfigurations;

	internal IList<PolicyConfigurationEntry> PolicyConfigurations => policyConfigurations;

	public BindingEvaluatorBase(PolicyConfigProvider crudMgr, PolicyScenario scenario)
	{
		ArgumentValidator.ThrowIfNull("crudMgr", crudMgr);
		try
		{
			PolicyConfigLoadingHelper.PolicyLoadingResult policyLoadingResult = PolicyConfigLoadingHelper.LoadPolicyConfigurations(crudMgr, scenario, null, null, loadBinding: true);
			policyConfigurations = policyLoadingResult.PolicyConfigurations;
		}
		catch (PolicyConfigProviderTransientException ex)
		{
			throw new PolicyEvaluationTransientException(ex.Message, ex, ex.IsPerObjectException);
		}
		catch (PolicyConfigProviderPermanentException ex2)
		{
			throw new PolicyEvaluationPermanentException(ex2.Message, ex2, ex2.IsPerObjectException);
		}
	}

	public IEnumerable<Guid> GetApplicablePolicies(BindingEvaluationContext context)
	{
		List<Guid> list = new List<Guid>((policyConfigurations != null) ? policyConfigurations.Count : 0);
		foreach (PolicyConfigurationEntry item in policyConfigurations ?? Enumerable.Empty<PolicyConfigurationEntry>())
		{
			List<PolicyBindingConfig> list2 = item.BindingConfigs.ToList();
			List<PolicyBindingConfig> list3 = list2.FindAll((PolicyBindingConfig p) => !p.IsExempt && Evaluate(context, p));
			if (!list3.Any())
			{
				context.TraceAndLogInformation("policy {0} isn't applicable for item {1} because it has no matching inclusion scopes", item.PolicyDefinitionConfig.Identity, context.SourceItem.Id);
				continue;
			}
			PolicyBindingConfig policyBindingConfig = list2.FirstOrDefault((PolicyBindingConfig p) => p.IsExempt && Evaluate(context, p));
			if (policyBindingConfig != null && list3.Count == 1)
			{
				context.TraceAndLogInformation("policy {0} isn't applicable for item {1} because it has matching exclusion scopes and more than 1 matching inclusion scopes", item.PolicyDefinitionConfig.Identity, context.SourceItem.Id);
			}
			else
			{
				list.Add(item.PolicyDefinitionConfig.Identity);
			}
		}
		return list;
	}

	protected internal abstract bool Evaluate(BindingEvaluationContext context, PolicyBindingConfig binding);
}

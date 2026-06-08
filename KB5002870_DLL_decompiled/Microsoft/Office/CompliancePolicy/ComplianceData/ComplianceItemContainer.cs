using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.ComplianceTask;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

public abstract class ComplianceItemContainer : IDisposable
{
	public abstract string Id { get; }

	public abstract bool HasItems { get; }

	public abstract string Template { get; }

	public abstract bool SupportsAssociation { get; }

	public abstract bool SupportsTemplateBinding { get; }

	public virtual int Level => -1;

	public abstract List<ComplianceItemContainer> Ancestors { get; }

	public abstract Workload Workload { get; }

	public bool IsExempt { get; set; }

	public PolicyApplicationMonitorManager PolicyApplicationMonitor { get; set; }

	public ComplianceService.PolicyApplicationContext PolicyApplicationContext { get; set; }

	public virtual bool ShouldProcessPeriodicPolicies(int periodicProcessingDays)
	{
		return true;
	}

	public abstract bool SupportsBinding(Workload workLoad, string scope);

	public abstract void UpdatePolicy(Dictionary<PolicyScenario, List<PolicyRuleConfig>> rules);

	public virtual void SetLastProcessedTime(DateTime time)
	{
	}

	public abstract bool AddPolicy(PolicyDefinitionConfig definition, PolicyRule rule);

	public abstract bool RemovePolicy(Guid id, PolicyScenario scenario, PolicyRule originalRule);

	public abstract bool HasPolicy(Guid policyId, PolicyScenario scenario);

	public abstract bool ForEachChildContainer(Func<ComplianceItemContainer, bool> containerHandler, Func<ComplianceItemContainer, Exception, bool> exHandler);

	public abstract bool SupportsPolicy(PolicyScenario scenario);

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected abstract void Dispose(bool disposing);
}

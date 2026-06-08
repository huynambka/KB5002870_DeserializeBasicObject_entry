using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

public abstract class ComplianceServiceProvider
{
	public abstract PolicyConfigProvider GetPolicyStore(ComplianceItemContainer rootContainer);

	public abstract PolicyConfigProvider GetPolicyStore(string tenantId);

	public abstract ExecutionLog GetExecutionLog();

	public abstract IAuditor GetAuditor();

	public ComplianceItemPagedReader GetPagedReader(ComplianceItemContainer container)
	{
		return GetPagedReader(container, null, filterResults: true);
	}

	public abstract ComplianceItemPagedReader GetPagedReader(ComplianceItemContainer container, IEnumerable<ComplianceItemContainer> exclusiveContainers, bool filterResults);

	public abstract RuleParser GetRuleParser();

	public abstract RuleCreator GetRuleCreator();

	public abstract IWorkloadExtensibility GetWorkloadExtensibility();

	public abstract ComplianceItemContainer GetComplianceItemContainer(string tenantId, string scope);

	public abstract ComplianceItemContainer GetComplianceItemContainer(string tenantId, string scope, Workload workload, bool isExempt);

	public abstract ComplianceItemContainer GetComplianceItemContainer(string tenantId, string scope, string storedBindingDisplayName);

	public abstract ComplianceItemContainer GetComplianceItemContainer(string tenantId, BindingMetadata scopeInfo, bool isExempt);

	public abstract TenantContext TryGetMsoTenantContext(string tenantId);
}

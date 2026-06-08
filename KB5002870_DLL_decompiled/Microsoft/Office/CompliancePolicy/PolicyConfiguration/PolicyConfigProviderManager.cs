using System;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public abstract class PolicyConfigProviderManager<T> : IPolicyConfigProviderManager where T : PolicyConfigProviderManager<T>, new()
{
	private static readonly T instance = new T();

	public static T Instance => instance;

	public virtual PolicyConfigProvider CreateForSyncEngine(Guid organizationId, string auxiliaryStore, bool enablePolicyApplication, ExecutionLog logProvider)
	{
		throw new NotImplementedException();
	}
}

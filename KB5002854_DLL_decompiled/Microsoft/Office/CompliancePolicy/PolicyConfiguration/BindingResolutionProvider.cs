using Microsoft.Office.CompliancePolicy.PolicySync;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

public abstract class BindingResolutionProvider
{
	protected internal SyncAgentContext SyncAgentContext { get; internal set; }

	public abstract BindingMetadata TryResolve(BindingMetadata bindingMetadata);
}

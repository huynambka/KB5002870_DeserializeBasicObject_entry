using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
public sealed class ScopeConfiguration : PolicyConfigurationBase
{
	[DataMember]
	public string AppliedScope { get; set; }

	[DataMember]
	public IncrementalAttribute<Mode> Mode { get; set; }

	[DataMember]
	public bool IsExclusionScope { get; set; }

	[DataMember]
	public Guid PolicyId { get; set; }

	[DataMember]
	public Guid BindingId { get; set; }

	public ScopeConfiguration()
		: base(ConfigurationObjectType.Scope)
	{
	}

	public ScopeConfiguration(Guid tenantId, Guid objectId)
		: base(ConfigurationObjectType.Scope, tenantId, objectId)
	{
	}

	public override void MergeInto(PolicyConfigBase originalObject, bool isObjectSync, PolicyConfigProvider policyConfigProvider, BindingResolutionProvider bindingResolutionProvider)
	{
		if (!isObjectSync)
		{
			throw new NotSupportedException();
		}
		ArgumentValidator.ThrowIfNull("policyConfigProvider", policyConfigProvider);
		PolicyBindingSetConfig policyBindingSetConfig = (PolicyBindingSetConfig)originalObject;
		List<PolicyBindingConfig> list = ((policyBindingSetConfig.AppliedScopes == null) ? new List<PolicyBindingConfig>(0) : new List<PolicyBindingConfig>(policyBindingSetConfig.AppliedScopes));
		policyBindingSetConfig.Identity = BindingId;
		policyBindingSetConfig.PolicyDefinitionConfigId = PolicyId;
		BindingMetadata bindingMetadata = null;
		try
		{
			bindingMetadata = BindingMetadata.FromStorage(AppliedScope);
		}
		catch (InvalidOperationException ex)
		{
			throw new SyncAgentPermanentException(ex.Message, ex, isPerObjectException: true);
		}
		PolicyBindingConfig policyBindingConfig = null;
		int num = list.FindIndex((PolicyBindingConfig item) => item.Identity == base.ObjectId);
		if (num >= 0)
		{
			policyBindingConfig = list[num];
			policyBindingConfig.MarkAsUpdated();
		}
		else
		{
			policyBindingConfig = policyConfigProvider.NewBlankConfigInstanceWrapper<PolicyBindingConfig>(base.ObjectId);
			list.Add(policyBindingConfig);
		}
		policyBindingConfig.Workload = base.Workload;
		policyBindingConfig.Name = base.Name;
		policyBindingConfig.Version = base.Version;
		policyBindingConfig.IsExempt = IsExclusionScope;
		policyBindingConfig.PolicyDefinitionConfigId = PolicyId;
		policyBindingConfig.Scope = bindingMetadata;
		if (Mode != null && Mode.Changed)
		{
			policyBindingConfig.Mode = Mode.Value;
		}
		policyBindingSetConfig.AppliedScopes = list;
	}
}

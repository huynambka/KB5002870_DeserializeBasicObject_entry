using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
public sealed class BindingConfiguration : PolicyConfigurationBase
{
	private static IDictionary<string, string> propertyNameMapping = new Dictionary<string, string> { 
	{
		"PolicyId",
		PolicyBindingSetConfigSchema.PolicyDefinitionConfigId
	} }.Merge(PolicyConfigurationBase.BasePropertyNameMapping);

	[DataMember]
	public Guid PolicyId { get; set; }

	[DataMember]
	[SkipReflectionMapping]
	public IncrementalCollection<ScopeConfiguration> AppliedScopes { get; set; }

	protected override IDictionary<string, string> PropertyNameMapping => propertyNameMapping;

	public BindingConfiguration()
		: base(ConfigurationObjectType.Binding)
	{
	}

	public BindingConfiguration(Guid tenantId, Guid objectId)
		: base(ConfigurationObjectType.Binding, tenantId, objectId)
	{
	}

	public override void MergeInto(PolicyConfigBase originalObject, bool isObjectSync, PolicyConfigProvider policyConfigProvider, BindingResolutionProvider bindingResolutionProvider)
	{
		base.MergeInto(originalObject, isObjectSync, null, null);
		ArgumentValidator.ThrowIfNull("policyConfigProvider", policyConfigProvider);
		if (AppliedScopes == null || !AppliedScopes.Changed)
		{
			return;
		}
		PolicyBindingSetConfig policyBindingSetConfig = (PolicyBindingSetConfig)originalObject;
		List<PolicyBindingConfig> list = ((policyBindingSetConfig.AppliedScopes == null) ? new List<PolicyBindingConfig>(0) : new List<PolicyBindingConfig>(policyBindingSetConfig.AppliedScopes));
		policyBindingSetConfig.Identity = base.ObjectId;
		if (isObjectSync)
		{
			foreach (PolicyBindingConfig item in list)
			{
				item.MarkAsDeleted();
			}
		}
		else if (AppliedScopes.RemovedValues != null)
		{
			foreach (ScopeConfiguration scope in AppliedScopes.RemovedValues)
			{
				Predicate<PolicyBindingConfig> match = (PolicyBindingConfig item) => item.Identity == scope.ObjectId;
				int num = list.FindIndex(match);
				if (num >= 0)
				{
					list[num].MarkAsDeleted();
				}
			}
		}
		if (AppliedScopes.ChangedValues != null)
		{
			foreach (ScopeConfiguration scope2 in AppliedScopes.ChangedValues)
			{
				if (string.IsNullOrEmpty(scope2.AppliedScope))
				{
					continue;
				}
				int num2 = list.FindIndex((PolicyBindingConfig item) => item.Identity == scope2.ObjectId);
				if (num2 >= 0)
				{
					BindingMetadata bindingMetadata = ConstructBindingMetadata(scope2, bindingResolutionProvider);
					if (bindingMetadata != null)
					{
						list[num2].Scope = bindingMetadata;
						list[num2].Workload = scope2.Workload;
						list[num2].Name = scope2.Name;
						list[num2].Version = scope2.Version;
						list[num2].IsExempt = scope2.IsExclusionScope;
						if (scope2.Mode != null && scope2.Mode.Changed)
						{
							list[num2].Mode = scope2.Mode.Value;
						}
						list[num2].MarkAsUpdated();
					}
					continue;
				}
				PolicyBindingConfig policyBindingConfig = policyConfigProvider.NewBlankConfigInstanceWrapper<PolicyBindingConfig>(scope2.ObjectId);
				policyBindingConfig.Workload = scope2.Workload;
				policyBindingConfig.Name = scope2.Name;
				policyBindingConfig.Version = scope2.Version;
				policyBindingConfig.IsExempt = scope2.IsExclusionScope;
				policyBindingConfig.PolicyDefinitionConfigId = PolicyId;
				BindingMetadata bindingMetadata2 = ConstructBindingMetadata(scope2, bindingResolutionProvider);
				if (bindingMetadata2 != null)
				{
					policyBindingConfig.Scope = bindingMetadata2;
					if (scope2.Mode != null && scope2.Mode.Changed)
					{
						policyBindingConfig.Mode = scope2.Mode.Value;
					}
					list.Add(policyBindingConfig);
				}
			}
		}
		policyBindingSetConfig.AppliedScopes = list;
	}

	internal static BindingMetadata ConstructBindingMetadata(ScopeConfiguration scope, BindingResolutionProvider bindingResolutionProvider)
	{
		BindingMetadata bindingMetadata = null;
		try
		{
			bindingMetadata = BindingMetadata.FromStorage(scope.AppliedScope);
		}
		catch (InvalidOperationException ex)
		{
			throw new SyncAgentPermanentException(ex.Message, ex, isPerObjectException: true);
		}
		if (bindingResolutionProvider != null)
		{
			bindingMetadata = bindingResolutionProvider.TryResolve(bindingMetadata);
		}
		return bindingMetadata;
	}
}

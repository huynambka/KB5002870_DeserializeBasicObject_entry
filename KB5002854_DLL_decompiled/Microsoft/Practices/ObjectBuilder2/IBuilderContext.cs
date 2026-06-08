using System;
using System.Collections.Generic;
using Microsoft.Practices.Unity;

namespace Microsoft.Practices.ObjectBuilder2;

public interface IBuilderContext
{
	IStrategyChain Strategies { get; }

	ILifetimeContainer Lifetime { get; }

	NamedTypeBuildKey OriginalBuildKey { get; }

	NamedTypeBuildKey BuildKey { get; set; }

	IPolicyList PersistentPolicies { get; }

	IPolicyList Policies { get; }

	IRecoveryStack RecoveryStack { get; }

	object Existing { get; set; }

	bool BuildComplete { get; set; }

	object CurrentOperation { get; set; }

	IBuilderContext ChildContext { get; }

	void AddResolverOverrides(IEnumerable<ResolverOverride> newOverrides);

	IDependencyResolverPolicy GetOverriddenResolver(Type dependencyType);

	object NewBuildUp(NamedTypeBuildKey newBuildKey);

	object NewBuildUp(NamedTypeBuildKey newBuildKey, Action<IBuilderContext> childCustomizationBlock);
}

using System;
using System.Collections.Generic;
using Microsoft.Practices.Unity;

namespace Microsoft.Practices.ObjectBuilder2;

public class BuilderContext : IBuilderContext
{
	private readonly IStrategyChain chain;

	private readonly ILifetimeContainer lifetime;

	private readonly IRecoveryStack recoveryStack = new RecoveryStack();

	private readonly NamedTypeBuildKey originalBuildKey;

	private readonly IPolicyList persistentPolicies;

	private readonly IPolicyList policies;

	private readonly CompositeResolverOverride resolverOverrides = new CompositeResolverOverride();

	public IStrategyChain Strategies => chain;

	public NamedTypeBuildKey BuildKey { get; set; }

	public object Existing { get; set; }

	public ILifetimeContainer Lifetime => lifetime;

	public NamedTypeBuildKey OriginalBuildKey => originalBuildKey;

	public IPolicyList PersistentPolicies => persistentPolicies;

	public IPolicyList Policies => policies;

	public IRecoveryStack RecoveryStack => recoveryStack;

	public bool BuildComplete { get; set; }

	public object CurrentOperation { get; set; }

	public IBuilderContext ChildContext { get; private set; }

	protected BuilderContext()
	{
	}

	public BuilderContext(IStrategyChain chain, ILifetimeContainer lifetime, IPolicyList policies, NamedTypeBuildKey originalBuildKey, object existing)
	{
		this.chain = chain;
		this.lifetime = lifetime;
		this.originalBuildKey = originalBuildKey;
		BuildKey = originalBuildKey;
		persistentPolicies = policies;
		this.policies = new PolicyList(persistentPolicies);
		Existing = existing;
	}

	public BuilderContext(IStrategyChain chain, ILifetimeContainer lifetime, IPolicyList persistentPolicies, IPolicyList transientPolicies, NamedTypeBuildKey buildKey, object existing)
	{
		this.chain = chain;
		this.lifetime = lifetime;
		this.persistentPolicies = persistentPolicies;
		policies = transientPolicies;
		originalBuildKey = buildKey;
		BuildKey = buildKey;
		Existing = existing;
	}

	public void AddResolverOverrides(IEnumerable<ResolverOverride> newOverrides)
	{
		resolverOverrides.AddRange(newOverrides);
	}

	public IDependencyResolverPolicy GetOverriddenResolver(Type dependencyType)
	{
		return resolverOverrides.GetResolver(this, dependencyType);
	}

	public object NewBuildUp(NamedTypeBuildKey newBuildKey)
	{
		ChildContext = new BuilderContext(chain, lifetime, persistentPolicies, policies, newBuildKey, null);
		ChildContext.AddResolverOverrides(Sequence.Collect<CompositeResolverOverride>(resolverOverrides));
		object result = ChildContext.Strategies.ExecuteBuildUp(ChildContext);
		ChildContext = null;
		return result;
	}

	public object NewBuildUp(NamedTypeBuildKey newBuildKey, Action<IBuilderContext> childCustomizationBlock)
	{
		ChildContext = new BuilderContext(chain, lifetime, persistentPolicies, policies, newBuildKey, null);
		ChildContext.AddResolverOverrides(Sequence.Collect<CompositeResolverOverride>(resolverOverrides));
		childCustomizationBlock(ChildContext);
		object result = ChildContext.Strategies.ExecuteBuildUp(ChildContext);
		ChildContext = null;
		return result;
	}
}

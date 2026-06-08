using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;

namespace Microsoft.Practices.Unity;

public abstract class ExtensionContext
{
	public abstract IUnityContainer Container { get; }

	public abstract StagedStrategyChain<UnityBuildStage> Strategies { get; }

	public abstract StagedStrategyChain<UnityBuildStage> BuildPlanStrategies { get; }

	public abstract IPolicyList Policies { get; }

	public abstract ILifetimeContainer Lifetime { get; }

	public abstract event EventHandler<RegisterEventArgs> Registering;

	public abstract event EventHandler<RegisterInstanceEventArgs> RegisteringInstance;

	public abstract event EventHandler<ChildContainerCreatedEventArgs> ChildContainerCreated;

	public abstract void RegisterNamedType(Type t, string name);
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity;

public class UnityContainer : IUnityContainer, IDisposable
{
	private class ExtensionContextImpl : ExtensionContext
	{
		private readonly UnityContainer container;

		public override IUnityContainer Container => container;

		public override StagedStrategyChain<UnityBuildStage> Strategies => container.strategies;

		public override StagedStrategyChain<UnityBuildStage> BuildPlanStrategies => container.buildPlanStrategies;

		public override IPolicyList Policies => container.policies;

		public override ILifetimeContainer Lifetime => container.lifetimeContainer;

		public override event EventHandler<RegisterEventArgs> Registering
		{
			add
			{
				container.registering += value;
			}
			remove
			{
				container.registering -= value;
			}
		}

		public override event EventHandler<RegisterInstanceEventArgs> RegisteringInstance
		{
			add
			{
				container.registeringInstance += value;
			}
			remove
			{
				container.registeringInstance -= value;
			}
		}

		public override event EventHandler<ChildContainerCreatedEventArgs> ChildContainerCreated
		{
			add
			{
				container.childContainerCreated += value;
			}
			remove
			{
				container.childContainerCreated -= value;
			}
		}

		public ExtensionContextImpl(UnityContainer container)
		{
			this.container = container;
		}

		public override void RegisterNamedType(Type t, string name)
		{
			container.registeredNames.RegisterType(t, name);
		}
	}

	private readonly UnityContainer parent;

	private LifetimeContainer lifetimeContainer;

	private StagedStrategyChain<UnityBuildStage> strategies;

	private StagedStrategyChain<UnityBuildStage> buildPlanStrategies;

	private PolicyList policies;

	private NamedTypesRegistry registeredNames;

	private List<UnityContainerExtension> extensions;

	private IStrategyChain cachedStrategies;

	private object cachedStrategiesLock;

	public IUnityContainer Parent => parent;

	private StagedStrategyChain<UnityBuildStage> ParentStrategies
	{
		get
		{
			if (parent != null)
			{
				return parent.strategies;
			}
			return null;
		}
	}

	private StagedStrategyChain<UnityBuildStage> ParentBuildPlanStrategies
	{
		get
		{
			if (parent != null)
			{
				return parent.buildPlanStrategies;
			}
			return null;
		}
	}

	private PolicyList ParentPolicies
	{
		get
		{
			if (parent != null)
			{
				return parent.policies;
			}
			return null;
		}
	}

	private NamedTypesRegistry ParentNameRegistry
	{
		get
		{
			if (parent != null)
			{
				return parent.registeredNames;
			}
			return null;
		}
	}

	public IEnumerable<ContainerRegistration> Registrations
	{
		get
		{
			Dictionary<Type, List<string>> allRegisteredNames = new Dictionary<Type, List<string>>();
			FillTypeRegistrationDictionary(allRegisteredNames);
			return from type in allRegisteredNames.Keys
				from name in allRegisteredNames[type]
				select new ContainerRegistration(type, name, policies);
		}
	}

	private event EventHandler<RegisterEventArgs> registering;

	private event EventHandler<RegisterInstanceEventArgs> registeringInstance;

	private event EventHandler<ChildContainerCreatedEventArgs> childContainerCreated;

	public UnityContainer()
		: this(null)
	{
		AddExtension(new UnityDefaultStrategiesExtension());
	}

	private UnityContainer(UnityContainer parent)
	{
		this.parent = parent;
		parent?.lifetimeContainer.Add(this);
		InitializeBuilderState();
		registering += delegate
		{
		};
		registeringInstance += delegate
		{
		};
		childContainerCreated += delegate
		{
		};
		AddExtension(new UnityDefaultBehaviorExtension());
		AddExtension(new InjectedMembers());
	}

	public IUnityContainer RegisterType(Type from, Type to, string name, LifetimeManager lifetimeManager, InjectionMember[] injectionMembers)
	{
		Guard.ArgumentNotNull(to, "to");
		if (string.IsNullOrEmpty(name))
		{
			name = null;
		}
		if (from != null && !from.IsGenericType && !to.IsGenericType)
		{
			Guard.TypeIsAssignable(from, to, "from");
		}
		this.registering(this, new RegisterEventArgs(from, to, name, lifetimeManager));
		if (injectionMembers.Length > 0)
		{
			ClearExistingBuildPlan(to, name);
			foreach (InjectionMember injectionMember in injectionMembers)
			{
				injectionMember.AddPolicies(from, to, name, policies);
			}
		}
		return this;
	}

	public IUnityContainer RegisterInstance(Type t, string name, object instance, LifetimeManager lifetime)
	{
		Guard.ArgumentNotNull(instance, "instance");
		Guard.ArgumentNotNull(lifetime, "lifetime");
		Guard.InstanceIsAssignable(t, instance, "instance");
		this.registeringInstance(this, new RegisterInstanceEventArgs(t, instance, name, lifetime));
		return this;
	}

	public object Resolve(Type t, string name, params ResolverOverride[] resolverOverrides)
	{
		return DoBuildUp(t, name, resolverOverrides);
	}

	public IEnumerable<object> ResolveAll(Type t, params ResolverOverride[] resolverOverrides)
	{
		IEnumerable<string> names = GetRegisteredNames(t);
		if (t.IsGenericType)
		{
			names = names.Concat(GetRegisteredNames(t.GetGenericTypeDefinition()));
		}
		names = names.Distinct();
		foreach (string name in names)
		{
			yield return Resolve(t, name, resolverOverrides);
		}
	}

	private IEnumerable<string> GetRegisteredNames(Type t)
	{
		return from s in registeredNames.GetKeys(t)
			where !string.IsNullOrEmpty(s)
			select s;
	}

	public object BuildUp(Type t, object existing, string name, params ResolverOverride[] resolverOverrides)
	{
		Guard.ArgumentNotNull(existing, "existing");
		Guard.InstanceIsAssignable(t, existing, "existing");
		return DoBuildUp(t, existing, name, resolverOverrides);
	}

	public void Teardown(object o)
	{
		IBuilderContext builderContext = null;
		try
		{
			Guard.ArgumentNotNull(o, "o");
			builderContext = new BuilderContext(GetStrategies().Reverse(), lifetimeContainer, policies, null, o);
			builderContext.Strategies.ExecuteTearDown(builderContext);
		}
		catch (Exception innerException)
		{
			throw new ResolutionFailedException(o.GetType(), null, innerException, builderContext);
		}
	}

	public IUnityContainer AddExtension(UnityContainerExtension extension)
	{
		extensions.Add(extension);
		extension.InitializeExtension(new ExtensionContextImpl(this));
		lock (cachedStrategiesLock)
		{
			cachedStrategies = null;
			return this;
		}
	}

	public object Configure(Type configurationInterface)
	{
		return extensions.Where((UnityContainerExtension ex) => configurationInterface.IsAssignableFrom(ex.GetType())).FirstOrDefault();
	}

	public IUnityContainer RemoveAllExtensions()
	{
		List<UnityContainerExtension> list = new List<UnityContainerExtension>(extensions);
		list.Reverse();
		foreach (UnityContainerExtension item in list)
		{
			item.Remove();
			if (item is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		extensions.Clear();
		strategies.Clear();
		policies.ClearAll();
		registeredNames.Clear();
		return this;
	}

	public IUnityContainer CreateChildContainer()
	{
		UnityContainer unityContainer = new UnityContainer(this);
		ExtensionContextImpl childContext = new ExtensionContextImpl(unityContainer);
		this.childContainerCreated(this, new ChildContainerCreatedEventArgs(childContext));
		return unityContainer;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		if (lifetimeContainer != null)
		{
			lifetimeContainer.Dispose();
			lifetimeContainer = null;
			if (parent != null && parent.lifetimeContainer != null)
			{
				parent.lifetimeContainer.Remove(this);
			}
		}
		extensions.OfType<IDisposable>().ForEach(delegate(IDisposable ex)
		{
			ex.Dispose();
		});
		extensions.Clear();
	}

	private object DoBuildUp(Type t, string name, IEnumerable<ResolverOverride> resolverOverrides)
	{
		return DoBuildUp(t, null, name, resolverOverrides);
	}

	private object DoBuildUp(Type t, object existing, string name, IEnumerable<ResolverOverride> resolverOverrides)
	{
		IBuilderContext builderContext = null;
		try
		{
			builderContext = new BuilderContext(GetStrategies(), lifetimeContainer, policies, new NamedTypeBuildKey(t, name), existing);
			builderContext.AddResolverOverrides(resolverOverrides);
			if (t.IsGenericTypeDefinition)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.CannotResolveOpenGenericType, t.FullName), "t");
			}
			return builderContext.Strategies.ExecuteBuildUp(builderContext);
		}
		catch (Exception innerException)
		{
			throw new ResolutionFailedException(t, name, innerException, builderContext);
		}
	}

	private IStrategyChain GetStrategies()
	{
		IStrategyChain strategyChain = cachedStrategies;
		if (strategyChain == null)
		{
			lock (cachedStrategiesLock)
			{
				strategyChain = ((cachedStrategies != null) ? cachedStrategies : (cachedStrategies = strategies.MakeStrategyChain()));
			}
		}
		return strategyChain;
	}

	private void InitializeBuilderState()
	{
		registeredNames = new NamedTypesRegistry(ParentNameRegistry);
		extensions = new List<UnityContainerExtension>();
		lifetimeContainer = new LifetimeContainer();
		strategies = new StagedStrategyChain<UnityBuildStage>(ParentStrategies);
		buildPlanStrategies = new StagedStrategyChain<UnityBuildStage>(ParentBuildPlanStrategies);
		policies = new PolicyList(ParentPolicies);
		cachedStrategies = null;
		cachedStrategiesLock = new object();
	}

	private void ClearExistingBuildPlan(Type typeToInject, string name)
	{
		NamedTypeBuildKey buildKey = new NamedTypeBuildKey(typeToInject, name);
		DependencyResolverTrackerPolicy.RemoveResolvers(policies, buildKey);
		((IPolicyList)policies).Set((IBuildPlanPolicy)new OverriddenBuildPlanMarkerPolicy(), (object)buildKey);
	}

	private void FillTypeRegistrationDictionary(IDictionary<Type, List<string>> typeRegistrations)
	{
		if (parent != null)
		{
			parent.FillTypeRegistrationDictionary(typeRegistrations);
		}
		foreach (Type registeredType in registeredNames.RegisteredTypes)
		{
			if (!typeRegistrations.ContainsKey(registeredType))
			{
				typeRegistrations[registeredType] = new List<string>();
			}
			typeRegistrations[registeredType] = typeRegistrations[registeredType].Concat(registeredNames.GetKeys(registeredType)).Distinct().ToList();
		}
	}
}

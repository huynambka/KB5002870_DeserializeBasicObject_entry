using System;

namespace Microsoft.Practices.Unity;

[Obsolete("Use the IUnityContainer.RegisterType method instead of this interface")]
public class InjectedMembers : UnityContainerExtension
{
	protected override void Initialize()
	{
	}

	public InjectedMembers ConfigureInjectionFor<TTypeToInject>(params InjectionMember[] injectionMembers)
	{
		return ConfigureInjectionFor(typeof(TTypeToInject), null, injectionMembers);
	}

	public InjectedMembers ConfigureInjectionFor<TTypeToInject>(string name, params InjectionMember[] injectionMembers)
	{
		return ConfigureInjectionFor(typeof(TTypeToInject), name, injectionMembers);
	}

	public InjectedMembers ConfigureInjectionFor(Type typeToInject, params InjectionMember[] injectionMembers)
	{
		return ConfigureInjectionFor(null, typeToInject, null, injectionMembers);
	}

	public InjectedMembers ConfigureInjectionFor(Type typeToInject, string name, params InjectionMember[] injectionMembers)
	{
		return ConfigureInjectionFor(null, typeToInject, name, injectionMembers);
	}

	public InjectedMembers ConfigureInjectionFor(Type serviceType, Type implementationType, string name, params InjectionMember[] injectionMembers)
	{
		base.Container.RegisterType(serviceType, implementationType, name, injectionMembers);
		return this;
	}
}

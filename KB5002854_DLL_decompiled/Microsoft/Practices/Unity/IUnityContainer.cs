using System;
using System.Collections.Generic;

namespace Microsoft.Practices.Unity;

public interface IUnityContainer : IDisposable
{
	IUnityContainer Parent { get; }

	IEnumerable<ContainerRegistration> Registrations { get; }

	IUnityContainer RegisterType(Type from, Type to, string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

	IUnityContainer RegisterInstance(Type t, string name, object instance, LifetimeManager lifetime);

	object Resolve(Type t, string name, params ResolverOverride[] resolverOverrides);

	IEnumerable<object> ResolveAll(Type t, params ResolverOverride[] resolverOverrides);

	object BuildUp(Type t, object existing, string name, params ResolverOverride[] resolverOverrides);

	void Teardown(object o);

	IUnityContainer AddExtension(UnityContainerExtension extension);

	object Configure(Type configurationInterface);

	IUnityContainer RemoveAllExtensions();

	IUnityContainer CreateChildContainer();
}

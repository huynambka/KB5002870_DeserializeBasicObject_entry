using System;

namespace Microsoft.Practices.Unity.StaticFactory;

[Obsolete("Use RegisterType<TInterface, TImpl>(new InjectionFactory(...)) instead of the extension's methods.")]
public class StaticFactoryExtension : UnityContainerExtension, IStaticFactoryConfiguration, IUnityContainerExtensionConfigurator
{
	protected override void Initialize()
	{
	}

	public IStaticFactoryConfiguration RegisterFactory<TTypeToBuild>(string name, Func<IUnityContainer, object> factoryMethod)
	{
		base.Container.RegisterType<TTypeToBuild>(name, new InjectionMember[1]
		{
			new InjectionFactory(factoryMethod)
		});
		return this;
	}

	public IStaticFactoryConfiguration RegisterFactory<TTypeToBuild>(Func<IUnityContainer, object> factoryMethod)
	{
		return RegisterFactory<TTypeToBuild>(null, factoryMethod);
	}
}

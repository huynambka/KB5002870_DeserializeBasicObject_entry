using System;

namespace Microsoft.Practices.Unity.StaticFactory;

public interface IStaticFactoryConfiguration : IUnityContainerExtensionConfigurator
{
	IStaticFactoryConfiguration RegisterFactory<TTypeToBuild>(Func<IUnityContainer, object> factoryMethod);

	IStaticFactoryConfiguration RegisterFactory<TTypeToBuild>(string name, Func<IUnityContainer, object> factoryMethod);
}

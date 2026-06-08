using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public class ContainerRegistration
{
	private readonly NamedTypeBuildKey buildKey;

	public Type RegisteredType => buildKey.Type;

	public Type MappedToType { get; private set; }

	public string Name => buildKey.Name;

	public Type LifetimeManagerType { get; private set; }

	public LifetimeManager LifetimeManager { get; private set; }

	internal ContainerRegistration(Type registeredType, string name, IPolicyList policies)
	{
		buildKey = new NamedTypeBuildKey(registeredType, name);
		MappedToType = GetMappedType(policies);
		LifetimeManagerType = GetLifetimeManagerType(policies);
		LifetimeManager = GetLifetimeManager(policies);
	}

	private Type GetMappedType(IPolicyList policies)
	{
		IBuildKeyMappingPolicy buildKeyMappingPolicy = policies.Get<IBuildKeyMappingPolicy>(buildKey);
		if (buildKeyMappingPolicy != null)
		{
			return buildKeyMappingPolicy.Map(buildKey, null).Type;
		}
		return buildKey.Type;
	}

	private Type GetLifetimeManagerType(IPolicyList policies)
	{
		NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(MappedToType, Name);
		ILifetimePolicy lifetimePolicy = policies.Get<ILifetimePolicy>(namedTypeBuildKey);
		if (lifetimePolicy != null)
		{
			return lifetimePolicy.GetType();
		}
		if (MappedToType.IsGenericType)
		{
			NamedTypeBuildKey namedTypeBuildKey2 = new NamedTypeBuildKey(MappedToType.GetGenericTypeDefinition(), Name);
			ILifetimeFactoryPolicy lifetimeFactoryPolicy = policies.Get<ILifetimeFactoryPolicy>(namedTypeBuildKey2);
			if (lifetimeFactoryPolicy != null)
			{
				return lifetimeFactoryPolicy.LifetimeType;
			}
		}
		return typeof(TransientLifetimeManager);
	}

	private LifetimeManager GetLifetimeManager(IPolicyList policies)
	{
		NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(MappedToType, Name);
		return (LifetimeManager)policies.Get<ILifetimePolicy>(namedTypeBuildKey);
	}
}

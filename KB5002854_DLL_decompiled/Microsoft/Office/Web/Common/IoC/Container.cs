using System;

namespace Microsoft.Office.Web.Common.IoC;

public class Container : IContainer
{
	private static readonly Lazy<IContainer> _instance = GetAnInstance();

	private readonly ContainerRegistrationCache _registractionCache = new ContainerRegistrationCache();

	public static IContainer Instance => _instance.Value;

	private static Lazy<IContainer> GetAnInstance()
	{
		return new Lazy<IContainer>(() => new Container());
	}

	public IContainerRegistration<TService> Register<TService>() where TService : class
	{
		return new ContainerRegistration<TService>(this, _registractionCache);
	}

	public IContainerRegistration<TService> RegisterUsingResolveCallback<TService>(ResolveCallback<TService> resolveCallback) where TService : class
	{
		return Register<TService>().UsingResolveCallback(resolveCallback);
	}

	public IContainerRegistration<TService> RegisterUsingTypeResolver<TService>(ITypeResolver<TService> typeResolver) where TService : class
	{
		return Register<TService>().UsingTypeResolver(typeResolver);
	}

	public T Resolve<T>() where T : class
	{
		if (!_registractionCache.TryLookupRegistration(typeof(T), out var registration))
		{
			throw new ArgumentException($"Type '{typeof(T).GetName()}' is not registered in the IoC container. Make sure you have registered the type.", "T");
		}
		return (T)registration.InternalCreate();
	}

	public Lazy<T> ResolveLazy<T>() where T : class
	{
		return new Lazy<T>(() => Resolve<T>());
	}

	public T TryResolve<T>() where T : class
	{
		if (!_registractionCache.TryLookupRegistration(typeof(T), out var registration))
		{
			return null;
		}
		return (T)registration.InternalCreate();
	}

	public bool TestCouldResolve<T>() where T : class
	{
		return TestCouldResolveType(typeof(T));
	}

	public bool TestCouldResolveType(Type type)
	{
		IContainerRegistrationInternal registration;
		return _registractionCache.TryLookupRegistration(type, out registration);
	}
}

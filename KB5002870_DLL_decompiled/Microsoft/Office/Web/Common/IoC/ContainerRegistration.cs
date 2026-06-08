using System;

namespace Microsoft.Office.Web.Common.IoC;

public class ContainerRegistration<TService> : IContainerRegistrationInternal, IContainerRegistration<TService> where TService : class
{
	private IContainer _container;

	private ContainerRegistrationCache _registrationCache;

	private TService _instance;

	private Func<TService> _factory;

	private bool _factoryBeingCalled;

	private object _lock = new object();

	public bool IsSingleton { get; private set; }

	object IContainerRegistrationInternal.Instance => _instance;

	internal ContainerRegistration(IContainer container, ContainerRegistrationCache registrationCache)
	{
		_container = container;
		_registrationCache = registrationCache;
		_factory = null;
		_registrationCache.StoreRegistration<TService>(this);
	}

	public IContainerRegistration<TService> As<T>() where T : class
	{
		bool validateType = false;
		return AsWithOptionalTypeCheck<T>(validateType);
	}

	public IContainerRegistration<TService> AsExtern<T>() where T : class
	{
		bool validateType = false;
		return AsWithOptionalTypeCheck<T>(validateType);
	}

	internal static void ValidateImplementsOrExtends<T>() where T : class
	{
		Type typeFromHandle = typeof(TService);
		Type typeFromHandle2 = typeof(T);
		if (!typeFromHandle2.IsAssignableFrom(typeFromHandle))
		{
			throw new ArgumentException($"Type '{typeFromHandle.GetName()}' does not implement interface or derive from type '{typeFromHandle2.GetName()}'", "T");
		}
	}

	public IContainerRegistration<TService> SingleInstance()
	{
		IsSingleton = true;
		return this;
	}

	public IContainerRegistration<TService> UsingFactory(Func<TService> factory)
	{
		_factory = factory;
		return this;
	}

	public IContainerRegistration<TService> UsingTypeResolver(ITypeResolver<TService> resolver)
	{
		return UsingResolveCallback(resolver.CreateInstance);
	}

	public IContainerRegistration<TService> UsingResolveCallback(ResolveCallback<TService> callback)
	{
		return UsingFactory(() => callback(_container, onlyResolve: false));
	}

	public object InternalCreate()
	{
		if (IsSingleton)
		{
			if (_instance == null)
			{
				lock (_lock)
				{
					if (_instance == null)
					{
						_instance = CreateInstance();
					}
				}
			}
			return _instance;
		}
		lock (_lock)
		{
			return CreateInstance();
		}
	}

	private TService CreateInstance()
	{
		if (_factory != null)
		{
			if (_factoryBeingCalled)
			{
				throw new InvalidOperationException($"Type '{typeof(TService).GetName()}' contains a circular reference in the IoC container.");
			}
			_factoryBeingCalled = true;
			try
			{
				return _factory();
			}
			finally
			{
				_factoryBeingCalled = false;
			}
		}
		return (TService)Activator.CreateInstance(typeof(TService));
	}

	private IContainerRegistration<TService> AsWithOptionalTypeCheck<T>(bool validateType) where T : class
	{
		if (validateType)
		{
			ValidateImplementsOrExtends<T>();
		}
		_registrationCache.StoreRegistration<T>(this);
		return this;
	}
}

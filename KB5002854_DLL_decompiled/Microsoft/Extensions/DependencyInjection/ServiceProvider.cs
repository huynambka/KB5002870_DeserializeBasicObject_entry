using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection.ServiceLookup;

namespace Microsoft.Extensions.DependencyInjection;

internal class ServiceProvider : IServiceProvider, IDisposable
{
	private class EmptyIEnumerableCallSite : IServiceCallSite
	{
		private readonly object _serviceInstance;

		private readonly Type _serviceType;

		public EmptyIEnumerableCallSite(Type serviceType, object serviceInstance)
		{
			_serviceType = serviceType;
			_serviceInstance = serviceInstance;
		}

		public object Invoke(ServiceProvider provider)
		{
			return _serviceInstance;
		}

		public Expression Build(Expression provider)
		{
			return Expression.Constant(_serviceInstance, _serviceType);
		}
	}

	private class TransientCallSite : IServiceCallSite
	{
		private readonly IServiceCallSite _service;

		public TransientCallSite(IServiceCallSite service)
		{
			_service = service;
		}

		public object Invoke(ServiceProvider provider)
		{
			return provider.CaptureDisposable(_service.Invoke(provider));
		}

		public Expression Build(Expression provider)
		{
			return Expression.Call(provider, CaptureDisposableMethodInfo, _service.Build(provider));
		}
	}

	private class ScopedCallSite : IServiceCallSite
	{
		private readonly IService _key;

		private readonly IServiceCallSite _serviceCallSite;

		public ScopedCallSite(IService key, IServiceCallSite serviceCallSite)
		{
			_key = key;
			_serviceCallSite = serviceCallSite;
		}

		public virtual object Invoke(ServiceProvider provider)
		{
			object value;
			lock (provider._resolvedServices)
			{
				if (!provider._resolvedServices.TryGetValue(_key, out value))
				{
					value = _serviceCallSite.Invoke(provider);
					provider._resolvedServices.Add(_key, value);
				}
			}
			return value;
		}

		public virtual Expression Build(Expression providerExpression)
		{
			ConstantExpression arg = Expression.Constant(_key, typeof(IService));
			ParameterExpression parameterExpression = Expression.Variable(typeof(object), "resolved");
			MemberExpression instance = Expression.Field(providerExpression, "_resolvedServices");
			MethodCallExpression expression = Expression.Call(instance, TryGetValueMethodInfo, arg, parameterExpression);
			BinaryExpression arg2 = Expression.Assign(parameterExpression, _serviceCallSite.Build(providerExpression));
			MethodCallExpression arg3 = Expression.Call(instance, AddMethodInfo, arg, parameterExpression);
			BlockExpression body = Expression.Block(typeof(object), new ParameterExpression[1] { parameterExpression }, Expression.IfThen(Expression.Not(expression), Expression.Block(arg2, arg3)), parameterExpression);
			return Lock(providerExpression, body);
		}

		private static Expression Lock(Expression providerExpression, Expression body)
		{
			MemberExpression arg = Expression.Field(providerExpression, "_resolvedServices");
			ParameterExpression parameterExpression = Expression.Variable(typeof(bool), "lockWasTaken");
			MethodCallExpression arg2 = Expression.Call(MonitorEnterMethodInfo, arg, parameterExpression);
			MethodCallExpression ifTrue = Expression.Call(MonitorExitMethodInfo, arg);
			BlockExpression body2 = Expression.Block(arg2, body);
			ConditionalExpression conditionalExpression = Expression.IfThen(parameterExpression, ifTrue);
			return Expression.Block(typeof(object), new ParameterExpression[1] { parameterExpression }, Expression.TryFinally(body2, conditionalExpression));
		}
	}

	private class SingletonCallSite : ScopedCallSite
	{
		public SingletonCallSite(IService key, IServiceCallSite serviceCallSite)
			: base(key, serviceCallSite)
		{
		}

		public override object Invoke(ServiceProvider provider)
		{
			return base.Invoke(provider._root);
		}

		public override Expression Build(Expression provider)
		{
			return base.Build(Expression.Field(provider, "_root"));
		}
	}

	private readonly ServiceProvider _root;

	private readonly ServiceTable _table;

	private bool _disposeCalled;

	private readonly Dictionary<IService, object> _resolvedServices = new Dictionary<IService, object>();

	private List<IDisposable> _transientDisposables;

	private static readonly Func<Type, ServiceProvider, Func<ServiceProvider, object>> _createServiceAccessor = CreateServiceAccessor;

	private static MethodInfo CaptureDisposableMethodInfo = GetMethodInfo<Func<ServiceProvider, object, object>>((ServiceProvider a, object b) => a.CaptureDisposable(b));

	private static MethodInfo TryGetValueMethodInfo = GetMethodInfo<Func<IDictionary<IService, object>, IService, object, bool>>((IDictionary<IService, object> a, IService b, object c) => a.TryGetValue(b, out c));

	private static MethodInfo AddMethodInfo = GetMethodInfo<Action<IDictionary<IService, object>, IService, object>>((IDictionary<IService, object> a, IService b, object c) => a.Add(b, c));

	private static MethodInfo MonitorEnterMethodInfo = GetMethodInfo<Action<object, bool>>((object lockObj, bool lockTaken) => Monitor.Enter(lockObj, ref lockTaken));

	private static MethodInfo MonitorExitMethodInfo = GetMethodInfo<Action<object>>((object lockObj) => Monitor.Exit(lockObj));

	private object SyncObject => _resolvedServices;

	public ServiceProvider(IEnumerable<ServiceDescriptor> serviceDescriptors)
	{
		_root = this;
		_table = new ServiceTable(serviceDescriptors);
		_table.Add(typeof(IServiceProvider), new ServiceProviderService());
		_table.Add(typeof(IServiceScopeFactory), new ServiceScopeService());
		_table.Add(typeof(IEnumerable<>), new OpenIEnumerableService(_table));
	}

	internal ServiceProvider(ServiceProvider parent)
	{
		_root = parent._root;
		_table = parent._table;
	}

	public object GetService(Type serviceType)
	{
		return ConcurrentDictionaryExtensions.GetOrAdd(_table.RealizedServices, serviceType, _createServiceAccessor, this)(this);
	}

	private static Func<ServiceProvider, object> CreateServiceAccessor(Type serviceType, ServiceProvider serviceProvider)
	{
		IServiceCallSite serviceCallSite = serviceProvider.GetServiceCallSite(serviceType, new HashSet<Type>());
		if (serviceCallSite != null)
		{
			return RealizeService(serviceProvider._table, serviceType, serviceCallSite);
		}
		return (ServiceProvider _) => (object)null;
	}

	internal static Func<ServiceProvider, object> RealizeService(ServiceTable table, Type serviceType, IServiceCallSite callSite)
	{
		int callCount = 0;
		return delegate(ServiceProvider provider)
		{
			if (Interlocked.Increment(ref callCount) == 2)
			{
				Task.Run(delegate
				{
					ParameterExpression parameterExpression = Expression.Parameter(typeof(ServiceProvider), "provider");
					Expression<Func<ServiceProvider, object>> expression = Expression.Lambda<Func<ServiceProvider, object>>(callSite.Build(parameterExpression), new ParameterExpression[1] { parameterExpression });
					table.RealizedServices[serviceType] = expression.Compile();
				});
			}
			return callSite.Invoke(provider);
		};
	}

	internal IServiceCallSite GetServiceCallSite(Type serviceType, ISet<Type> callSiteChain)
	{
		try
		{
			if (callSiteChain.Contains(serviceType))
			{
				throw new InvalidOperationException(Resources.FormatCircularDependencyException(serviceType));
			}
			callSiteChain.Add(serviceType);
			if (_table.TryGetEntry(serviceType, out var entry))
			{
				return GetResolveCallSite(entry.Last, callSiteChain);
			}
			object emptyIEnumerableOrNull = GetEmptyIEnumerableOrNull(serviceType);
			if (emptyIEnumerableOrNull != null)
			{
				return new EmptyIEnumerableCallSite(serviceType, emptyIEnumerableOrNull);
			}
			return null;
		}
		finally
		{
			callSiteChain.Remove(serviceType);
		}
	}

	internal IServiceCallSite GetResolveCallSite(IService service, ISet<Type> callSiteChain)
	{
		IServiceCallSite serviceCallSite = service.CreateCallSite(this, callSiteChain);
		if (service.Lifetime == ServiceLifetime.Transient)
		{
			return new TransientCallSite(serviceCallSite);
		}
		if (service.Lifetime == ServiceLifetime.Scoped)
		{
			return new ScopedCallSite(service, serviceCallSite);
		}
		return new SingletonCallSite(service, serviceCallSite);
	}

	public void Dispose()
	{
		lock (SyncObject)
		{
			if (_disposeCalled)
			{
				return;
			}
			_disposeCalled = true;
			if (_transientDisposables != null)
			{
				foreach (IDisposable transientDisposable in _transientDisposables)
				{
					transientDisposable.Dispose();
				}
				_transientDisposables.Clear();
			}
			foreach (KeyValuePair<IService, object> resolvedService in _resolvedServices)
			{
				(resolvedService.Value as IDisposable)?.Dispose();
			}
			_resolvedServices.Clear();
		}
	}

	private object CaptureDisposable(object service)
	{
		if (this != service && service is IDisposable item)
		{
			lock (SyncObject)
			{
				if (_transientDisposables == null)
				{
					_transientDisposables = new List<IDisposable>();
				}
				_transientDisposables.Add(item);
			}
		}
		return service;
	}

	private object GetEmptyIEnumerableOrNull(Type serviceType)
	{
		TypeInfo typeInfo = serviceType.GetTypeInfo();
		if (typeInfo.IsGenericType && (object)serviceType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
		{
			return Array.CreateInstance(typeInfo.GenericTypeArguments[0], new int[1]);
		}
		return null;
	}

	private static MethodInfo GetMethodInfo<T>(Expression<T> expr)
	{
		return ((MethodCallExpression)expr.Body).Method;
	}
}

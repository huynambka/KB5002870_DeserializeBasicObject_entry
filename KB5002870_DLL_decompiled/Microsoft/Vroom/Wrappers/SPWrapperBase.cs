using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.Vroom.Exceptions;

namespace Microsoft.Vroom.Wrappers;

internal abstract class SPWrapperBase<TSPObject>
{
	private class PropertyGetSet<TUnderlying, TProperty>
	{
		public Func<TUnderlying, TProperty> Get { get; private set; }

		public Action<TUnderlying, TProperty> Set { get; private set; }

		public PropertyGetSet(Func<TUnderlying, TProperty> get, Action<TUnderlying, TProperty> set)
		{
			Get = get;
			Set = set;
		}
	}

	private static readonly ConcurrentDictionary<string, object> PropertyDelegates = new ConcurrentDictionary<string, object>();

	private readonly ISelma selma;

	private readonly IDictionary<string, object> propertyCache = new Dictionary<string, object>();

	private readonly IDictionary<string, object> propertyOverrides = new Dictionary<string, object>();

	protected internal TSPObject Underlying { get; private set; }

	protected SPWrapperBase(TSPObject underlying, ISelma selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)underlying, "underlying");
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		this.selma = selma;
		Underlying = underlying;
	}

	public static TSPObject Unwrap(object untypedWrapper)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		TSPObject result = default(TSPObject);
		if (untypedWrapper != null)
		{
			if (!(untypedWrapper is SPWrapperBase<TSPObject> { Underlying: var underlying }))
			{
				throw new AssertionFailedVroomException((ErrorType)1, $"Cannot unwrap {untypedWrapper.GetType()} to {typeof(TSPObject)}");
			}
			return underlying;
		}
		return result;
	}

	public virtual void Update()
	{
		propertyCache.Clear();
	}

	protected TProperty Get<TProperty>(Func<TSPObject, TProperty> method = null, [CallerMemberName] string caller = null)
	{
		return GetInternal(method, caller);
	}

	protected TProperty GetExpensive<TProperty>(Func<TSPObject, TProperty> method = null, int expectedSqlQueries = 1, [CallerMemberName] string caller = null)
	{
		return GetInternal(method, caller, expectedSqlQueries);
	}

	protected TWrapper GetWrapper<TWrapper, TWrapped>(Func<TSPObject, TWrapped> method = null, string name = null, [CallerMemberName] string caller = null) where TWrapper : class
	{
		return GetInternal((TSPObject spObject) => GetWrapperInternal<TWrapper, TWrapped>(method, name, caller), caller);
	}

	protected TWrapper GetWrapperExpensive<TWrapper, TWrapped>(Func<TSPObject, TWrapped> method = null, string name = null, int expectedSqlQueries = 1, [CallerMemberName] string caller = null) where TWrapper : class
	{
		return GetInternal((TSPObject spObject) => GetWrapperInternal<TWrapper, TWrapped>(method, name, caller), caller, expectedSqlQueries);
	}

	protected void Set<TProperty>(TProperty value, Action<TSPObject, TProperty> method = null, [CallerMemberName] string caller = null)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)caller, "caller");
		Type type = GetType();
		_ = type.Name + "." + caller;
		if (method == null)
		{
			method = ((PropertyGetSet<TSPObject, TProperty>)PropertyDelegates.GetOrAdd(caller, GetPropertyDelegates<TProperty>)).Set;
		}
		if (method != null)
		{
			ISPMonitoredScope iSPMonitoredScope = null;
			using (iSPMonitoredScope)
			{
				method(Underlying, value);
			}
			propertyCache[caller] = value;
		}
		else
		{
			propertyOverrides[caller] = value;
		}
	}

	protected void SetWrapper<TWrapper, TWrapped>(TWrapper value, Action<TSPObject, TWrapped> method = null, string name = null, [CallerMemberName] string caller = null) where TWrapper : class
	{
		Set(value, delegate(TSPObject u, TWrapper v)
		{
			SetWrapperInternal(v, method, name, caller);
		}, caller);
	}

	private TProperty GetInternal<TProperty>(Func<TSPObject, TProperty> method, string caller, int expectedSqlQueries = 0)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)caller, "caller");
		if (propertyOverrides.TryGetValue(caller, out var value) || propertyCache.TryGetValue(caller, out value))
		{
			return (TProperty)value;
		}
		TProperty val = default(TProperty);
		Type type = GetType();
		string text = type.Name + "." + caller;
		if (method == null)
		{
			method = ((PropertyGetSet<TSPObject, TProperty>)PropertyDelegates.GetOrAdd(caller, GetPropertyDelegates<TProperty>)).Get;
		}
		if (method != null)
		{
			using ((expectedSqlQueries > 0) ? selma.Get<ISPMonitoredScope>((object)new
			{
				name = "[Vroom] Get " + text,
				traceLevel = (TraceSeverity)50
			}) : null)
			{
				val = method(Underlying);
			}
		}
		propertyCache[caller] = val;
		return val;
	}

	private static PropertyGetSet<TSPObject, TProperty> GetPropertyDelegates<TProperty>(string propertyName)
	{
		PropertyInfo property = typeof(TSPObject).GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		Func<TSPObject, TProperty> get = null;
		Action<TSPObject, TProperty> set = null;
		if (property != null && typeof(TProperty).IsAssignableFrom(property.PropertyType))
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(TSPObject));
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(TProperty));
			if (property.GetMethod != null && IsMethodAccessible(property.GetMethod))
			{
				get = Expression.Lambda<Func<TSPObject, TProperty>>(Expression.Call(parameterExpression, property.GetMethod), new ParameterExpression[1] { parameterExpression }).Compile();
			}
			if (property.SetMethod != null && IsMethodAccessible(property.SetMethod))
			{
				set = Expression.Lambda<Action<TSPObject, TProperty>>(Expression.Call(parameterExpression, property.SetMethod, parameterExpression2), new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
			}
		}
		return new PropertyGetSet<TSPObject, TProperty>(get, set);
	}

	private static bool IsMethodAccessible(MethodInfo method)
	{
		if (!method.IsAssembly && !method.IsFamilyAndAssembly)
		{
			return method.IsPublic;
		}
		return true;
	}

	private TWrapper GetWrapperInternal<TWrapper, TWrapped>(Func<TSPObject, TWrapped> method, string name, string caller) where TWrapper : class
	{
		method = method ?? ((PropertyGetSet<TSPObject, TWrapped>)PropertyDelegates.GetOrAdd(caller, GetPropertyDelegates<TWrapped>)).Get;
		return selma.Silent.Get<TWrapper>(name, (object)new
		{
			underlying = Selma.F<TWrapped>((Func<TWrapped>)(() => method(Underlying)))
		});
	}

	private void SetWrapperInternal<TWrapper, TWrapped>(TWrapper value, Action<TSPObject, TWrapped> method, string name, string caller) where TWrapper : class
	{
		method = method ?? ((PropertyGetSet<TSPObject, TWrapped>)PropertyDelegates.GetOrAdd(caller, GetPropertyDelegates<TWrapped>)).Set;
		if (method != null)
		{
			method(Underlying, SPWrapperBase<TWrapped>.Unwrap((object)value));
		}
		else
		{
			propertyOverrides[caller] = value;
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Microsoft.SharePoint.Client;

internal abstract class RequestProcessor
{
	private ClientServiceHost m_serviceHost;

	private List<object> m_requestedObjects;

	private static Type[] s_typePromotionOrder = new Type[11]
	{
		typeof(decimal),
		typeof(double),
		typeof(float),
		typeof(ulong),
		typeof(long),
		typeof(uint),
		typeof(int),
		typeof(ushort),
		typeof(short),
		typeof(byte),
		typeof(sbyte)
	};

	public ClientServiceHost ServiceHost => m_serviceHost;

	public abstract bool StrongTypedExpandoField { get; }

	public virtual bool CaseInsensitiveMemberName => false;

	internal List<object> RequestedObjects => m_requestedObjects;

	protected RequestProcessor(ClientServiceHost serviceHost)
	{
		if (serviceHost == null)
		{
			throw new ArgumentNullException("serviceHost");
		}
		m_serviceHost = serviceHost;
		m_requestedObjects = new List<object>();
	}

	internal static int ObjectsCompare(object left, object right)
	{
		if (left == null)
		{
			if (right != null)
			{
				return -1;
			}
			return 0;
		}
		if (right == null)
		{
			if (left != null)
			{
				return 1;
			}
			return 0;
		}
		Type type = left.GetType();
		Type type2 = right.GetType();
		if (type.IsEnum)
		{
			Type underlyingType = Enum.GetUnderlyingType(type);
			left = Convert.ChangeType(left, underlyingType, CultureInfo.InvariantCulture);
			type = left.GetType();
		}
		if (type2.IsEnum)
		{
			Type underlyingType2 = Enum.GetUnderlyingType(type2);
			right = Convert.ChangeType(right, underlyingType2, CultureInfo.InvariantCulture);
			type2 = right.GetType();
		}
		if (type == type2)
		{
			return Comparer.DefaultInvariant.Compare(left, right);
		}
		Type type3 = null;
		if (s_typePromotionOrder.Contains(type) && s_typePromotionOrder.Contains(type2))
		{
			for (int i = 0; i < s_typePromotionOrder.Length; i++)
			{
				if (type == s_typePromotionOrder[i] || type2 == s_typePromotionOrder[i])
				{
					type3 = s_typePromotionOrder[i];
					break;
				}
			}
		}
		if (type3 != null)
		{
			if (type != type3)
			{
				left = Convert.ChangeType(left, type3, CultureInfo.InvariantCulture);
			}
			if (type2 != type3)
			{
				right = Convert.ChangeType(right, type3, CultureInfo.InvariantCulture);
			}
		}
		return Comparer.DefaultInvariant.Compare(left, right);
	}

	internal static bool ObjectsEqual(object obj1, object obj2)
	{
		if (obj1 == null || obj2 == null)
		{
			return obj1 == obj2;
		}
		Type type = obj1.GetType();
		Type type2 = obj2.GetType();
		if (type.IsEnum)
		{
			Type underlyingType = Enum.GetUnderlyingType(type);
			obj1 = Convert.ChangeType(obj1, underlyingType, CultureInfo.InvariantCulture);
			type = obj1.GetType();
		}
		if (type2.IsEnum)
		{
			Type underlyingType2 = Enum.GetUnderlyingType(type2);
			obj2 = Convert.ChangeType(obj2, underlyingType2, CultureInfo.InvariantCulture);
			type2 = obj2.GetType();
		}
		if (type == type2)
		{
			return object.Equals(obj1, obj2);
		}
		Type type3 = null;
		if (s_typePromotionOrder.Contains(type) && s_typePromotionOrder.Contains(type2))
		{
			for (int i = 0; i < s_typePromotionOrder.Length; i++)
			{
				if (type == s_typePromotionOrder[i] || type2 == s_typePromotionOrder[i])
				{
					type3 = s_typePromotionOrder[i];
					break;
				}
			}
		}
		if (type3 != null)
		{
			if (type != type3)
			{
				obj1 = Convert.ChangeType(obj1, type3, CultureInfo.InvariantCulture);
			}
			if (type2 != type3)
			{
				obj2 = Convert.ChangeType(obj2, type3, CultureInfo.InvariantCulture);
			}
		}
		return object.Equals(obj1, obj2);
	}

	protected MethodInfo GetMethod(Expression expression, string methodName, ProxyContext proxyContext)
	{
		Type type = expression.Type;
		ServerStub serverStub = ProxyMap.GetServerStub(type, m_serviceHost);
		if (serverStub != null)
		{
			serverStub.CheckBlockedMethod(methodName, proxyContext);
			if (serverStub.TryGetMethodInfo(methodName, proxyContext, out var method))
			{
				MethodInfo method2 = GetMethod(type, method.OriginalName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (ServiceHost.IsFeatureEnabled(ClientServiceExpFeatureId.ExpandoFieldQuery) && method2 == null && serverStub.HasExpandoFields && methodName == "GetFieldValue")
				{
					method2 = type.GetMethod(method.OriginalName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(string) }, null);
				}
				if (method2 != null)
				{
					return method2;
				}
			}
			throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
		}
		throw new ServerProxyNotFoundException(type);
	}

	protected MethodInfo GetStaticMethod(string typeId, string methodName, ProxyContext proxyContext)
	{
		Guid typeId2 = new Guid(typeId);
		ServerStub serverStub = ProxyMap.GetServerStub(typeId2, m_serviceHost);
		if (serverStub != null)
		{
			serverStub.CheckBlockedMethod(methodName, proxyContext);
			if (serverStub.TryGetMethodInfo(methodName, proxyContext, out var method))
			{
				MethodInfo method2 = GetMethod(serverStub.TargetType, method.OriginalName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (method2 != null)
				{
					return method2;
				}
			}
			throw new InvalidClientQueryException(Resources.GetString("ClientRequestMethodNotExist", methodName));
		}
		throw new ServerProxyNotFoundException(typeId2);
	}

	private MethodInfo GetMethod(Type type, string methodName, BindingFlags bindingFlags)
	{
		return (from m in type.GetMethods(bindingFlags)
			where m.Name == methodName && m.GetCustomAttributes(typeof(ClientCallableAttribute), inherit: false).Length > 0
			select m).FirstOrDefault();
	}

	internal static PropertyInfo GetProperty(Expression expression, string propName, ProxyContext proxyContext)
	{
		Type type = expression.Type;
		ServerStub serverStub = ProxyMap.GetServerStub(type, proxyContext.ServiceHost);
		PropertyInformation property;
		if (serverStub != null)
		{
			serverStub.CheckBlockedGetProperty(propName, proxyContext);
			if (serverStub.TryGetPropertyInfo(propName, proxyContext, out property))
			{
				PropertyInfo property2 = GetProperty(type, property.OriginalName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (property2 != null)
				{
					return property2;
				}
			}
		}
		ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(type, proxyContext.ServiceHost);
		if (valueTypeConverter != null && valueTypeConverter.TryGetPropertyInfo(propName, proxyContext, out property))
		{
			PropertyInfo property3 = GetProperty(type, property.OriginalName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property3 != null)
			{
				return property3;
			}
		}
		if (serverStub == null && valueTypeConverter == null)
		{
			throw new ServerProxyNotFoundException(type);
		}
		throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", propName));
	}

	protected PropertyInfo GetStaticProperty(string typeId, string propName, ProxyContext proxyContext)
	{
		Guid typeId2 = new Guid(typeId);
		ServerStub serverStub = ProxyMap.GetServerStub(typeId2, m_serviceHost);
		if (serverStub != null)
		{
			serverStub.CheckBlockedGetProperty(propName, proxyContext);
			if (serverStub.TryGetPropertyInfo(propName, proxyContext, out var property))
			{
				PropertyInfo property2 = GetProperty(serverStub.TargetType, property.OriginalName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (property2 != null)
				{
					return property2;
				}
			}
			throw new InvalidClientQueryException(Resources.GetString("ClientRequestFieldNotExist", propName));
		}
		throw new ServerProxyNotFoundException(typeId2);
	}

	private static PropertyInfo GetProperty(Type type, string propName, BindingFlags bindingFlags)
	{
		return (from p in type.GetProperties(bindingFlags)
			where p.Name == propName && p.GetCustomAttributes(typeof(ClientCallableAttribute), inherit: false).Length > 0
			select p).FirstOrDefault();
	}

	internal void AddRequestedObject(object value)
	{
		if (value != null && m_requestedObjects.FirstOrDefault((object item) => object.ReferenceEquals(item, value)) == null)
		{
			Type type = value.GetType();
			ServerStub serverStub = ProxyMap.GetServerStub(type, ServiceHost);
			if (serverStub != null)
			{
				m_requestedObjects.Add(value);
			}
		}
	}
}

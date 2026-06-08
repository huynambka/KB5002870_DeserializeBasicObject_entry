using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPObjectModelTypeCollection : SPAutoSerializingObject, IEnumerable<SPObjectModelType>, IEnumerable
{
	private const string GetPrefix = "get_";

	private const string SetPrefix = "set_";

	[Persisted]
	private Dictionary<Guid, SPObjectModelType> m_types;

	private bool m_hasMethods;

	private bool m_hasGetProperties;

	private bool m_hasSetProperties;

	private bool m_flagsInited;

	private Dictionary<Guid, SPObjectModelType> Types
	{
		get
		{
			Dictionary<Guid, SPObjectModelType> dictionary = m_types;
			if (dictionary == null)
			{
				dictionary = (m_types = new Dictionary<Guid, SPObjectModelType>());
			}
			return dictionary;
		}
	}

	internal bool HasMethods
	{
		get
		{
			EnsureInitHasFlags();
			return m_hasMethods;
		}
	}

	internal bool HasGetProperties
	{
		get
		{
			EnsureInitHasFlags();
			return m_hasGetProperties;
		}
	}

	internal bool HasSetProperties
	{
		get
		{
			EnsureInitHasFlags();
			return m_hasSetProperties;
		}
	}

	public int Count => Types.Count;

	public SPObjectModelType this[Type type]
	{
		get
		{
			Guid serverTypeId = GetServerTypeId(type);
			return this[serverTypeId];
		}
	}

	public SPObjectModelType this[Guid typeId]
	{
		get
		{
			Dictionary<Guid, SPObjectModelType> types = Types;
			SPObjectModelType value = null;
			if (types.TryGetValue(typeId, out value))
			{
				return value;
			}
			return null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<SPObjectModelType> IEnumerable<SPObjectModelType>.GetEnumerator()
	{
		return Types.Values.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return Types.Values.GetEnumerator();
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		InitHasFlags();
	}

	private void EnsureInitHasFlags()
	{
		if (!m_flagsInited)
		{
			InitHasFlags();
		}
	}

	private void InitHasFlags()
	{
		Dictionary<Guid, SPObjectModelType> types = m_types;
		m_hasGetProperties = false;
		m_hasSetProperties = false;
		m_hasMethods = false;
		if (types != null)
		{
			foreach (SPObjectModelType value in types.Values)
			{
				if (!m_hasGetProperties && value.GetProperties.Count > 0)
				{
					m_hasGetProperties = true;
				}
				if (!m_hasSetProperties && value.SetProperties.Count > 0)
				{
					m_hasSetProperties = true;
				}
				if (!m_hasMethods && value.Methods.Count > 0)
				{
					m_hasMethods = true;
				}
			}
		}
		m_flagsInited = true;
	}

	public void Add(Type type, string member)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (string.IsNullOrEmpty(member))
		{
			throw new ArgumentNullException("member");
		}
		Guid serverTypeId = GetServerTypeId(type);
		Dictionary<Guid, SPObjectModelType> types = Types;
		SPObjectModelType value = null;
		if (!types.TryGetValue(serverTypeId, out value) || value == null)
		{
			value = new SPObjectModelType();
		}
		value.FullName = type.FullName;
		if (member.StartsWith("get_"))
		{
			string text = member.Substring("get_".Length);
			if (!IsClientPropertyDefined(type, text, isGet: true))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(895629105u, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
			}
			if (!value.GetProperties.Contains(text))
			{
				value.GetProperties.Add(text);
			}
		}
		else if (member.StartsWith("set_"))
		{
			string text2 = member.Substring("set_".Length);
			if (!IsClientPropertyDefined(type, text2, isGet: false))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(895629109u, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
			}
			if (!value.SetProperties.Contains(text2))
			{
				value.SetProperties.Add(text2);
			}
		}
		else
		{
			if (!IsClientMethodDefined(type, member))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(895629110u, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
			}
			if (!value.Methods.Contains(member))
			{
				value.Methods.Add(member);
			}
		}
		types[serverTypeId] = value;
		InitHasFlags();
	}

	public void Remove(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		Guid serverTypeId = GetServerTypeId(type);
		Dictionary<Guid, SPObjectModelType> types = Types;
		types.Remove(serverTypeId);
		InitHasFlags();
	}

	public void Remove(Type type, string member)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (string.IsNullOrEmpty(member))
		{
			throw new ArgumentNullException("member");
		}
		Guid serverTypeId = GetServerTypeId(type);
		SPObjectModelType value = null;
		Dictionary<Guid, SPObjectModelType> types = Types;
		if (types.TryGetValue(serverTypeId, out value) && value != null)
		{
			if (member.StartsWith("get_"))
			{
				string text = member.Substring("get_".Length);
				if (!IsClientPropertyDefined(type, text, isGet: true))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(895629111u, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
				}
				value.GetProperties.Remove(text);
			}
			else if (member.StartsWith("set_"))
			{
				string text2 = member.Substring("set_".Length);
				if (!IsClientPropertyDefined(type, text2, isGet: false))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(895629112u, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
				}
				value.SetProperties.Remove(text2);
			}
			else
			{
				if (!IsClientMethodDefined(type, member))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(895629113u, ULSCat.msoulscat_WSS_General, "member", typeof(ArgumentOutOfRangeException));
				}
				value.Methods.Remove(member);
			}
			if (value.Methods.Count == 0 && value.GetProperties.Count == 0 && value.SetProperties.Count == 0)
			{
				types.Remove(serverTypeId);
			}
		}
		InitHasFlags();
	}

	public void RemoveAll()
	{
		m_types = null;
		InitHasFlags();
	}

	private static Guid GetServerTypeId(Type type)
	{
		ClientCallableTypeAttribute clientCallableTypeAttribute = (ClientCallableTypeAttribute)Attribute.GetCustomAttribute(type, typeof(ClientCallableTypeAttribute));
		if (clientCallableTypeAttribute == null || string.IsNullOrEmpty(clientCallableTypeAttribute.ServerTypeId) || clientCallableTypeAttribute.ValueObject)
		{
			throw new SPException(SPResource.GetString("NotClientCallableClientObject", type.FullName));
		}
		return new Guid(clientCallableTypeAttribute.ServerTypeId);
	}

	private static bool IsClientPropertyDefined(Type type, string propName, bool isGet)
	{
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		PropertyInfo[] properties = type.GetProperties(bindingAttr);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.IsSpecialName || propertyInfo.GetIndexParameters().Length > 0)
			{
				continue;
			}
			Attribute[] customAttributes = Attribute.GetCustomAttributes(propertyInfo, inherit: true);
			foreach (Attribute attribute in customAttributes)
			{
				if (attribute is ClientCallableAttribute clientCallableAttribute && (clientCallableAttribute.Name == propName || (string.IsNullOrEmpty(clientCallableAttribute.Name) && propName == propertyInfo.Name)))
				{
					if ((isGet && propertyInfo.CanRead) || (!isGet && propertyInfo.CanWrite))
					{
						return true;
					}
					return false;
				}
			}
		}
		return false;
	}

	private static bool IsClientMethodDefined(Type type, string methodName)
	{
		ClientCallableTypeAttribute clientCallableTypeAttribute = (ClientCallableTypeAttribute)Attribute.GetCustomAttribute(type, typeof(ClientCallableTypeAttribute));
		if (clientCallableTypeAttribute == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(clientCallableTypeAttribute.GetExpandoFieldValueMethodName) && methodName == "GetFieldValue")
		{
			return true;
		}
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
		MethodInfo[] methods = type.GetMethods(bindingAttr);
		foreach (MethodInfo methodInfo in methods)
		{
			Attribute[] customAttributes = Attribute.GetCustomAttributes(methodInfo, inherit: true);
			foreach (Attribute attribute in customAttributes)
			{
				if (attribute is ClientCallableAttribute clientCallableAttribute && (clientCallableAttribute.Name == methodName || (string.IsNullOrEmpty(clientCallableAttribute.Name) && methodName == methodInfo.Name)))
				{
					return true;
				}
			}
		}
		return false;
	}
}

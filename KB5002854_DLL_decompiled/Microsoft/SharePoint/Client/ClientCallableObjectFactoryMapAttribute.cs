using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public class ClientCallableObjectFactoryMapAttribute : Attribute
{
	private string m_factoryTypeId;

	private Type m_factoryType;

	public string Id
	{
		get
		{
			return m_factoryTypeId;
		}
		set
		{
			m_factoryTypeId = value;
		}
	}

	public Type Type
	{
		get
		{
			return m_factoryType;
		}
		set
		{
			m_factoryType = value;
		}
	}

	public ClientCallableObjectFactoryMapAttribute(string factoryTypeId, Type factoryType)
	{
		m_factoryTypeId = factoryTypeId;
		m_factoryType = factoryType;
	}
}

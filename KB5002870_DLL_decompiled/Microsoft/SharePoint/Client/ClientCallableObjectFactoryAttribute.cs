using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ClientCallableObjectFactoryAttribute : Attribute
{
	private string m_serverTypeId;

	public string ServerTypeId
	{
		get
		{
			return m_serverTypeId;
		}
		set
		{
			m_serverTypeId = value;
		}
	}
}

using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class ClientNamespaceMapAttribute : Attribute
{
	private string m_serverNamespace;

	private string m_scriptClientNamespace;

	private string m_managedClientNamespace;

	public string ServerNamespace => m_serverNamespace;

	public string ScriptClientNamespace
	{
		get
		{
			return m_scriptClientNamespace;
		}
		set
		{
			m_scriptClientNamespace = value;
		}
	}

	public string ManagedClientNamespace
	{
		get
		{
			return m_managedClientNamespace;
		}
		set
		{
			m_managedClientNamespace = value;
		}
	}

	public string ServerStubNamespace { get; set; }

	public ClientNamespaceMapAttribute(string serverNamespace)
	{
		m_serverNamespace = serverNamespace;
	}
}

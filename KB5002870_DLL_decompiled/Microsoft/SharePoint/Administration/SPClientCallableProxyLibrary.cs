using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClientCallableProxyLibrary : SPAutoSerializingObject
{
	[Persisted]
	private string m_assemblyName;

	[Persisted]
	private bool m_supportAppAuth;

	public string AssemblyName
	{
		get
		{
			return m_assemblyName;
		}
		set
		{
			m_assemblyName = value;
		}
	}

	public bool SupportAppAuthentication
	{
		get
		{
			return m_supportAppAuth;
		}
		set
		{
			m_supportAppAuth = value;
		}
	}
}

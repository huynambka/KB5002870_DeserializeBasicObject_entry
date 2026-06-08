using System;
using System.Configuration.Provider;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Security;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class LdapProviderException : ProviderException
{
	public LdapProviderException()
	{
	}

	public LdapProviderException(string msg)
	{
	}

	public LdapProviderException(string msg, Exception e)
	{
	}

	protected LdapProviderException(SerializationInfo i, StreamingContext c)
	{
	}
}

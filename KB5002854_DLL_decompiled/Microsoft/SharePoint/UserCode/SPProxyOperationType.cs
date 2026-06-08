using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProxyOperationType : SPAutoSerializingObject, IEquatable<SPProxyOperationType>
{
	[Persisted]
	private string assemblyName;

	[Persisted]
	private string typeName;

	public string AssemblyName => assemblyName;

	public string TypeName => typeName;

	public SPProxyOperationType()
	{
	}

	public SPProxyOperationType(string assemblyName, string typeName)
	{
		this.assemblyName = assemblyName;
		this.typeName = typeName;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Equals(SPProxyOperationType other)
	{
		if (other == null)
		{
			return false;
		}
		if (string.Equals(AssemblyName, other.AssemblyName, StringComparison.Ordinal))
		{
			return string.Equals(TypeName, other.TypeName, StringComparison.Ordinal);
		}
		return false;
	}
}

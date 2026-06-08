using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class DirectoryServiceNamingContext
{
	public List<string> ContainersExcluded
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public List<string> ContainersIncluded
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public string DistinguishedName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string DomainName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsConfigurationNamingContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsDomain
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Guid ObjectId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public List<string> PreferredDomainControllers
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool UseOnlyPreferredDomainControllers
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public DirectoryServiceNamingContext(string distinguishedName, string domainName, bool isDomain, Guid objectId, List<string> containersIncluded, List<string> containersExcluded, List<string> preferredDomainControllers, bool useOnlyPreferredDomainControllers, bool isConfigurationNamingContext)
	{
	}

	public DirectoryServiceNamingContext(string distinguishedName, string domainName, bool isDomain, Guid objectId, List<string> containersIncluded, List<string> containersExcluded, List<string> preferredDomainControllers, bool useOnlyPreferredDomainControllers)
	{
	}

	internal void RemovePreferredDomainControllers()
	{
	}
}

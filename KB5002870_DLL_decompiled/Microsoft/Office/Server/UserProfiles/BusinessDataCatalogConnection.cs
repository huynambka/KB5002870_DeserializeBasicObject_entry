using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BusinessDataCatalogConnection : Connection
{
	internal override string DisplayNamePrefix
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string EntityName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string EntityNamespace
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string FilterName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string MappedAttribute
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string ProfilePropertyName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string SystemName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal BusinessDataCatalogConnection(ConnectionManager ds, MAConfiguration maConfiguration)
	{
	}

	internal BusinessDataCatalogConnection(ConnectionManager ds, string displayName, string systemName, string entityName, string entityNamespace, string profilePropertyName, string mappedPropertyAttributeName, List<DSMLAttribute> attributeList)
	{
	}

	internal BusinessDataCatalogConnection(ConnectionManager ds, string displayName, string systemName, string entityName, string entityNamespace, string profilePropertyName, string filterName, string mappedPropertyAttributeName, List<DSMLAttribute> attributeList)
	{
	}

	internal override void UpdateInternal()
	{
	}

	public override void Delete()
	{
	}
}

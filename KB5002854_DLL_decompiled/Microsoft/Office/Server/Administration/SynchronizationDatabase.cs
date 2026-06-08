using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[Guid("EF7B51D9-01E5-4475-B0E9-D3EA85F9C6DF")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SynchronizationDatabase : Microsoft.Office.Server.Administration.BaseDatabase
{
	internal bool? UpgradedDB
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SynchronizationDatabase()
	{
	}

	internal SynchronizationDatabase(SPDatabaseParameters parameters)
	{
	}

	public override void Provision()
	{
	}

	internal void EnableServiceBroker()
	{
	}

	internal static string CreateASCIIName()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string EnsureASCIIName(string syncDBName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

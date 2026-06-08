using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class BaseDatabase : SPDatabase
{
	public override bool CanSelectForBackup
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool CanSelectForRestore
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsAvailable
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SqlSession SqlSession
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected internal bool WasCreated
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public BaseDatabase()
	{
	}

	internal BaseDatabase(SPDatabaseParameters parameters)
	{
	}

	internal void RevokeApplicationAccess(SecurityIdentifier sid)
	{
	}

	internal void RevokeApplicationAccess(SecurityIdentifier sid, string role)
	{
	}

	internal void EnsureApplicationAccess(SecurityIdentifier sid)
	{
	}

	internal void EnsureApplicationAccess(SecurityIdentifier sid, string role)
	{
	}
}

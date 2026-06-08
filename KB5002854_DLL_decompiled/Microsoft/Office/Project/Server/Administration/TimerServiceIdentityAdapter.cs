using System;
using Microsoft.Office.Project.Server.Data;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

internal sealed class TimerServiceIdentityAdapter : IServiceIdentityWithAccessToDatabase
{
	public string Name => ((SPPersistedObject)SPFarm.Local.TimerService).Name;

	public Guid Id => ((SPPersistedObject)SPFarm.Local.TimerService).Id;

	public string NewUsername => ((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity.Username;

	public SqlDatabaseRole[] SqlRolesTheIdentityMustBeIn => new SqlDatabaseRole[1] { SqlDatabaseRole.DatabaseOwner };

	public static IServiceIdentityWithAccessToDatabase GetInstance()
	{
		return new TimerServiceIdentityAdapter();
	}
}

using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.UserProfiles.PowerShell;

internal class ProfileTransferDatabase
{
	internal static Microsoft.Office.Server.UserProfiles.PowerShell.ProfileTransferDatabase CreateDatabase(string fileName, Guid[] partitionIDs, Guid[] targetPartitionIDs, SPDatabase database, int batchSize, SPServer server, string dbOwner)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.PowerShell.ProfileTransferDatabase AttachDatabase(string fileName, Guid[] partitionIDs, SPDatabase database, int batchSize, SPServer server)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void DetachDB()
	{
	}

	internal void DeleteDB()
	{
	}

	internal void CheckVersionsMatch()
	{
	}

	internal void ExportData(SPCmdlet cmdlet, bool excludeEventLogs, bool setStateToHidden)
	{
	}

	internal void ImportData(SPCmdlet cmdlet, bool excludeEventLogs)
	{
	}
}

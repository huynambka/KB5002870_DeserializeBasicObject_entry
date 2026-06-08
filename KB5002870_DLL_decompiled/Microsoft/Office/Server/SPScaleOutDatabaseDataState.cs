using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPScaleOutDatabaseDataState
{
	public int PartitionCount { get; private set; }

	public long TotalWeight { get; private set; }

	public SPScaleOutDatabaseDataRange Range { get; private set; }

	public SPDatabase Database { get; private set; }

	internal SPScaleOutDatabaseDataState(int partitionCount, long totalWeight, SPScaleOutDatabaseDataRange range, SPDatabase database)
	{
		PartitionCount = partitionCount;
		TotalWeight = totalWeight;
		Range = range;
		Database = database;
	}
}

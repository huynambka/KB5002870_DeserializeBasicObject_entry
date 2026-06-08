using System;

namespace Microsoft.Office.Server;

internal class SPScaleOutDatabaseLogDatabaseInformation
{
	public DateTime MajorActionStartTime { get; private set; }

	public Guid ScaleOutDatabaseId { get; private set; }

	internal SPScaleOutDatabaseLogDatabaseInformation(DateTime majorActionStartTimeOnOther, Guid scaleOutDatabaseIdOnOther)
	{
		MajorActionStartTime = majorActionStartTimeOnOther;
		ScaleOutDatabaseId = scaleOutDatabaseIdOnOther;
	}
}

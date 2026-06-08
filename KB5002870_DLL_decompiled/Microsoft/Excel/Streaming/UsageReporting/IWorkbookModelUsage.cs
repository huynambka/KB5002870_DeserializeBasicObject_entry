using System;

namespace Microsoft.Excel.Streaming.UsageReporting;

internal interface IWorkbookModelUsage
{
	Guid Connect(Guid modelHandle, string userName);

	Guid Load(string serverName, string databaseName, string imageUrl, string imageID, int fileVersion, string userName, int imageSize, int dbSize, int healthScore, int elapsedTime);

	void MachineHealthCalculated(string serverName, long highMemoryLimitKB, long lowMemoryLimitKB, long memoryUsageKB, long shrinkableMemoryKB, int percentProcessorUtilization);

	void RequestComplete(Guid connectionHandle, RequestType reqType, int elapsedTime);

	void Unload(Guid modelHandle, int elapsedTime);

	void UnloadAbandoned(string serverName, string databaseName, string imageUrl, int elapsedTime);
}

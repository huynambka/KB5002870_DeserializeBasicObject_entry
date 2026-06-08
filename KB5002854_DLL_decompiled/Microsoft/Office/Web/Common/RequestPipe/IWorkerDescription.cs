namespace Microsoft.Office.Web.Common.RequestPipe;

public interface IWorkerDescription
{
	string WorkerName { get; }

	string AppDllName { get; }

	string AppServerTypeName { get; }

	uint ActiveInstanceCount { get; }

	WorkerType WorkerType { get; }

	bool IsCurrentRole { get; }

	uint RecycleThreshold { get; }

	uint KeepAliveTimeOut { get; }

	uint WorkerTimeOut { get; }

	bool IsSandBoxed { get; }

	string ValidationDll { get; }

	string ValidationTypeName { get; }

	string[] ValidOutputFileExtensions { get; }

	string[] ProcessWhiteList { get; }

	bool IsBatchedTracing { get; }

	int QuotaFileHandlesPerConversion { get; }

	int QuotaLogsPerConversion { get; }

	uint QuotaCommittedMemory { get; }

	void SetProperties(string appDllName, string viewerServerTypeName, uint activeInstanceCount, uint recycleThreshold, uint keepAliveTimeOut, uint workerTimeOut, bool isSandBoxed, string validationDll, string validationType, string[] validExtensions, string[] processWhiteList, bool isBatchedTracing, int quotaFileHandlesPerConversion, int quotaLogsPerConversion, uint quotaCommittedMemory);
}

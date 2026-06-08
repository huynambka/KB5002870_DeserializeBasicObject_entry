namespace Microsoft.Office.Web.Common.RequestPipe;

public sealed class WorkerDescription : IWorkerDescription
{
	public uint RecycleThreshold { get; private set; }

	public uint ActiveInstanceCount { get; private set; }

	public string WorkerName { get; private set; }

	public string AppDllName { get; private set; }

	public string AppServerTypeName { get; private set; }

	public WorkerType WorkerType { get; private set; }

	public bool IsCurrentRole { get; private set; }

	public bool IsSandBoxed { get; private set; }

	public uint KeepAliveTimeOut { get; private set; }

	public uint WorkerTimeOut { get; private set; }

	public string ValidationDll { get; private set; }

	public string ValidationTypeName { get; private set; }

	public string[] ValidOutputFileExtensions { get; private set; }

	public string[] ProcessWhiteList { get; private set; }

	public bool IsBatchedTracing { get; private set; }

	public int QuotaFileHandlesPerConversion { get; private set; }

	public int QuotaLogsPerConversion { get; private set; }

	public uint QuotaCommittedMemory { get; private set; }

	public WorkerDescription(string workerName, WorkerType workerType)
	{
		Init(workerName, workerType, isCurrentRole: false);
	}

	public WorkerDescription(IWorkerDescription workerDescription)
	{
		Init(workerDescription.WorkerName, workerDescription.WorkerType, workerDescription.IsCurrentRole);
		SetProperties(workerDescription.AppDllName, workerDescription.AppServerTypeName, workerDescription.ActiveInstanceCount, workerDescription.RecycleThreshold, workerDescription.KeepAliveTimeOut, workerDescription.WorkerTimeOut, workerDescription.IsSandBoxed, workerDescription.ValidationDll, workerDescription.ValidationTypeName, workerDescription.ValidOutputFileExtensions, workerDescription.ProcessWhiteList, workerDescription.IsBatchedTracing, workerDescription.QuotaFileHandlesPerConversion, workerDescription.QuotaLogsPerConversion, workerDescription.QuotaCommittedMemory);
	}

	public void Init(string workerName, WorkerType workerType, bool isCurrentRole)
	{
		WorkerName = workerName;
		WorkerType = workerType;
		IsCurrentRole = isCurrentRole;
	}

	public void SetProperties(string appDllName, string appServerTypeName, uint activeInstanceCount, uint recycleThreshold, uint keepAliveTimeOut, uint workerTimeOut, bool isSandBoxed, string validationDll, string validationType, string[] validExtensions, string[] processWhiteList, bool isBatchedTracing, int quotaFileHandlesPerConversion, int quotaLogsPerConversion, uint quotaCommittedMemory)
	{
		AppDllName = appDllName;
		AppServerTypeName = appServerTypeName;
		ActiveInstanceCount = activeInstanceCount;
		IsCurrentRole = true;
		RecycleThreshold = recycleThreshold;
		KeepAliveTimeOut = keepAliveTimeOut;
		WorkerTimeOut = workerTimeOut;
		IsSandBoxed = isSandBoxed;
		ValidationDll = validationDll;
		ValidationTypeName = validationType;
		ValidOutputFileExtensions = validExtensions;
		ProcessWhiteList = processWhiteList;
		IsBatchedTracing = isBatchedTracing;
		QuotaFileHandlesPerConversion = quotaFileHandlesPerConversion;
		QuotaLogsPerConversion = quotaLogsPerConversion;
		QuotaCommittedMemory = quotaCommittedMemory;
	}
}

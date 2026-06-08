using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.PowerPoint.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.RequestPipe;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal sealed class ConversionEnvironment : IAppManagerEnvironment, IEnvironment
{
	private Dictionary<string, IWorkerDescription> m_workerDescriptions = new Dictionary<string, IWorkerDescription>();

	private Guid m_id = Guid.NewGuid();

	public TimeSpan RequestTimeout => new TimeSpan(0, 0, 0, 0, Config.GetValue("RequestTimeoutInMilliseconds", 0));

	public string BackendAppServiceConfigName
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string BackendAppServiceHostAddress
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string AppServerHostExe => "pptworker.exe";

	public string AppServerHostPath => Path.Combine(SetupUtility.InstallLocation, "WebServices\\ConversionServices");

	public string AppChannelServiceHostAddress => "net.pipe://127.0.0.1/PowerPointConversion" + m_id;

	public Dictionary<string, IWorkerDescription> WorkerDescriptions => m_workerDescriptions;

	public bool UseLocalStore => true;

	public string LocalCacheStoreDirectory => PowerPointConversionServiceApplication.Current.CachePath;

	public TimeSpan ExpireDocumentsFromBackendCacheTime => new TimeSpan(0, 0, 0, checked((int)PowerPointConversionServiceApplication.Current.CacheExpirationPeriodInSeconds));

	public TimeSpan ExpireDocumentFromBackendCacheIfNotAccessedTime => new TimeSpan(0, 0, 0, checked((int)Config.GetValue("ExpireDocumentFromBackendCacheIfNotAccessedTime", 120000u)));

	public int BackendCacheStreamingBufferSize => Config.GetValue("BackendCacheStreamingBufferSize", 262144);

	public int MaxBackendQueuedConversions => 0;

	public int MaxBackendWaitingQueuePosition => 0;

	public int MaxBackendConcurrentDataCalls => Config.GetValue("MaxBackendConcurrentDataCalls", 200);

	public int MaxBackendWaitingDataCalls => Config.GetValue("MaxBackendWaitingDataCalls", 50);

	public int MaxBackendConcurrentDownloads => 0;

	public bool IsStrongNamingNeeded => true;

	public WorkerType WorkerTypesFromCurrentServerRoles => WorkerType.WorkerType2;

	public uint MaxStarvationCount => 0u;

	public event EventHandler Updated;

	public ConversionEnvironment()
	{
		WorkerDescription workerDescription = new WorkerDescription("PowerPointServer", WorkerType.WorkerType2);
		checked
		{
			workerDescription.SetProperties("pptconversion.dll", "PowerPointServer.PowerPointServer", PowerPointConversionServiceApplication.Current.WorkerProcessCount, PowerPointConversionServiceApplication.Current.MaximumConversionsPerWorker, PowerPointConversionServiceApplication.Current.WorkerKeepAliveTimeoutInSeconds * 1000, PowerPointConversionServiceApplication.Current.WorkerTimeoutInSeconds * 1000, isSandBoxed: true, "Microsoft.Office.Server.PowerPoint.dll", "Microsoft.Office.Server.PowerPoint.Conversion.OutputValidator", new string[6] { ".png", ".jpg", ".pptx", ".pdf", ".xps", ".xml" }, new string[1] { "dw20.exe" }, isBatchedTracing: true, Config.GetValue("PowerPointServerQuotaFileHandlesPerConversion", 50), Config.GetValue("PowerPointServerQuotaLogStatementsPerConversion", 1000000), Config.GetValue("PowerPointServerQuotaCommittedMemoryInMB", 2048u));
			m_workerDescriptions.Add("Worker1", workerDescription);
		}
	}

	public void Update()
	{
		if (this.Updated != null)
		{
			this.Updated(this, null);
		}
	}

	public WorkerType GetWorkerType(string workerName)
	{
		return WorkerType.WorkerType2;
	}

	public IWorkerDescription GetWorkerDescription(WorkerType workerType)
	{
		return m_workerDescriptions["Worker1"];
	}
}

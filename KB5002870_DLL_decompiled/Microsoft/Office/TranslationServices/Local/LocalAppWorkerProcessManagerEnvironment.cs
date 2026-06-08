using System;
using System.Collections.Generic;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Web.Common.RequestPipe;

namespace Microsoft.Office.TranslationServices.Local;

internal sealed class LocalAppWorkerProcessManagerEnvironment : Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment
{
	private WorkerDescription m_workerDescription;

	private Dictionary<string, IWorkerDescription> m_workerDescriptions;

	public override WorkerType WorkerTypesFromCurrentServerRoles => WorkerType.WorkerType1;

	public override Dictionary<string, IWorkerDescription> WorkerDescriptions => m_workerDescriptions;

	internal LocalAppWorkerProcessManagerEnvironment(ConversionServiceApplication serviceApp, Guid id)
		: base(id)
	{
		Log.TraceTag(1832482154u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Creating conversion manager with id {0}", serviceApp, id);
		m_workerDescription = new WorkerDescription("TranslationWorker", WorkerType.WorkerType1);
		m_workerDescription.SetProperties("TranslationWorker.dll", "TranslationViewerServer", (uint)serviceApp.TotalActiveProcesses, (uint)serviceApp.RecycleProcessThreshold, (uint)serviceApp.KeepAliveTimeout.TotalMilliseconds, (uint)serviceApp.MaximumConversionTime.TotalMilliseconds, isSandBoxed: true, null, null, null, null, Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment.GetBaseSetting("TranslationServiceIsBatchedTracing", defaultValue: false), Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment.GetBaseSetting("TranslationServiceQuotaFileHandlesPerConversion", 30), Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment.GetBaseSetting("TranslationServiceQuotaLogStatementsPerConversion", 75), Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment.GetBaseSetting("TranslationServiceQuotaCommittedMemoryInMB", 2048u));
		m_workerDescriptions = new Dictionary<string, IWorkerDescription> { { m_workerDescription.WorkerName, m_workerDescription } };
	}

	public override IWorkerDescription GetWorkerDescription(WorkerType workerType)
	{
		return m_workerDescription;
	}

	public override WorkerType GetWorkerType(string workerName)
	{
		return WorkerType.WorkerType1;
	}
}

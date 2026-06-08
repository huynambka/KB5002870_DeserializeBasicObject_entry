using System;
using System.Collections.Generic;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Word.Server.Service;

namespace Microsoft.Office.Word.Server.Local;

internal sealed class LocalAppWorkerProcessManagerEnvironment : Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment
{
	private Dictionary<string, IWorkerDescription> m_workerDescriptions;

	private WorkerDescription m_workerDescription;

	private WordServiceApplication m_serviceApp;

	public override WorkerType WorkerTypesFromCurrentServerRoles => GetWorkerType("WordAutomationServices");

	public override Dictionary<string, IWorkerDescription> WorkerDescriptions => m_workerDescriptions;

	internal LocalAppWorkerProcessManagerEnvironment(ConversionServiceApplication serviceAppBase, Guid id)
		: base(id)
	{
		WordServiceApplication wordServiceApplication = (WordServiceApplication)serviceAppBase;
		Log.TraceTag(1832024168u, Log.Category.TimerJob, Log.Level.Verbose, "{0:T}: Creating conversion manager with id {0}", wordServiceApplication, id);
		m_serviceApp = wordServiceApplication;
		m_workerDescriptions = new Dictionary<string, IWorkerDescription>(1);
		m_workerDescription = new WorkerDescription("WordAutomationServices", WorkerType.WorkerType1);
		m_workerDescription.SetProperties("WdsrvWorker.dll", Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment.GetBaseSetting("WordServerClass", "WACWS"), (uint)wordServiceApplication.TotalActiveProcesses, (uint)wordServiceApplication.RecycleProcessThreshold, (uint)wordServiceApplication.KeepAliveTimeout.TotalMilliseconds, (uint)wordServiceApplication.MaximumConversionTime.TotalMilliseconds, !wordServiceApplication.DisableSandbox, null, null, null, null, Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment.GetBaseSetting("WordServerIsBatchedTracing", defaultValue: true), Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment.GetBaseSetting("WordServerQuotaFileHandlesPerConversion", 30), Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment.GetBaseSetting("WordServerQuotaLogStatementsPerConversion", 75), Microsoft.Office.ConversionServices.Local.LocalAppWorkerProcessManagerEnvironment.GetBaseSetting("WordServerQuotaCommittedMemoryInMB", 2048u));
		m_workerDescriptions.Add("WordAutomationServices", m_workerDescription);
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

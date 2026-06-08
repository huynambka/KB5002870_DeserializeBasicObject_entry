using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server;

internal class BackgroundTasks
{
	private static BackgroundTasks SingletonInstance = new BackgroundTasks();

	private TaskScheduler taskScheduler;

	private object lockObject = new object();

	public static BackgroundTasks Instance
	{
		get
		{
			ULS.SendTraceTag(1681155960u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "BackgroundTasks instance accesed.");
			return SingletonInstance;
		}
	}

	private BackgroundTasks()
	{
	}

	public void Start()
	{
		if (!SecureStoreServiceHostFactory.IsCreateServiceHostInvoked)
		{
			return;
		}
		if (taskScheduler != null)
		{
			ULS.SendTraceTag(1681155961u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Monitorable, "BackgroundTasks.Start - The TaskScheduler is not null.");
			return;
		}
		List<ITask> list = new List<ITask>(2);
		SecureStoreServiceApplication.Current.TargetApplicationManager.GetAuditInfo(out var purgeAuditDays, out var _);
		SPSqlCommand purgeAuditCommand = SecureStoreServiceApplication.Current.DatabaseProvider.GetPurgeAuditCommand(purgeAuditDays);
		list.Add(new SqlCommandTask(TimeSpan.FromHours(24.0), enabled: true, purgeAuditCommand, ULSEvent.eventSECURESTORE_PURGE_AUDIT_RECORDS_RESULTS_SUCCESS, ULSEvent.eventSECURESTORE_PURGE_AUDIT_RECORDS_FAILED));
		SPSqlCommand purgeTicketCommand = SecureStoreServiceApplication.Current.DatabaseProvider.GetPurgeTicketCommand();
		list.Add(new SqlCommandTask(TimeSpan.FromHours(24.0), enabled: true, purgeTicketCommand, ULSEvent.eventSECURESTORE_PURGE_TICKET_RESULTS_SUCCESS, ULSEvent.eventSECURESTORE_PURGE_TICKETS_FAILED));
		lock (lockObject)
		{
			if (taskScheduler != null)
			{
				ULS.SendTraceTag(1681155962u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "BackgroundTasks.Start - The TaskScheduler is not null. Failed in 2nd check.");
				string message = Resources.ResourceManager.GetString("Task_TasksAlreadyRunning");
				throw new InvalidOperationException(message);
			}
			ULS.SendTraceTag(1681156144u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "BackgroundTasks.Start - Starting TaskScheduler");
			taskScheduler = new TaskScheduler(list);
			taskScheduler.Start();
			ULS.SendTraceTag(1681156145u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "BackgroundTasks.Start - Started TaskScheduler");
		}
	}

	public void Stop()
	{
		if (taskScheduler == null)
		{
			ULS.SendTraceTag(1681156146u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "BackgroundTasks.Stop - The TaskScheduler is null.");
			return;
		}
		lock (lockObject)
		{
			if (taskScheduler == null)
			{
				ULS.SendTraceTag(1681156147u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "BackgroundTasks.Stop - The TaskScheduler is null. Failed in 2nd check.");
				return;
			}
			ULS.SendTraceTag(1681156148u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "BackgroundTasks.Stop - Stopping TaskScheduler");
			taskScheduler.Stop();
			taskScheduler = null;
			ULS.SendTraceTag(1681156149u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "BackgroundTasks.Stop - Stopped TaskScheduler");
		}
	}
}

using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.ExchangeSync;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ExchangeOofSyncScheduledTimerJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	public string Name => "ExchangeOofSyncScheduled";

	public string DisplayName => PSResourceManager.PSI.GetString("EXCHANGEOOFSYNCSCHEDULED_TIMERJOB_TITLE");

	public string Description => PSResourceManager.PSI.GetString("EXCHANGEOOFSYNCSCHEDULED_TIMERJOB_DESCRIPTION");

	public bool IsReadOnlySafe => false;

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(IPlatformContext context)
	{
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(context);
		if (readOnlySettings.GetValue<bool?>("WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED") != true)
		{
			return;
		}
		context.Error.SendTraceTag(4244630u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, $"Exchange Sync is enabled, enqueueing a calendar out of office sync job.");
		ExchangeProfileDataSet exchangeProfileDataSet = context.Dal.Operational.Statusing.ReadResourcesForExchangeCalOofSync();
		if (exchangeProfileDataSet != null && exchangeProfileDataSet.Profile.Count != 0)
		{
			QueueSystem queueSystem = new QueueSystem(context);
			try
			{
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ExchangeCalOofSync, QueueConstants.QueueMsgPriority.LowPriority, ExchangeCalendarSyncUtil.ExchangeCalOOfSyncCorrelationUID, PSUtility.NewSequentialUid());
				queueSender.Send(new ExchangeCalendarOofSyncUpdate(exchangeProfileDataSet));
				queueSender.EndMessageGroup();
			}
			catch (CorrelationBlockedException)
			{
				context.Error.SendTraceTag(4244631u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.High, "Ran into a blocking correlation.");
				throw;
			}
			context.Error.SendTraceTag(4244632u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Medium, $"Enqueued a calendar out of office sync job.");
		}
	}
}

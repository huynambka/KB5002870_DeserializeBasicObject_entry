using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

[Guid("FCD14F7A-E0EE-4CA4-992E-AA3D14AF3C4A")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class RecordsRepositoryJobDefinition : SPAllSitesJobDefinition
{
	public const string JobName = "RouterProcessingJob";

	private const string LastRunKey = "dlc_RouterJobLastRun";

	private const int MaxRunningTimeThresholdInMinutes = 1320;

	public override bool EnableBackup => true;

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.RecordsRepositoryJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.RecordsRepositoryJobDescription);

	public RecordsRepositoryJobDefinition()
	{
	}

	public RecordsRepositoryJobDefinition(SPWebApplication webApp)
		: base("RouterProcessingJob", webApp)
	{
	}

	[Obsolete("Please use RecordsRepositoryJobDefinition(SPWebApplication).")]
	public RecordsRepositoryJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
	{
		throw new InvalidOperationException();
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RouterProcessingTimerJob" + ((SPPersistedObject)contentDatabase).Id.ToString(), TaggingUtilities.ReserveTag(22341701u), TaggingUtilities.ReserveTag(22341702u), TaggingUtilities.ReserveTag(22341703u), (SPLogType)1);
		DateTime now = DateTime.Now;
		ULS.SendTraceTag(1952608611u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Medium, "Content Organizer Processing has started on contentDB: " + ((SPPersistedObject)contentDatabase).Name);
		((SPAllSitesJobDefinition)this).Execute(contentDatabase, jobState);
		DateTime now2 = DateTime.Now;
		ULS.SendTraceTag(1952608614u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Medium, "Content Organizer Processing has finished.\nTime Spent: {0}. Database: {1}.", now2.Subtract(now).ToString(), ((SPPersistedObject)contentDatabase).Name);
		if (now2.Subtract(now).TotalMinutes > 1320.0)
		{
			sPReliabilityMonitor.UnexpectedFailure(new Exception($"Router processing job has been running longer than the thread hold of {1320} minutes for contentDB: {((SPPersistedObject)contentDatabase).Name}"));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
	}

	public override void ProcessSite(SPSite siteToProcess, SPJobState jobState)
	{
		if (siteToProcess == null)
		{
			throw new ArgumentNullException("siteToProcess");
		}
		ULS.SendTraceTag(22128201u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Medium, "Content Organizer Processing on site: " + siteToProcess.Url);
		try
		{
			TimerJobUtility tju = new TimerJobUtility("RouterProcessingJob", jobState);
			tju.CancellationGranularity = IterationGranularity.Item;
			tju.ResumeGranularity = IterationGranularity.Web;
			tju.ProcessSite(siteToProcess, delegate(SPSite site)
			{
				ProcessEachSite(tju, site);
			});
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcRtgProcessingFailedSite_ss.Send(siteToProcess.Url, ex.ToString());
		}
	}

	internal void ProcessEachSite(TimerJobUtility tju, SPSite site)
	{
		tju.ProcessSite(site, delegate(SPWeb web)
		{
			EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(web);
			if (ecmDocumentRoutingWeb.IsRoutingEnabled)
			{
				if (ecmDocumentRoutingWeb.IsEmailRoutingEnabled)
				{
					EmailRecordsHandler.ProcessEmailRecords(web, tju);
				}
				ecmDocumentRoutingWeb.SyncAllShadowContentTypes();
				ecmDocumentRoutingWeb.ProcessWaitingFiles(tju);
				try
				{
					((StringDictionary)(object)site.RootWeb.Properties)["dlc_RouterJobLastRun"] = DateTime.UtcNow.ToString();
					site.RootWeb.Properties.Update();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35136336u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Medium, "RoutingProcessJob: Unable to update lastRunTime property of site [{0}].  Exception: {1}", site.Url, ex);
				}
			}
		}, delegate(SPWeb web, Exception e)
		{
			ULSEvent.eventDlcRtgProcessingFailedWeb_ss.Send(web.Url, e.ToString());
			return false;
		});
	}
}

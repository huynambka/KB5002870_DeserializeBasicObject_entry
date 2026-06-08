using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Internal;

[Guid("4A0CA3A2-FF35-44CD-96DB-78D17CD7E778")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class HoldReportJobDefinition : SPAllSitesJobDefinition
{
	internal const string JobName = "HoldProcessing";

	internal const string JobScope = "Hold Report Generation and Hold Release Processing";

	public override bool EnableBackup => true;

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.HoldJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.HoldReportJobDescription);

	public HoldReportJobDefinition()
	{
	}

	public HoldReportJobDefinition(SPWebApplication webApp)
		: base("HoldProcessing", webApp)
	{
	}

	[Obsolete("Please use HoldReportJobDefinition(SPWebApplication).")]
	public HoldReportJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
	{
		throw new InvalidOperationException();
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		DateTime now = DateTime.Now;
		ULSEvent.eventDlcHoldTimerJobStarted.Send();
		ULS.SendTraceTag(947482728u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Hold processing has started.");
		((SPAllSitesJobDefinition)this).Execute(contentDatabase, jobState);
		DateTime now2 = DateTime.Now;
		ULSEvent.eventDlcHoldTimerJobStopped.Send();
		ULS.SendTraceTag(1952608374u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Hold processing has finished.\nTime Spent: {0}. Database: {1}.", now2.Subtract(now).ToString(), ((SPPersistedObject)contentDatabase).Name);
	}

	public override void ProcessSite(SPSite siteToProcess, SPJobState jobState)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (siteToProcess == null)
		{
			throw new ArgumentNullException("siteToProcess");
		}
		try
		{
			if ((int)siteToProcess.AdministrationSiteType == 1)
			{
				return;
			}
			TimerJobUtility tju = new TimerJobUtility("HoldProcessing", jobState);
			tju.DisableEventFiring = true;
			tju.ProcessSite(siteToProcess, delegate(SPSite site)
			{
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Expected O, but got Unknown
				try
				{
					Hold.PerfmonManager.PerfmonInstanceCreate(site.Url, site.ID);
					SPMonitoredScope val = new SPMonitoredScope("Hold Report Generation and Hold Release Processing");
					try
					{
						if (Hold.IsEdiscoverySubscriptionHub(site))
						{
							SPList holdsList = Hold.GetHoldsList(site.RootWeb);
							try
							{
								Hold.EnableEdiscoveryForAllSubscriptionSites(holdsList);
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(946501238u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Unable to enable ediscovery across the subscription. Error : {0}", ex2.Message);
							}
						}
						using Hold.HoldsListCache holdsListCache = new Hold.HoldsListCache(site);
						if (holdsListCache.HoldsLists.Count > 0 || Records.IsInPlaceRecordsEnabled(site))
						{
							HoldReportsWriter reportsWriter = new HoldReportsWriter(site);
							try
							{
								reportsWriter.Initialize(holdsListCache.HoldsLists);
								tju.ProcessSite(site, delegate(SPWeb web)
								{
									if (Hold.IsHoldUsed(web) || Records.IsInPlaceRecordsEnabled(web))
									{
										Hold.ProcessAndReport(web, tju, reportsWriter, removeMissingHolds: true);
									}
								}, delegate(SPWeb web, Exception e)
								{
									ULSEvent.eventDlcHoldProcessingFailedSite_ss.Send(site.Url, e.ToString());
									return false;
								});
								reportsWriter.EndAllReports();
								return;
							}
							finally
							{
								if (reportsWriter != null)
								{
									((IDisposable)reportsWriter).Dispose();
								}
							}
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				finally
				{
					Hold.PerfmonManager.PerfmonInstanceClose(site.ID);
				}
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7742977u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Exception when processing Holds. Error : {0}", ex.ToString());
			ULSEvent.eventDlcHoldProcessingFailedSite_ss.Send(siteToProcess.Url, ex.ToString());
		}
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("611573DB-FDED-471e-9249-D899956FBD3F")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWorkItemJobDefinition : SPPausableJobDefinition
{
	private bool m_obsoleteProcessWorkItemsOverriden;

	protected virtual bool EnableRandomDatabaseProcessing => false;

	public virtual int BatchFetchLimit => SPWebService.ContentService.WorkItemEventDeliveryBatchSize;

	public virtual bool AutoDeleteWorkItemWhenException => true;

	public SPWorkItemJobDefinition()
	{
	}

	[Obsolete("Use the simplified SPWorkItemJobDefinition constructor", false)]
	public SPWorkItemJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
		: base(name, webApplication, null, SPJobLockType.ContentDatabase)
	{
	}

	[Obsolete("Use the simplified SPWorkItemJobDefinition constructor", false)]
	public SPWorkItemJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
		: base(name, service, null, SPJobLockType.None)
	{
	}

	protected SPWorkItemJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, null, SPJobLockType.ContentDatabase)
	{
	}

	protected SPWorkItemJobDefinition(string name, SPWebApplication webApplication, SPJobLockType lockType)
		: base(name, webApplication, null, lockType)
	{
	}

	internal SPWorkItemJobDefinition(string name, SPService service)
		: base(name, service, null, SPJobLockType.None)
	{
	}

	internal bool IsNoLockTypeDBPartitioningFlightEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NoLockTypeDBPartitioningFlight);
	}

	internal bool ShouldUseExclusionListForPartitioning()
	{
		Guid id = new Guid("A687CDBC-7A3A-42EC-89D8-9E8B88E3A9D3");
		bool flag = !SPKillSwitch.IsActivated(id, "1/15/2018", "ExclusionListForPartitioningTimerJobsAndDBs");
		ULS.SendTraceTag(35484759u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:ShouldUseExclusionListForPartitioning]: shouldUseExclusionListForPartitioning value is [{0}] after KS check. ", flag);
		return flag;
	}

	internal bool ShouldUsePartitioningBuckets()
	{
		Guid id = new Guid("30135A00-BBCB-4700-908F-93D205D684DC");
		bool flag = !SPKillSwitch.IsActivated(id, "1/15/2018", "ShouldUsePartitioningBucketsKillswitch");
		ULS.SendTraceTag(35484760u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:ShouldUsePartitioningBuckets]: shouldUsePartitioningBuckets value is [{0}] after KS check.", flag);
		return flag;
	}

	public override void Execute(SPJobState jobState)
	{
		SPWebApplication sPWebApplication = base.Parent as SPWebApplication;
		if (sPWebApplication != null && base.LockType == SPJobLockType.ContentDatabase)
		{
			SPContentDatabase db = sPWebApplication.ContentDatabases[jobState.TargetInstanceId];
			HandleOneContentDatabase(db, jobState);
		}
		else
		{
			if (base.LockType != SPJobLockType.None)
			{
				return;
			}
			bool flag;
			do
			{
				flag = false;
				bool flag2 = IsNoLockTypeDBPartitioningFlightEnabled();
				bool flag3 = true;
				string text = ((Name != null) ? Name : "");
				if (flag2)
				{
					ULS.SendTraceTag(35484761u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning]: NoLockTypeDBPartitioningFlight is ENABLED! [isNoLockTypeDBPartitioningFlightEnabled = {0}];", flag2);
					_ = string.Empty;
					if (!string.IsNullOrEmpty(text) && ShouldUseExclusionListForPartitioning())
					{
						flag3 = CheckIfTimerJobInPartitioningExcludeList(text);
						if (flag3)
						{
							ULS.SendTraceTag(35484762u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning]: isCurrentTimerJobInPartitioningExcludeList is [{0}] for Timer Job [{1}]. It is ALLOWED to pick up workitems from ALL DBs!", flag3, text);
						}
					}
				}
				foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
				{
					List<SPContentDatabase> list = null;
					if (flag2 && !flag3)
					{
						list = GetTimerJobDatabasesAssignedToCurrentServer(webApplication);
					}
					else
					{
						if (!flag2)
						{
							ULS.SendTraceTag(33944450u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning]: NoLockTypeDBPartitioningFlight is DISABLED! Reverting to old behavior. [isNoLockTypeDBPartitioningFlightEnabled = {0}]", flag2);
						}
						list = new List<SPContentDatabase>();
						for (int i = 0; i < webApplication.ContentDatabases.Count; i++)
						{
							list.Add(webApplication.ContentDatabases[i]);
						}
					}
					if (EnableRandomDatabaseProcessing)
					{
						IEnumerable<SPContentDatabase> source = OrderRandomly(list);
						list = source.ToList();
					}
					foreach (SPContentDatabase item in list)
					{
						if (SPContentDatabaseLockManager.CanProcessContentDatabase(item))
						{
							if (jobState.ShouldStop)
							{
								flag = false;
								break;
							}
							flag |= HandleOneContentDatabase(item, jobState);
						}
					}
				}
			}
			while (flag);
		}
	}

	internal bool CheckIfTimerJobInPartitioningExcludeList(string timerJobName)
	{
		bool flag = false;
		new List<string>();
		try
		{
			SPTimerService timerService = SPFarm.LocalOrThrow.TimerService;
			string exclusionListForTimerJobToDatabasePartitioning = timerService.ExclusionListForTimerJobToDatabasePartitioning;
			if (!string.IsNullOrEmpty(exclusionListForTimerJobToDatabasePartitioning))
			{
				string[] array = exclusionListForTimerJobToDatabasePartitioning.Split(timerService.EXCLUSIONLIST_SEPARATOR);
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (!string.IsNullOrEmpty(text) && string.Equals(text, timerJobName, StringComparison.InvariantCultureIgnoreCase))
					{
						flag = true;
						ULS.SendTraceTag(35484763u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:CheckIfTimerJobInPartitioningExcludeList]: Returning [{0}].  Timer Job [{1}] is FOUND in the exclusion list.  This job will be allowed to pick up workitems from ALL DBs!", flag, timerJobName);
						break;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(35484764u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:CheckIfTimerJobInPartitioningExcludeList]: Exclusion list is NULL or EMPTY!  All NoLockType Timer jobs will be subject to partitioning and is NOT allowed to pick up workitems from all DBs!");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35484765u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:CheckIfTimerJobInPartitioningExcludeList]: Returning [{0}].  Exception hit when checking if current timer job is in the exclusion list.  [{1}]", flag, ex.ToString());
		}
		return flag;
	}

	internal List<SPContentDatabase> GetTimerJobDatabasesAssignedToAllWebApps()
	{
		SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWorkItemJobDefinition:GetTimerJobDatabasesAssignedToAllWebApps", TaggingUtilities.ReserveTag(33944451u), TaggingUtilities.ReserveTag(33944452u), TaggingUtilities.ReserveTag(33944453u), SPComponentId.SPTimerJob, SPFeatureId.SPDatabase_Content, SPOperationId.TimerService_TimerJobDatabasePartitioningForAllWebApps);
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		try
		{
			foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
			{
				if (!(webApplication != null))
				{
					continue;
				}
				List<SPContentDatabase> timerJobDatabasesAssignedToCurrentServer = GetTimerJobDatabasesAssignedToCurrentServer(webApplication);
				foreach (SPContentDatabase item in timerJobDatabasesAssignedToCurrentServer)
				{
					list.Add(item);
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
		}
		return list;
	}

	internal List<SPContentDatabase> GetTimerJobDatabasesAssignedToCurrentServer(SPWebApplication app)
	{
		SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWorkItemJobDefinition:GetTimerJobDatabasesAssignedToCurrentServer", TaggingUtilities.ReserveTag(33944454u), TaggingUtilities.ReserveTag(33944455u), TaggingUtilities.ReserveTag(33944456u), SPComponentId.SPTimerJob, SPFeatureId.SPDatabase_Content, SPOperationId.TimerService_TimerJobDatabasePartitioningPerWebApp);
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		try
		{
			ULS.SendTraceTag(33944457u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning]: GetTimerJobDatabasesAssignedToCurrentServer started for SQL COGs Improvement.");
			if (app == null)
			{
				ULS.SendTraceTag(33944458u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: WebApp parameter is NULL!  Returning an empty databaseList!");
				return list;
			}
			int partitioningConstant = GetPartitioningConstant(app);
			List<SPServer> sPServersForStarvationPrevention = GetSPServersForStarvationPrevention(partitioningConstant);
			CachedPartitioningBucketForBackEndServerAndDatabase cachedPartitioningBucketForBackEndServerAndDatabase = null;
			if (ShouldUsePartitioningBuckets())
			{
				try
				{
					cachedPartitioningBucketForBackEndServerAndDatabase = SPFarm.LocalOrThrow.TimerService.CachedPartitioningBucketForBackEndServerAndDatabase;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35484766u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetTimerJobDatabasesAssignedToCurrentServer]: FAILED to get the partition buckets! [Exception Details = {0}]", ex.ToString());
				}
			}
			for (int i = 0; i < app.ContentDatabases.Count; i++)
			{
				bool flag = true;
				try
				{
					if (SPServer.Local != null)
					{
						_ = SPServer.Local.Id;
						int num = Math.Abs(SPServer.Local.Id.GetHashCode());
						int num2 = Math.Abs(app.ContentDatabases[i].Id.GetHashCode());
						int num3 = num;
						int num4 = num2;
						bool flag2 = true;
						if (ShouldUsePartitioningBuckets())
						{
							int num5 = -1;
							int num6 = -1;
							if (cachedPartitioningBucketForBackEndServerAndDatabase != null)
							{
								num5 = cachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId(num, CachedPartitioningBucketForBackEndServerAndDatabase.PartitioningNode.BackEndServer);
								num6 = cachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId(num2, CachedPartitioningBucketForBackEndServerAndDatabase.PartitioningNode.Database);
								ULS.SendTraceTag(35484767u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: databasePartitionBucketId [{0}] for database [{1}] found! spServerPartitionBucketId [{2}] for server [{3}] found!", num6, app.ContentDatabases[i].Name, num5, SPServer.Local.Name);
							}
							else
							{
								ULS.SendTraceTag(35484768u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: partitionBuckets is NULL!");
							}
							num3 = num5;
							num4 = num6;
						}
						else
						{
							ULS.SendTraceTag(35484769u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: partitionBuckets is NOT used.  Using SPServer.Local.Id.GetHashCode() and app.ContentDatabases.Id.GetHashCode() as spServerIdForModulo and dbIdForModulo to check if allowed.");
						}
						if (num3 >= 0 && num4 >= 0)
						{
							flag2 = num3 % partitioningConstant == num4 % partitioningConstant;
							ULS.SendTraceTag(35484770u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: canProcessDB Value is [{0}] based on spServerIdForModulo [{1}], dbIdForModulo [{2}] using modulo of the dbTimerJobPartitionConstant [{3}]!", flag2, num3, num4, partitioningConstant);
						}
						bool flag3 = IsSPServerInStarvationPreventionList(SPServer.Local, sPServersForStarvationPrevention);
						if (flag2 || flag3)
						{
							if (flag3)
							{
								ULS.SendTraceTag(35484771u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: This SPServer [{0}] is a NON-PARTITIONED Server and will be ALLOWED to pickup workitems on DB=[{1}]! The modulo of spServerPartitionBucketId=[{2}] and databasePartitionBucketId=[{3}] using partitioningConstant=[{4}] DOES match! addDBToList=[{5}] ", SPServer.Local.DisplayName, app.ContentDatabases[i].Name, num3, num4, partitioningConstant, flag);
							}
							else
							{
								ULS.SendTraceTag(33944459u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: This SPServer [{0}] is ALLOWED to pickup workitems on DB=[{1}]! The modulo of spServerPartitionBucketId=[{2}] and databasePartitionBucketId=[{3}] using partitioningConstant=[{4}] DOES match! addDBToList=[{5}] ", SPServer.Local.DisplayName, app.ContentDatabases[i].Name, num3, num4, partitioningConstant, flag);
							}
						}
						else
						{
							flag = false;
							ULS.SendTraceTag(33944460u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:GetTimerJobDatabasesAssignedToCurrentServer]: This SPServer [{0}] is NOT ALLOWED to pickup workitems on DB ID=[{1}]! The modulo of spServerPartitionBucketId=[{2}] and databasePartitionBucketId=[{3}] using partitioningConstant=[{4}] DOES NOT match! addDBToList=[{5}] ", SPServer.Local.DisplayName, app.ContentDatabases[i].Name, num3, num4, partitioningConstant, flag);
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(33944461u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "[NoLockTypeDBPartitioning:GetTimerJobDatabasesAssignedToCurrentServer]: NoLockTypeDBPartitioning feature hit an exception!  Reverting to old behavior! [addDBToList = {0}]; [Exception Details = {1}]", flag, ex2.ToString());
					sPReliabilityMonitor.UnexpectedFailure(ex2.ToString());
				}
				if (flag)
				{
					list.Add(app.ContentDatabases[i]);
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(33944462u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "[NoLockTypeDBPartitioning:GetTimerJobDatabasesAssignedToCurrentServer]: NoLockTypeDBPartitioning feature hit an exception!  Reverting to old behavior and returning all DBs! [Exception Details = {1}]", ex3.ToString());
			list = new List<SPContentDatabase>();
			for (int j = 0; j < app.ContentDatabases.Count; j++)
			{
				list.Add(app.ContentDatabases[j]);
			}
			sPReliabilityMonitor.UnexpectedFailure(ex3.ToString());
		}
		return list;
	}

	private int GetPartitioningConstant(SPWebApplication app)
	{
		int num = 3;
		try
		{
			num = SPFarm.LocalOrThrow.TimerService.DatabaseAndTimerJobPartitioningConstant;
			if (SPFarm.Local != null && SPFarm.Local.Servers != null && num > SPFarm.Local.Servers.Count)
			{
				ULS.SendTraceTag(33944463u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetPartitioningConstant]: Using the value [{1}] as the partitioning constant because the stored default Value for dbTimerJobPartitionConstant [{0}] is GREATER THAN the number of total SPServers = [{1}].", num, SPFarm.Local.Servers.Count);
				num = SPFarm.Local.Servers.Count;
			}
			if (app.ContentDatabases != null && num > app.ContentDatabases.Count)
			{
				num = app.ContentDatabases.Count;
				ULS.SendTraceTag(33944464u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetPartitioningConstant]: Using the value [{1}] as the partitioning constant because the stored default Value fr dbTimerJobPartitionConstant [{0}]is GREATER THAN the number of total DBs = [{1}].", num, app.ContentDatabases.Count);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33944465u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning: GetPartitioningConstant]: Using Default Value of [{0}] for dbTimerJobPartitionConstant. Failed to retrieve the Farm's TimerService DatabaseAndTimerJobPartitioningConstant property value!; Exception: [{1}] ", num, ex.ToString());
		}
		return num;
	}

	private List<SPServer> GetSPServersForStarvationPrevention(int minumumServerCount)
	{
		List<SPServer> list = new List<SPServer>();
		try
		{
			if (SPFarm.Local != null && SPFarm.Local.Servers != null && SPFarm.Local.Servers.Count > 0)
			{
				int num = 0;
				foreach (SPServer server in SPFarm.Local.Servers)
				{
					SPTimerServiceInstance sPTimerServiceInstance = null;
					if (server.ServiceInstances != null)
					{
						sPTimerServiceInstance = server.ServiceInstances.GetValue<SPTimerServiceInstance>();
					}
					if (num < minumumServerCount && sPTimerServiceInstance != null && sPTimerServiceInstance.AllowContentDatabaseJobs && !IsSPServerInStarvationPreventionList(server, list))
					{
						list.Add(server);
						num++;
						ULS.SendTraceTag(33944466u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:GetSPServersForStarvationPrevention]: Added SPServer Name=[{0}]; Hash Code [{3}] and DisplayName=[{1}]; Role=[(2)] to the list of servers still allowed to pick up workitems from all DBs.", server.Name, server.DisplayName, server.Role, Math.Abs(server.Id.GetHashCode()));
					}
					if (num >= minumumServerCount)
					{
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33944467u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetSPServersForStarvationPrevention]: Exception Hit while getting the SPServers for Starvation Prevention List!!! Exception [{0}]", ex.ToString());
		}
		if (list.Count == 0)
		{
			ULS.SendTraceTag(33944468u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetSPServersForStarvationPrevention]: WARNING!!! Timer Job starvation may occur!  serverListAllowedOnAllDBs count is ZERO!");
		}
		return list;
	}

	private bool IsSPServerInStarvationPreventionList(SPServer localServer, List<SPServer> serverListAllowedOnAllDBs)
	{
		bool result = false;
		foreach (SPServer serverListAllowedOnAllDB in serverListAllowedOnAllDBs)
		{
			if (localServer.Id == serverListAllowedOnAllDB.Id)
			{
				result = true;
				ULS.SendTraceTag(33944469u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: IsSPServerInStarvationPreventionList]:  Server with ID [{0}] and DisplayName [{1}] will be allowed to access Timer Job Workitems in ALL the DBs!", serverListAllowedOnAllDB.Id, serverListAllowedOnAllDB.DisplayName);
			}
		}
		return result;
	}

	private static IEnumerable<T> OrderRandomly<T>(IEnumerable<T> items)
	{
		Random random = new Random();
		List<T> copy = items.ToList();
		while (copy.Count > 0)
		{
			int index = random.Next(copy.Count);
			yield return copy[index];
			copy.RemoveAt(index);
		}
	}

	private bool HandleOneContentDatabase(SPContentDatabase db, SPJobState jobState)
	{
		bool continueProcessing = false;
		if (!SPContentDatabaseLockManager.CanProcessContentDatabase(db))
		{
			ULS.SendTraceTag(4511684u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Skipping work item processing for [{0}] [{1}] because CanProcessContentDatabase is false.", db, db.Id);
		}
		else
		{
			try
			{
				SPWorkItemCollection workItems = GetWorkItems(db, WorkItemType());
				workItems.ProcessingBatchSize = BatchFetchLimit;
				workItems.ProcessingThrottle = 0;
				if (workItems.Count > 0)
				{
					continueProcessing = true;
					try
					{
						m_obsoleteProcessWorkItemsOverriden = true;
						if (base.LockType == SPJobLockType.None)
						{
							ProcessWorkItems(db, workItems, ref continueProcessing);
						}
						else
						{
							ProcessWorkItems(db, workItems);
						}
						if (!m_obsoleteProcessWorkItemsOverriden)
						{
							continueProcessing = ProcessWorkItems(db, workItems, jobState);
						}
					}
					catch (Exception ex)
					{
						continueProcessing = false;
						if (AutoDeleteWorkItemWhenException)
						{
							try
							{
								SPWorkItem sPWorkItem = workItems[workItems.PotentialErrorIndex];
								sPWorkItem.Delete();
								ULS.SendTraceTag(946758455u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TimerJob WorkItem Processing: auto delete workitem Id({0}) that had the following exception.", sPWorkItem.Id.ToString());
							}
							catch
							{
							}
						}
						ULS.SendTraceTag(6354848u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "TimerJob WorkItem Processing: Exception processing workitems of type [{0}]. DB: [{1}], Error: {2}", WorkItemType(), db.Name, ex.ToString());
						throw;
					}
					finally
					{
						if (workItems.RevertAllInProgressWorkItems(db, WorkItemType()))
						{
							continueProcessing = false;
						}
					}
				}
			}
			catch (Exception ex2)
			{
				continueProcessing = false;
				ULS.SendTraceTag(946758456u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TimerJob WorkItem Processing exception: {0}", ex2.ToString());
			}
		}
		return continueProcessing;
	}

	public virtual Guid WorkItemType()
	{
		throw new InvalidOperationException();
	}

	protected virtual SPWorkItemCollection GetWorkItems(SPContentDatabase db, Guid workItemType)
	{
		return db.GetActiveWorkItems(WorkItemType());
	}

	[Obsolete("Override the ProcessWorkItems method with SPJobState support instead.", false)]
	public virtual void ProcessWorkItems(SPContentDatabase db, SPWorkItemCollection workItems)
	{
		m_obsoleteProcessWorkItemsOverriden = false;
	}

	[Obsolete("Override the ProcessWorkItems method with SPJobState support instead.", false)]
	public virtual void ProcessWorkItems(SPContentDatabase db, SPWorkItemCollection workItems, ref bool continueProcessing)
	{
		m_obsoleteProcessWorkItemsOverriden = false;
	}

	protected virtual bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
	{
		bool flag = true;
		ULS.SendTraceTag(1647933550u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Begin processing {0} work items for job: {1}", workItems.Count.ToString(CultureInfo.InvariantCulture), Name);
		int num = 0;
		int count = workItems.Count;
		int num2 = count / 20;
		if (num2 == 0)
		{
			num2 = 1;
		}
		foreach (SPWorkItem workItem in workItems)
		{
			if (num == 0 && num2 == 1)
			{
				UpdateProgress(5);
			}
			if (jobState.ShouldStop || !flag)
			{
				ULS.SendTraceTag(1647933551u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Pausing or stopping work item processing. {0} work items processed for job: {1}", num.ToString(CultureInfo.InvariantCulture), Name);
				break;
			}
			if (workItem != null)
			{
				flag |= ProcessWorkItem(contentDatabase, workItems, workItem, jobState);
				if (num % num2 == 0)
				{
					float num3 = (float)(num + 1) / (float)count * 100f;
					UpdateProgress((int)num3);
				}
				num++;
			}
		}
		if (num == count && (num - 1) % num2 != 0)
		{
			UpdateProgress(100);
		}
		return flag;
	}

	protected virtual bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		throw new InvalidOperationException();
	}
}

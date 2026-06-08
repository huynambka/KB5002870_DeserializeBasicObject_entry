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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002BF RID: 703
	[Guid("611573DB-FDED-471e-9249-D899956FBD3F")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWorkItemJobDefinition : SPPausableJobDefinition
	{
		// Token: 0x060022F8 RID: 8952 RVA: 0x001E5D44 File Offset: 0x001E3F44
		public SPWorkItemJobDefinition()
		{
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x001E5D4C File Offset: 0x001E3F4C
		[Obsolete("Use the simplified SPWorkItemJobDefinition constructor", false)]
		public SPWorkItemJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
			: base(name, webApplication, null, SPJobLockType.ContentDatabase)
		{
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x001E5D58 File Offset: 0x001E3F58
		[Obsolete("Use the simplified SPWorkItemJobDefinition constructor", false)]
		public SPWorkItemJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x001E5D64 File Offset: 0x001E3F64
		protected SPWorkItemJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, null, SPJobLockType.ContentDatabase)
		{
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x001E5D70 File Offset: 0x001E3F70
		protected SPWorkItemJobDefinition(string name, SPWebApplication webApplication, SPJobLockType lockType)
			: base(name, webApplication, null, lockType)
		{
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x001E5D7C File Offset: 0x001E3F7C
		internal SPWorkItemJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x001E5D88 File Offset: 0x001E3F88
		internal bool IsNoLockTypeDBPartitioningFlightEnabled()
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NoLockTypeDBPartitioningFlight);
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x001E5D94 File Offset: 0x001E3F94
		internal bool ShouldUseExclusionListForPartitioning()
		{
			Guid guid = new Guid("A687CDBC-7A3A-42EC-89D8-9E8B88E3A9D3");
			bool flag = !SPKillSwitch.IsActivated(guid, "1/15/2018", "ExclusionListForPartitioningTimerJobsAndDBs");
			ULS.SendTraceTag(35484759U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:ShouldUseExclusionListForPartitioning]: shouldUseExclusionListForPartitioning value is [{0}] after KS check. ", new object[] { flag });
			return flag;
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x001E5DEC File Offset: 0x001E3FEC
		internal bool ShouldUsePartitioningBuckets()
		{
			Guid guid = new Guid("30135A00-BBCB-4700-908F-93D205D684DC");
			bool flag = !SPKillSwitch.IsActivated(guid, "1/15/2018", "ShouldUsePartitioningBucketsKillswitch");
			ULS.SendTraceTag(35484760U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:ShouldUsePartitioningBuckets]: shouldUsePartitioningBuckets value is [{0}] after KS check.", new object[] { flag });
			return flag;
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06002301 RID: 8961 RVA: 0x001E5E41 File Offset: 0x001E4041
		protected virtual bool EnableRandomDatabaseProcessing
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x001E5E44 File Offset: 0x001E4044
		public override void Execute(SPJobState jobState)
		{
			SPWebApplication spwebApplication = base.Parent as SPWebApplication;
			if (spwebApplication != null && base.LockType == SPJobLockType.ContentDatabase)
			{
				SPContentDatabase spcontentDatabase = spwebApplication.ContentDatabases[jobState.TargetInstanceId];
				this.HandleOneContentDatabase(spcontentDatabase, jobState);
				return;
			}
			if (base.LockType == SPJobLockType.None)
			{
				bool flag;
				do
				{
					flag = false;
					bool flag2 = this.IsNoLockTypeDBPartitioningFlightEnabled();
					bool flag3 = true;
					string text = ((this.Name != null) ? this.Name : "");
					if (flag2)
					{
						ULS.SendTraceTag(35484761U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning]: NoLockTypeDBPartitioningFlight is ENABLED! [isNoLockTypeDBPartitioningFlightEnabled = {0}];", new object[] { flag2 });
						string empty = string.Empty;
						if (!string.IsNullOrEmpty(text) && this.ShouldUseExclusionListForPartitioning())
						{
							flag3 = this.CheckIfTimerJobInPartitioningExcludeList(text);
							if (flag3)
							{
								ULS.SendTraceTag(35484762U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning]: isCurrentTimerJobInPartitioningExcludeList is [{0}] for Timer Job [{1}]. It is ALLOWED to pick up workitems from ALL DBs!", new object[] { flag3, text });
							}
						}
					}
					foreach (SPWebApplication spwebApplication2 in SPWebService.ContentService.WebApplications)
					{
						List<SPContentDatabase> list;
						if (flag2 && !flag3)
						{
							list = this.GetTimerJobDatabasesAssignedToCurrentServer(spwebApplication2);
						}
						else
						{
							if (!flag2)
							{
								ULS.SendTraceTag(33944450U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning]: NoLockTypeDBPartitioningFlight is DISABLED! Reverting to old behavior. [isNoLockTypeDBPartitioningFlightEnabled = {0}]", new object[] { flag2 });
							}
							list = new List<SPContentDatabase>();
							for (int i = 0; i < spwebApplication2.ContentDatabases.Count; i++)
							{
								list.Add(spwebApplication2.ContentDatabases[i]);
							}
						}
						if (this.EnableRandomDatabaseProcessing)
						{
							IEnumerable<SPContentDatabase> enumerable = SPWorkItemJobDefinition.OrderRandomly<SPContentDatabase>(list);
							list = enumerable.ToList<SPContentDatabase>();
						}
						foreach (SPContentDatabase spcontentDatabase2 in list)
						{
							if (SPContentDatabaseLockManager.CanProcessContentDatabase(spcontentDatabase2))
							{
								if (jobState.ShouldStop)
								{
									flag = false;
									break;
								}
								flag |= this.HandleOneContentDatabase(spcontentDatabase2, jobState);
							}
						}
					}
				}
				while (flag);
			}
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x001E607C File Offset: 0x001E427C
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
					string[] array = exclusionListForTimerJobToDatabasePartitioning.Split(new char[] { timerService.EXCLUSIONLIST_SEPARATOR });
					foreach (string text in array)
					{
						if (!string.IsNullOrEmpty(text) && string.Equals(text, timerJobName, StringComparison.InvariantCultureIgnoreCase))
						{
							flag = true;
							ULS.SendTraceTag(35484763U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:CheckIfTimerJobInPartitioningExcludeList]: Returning [{0}].  Timer Job [{1}] is FOUND in the exclusion list.  This job will be allowed to pick up workitems from ALL DBs!", new object[] { flag, timerJobName });
							break;
						}
					}
				}
				else
				{
					ULS.SendTraceTag(35484764U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:CheckIfTimerJobInPartitioningExcludeList]: Exclusion list is NULL or EMPTY!  All NoLockType Timer jobs will be subject to partitioning and is NOT allowed to pick up workitems from all DBs!");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35484765U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:CheckIfTimerJobInPartitioningExcludeList]: Returning [{0}].  Exception hit when checking if current timer job is in the exclusion list.  [{1}]", new object[]
				{
					flag,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x001E6194 File Offset: 0x001E4394
		internal List<SPContentDatabase> GetTimerJobDatabasesAssignedToAllWebApps()
		{
			SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWorkItemJobDefinition:GetTimerJobDatabasesAssignedToAllWebApps", TaggingUtilities.ReserveTag(33944451U), TaggingUtilities.ReserveTag(33944452U), TaggingUtilities.ReserveTag(33944453U), SPComponentId.SPTimerJob, SPFeatureId.SPDatabase_Content, SPOperationId.TimerService_TimerJobDatabasePartitioningForAllWebApps, SPLogType.Engagement, null);
			List<SPContentDatabase> list = new List<SPContentDatabase>();
			try
			{
				foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
				{
					if (spwebApplication != null)
					{
						List<SPContentDatabase> timerJobDatabasesAssignedToCurrentServer = this.GetTimerJobDatabasesAssignedToCurrentServer(spwebApplication);
						foreach (SPContentDatabase spcontentDatabase in timerJobDatabasesAssignedToCurrentServer)
						{
							list.Add(spcontentDatabase);
						}
					}
				}
				spreliabilityMonitor.Success(null);
			}
			catch (Exception ex)
			{
				spreliabilityMonitor.UnexpectedFailure(ex, null);
			}
			return list;
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x001E62A0 File Offset: 0x001E44A0
		internal List<SPContentDatabase> GetTimerJobDatabasesAssignedToCurrentServer(SPWebApplication app)
		{
			SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWorkItemJobDefinition:GetTimerJobDatabasesAssignedToCurrentServer", TaggingUtilities.ReserveTag(33944454U), TaggingUtilities.ReserveTag(33944455U), TaggingUtilities.ReserveTag(33944456U), SPComponentId.SPTimerJob, SPFeatureId.SPDatabase_Content, SPOperationId.TimerService_TimerJobDatabasePartitioningPerWebApp, SPLogType.Engagement, null);
			List<SPContentDatabase> list = new List<SPContentDatabase>();
			try
			{
				ULS.SendTraceTag(33944457U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning]: GetTimerJobDatabasesAssignedToCurrentServer started for SQL COGs Improvement.");
				if (app == null)
				{
					ULS.SendTraceTag(33944458U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: WebApp parameter is NULL!  Returning an empty databaseList!");
					return list;
				}
				int partitioningConstant = this.GetPartitioningConstant(app);
				List<SPServer> spserversForStarvationPrevention = this.GetSPServersForStarvationPrevention(partitioningConstant);
				CachedPartitioningBucketForBackEndServerAndDatabase cachedPartitioningBucketForBackEndServerAndDatabase = null;
				if (this.ShouldUsePartitioningBuckets())
				{
					try
					{
						cachedPartitioningBucketForBackEndServerAndDatabase = SPFarm.LocalOrThrow.TimerService.CachedPartitioningBucketForBackEndServerAndDatabase;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(35484766U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetTimerJobDatabasesAssignedToCurrentServer]: FAILED to get the partition buckets! [Exception Details = {0}]", new object[] { ex.ToString() });
					}
				}
				for (int i = 0; i < app.ContentDatabases.Count; i++)
				{
					bool flag = true;
					try
					{
						if (SPServer.Local != null)
						{
							Guid id = SPServer.Local.Id;
							int num = Math.Abs(SPServer.Local.Id.GetHashCode());
							int num2 = Math.Abs(app.ContentDatabases[i].Id.GetHashCode());
							int num3 = num;
							int num4 = num2;
							bool flag2 = true;
							if (this.ShouldUsePartitioningBuckets())
							{
								int num5 = -1;
								int num6 = -1;
								if (cachedPartitioningBucketForBackEndServerAndDatabase != null)
								{
									num5 = cachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId(num, CachedPartitioningBucketForBackEndServerAndDatabase.PartitioningNode.BackEndServer);
									num6 = cachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId(num2, CachedPartitioningBucketForBackEndServerAndDatabase.PartitioningNode.Database);
									ULS.SendTraceTag(35484767U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: databasePartitionBucketId [{0}] for database [{1}] found! spServerPartitionBucketId [{2}] for server [{3}] found!", new object[]
									{
										num6,
										app.ContentDatabases[i].Name,
										num5,
										SPServer.Local.Name
									});
								}
								else
								{
									ULS.SendTraceTag(35484768U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: partitionBuckets is NULL!");
								}
								num3 = num5;
								num4 = num6;
							}
							else
							{
								ULS.SendTraceTag(35484769U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: partitionBuckets is NOT used.  Using SPServer.Local.Id.GetHashCode() and app.ContentDatabases.Id.GetHashCode() as spServerIdForModulo and dbIdForModulo to check if allowed.");
							}
							if (num3 >= 0 && num4 >= 0)
							{
								flag2 = num3 % partitioningConstant == num4 % partitioningConstant;
								ULS.SendTraceTag(35484770U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: canProcessDB Value is [{0}] based on spServerIdForModulo [{1}], dbIdForModulo [{2}] using modulo of the dbTimerJobPartitionConstant [{3}]!", new object[] { flag2, num3, num4, partitioningConstant });
							}
							bool flag3 = this.IsSPServerInStarvationPreventionList(SPServer.Local, spserversForStarvationPrevention);
							if (flag2 || flag3)
							{
								if (flag3)
								{
									ULS.SendTraceTag(35484771U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: This SPServer [{0}] is a NON-PARTITIONED Server and will be ALLOWED to pickup workitems on DB=[{1}]! The modulo of spServerPartitionBucketId=[{2}] and databasePartitionBucketId=[{3}] using partitioningConstant=[{4}] DOES match! addDBToList=[{5}] ", new object[]
									{
										SPServer.Local.DisplayName,
										app.ContentDatabases[i].Name,
										num3,
										num4,
										partitioningConstant,
										flag
									});
								}
								else
								{
									ULS.SendTraceTag(33944459U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: GetTimerJobDatabasesAssignedToCurrentServer]: This SPServer [{0}] is ALLOWED to pickup workitems on DB=[{1}]! The modulo of spServerPartitionBucketId=[{2}] and databasePartitionBucketId=[{3}] using partitioningConstant=[{4}] DOES match! addDBToList=[{5}] ", new object[]
									{
										SPServer.Local.DisplayName,
										app.ContentDatabases[i].Name,
										num3,
										num4,
										partitioningConstant,
										flag
									});
								}
							}
							else
							{
								flag = false;
								ULS.SendTraceTag(33944460U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:GetTimerJobDatabasesAssignedToCurrentServer]: This SPServer [{0}] is NOT ALLOWED to pickup workitems on DB ID=[{1}]! The modulo of spServerPartitionBucketId=[{2}] and databasePartitionBucketId=[{3}] using partitioningConstant=[{4}] DOES NOT match! addDBToList=[{5}] ", new object[]
								{
									SPServer.Local.DisplayName,
									app.ContentDatabases[i].Name,
									num3,
									num4,
									partitioningConstant,
									flag
								});
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(33944461U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "[NoLockTypeDBPartitioning:GetTimerJobDatabasesAssignedToCurrentServer]: NoLockTypeDBPartitioning feature hit an exception!  Reverting to old behavior! [addDBToList = {0}]; [Exception Details = {1}]", new object[]
						{
							flag,
							ex2.ToString()
						});
						spreliabilityMonitor.UnexpectedFailure(ex2.ToString(), null);
					}
					if (flag)
					{
						list.Add(app.ContentDatabases[i]);
					}
				}
				spreliabilityMonitor.Success(null);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(33944462U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "[NoLockTypeDBPartitioning:GetTimerJobDatabasesAssignedToCurrentServer]: NoLockTypeDBPartitioning feature hit an exception!  Reverting to old behavior and returning all DBs! [Exception Details = {1}]", new object[] { ex3.ToString() });
				list = new List<SPContentDatabase>();
				for (int j = 0; j < app.ContentDatabases.Count; j++)
				{
					list.Add(app.ContentDatabases[j]);
				}
				spreliabilityMonitor.UnexpectedFailure(ex3.ToString(), null);
			}
			return list;
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x001E67E0 File Offset: 0x001E49E0
		private int GetPartitioningConstant(SPWebApplication app)
		{
			int num = 3;
			try
			{
				num = SPFarm.LocalOrThrow.TimerService.DatabaseAndTimerJobPartitioningConstant;
				if (SPFarm.Local != null && SPFarm.Local.Servers != null && num > SPFarm.Local.Servers.Count)
				{
					ULS.SendTraceTag(33944463U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetPartitioningConstant]: Using the value [{1}] as the partitioning constant because the stored default Value for dbTimerJobPartitionConstant [{0}] is GREATER THAN the number of total SPServers = [{1}].", new object[]
					{
						num,
						SPFarm.Local.Servers.Count
					});
					num = SPFarm.Local.Servers.Count;
				}
				if (app.ContentDatabases != null && num > app.ContentDatabases.Count)
				{
					num = app.ContentDatabases.Count;
					ULS.SendTraceTag(33944464U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetPartitioningConstant]: Using the value [{1}] as the partitioning constant because the stored default Value fr dbTimerJobPartitionConstant [{0}]is GREATER THAN the number of total DBs = [{1}].", new object[]
					{
						num,
						app.ContentDatabases.Count
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(33944465U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning: GetPartitioningConstant]: Using Default Value of [{0}] for dbTimerJobPartitionConstant. Failed to retrieve the Farm's TimerService DatabaseAndTimerJobPartitioningConstant property value!; Exception: [{1}] ", new object[]
				{
					num,
					ex.ToString()
				});
			}
			return num;
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x001E6920 File Offset: 0x001E4B20
		private List<SPServer> GetSPServersForStarvationPrevention(int minumumServerCount)
		{
			List<SPServer> list = new List<SPServer>();
			try
			{
				if (SPFarm.Local != null && SPFarm.Local.Servers != null && SPFarm.Local.Servers.Count > 0)
				{
					int num = 0;
					foreach (SPServer spserver in SPFarm.Local.Servers)
					{
						SPTimerServiceInstance sptimerServiceInstance = null;
						if (spserver.ServiceInstances != null)
						{
							sptimerServiceInstance = spserver.ServiceInstances.GetValue<SPTimerServiceInstance>();
						}
						if (num < minumumServerCount && sptimerServiceInstance != null && sptimerServiceInstance.AllowContentDatabaseJobs && !this.IsSPServerInStarvationPreventionList(spserver, list))
						{
							list.Add(spserver);
							num++;
							ULS.SendTraceTag(33944466U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning:GetSPServersForStarvationPrevention]: Added SPServer Name=[{0}]; Hash Code [{3}] and DisplayName=[{1}]; Role=[(2)] to the list of servers still allowed to pick up workitems from all DBs.", new object[]
							{
								spserver.Name,
								spserver.DisplayName,
								spserver.Role,
								Math.Abs(spserver.Id.GetHashCode())
							});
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
				ULS.SendTraceTag(33944467U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetSPServersForStarvationPrevention]: Exception Hit while getting the SPServers for Starvation Prevention List!!! Exception [{0}]", new object[] { ex.ToString() });
			}
			if (list.Count == 0)
			{
				ULS.SendTraceTag(33944468U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "[NoLockTypeDBPartitioning:GetSPServersForStarvationPrevention]: WARNING!!! Timer Job starvation may occur!  serverListAllowedOnAllDBs count is ZERO!");
			}
			return list;
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x001E6AD8 File Offset: 0x001E4CD8
		private bool IsSPServerInStarvationPreventionList(SPServer localServer, List<SPServer> serverListAllowedOnAllDBs)
		{
			bool flag = false;
			foreach (SPServer spserver in serverListAllowedOnAllDBs)
			{
				if (localServer.Id == spserver.Id)
				{
					flag = true;
					ULS.SendTraceTag(33944469U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "[NoLockTypeDBPartitioning: IsSPServerInStarvationPreventionList]:  Server with ID [{0}] and DisplayName [{1}] will be allowed to access Timer Job Workitems in ALL the DBs!", new object[] { spserver.Id, spserver.DisplayName });
				}
			}
			return flag;
		}

		// Token: 0x06002309 RID: 8969 RVA: 0x001E6CA0 File Offset: 0x001E4EA0
		private static IEnumerable<T> OrderRandomly<T>(IEnumerable<T> items)
		{
			Random random = new Random();
			List<T> copy = items.ToList<T>();
			while (copy.Count > 0)
			{
				int index = random.Next(copy.Count);
				yield return copy[index];
				copy.RemoveAt(index);
			}
			yield break;
		}

		// Token: 0x0600230A RID: 8970 RVA: 0x001E6CC0 File Offset: 0x001E4EC0
		private bool HandleOneContentDatabase(SPContentDatabase db, SPJobState jobState)
		{
			bool flag = false;
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(db))
			{
				ULS.SendTraceTag(4511684U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Skipping work item processing for [{0}] [{1}] because CanProcessContentDatabase is false.", new object[] { db, db.Id });
			}
			else
			{
				try
				{
					SPWorkItemCollection workItems = this.GetWorkItems(db, this.WorkItemType());
					workItems.ProcessingBatchSize = this.BatchFetchLimit;
					workItems.ProcessingThrottle = 0;
					if (workItems.Count > 0)
					{
						flag = true;
						try
						{
							this.m_obsoleteProcessWorkItemsOverriden = true;
							if (base.LockType == SPJobLockType.None)
							{
								this.ProcessWorkItems(db, workItems, ref flag);
							}
							else
							{
								this.ProcessWorkItems(db, workItems);
							}
							if (!this.m_obsoleteProcessWorkItemsOverriden)
							{
								flag = this.ProcessWorkItems(db, workItems, jobState);
							}
						}
						catch (Exception ex)
						{
							flag = false;
							if (this.AutoDeleteWorkItemWhenException)
							{
								try
								{
									SPWorkItem spworkItem = workItems[workItems.PotentialErrorIndex];
									spworkItem.Delete();
									ULS.SendTraceTag(946758455U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TimerJob WorkItem Processing: auto delete workitem Id({0}) that had the following exception.", new object[] { spworkItem.Id.ToString() });
								}
								catch
								{
								}
							}
							ULS.SendTraceTag(6354848U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "TimerJob WorkItem Processing: Exception processing workitems of type [{0}]. DB: [{1}], Error: {2}", new object[]
							{
								this.WorkItemType(),
								db.Name,
								ex.ToString()
							});
							throw;
						}
						finally
						{
							if (workItems.RevertAllInProgressWorkItems(db, this.WorkItemType()))
							{
								flag = false;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					flag = false;
					ULS.SendTraceTag(946758456U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TimerJob WorkItem Processing exception: {0}", new object[] { ex2.ToString() });
				}
			}
			return flag;
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x001E6EC8 File Offset: 0x001E50C8
		public virtual Guid WorkItemType()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x001E6ECF File Offset: 0x001E50CF
		protected virtual SPWorkItemCollection GetWorkItems(SPContentDatabase db, Guid workItemType)
		{
			return db.GetActiveWorkItems(this.WorkItemType());
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x001E6EDD File Offset: 0x001E50DD
		[Obsolete("Override the ProcessWorkItems method with SPJobState support instead.", false)]
		public virtual void ProcessWorkItems(SPContentDatabase db, SPWorkItemCollection workItems)
		{
			this.m_obsoleteProcessWorkItemsOverriden = false;
		}

		// Token: 0x0600230E RID: 8974 RVA: 0x001E6EE6 File Offset: 0x001E50E6
		[Obsolete("Override the ProcessWorkItems method with SPJobState support instead.", false)]
		public virtual void ProcessWorkItems(SPContentDatabase db, SPWorkItemCollection workItems, ref bool continueProcessing)
		{
			this.m_obsoleteProcessWorkItemsOverriden = false;
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x001E6EF0 File Offset: 0x001E50F0
		protected virtual bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
		{
			bool flag = true;
			ULS.SendTraceTag(1647933550U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Begin processing {0} work items for job: {1}", new object[]
			{
				workItems.Count.ToString(CultureInfo.InvariantCulture),
				this.Name
			});
			int num = 0;
			int count = workItems.Count;
			int num2 = count / 20;
			if (num2 == 0)
			{
				num2 = 1;
			}
			foreach (object obj in workItems)
			{
				SPWorkItem spworkItem = (SPWorkItem)obj;
				if (num == 0 && num2 == 1)
				{
					base.UpdateProgress(5);
				}
				if (jobState.ShouldStop || !flag)
				{
					ULS.SendTraceTag(1647933551U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Pausing or stopping work item processing. {0} work items processed for job: {1}", new object[]
					{
						num.ToString(CultureInfo.InvariantCulture),
						this.Name
					});
					break;
				}
				if (spworkItem != null)
				{
					flag |= this.ProcessWorkItem(contentDatabase, workItems, spworkItem, jobState);
					if (num % num2 == 0)
					{
						float num3 = (float)(num + 1) / (float)count * 100f;
						base.UpdateProgress((int)num3);
					}
					num++;
				}
			}
			if (num == count && (num - 1) % num2 != 0)
			{
				base.UpdateProgress(100);
			}
			return flag;
		}

		// Token: 0x06002310 RID: 8976 RVA: 0x001E7040 File Offset: 0x001E5240
		protected virtual bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06002311 RID: 8977 RVA: 0x001E7047 File Offset: 0x001E5247
		public virtual int BatchFetchLimit
		{
			get
			{
				return SPWebService.ContentService.WorkItemEventDeliveryBatchSize;
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06002312 RID: 8978 RVA: 0x001E7053 File Offset: 0x001E5253
		public virtual bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400176F RID: 5999
		private bool m_obsoleteProcessWorkItemsOverriden;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

public sealed class TaxonomyGroupsReplicationTimerJobDefinition : SPJobDefinition
{
	internal const string TimerJobName = "Taxonomy Groups Replication";

	[Persisted]
	private const int MaximumReTryCount = 3;

	[Persisted]
	private string graphApiEndpoint;

	[Persisted]
	private Uri remoteSiteUrl;

	[Persisted]
	private Uri localSiteUrl;

	[Persisted]
	private string localTermStoreName;

	[Persisted]
	private Collection<string> replicatedGroupNames;

	[Persisted]
	private bool isReplicateAllGroups;

	[Persisted]
	private Collection<Guid> replicatedGroupGuids;

	[Persisted]
	private DateTime lastGetChangesTimeForRemoteDatabase;

	[Persisted]
	private DateTime lastFullReplicationTime;

	[Persisted]
	private DateTime lastSuccessfulReplicationTime;

	[Persisted]
	private readonly TimeSpan FullReplicationInterval = TimeSpan.FromDays(7.0);

	[Persisted]
	private readonly TimeSpan FullReplicationFailureMaxTimeSpan = TimeSpan.FromDays(3.0);

	[Persisted]
	private readonly TimeSpan RemoteDatabaseChangeLogPersistedTime = TimeSpan.FromDays(14.0);

	public override string DisplayName => Resources.GetString("TaxonomyGroupsReplicationTimerJobName");

	public override string Description => Resources.GetFormattedString("TaxonomyGroupsReplicationTimerjobDescription", RemoteSiteUrl, LocalSiteUrl, LocalTermStoreName, SPHttpUtility.HtmlEncode(string.Join(";", replicatedGroupNames)), IsReplicateAllGroups, lastFullReplicationTime.ToString("u", CultureInfo.CurrentCulture));

	public override bool EnableBackup => true;

	public string GraphApiEndpoint
	{
		get
		{
			return graphApiEndpoint;
		}
		set
		{
			graphApiEndpoint = value;
		}
	}

	internal Uri RemoteSiteUrl => remoteSiteUrl;

	internal Uri LocalSiteUrl => localSiteUrl;

	internal string LocalTermStoreName => localTermStoreName;

	internal ReadOnlyCollection<Guid> ReplicatedGroupGuids => new ReadOnlyCollection<Guid>(replicatedGroupGuids);

	internal bool IsReplicateAllGroups => isReplicateAllGroups;

	internal DateTime LastGetChangesTimeForRemoteDatabase => lastGetChangesTimeForRemoteDatabase;

	public TaxonomyGroupsReplicationTimerJobDefinition()
	{
	}

	internal TaxonomyGroupsReplicationTimerJobDefinition(Uri remoteSiteUrl, Uri localSiteUrl, string localTermStoreName, string[] replicatedGroupNames, Guid[] replicatedGroupGuids, bool isReplicateAllGroups)
		: base("Taxonomy Groups Replication", (SPService)(object)SPFarm.Local.TimerService, (SPServer)null, (SPJobLockType)2)
	{
		this.remoteSiteUrl = remoteSiteUrl;
		this.localSiteUrl = localSiteUrl;
		this.localTermStoreName = localTermStoreName;
		lastGetChangesTimeForRemoteDatabase = DateTime.MinValue;
		lastFullReplicationTime = DateTime.MinValue;
		lastSuccessfulReplicationTime = DateTime.MinValue;
		this.replicatedGroupNames = new Collection<string>(replicatedGroupNames);
		this.replicatedGroupGuids = new Collection<Guid>(replicatedGroupGuids);
		this.isReplicateAllGroups = isReplicateAllGroups;
	}

	internal static void DeleteExistingJobDefinitions()
	{
		SPFarm local = SPFarm.Local;
		CommonUtilities.ConfirmNotNull(local, "farm");
		TaxonomyGroupsReplicationTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local.TimerService).JobDefinitions).GetValue<TaxonomyGroupsReplicationTimerJobDefinition>("Taxonomy Groups Replication");
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			((SPPersistedObject)value).Delete();
			ULS.SendTraceTag(18940864u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deleted taxonomy groups replication job definition: {0}", ((SPPersistedObject)value).Id);
		}
	}

	public static TaxonomyGroupsReplicationTimerJobDefinition CreateDefinition(Uri remoteSiteUrl, Uri localSiteUrl, string onPremTermStoreName, string[] replicatedGroupNames)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		DeleteExistingJobDefinitions();
		CommonUtilities.ConfirmNotNull(remoteSiteUrl, "remoteSiteUrl");
		checked
		{
			int num = Math.Abs(unchecked(remoteSiteUrl.GetHashCode() % 5)) + 1;
			ULS.SendTraceTag(18940865u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Calculated hour bucket for remote site url {0} as {1}.", remoteSiteUrl, num);
			SPDailySchedule val = new SPDailySchedule();
			val.BeginHour = num - 1;
			val.BeginMinute = 0;
			val.BeginSecond = 0;
			val.EndHour = num + 1;
			val.EndMinute = 59;
			val.EndSecond = 59;
			CommonUtilities.ConfirmNotNull(localSiteUrl, "localSiteUrl");
			CommonUtilities.ConfirmNotNullOrEmpty(onPremTermStoreName, "onPremTermStoreName");
			onPremTermStoreName = onPremTermStoreName.Trim();
			TermStore localTermStore = TermStoreFactory.GetLocalTermStore(localSiteUrl, onPremTermStoreName);
			CommonUtilities.ConfirmNotNull(localTermStore, "localTermStore");
			TermStore remoteTermStore = TermStoreFactory.GetRemoteTermStore(remoteSiteUrl);
			CommonUtilities.ConfirmNotNull(remoteTermStore, "remoteTermStore");
			RemoteService remoteService = new RemoteService(remoteTermStore);
			CommonUtilities.ConfirmNotNull(remoteService, "remoteService");
			HashSet<Guid> hashSet = null;
			bool flag;
			if (replicatedGroupNames == null || replicatedGroupNames.Length == 0)
			{
				flag = true;
				hashSet = remoteService.GetAllGroupIds();
				replicatedGroupNames = remoteService.GetTargetGroupNames(hashSet).ToArray();
			}
			else
			{
				for (int i = 0; i < replicatedGroupNames.Length; i++)
				{
					CommonUtilities.ConfirmNotNullOrEmpty(replicatedGroupNames[i], "replicationGroupName");
					replicatedGroupNames[i] = replicatedGroupNames[i].Trim();
				}
				flag = false;
				hashSet = remoteService.GetTargetGroupIds(new HashSet<string>(replicatedGroupNames));
			}
			TaxonomyGroupsReplicationTimerJobDefinition taxonomyGroupsReplicationTimerJobDefinition = new TaxonomyGroupsReplicationTimerJobDefinition(remoteSiteUrl, localSiteUrl, onPremTermStoreName, replicatedGroupNames, hashSet.ToArray(), flag);
			((SPJobDefinition)taxonomyGroupsReplicationTimerJobDefinition).Schedule = (SPSchedule)(object)val;
			TaxonomyGroupsReplicationTimerJobDefinition taxonomyGroupsReplicationTimerJobDefinition2 = taxonomyGroupsReplicationTimerJobDefinition;
			((SPPersistedObject)taxonomyGroupsReplicationTimerJobDefinition2).Update();
			ULS.SendTraceTag(18940866u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished scheduling taxonomy groups replication job from remote site url {0}", remoteSiteUrl);
			return taxonomyGroupsReplicationTimerJobDefinition2;
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Expected O, but got Unknown
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		CodeToRunWithRetries val = null;
		DateTime replicationStartTime = DateTime.UtcNow;
		bool isFullProperties = false;
		DateTime dateTime = lastGetChangesTimeForRemoteDatabase;
		bool replicateDelta = dateTime != DateTime.MinValue;
		if (DateTime.UtcNow - lastSuccessfulReplicationTime > FullReplicationFailureMaxTimeSpan)
		{
			replicateDelta = false;
		}
		if (replicationStartTime - lastFullReplicationTime > FullReplicationInterval)
		{
			replicateDelta = false;
		}
		ULS.SendTraceTag(18940867u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Taxonomy replication: start executing taxonomy groups replication, Is Incremental Replication: {0}, lastest changed item of last replication modified time: {1}, last successful replication time(Utc): {2}", replicateDelta, dateTime, lastSuccessfulReplicationTime);
		int num = 0;
		Exception ex = null;
		TaxonomyUserEngagement.Flush();
		TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_TimerJobStarted", new Dictionary<string, object>
		{
			{ "replicateDelta", replicateDelta },
			{ "lastReplicationTime", dateTime }
		});
		HashSet<Guid> remoteGroupGuids;
		HashSet<string> remoteGroupNames;
		HybridTaxonomyStatus hybridTaxonomyStatus;
		DateTime getChangesTimeForRemoteDatabase;
		while (true)
		{
			try
			{
				TermStore localTermStore = TermStoreFactory.GetLocalTermStore(LocalSiteUrl, LocalTermStoreName);
				CommonUtilities.ConfirmNotNull(localTermStore, "localTermStore");
				TermStore remoteTermStore = TermStoreFactory.GetRemoteTermStore(RemoteSiteUrl);
				CommonUtilities.ConfirmNotNull(remoteTermStore, "remoteTermStore");
				RemoteService remoteService = new RemoteService(remoteTermStore);
				if (isReplicateAllGroups)
				{
					remoteGroupGuids = remoteService.GetAllGroupIds();
					remoteGroupNames = remoteService.GetTargetGroupNames(remoteGroupGuids);
					hybridTaxonomyStatus = localTermStore.Replicate(remoteTermStore, replicateDelta, isFullProperties, new HashSet<Guid>(replicatedGroupGuids.Union(remoteGroupGuids)), dateTime, out getChangesTimeForRemoteDatabase);
				}
				else
				{
					remoteGroupGuids = new HashSet<Guid>(replicatedGroupGuids);
					remoteGroupNames = remoteService.GetTargetGroupNames(remoteGroupGuids);
					hybridTaxonomyStatus = localTermStore.Replicate(remoteTermStore, replicateDelta, isFullProperties, remoteGroupGuids, dateTime, out getChangesTimeForRemoteDatabase);
				}
				ULS.SendTraceTag(18940868u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Taxonomy replication: successfully execute taxonomy groups replication, last replication time is {0}, error code is: {1}", getChangesTimeForRemoteDatabase, hybridTaxonomyStatus);
			}
			catch (Exception ex2)
			{
				num = checked(num + 1);
				TaxonomyUserEngagement.WriteException("SharePointHybridTaxonomy_ReplicationException", ex2, new Dictionary<string, object> { { "attemptTimes", num } }, (DateTime.UtcNow - replicationStartTime).TotalMilliseconds);
				ULS.SendExceptionTag(18940869u, ULSCat.msoulscat_OSRV_Taxonomy, ex2, "Taxonomy replication: attempt times:{0}", num);
				if (num != 3)
				{
					continue;
				}
				if (!replicateDelta && DateTime.UtcNow - LastGetChangesTimeForRemoteDatabase < RemoteDatabaseChangeLogPersistedTime)
				{
					ex = ex2;
					replicateDelta = true;
					num = 0;
					continue;
				}
				if (ex != null)
				{
					TaxonomyUserEngagement.WriteException("SharePointHybridTaxonomy_FullAndIncrementalReplicationFailed", ex2, null, (DateTime.UtcNow - replicationStartTime).TotalMilliseconds);
					TaxonomyUserEngagement.Flush();
					throw new SPException(Resources.GetFormattedString("TaxonomyFullReplicationAndIncrementalReplicationFailure", ex.Message, ex2.Message));
				}
				TaxonomyUserEngagement.WriteException(replicateDelta ? "SharePointHybridTaxonomy_IncrementalReplicationFailed" : "SharePointHybridTaxonomy_FullReplicationFailed", ex2, null, (DateTime.UtcNow - replicationStartTime).TotalMilliseconds);
				TaxonomyUserEngagement.Flush();
				throw;
			}
			break;
		}
		if (ex != null)
		{
			TaxonomyUserEngagement.WriteException("SharePointHybridTaxonomy_FullReplicationFailedButIncrementalReplicationSucceeded", ex, null, (DateTime.UtcNow - replicationStartTime).TotalMilliseconds);
			TaxonomyUserEngagement.Flush();
			throw new SPException(Resources.GetFormattedString("TaxonomyFullReplicationFailure", ex.Message));
		}
		try
		{
			if (val == null)
			{
				val = (CodeToRunWithRetries)delegate
				{
					if (!replicateDelta)
					{
						lastFullReplicationTime = replicationStartTime;
					}
					lastSuccessfulReplicationTime = replicationStartTime;
					lastGetChangesTimeForRemoteDatabase = getChangesTimeForRemoteDatabase;
					if (isReplicateAllGroups)
					{
						replicatedGroupGuids = new Collection<Guid>(remoteGroupGuids.ToArray());
					}
					replicatedGroupNames = new Collection<string>(remoteGroupNames.ToArray());
					try
					{
						PropertyInfo property = typeof(SPJobDefinition).GetProperty("RunNowTime", BindingFlags.Instance | BindingFlags.NonPublic);
						if (property != null)
						{
							DateTime utcNow = DateTime.UtcNow;
							DateTime dateTime2 = (DateTime)property.GetValue(this, null);
							if (dateTime2 <= utcNow && dateTime2 >= utcNow.AddMinutes(-2.0))
							{
								property.SetValue(this, DateTime.MinValue, null);
							}
						}
					}
					catch (Exception ex4)
					{
						if (SPUtility.FIsProcessCriticalException(ex4))
						{
							throw;
						}
					}
					((SPPersistedObject)this).Update();
				};
			}
			((SPPersistedObject)this).RunWithConcurrencyRetries(val);
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(18940870u, ULSCat.msoulscat_OSRV_Taxonomy, ex3, "Failed to update the taxonomy groups replication timer job object");
			TaxonomyUserEngagement.WriteException("SharePointHybridTaxonomy_ReplicationUpdateTimerJobFailure", ex3, null, (DateTime.UtcNow - replicationStartTime).TotalMilliseconds);
			TaxonomyUserEngagement.Flush();
			throw;
		}
		IList<string> list = new List<string>();
		if ((hybridTaxonomyStatus & HybridTaxonomyStatus.IDMappingFailure) != 0)
		{
			ULS.SendTraceTag(19482266u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy replication timer job: Taxonomy replication has been performed but hits IDMapping failure");
		}
		if ((hybridTaxonomyStatus & HybridTaxonomyStatus.ItemOperationFailure) != 0)
		{
			list.Add(Resources.GetString("TaxonomyReplicationItemOperationFailure"));
		}
		if (list.Count > 0)
		{
			TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_ReplicationExpectedException", new Dictionary<string, object> { { "errorCode", hybridTaxonomyStatus } }, (DateTime.UtcNow - replicationStartTime).TotalMilliseconds);
			TaxonomyUserEngagement.Flush();
			throw new SPException(Resources.GetFormattedString("TaxonomyReplicationExpectedFailureMessage", string.Join(string.Empty, list)));
		}
		TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_ReplicationSucceeded", new Dictionary<string, object>
		{
			{ "replicateDelta", replicateDelta },
			{
				"lastReplicationTime",
				dateTime.ToString("u", CultureInfo.InvariantCulture)
			},
			{ "retryTimes", num },
			{ "resultErrorCode", hybridTaxonomyStatus }
		}, (DateTime.UtcNow - replicationStartTime).TotalMilliseconds);
		TaxonomyUserEngagement.Flush();
		((SPPersistedObject)this).Uncache();
	}
}

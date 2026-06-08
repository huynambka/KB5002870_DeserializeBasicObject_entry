using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Runtime.Caching;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Engagements;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class EngagementDal : EngagementDalBase
{
	internal static class PreloadedEngagements
	{
		private static MemoryCache PreloadedEngagementsCaching = PSMemoryCache.Default;

		private static string GetCacheKey(IPJContext context, params string[] keySuffixes)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_PreloadedEngagementCaching_{1}", new object[2]
			{
				context.UserGuid,
				string.Join("_", keySuffixes)
			});
		}

		internal static object GetCacheValue(IPJContext context, params string[] keySuffixes)
		{
			string cacheKey = GetCacheKey(context, keySuffixes);
			ULS.SendTraceTag(20744343u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Fetching cache item for key {0}", cacheKey);
			if (PreloadedEngagementsCaching.Contains(cacheKey))
			{
				ULS.SendTraceTag(20744344u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Fetched cache item for key {0}", cacheKey);
				object obj = PreloadedEngagementsCaching[cacheKey];
				return ((EngagementDataSet)obj).Copy();
			}
			return new EngagementDataSet();
		}

		internal static void SetCacheValue(IPJContext context, object value, params string[] keySuffixes)
		{
			string cacheKey = GetCacheKey(context, keySuffixes);
			if (PreloadedEngagementsCaching.Contains(cacheKey))
			{
				ULS.SendTraceTag(20744345u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Setting cache item for key {0}, but remove cache item first since key exists", cacheKey);
				PreloadedEngagementsCaching.Remove(cacheKey);
			}
			value = ((EngagementDataSet)value).Copy();
			ULS.SendTraceTag(20744346u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Set cache item for key {0}", cacheKey);
			PreloadedEngagementsCaching.Add(cacheKey, value, new CacheItemPolicy
			{
				SlidingExpiration = TimeSpan.FromHours(3.0)
			});
		}

		internal static void RemoveCacheItem(IPJContext context, params string[] keySuffixes)
		{
			string cacheKey = GetCacheKey(context, keySuffixes);
			ULS.SendTraceTag(20744347u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Removing cache item for key {0}", cacheKey);
			if (PreloadedEngagementsCaching.Contains(cacheKey))
			{
				PreloadedEngagementsCaching.Remove(cacheKey);
				ULS.SendTraceTag(20744348u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Removed cache item for key {0}", cacheKey);
			}
		}
	}

	protected static class EngagementTranslation
	{
		public static void SliceSegmentsByDay(IEnumerable<EngagementDataSet.EngagementsRow> engagements, ref IEnumerable<EngagementDataSet.EngagementSegmentsRow> segments, Microsoft.Office.Project.SvrDataEdit.SvrDataEdit dataEdit, Guid contextResId)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("Slice Segments By Day for Engagements");
			try
			{
				if (segments.Count() == 0)
				{
					return;
				}
				Dictionary<Guid, List<IEngagementData>> dictionary = SortEngagementsByProject(engagements, segments, contextResId);
				List<EngagementDataSet.EngagementSegmentsRow> list = new List<EngagementDataSet.EngagementSegmentsRow>();
				foreach (KeyValuePair<Guid, List<IEngagementData>> item in dictionary)
				{
					Guid key = item.Key;
					List<IEngagementData> value = item.Value;
					SvrDoc svrDoc = null;
					SPMonitoredScope val2 = new SPMonitoredScope("Creating SvrDoc for project " + key);
					try
					{
						svrDoc = dataEdit.InitSvrEditForDoc(key, useProjectResources: false) as SvrDoc;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					EngagementContainer engagementContainer = svrDoc.GetEngagementContainer();
					foreach (IEngagementData item2 in value)
					{
						EngagementNode node = engagementContainer.CreateEngagement(item2.engagementGuid, item2.resourceGuid, item2.projectGuid);
						engagementContainer.SetEngagementData(node, item2);
						list.AddRange(RetrieveSlicedSegments(engagementContainer, node));
					}
				}
				segments = list;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		public static Dictionary<Guid, List<IEngagementData>> SortEngagementsByProject(IEnumerable<EngagementDataSet.EngagementsRow> engagements, IEnumerable<EngagementDataSet.EngagementSegmentsRow> segments, Guid contextResId)
		{
			List<IEngagementData> list = new List<IEngagementData>();
			Dictionary<Guid, List<EngagementDataSet.EngagementSegmentsRow>> dictionary = (from s in segments
				group s by s.EGMT_UID).ToDictionary((IGrouping<Guid, EngagementDataSet.EngagementSegmentsRow> grp) => grp.Key, (IGrouping<Guid, EngagementDataSet.EngagementSegmentsRow> grp) => grp.ToList());
			foreach (EngagementDataSet.EngagementsRow engagement in engagements)
			{
				if (!dictionary.TryGetValue(engagement.EGMT_UID, out var value))
				{
					value = new List<EngagementDataSet.EngagementSegmentsRow>();
				}
				IEngagementData item = CreateIEngagementDataFromEngagementAndSegments(engagement, value, contextResId);
				list.Add(item);
			}
			return (from e in list
				group e by e.projectGuid).ToDictionary((IGrouping<Guid, IEngagementData> grp) => grp.Key, (IGrouping<Guid, IEngagementData> grp) => grp.ToList());
		}

		public static IEngagementData CreateIEngagementDataFromEngagementAndSegments(EngagementDataSet.EngagementsRow engagement, IEnumerable<EngagementDataSet.EngagementSegmentsRow> engagementSegments, Guid contextResId)
		{
			IEngagementData engagementData = new EngagementData();
			engagementData.engagementGuid = engagement.EGMT_UID;
			engagementData.engagementName = (engagement.IsEGMT_NAMENull() ? string.Empty : engagement.EGMT_NAME);
			engagementData.projectGuid = engagement.PROJ_UID;
			engagementData.resourceGuid = engagement.RES_UID;
			engagementData.lastModifiedByResourceGuid = (engagement.IsLAST_MODIFIED_BY_RES_UIDNull() ? contextResId : engagement.LAST_MODIFIED_BY_RES_UID);
			engagementData.status = (ResourceEngagements.Status)engagement.STATUS;
			engagementData.draftRevisionCounter = engagement.DRAFT_REV_COUNTER;
			engagementData.proposedRevisionCounter = engagement.PROPOSED_REV_COUNTER;
			engagementData.committedRevisionCounter = engagement.COMMITTED_REV_COUNTER;
			foreach (EngagementDataSet.EngagementSegmentsRow engagementSegment in engagementSegments)
			{
				ResourceEngagements.Status sEGMENT_TYPE = (ResourceEngagements.Status)engagementSegment.SEGMENT_TYPE;
				DateTime sEGMENT_START_DATE = engagementSegment.SEGMENT_START_DATE;
				DateTime sEGMENT_FINISH_DATE = engagementSegment.SEGMENT_FINISH_DATE;
				double units = (double)engagementSegment.SEGMENT_MAX_UNITS;
				double work = (double)engagementSegment.SEGMENT_WORK;
				EngagementSegment item = new EngagementSegment(sEGMENT_START_DATE, sEGMENT_FINISH_DATE, units, work);
				switch (sEGMENT_TYPE)
				{
				case ResourceEngagements.Status.Draft:
					engagementData.draftSegments.Add(item);
					break;
				case ResourceEngagements.Status.Proposed:
					engagementData.proposedSegments.Add(item);
					break;
				case ResourceEngagements.Status.Committed:
					engagementData.committedSegments.Add(item);
					break;
				}
			}
			return engagementData;
		}

		public static List<EngagementDataSet.EngagementSegmentsRow> RetrieveSlicedSegments(EngagementContainer engagementContainer, EngagementNode node)
		{
			List<EngagementDataSet.EngagementSegmentsRow> list = new List<EngagementDataSet.EngagementSegmentsRow>();
			EngagementDataSet.EngagementSegmentsDataTable segmentsTable = new EngagementDataSet.EngagementSegmentsDataTable();
			SliceInternal(engagementContainer, node, EngagementDataType.Draft, segmentsTable, list);
			SliceInternal(engagementContainer, node, EngagementDataType.Proposed, segmentsTable, list);
			SliceInternal(engagementContainer, node, EngagementDataType.Committed, segmentsTable, list);
			return list;
		}

		private static void SliceInternal(EngagementContainer engagementContainer, EngagementNode node, EngagementDataType dataType, EngagementDataSet.EngagementSegmentsDataTable segmentsTable, List<EngagementDataSet.EngagementSegmentsRow> segments)
		{
			EngagementVersion version = node.GetVersion(dataType);
			if (((Int64Contour)version.Contour).SegmentCount > 0)
			{
				DateTime dateTime = ((Int64Contour)version.Contour).startDate.Date;
				while (dateTime < ((Int64Contour)version.Contour).finishDate)
				{
					EngagementDataSet.EngagementSegmentsRow engagementSegmentsRow = segmentsTable.NewEngagementSegmentsRow();
					engagementSegmentsRow.EGMT_UID = node.guid;
					engagementSegmentsRow.SEGMENT_START_DATE = dateTime;
					engagementSegmentsRow.SEGMENT_FINISH_DATE = dateTime.AddDays(1.0);
					engagementSegmentsRow.SEGMENT_MAX_UNITS = decimal.Parse(version.GetPeriodEngagementUnits(dateTime, dateTime.AddDays(1.0)).ToString());
					engagementSegmentsRow.SEGMENT_WORK = decimal.Parse(version.GetPeriodEngagementWork(dateTime, dateTime.AddDays(1.0)).ToString());
					engagementSegmentsRow.SEGMENT_TYPE = (byte)GetSegmentType(dataType);
					segmentsTable.AddEngagementSegmentsRow(engagementSegmentsRow);
					segments.Add(engagementSegmentsRow);
					dateTime = dateTime.AddDays(1.0);
				}
			}
		}

		private static ResourceEngagements.Status GetSegmentType(EngagementDataType dataType)
		{
			return dataType switch
			{
				EngagementDataType.Draft => ResourceEngagements.Status.Draft, 
				EngagementDataType.Proposed => ResourceEngagements.Status.Proposed, 
				EngagementDataType.Committed => ResourceEngagements.Status.Committed, 
				_ => throw new InvalidOperationException(), 
			};
		}
	}

	private static readonly DataStoreEnum _engagementStore = DataStoreEnum.PublishedStore;

	private Lazy<DalDataAccess> _dataAccess;

	private Lazy<Microsoft.Office.Project.SvrDataEdit.SvrDataEdit> _dataedit;

	private Dictionary<Guid, SvrDoc> _svrDocs;

	private DalDataAccess DataAccess => _dataAccess.Value;

	internal Dictionary<Guid, EngagementDataSet> EngagementCache
	{
		get
		{
			object cacheValue = ProjectDal.DataEditCaching.GetCacheValue(_dal.Context, _engagementStore, "AllEngagementData");
			Dictionary<Guid, EngagementDataSet> dictionary = null;
			if (cacheValue == null)
			{
				dictionary = new Dictionary<Guid, EngagementDataSet>();
				ProjectDal.DataEditCaching.SetCacheValue(_dal.Context, dictionary, _engagementStore, "AllEngagementData");
			}
			else
			{
				dictionary = (Dictionary<Guid, EngagementDataSet>)cacheValue;
			}
			return dictionary;
		}
	}

	private bool CacheEnabled => ProjectDal.DataEditCaching.IsCachingEnabledForRequest(_dal.Context);

	private Microsoft.Office.Project.SvrDataEdit.SvrDataEdit DataEdit => _dataedit.Value;

	internal Dictionary<Guid, SvrDoc> SvrDocs => _svrDocs;

	internal EngagementDal(DAL dal)
		: base(dal, _engagementStore)
	{
		Func<DalDataAccess> valueFactory = delegate
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("Initializing DalDataAccess for Engagements");
			try
			{
				return new DalDataAccess(_dal, DataStoreEnum.WorkingStore);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		};
		_dataAccess = new Lazy<DalDataAccess>(valueFactory);
		_dataedit = new Lazy<Microsoft.Office.Project.SvrDataEdit.SvrDataEdit>(delegate
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("Initializing SvrDataEdit for Engagements");
			try
			{
				return new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(DataAccess);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		_svrDocs = new Dictionary<Guid, SvrDoc>();
	}

	private static void DropSegmentsAndComments(EngagementDataSet eds)
	{
		eds.Relations.Remove("FK_Engagements_EngagementSegments");
		eds.Relations.Remove("FK_Engagements_EngagementComments");
		eds.EngagementComments.Constraints.Clear();
		eds.EngagementSegments.Constraints.Clear();
		eds.Tables.Remove(eds.EngagementSegments);
		eds.Tables.Remove(eds.EngagementComments);
	}

	internal EngagementDataSet ReadEngagementMetaDataForProject(Guid projUid)
	{
		return ReadEngagementsMetaDataForProjects(new HashSet<Guid> { projUid });
	}

	internal BatchResultForQuery<EngagementDataSet> ReadEngagementMetaDataForResources(ISqlBatchRequest batch, ISet<Guid> resUidList, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		return ReadEngagementsMetaDataForResources(batch, resUidList, delegate(BatchResultForQuery<EngagementDataSet> batchResult)
		{
			if (callback != null)
			{
				callback(batchResult);
			}
		});
	}

	internal EngagementDataSet ReadEngagementMetaDataForResources(ISet<Guid> resUidList)
	{
		return ReadEngagementsMetaDataForResources(resUidList);
	}

	[Obsolete("Use ReadEngagements instead")]
	internal EngagementDataSet ReadEngagementWithDataByDay(ISet<Guid> engagementUids)
	{
		EngagementDataSet engagementDataSet = ReadCachedEngagements(engagementUids);
		EngagementDataSet engagementDataSet2 = ReadUncachedEngagements(engagementUids);
		if (CacheEnabled && engagementDataSet2.Engagements.Count > 0)
		{
			UpdateEngagementCache(engagementDataSet2);
		}
		engagementDataSet.Merge(engagementDataSet2);
		return engagementDataSet;
	}

	internal BatchResultForQuery<EngagementDataSet> ReadEngagementMetaData(ISqlBatchRequest batchRequest, ISet<Guid> engagementUids, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		return ReadEngagementsMetaData(batchRequest, engagementUids, delegate(BatchResultForQuery<EngagementDataSet> batchResult)
		{
			if (callback != null)
			{
				callback(batchResult);
			}
		});
	}

	internal new EngagementDataSet ReadEngagementsMetaData(ISet<Guid> engagementUids)
	{
		return base.ReadEngagementsMetaData(engagementUids);
	}

	internal EngagementDataSet ReadEngagementComments(ISet<Guid> engagementUids)
	{
		return ReadEngagementsComments(engagementUids);
	}

	internal new EngagementDataSet ReadEngagementsForProject(Guid projectUid)
	{
		EngagementDataSet engagementDataSet = base.ReadEngagementsForProject(projectUid);
		if (CacheEnabled)
		{
			PreloadDataEditInformation(engagementDataSet);
		}
		engagementDataSet.CollapseSegments(DataEdit, _svrDocs);
		return engagementDataSet;
	}

	internal new EngagementDataSet ReadEngagementsForResources(ISet<Guid> resourceSet)
	{
		EngagementDataSet engagementDataSet = base.ReadEngagementsForResources(resourceSet);
		if (CacheEnabled)
		{
			PreloadDataEditInformation(engagementDataSet);
		}
		engagementDataSet.CollapseSegments(DataEdit, _svrDocs);
		return engagementDataSet;
	}

	internal new EngagementDataSet ReadEngagements(ISet<Guid> engagementUids)
	{
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		engagementDataSet.EnforceConstraints = false;
		engagementDataSet.Merge(ReadCachedEngagements(engagementUids));
		EngagementDataSet engagementDataSet2 = ReadUncachedEngagements(engagementUids);
		engagementDataSet.Merge(engagementDataSet2);
		if (CacheEnabled && engagementDataSet2.Engagements.Count > 0)
		{
			PreloadDataEditInformation(engagementDataSet2);
		}
		engagementDataSet.CollapseSegments(DataEdit, _svrDocs);
		return engagementDataSet;
	}

	private EngagementDataSet ReadCachedEngagements(ISet<Guid> engagementUids)
	{
		EngagementDataSet engagementDataSet = new EngagementDataSet();
		engagementDataSet.EnforceConstraints = false;
		if (CacheEnabled)
		{
			Dictionary<Guid, EngagementDataSet> engagementCache = EngagementCache;
			foreach (Guid engagementUid in engagementUids)
			{
				if (engagementCache.TryGetValue(engagementUid, out var value))
				{
					engagementDataSet.Merge(value);
				}
			}
		}
		engagementDataSet.EnforceConstraints = true;
		return engagementDataSet;
	}

	private EngagementDataSet ReadUncachedEngagements(ISet<Guid> engagementUids)
	{
		ISet<Guid> set;
		if (CacheEnabled)
		{
			Dictionary<Guid, EngagementDataSet> cachedEngagements = EngagementCache;
			set = engagementUids.Where((Guid g) => !cachedEngagements.ContainsKey(g)).ToSet();
		}
		else
		{
			set = engagementUids;
		}
		if (set.Count > 0)
		{
			return base.ReadEngagements(set);
		}
		return new EngagementDataSet();
	}

	internal new BatchResultForQuery<EngagementDataSet> ReadEngagements(ISqlBatchRequest batchRequest, ISet<Guid> engagementUids, Action<BatchResultForQuery<EngagementDataSet>> callback = null)
	{
		return base.ReadEngagements(batchRequest, engagementUids, (Action<BatchResultForQuery<EngagementDataSet>>)delegate(BatchResultForQuery<EngagementDataSet> batchResult)
		{
			EngagementDataSet dataSet = batchResult.DataSet;
			if (CacheEnabled)
			{
				PreloadDataEditInformation(dataSet);
			}
			batchResult.DataSet.CollapseSegments(DataEdit, _svrDocs);
			if (callback != null)
			{
				callback(batchResult);
			}
		});
	}

	internal new DataSet GetResourcePlanMigrateInfo(Guid projectUid)
	{
		return base.GetResourcePlanMigrateInfo(projectUid);
	}

	internal new DataSet GetProjectDataForResPlanMigrationForProject(Guid projectUid)
	{
		return base.GetProjectDataForResPlanMigrationForProject(projectUid);
	}

	internal void AddEngagements(ISqlBatchRequest batchRequest, IEnumerable<Engagement.EngagementChangeInfo> createdEngagements, IEnumerable<EngagementDataSet.EngagementCommentsRow> createdComments, bool isResourcePlanMigrate, ISet<Guid> submitEngagementUids = null, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		IEnumerable<EngagementDataSet.EngagementsRow> createdEngagements2 = createdEngagements.Select((Engagement.EngagementChangeInfo c) => c.EngagementRow);
		IEnumerable<EngagementDataSet.EngagementSegmentsRow> createdSegments = createdEngagements.SelectMany((Engagement.EngagementChangeInfo c) => c.GetAllSegmentsForUpdatedContours());
		AddEngagements(batchRequest, createdEngagements2, createdSegments, createdComments, isResourcePlanMigrate, submitEngagementUids, callback);
	}

	internal void AddEngagements(ISqlBatchRequest batchRequest, IEnumerable<EngagementDataSet.EngagementsRow> createdEngagements, IEnumerable<EngagementDataSet.EngagementSegmentsRow> createdSegments, IEnumerable<EngagementDataSet.EngagementCommentsRow> createdComments, bool isResourcePlanMigrate, ISet<Guid> submitEngagmentUids = null, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		EngagementTranslation.SliceSegmentsByDay(createdEngagements, ref createdSegments, DataEdit, _dal.Context.ResId);
		IEnumerable<EngagementSegmentsUdtRecord> insertedSegments = createdSegments.Select((EngagementDataSet.EngagementSegmentsRow s) => s.ToEngagementsSegmentUDT());
		IEnumerable<EngagementCommentsUdtRecord> insertedComments = createdComments.Select((EngagementDataSet.EngagementCommentsRow c) => c.ToEngagementCommentsUDT(_dal.Context.ResId));
		IEnumerable<Engagements3UdtRecord> insertedEngagements = createdEngagements.Select((EngagementDataSet.EngagementsRow c) => c.ToEngagementsUDT(isResourcePlanMigrate ? c.LAST_MODIFIED_BY_RES_UID : _dal.Context.ResId));
		AddEngagements(batchRequest, insertedEngagements, insertedSegments, insertedComments, submitEngagmentUids, isResourcePlanMigrate, _dal.Context.ResId, callback);
	}

	internal void AddEngagementComments(IEnumerable<EngagementDataSet.EngagementCommentsRow> createdComments)
	{
		IEnumerable<EngagementCommentsUdtRecord> insertedComments = createdComments.Select((EngagementDataSet.EngagementCommentsRow c) => c.ToEngagementCommentsUDT(_dal.Context.ResId));
		AddEngagementComments(insertedComments);
		if (CacheEnabled)
		{
			InvalidateCache(createdComments.Select((EngagementDataSet.EngagementCommentsRow r) => r.Field<Guid>("EGMT_UID")).Distinct().ToArray());
		}
	}

	internal void AddEngagementComments(ISqlBatchRequest batchRequest, IEnumerable<EngagementDataSet.EngagementCommentsRow> createdComments, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		IEnumerable<EngagementCommentsUdtRecord> insertedComments = createdComments.Select((EngagementDataSet.EngagementCommentsRow c) => c.ToEngagementCommentsUDT(_dal.Context.ResId));
		AddEngagementComments(batchRequest, insertedComments, callback);
		if (CacheEnabled)
		{
			InvalidateCache(createdComments.Select((EngagementDataSet.EngagementCommentsRow r) => r.Field<Guid>("EGMT_UID")).Distinct().ToArray());
		}
	}

	internal void UpdateEngagements(ISqlBatchRequest batchRequest, IEnumerable<Engagement.EngagementChangeInfo> updates, IEnumerable<EngagementDataSet.EngagementCommentsRow> createdComments, ISet<Guid> engagementUidsForSubmit, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		IEnumerable<EngagementDataSet.EngagementsRow> updatedEngagements = updates.Select((Engagement.EngagementChangeInfo c) => c.EngagementRow);
		IEnumerable<EngagementDataSet.EngagementSegmentsRow> updatedSegments = updates.SelectMany((Engagement.EngagementChangeInfo c) => c.GetAllSegmentsForUpdatedContours());
		ISet<Guid> replaceDraft = updates.Where((Engagement.EngagementChangeInfo c) => c.HasContourChanges(ResourceEngagements.Status.Draft)).ToSet((Engagement.EngagementChangeInfo c) => c.EngagementUid);
		ISet<Guid> replaceCommited = updates.Where((Engagement.EngagementChangeInfo c) => c.HasContourChanges(ResourceEngagements.Status.Committed) || c.IsAccept || c.IsReject).ToSet((Engagement.EngagementChangeInfo c) => c.EngagementUid);
		AuditEngagementUpdates(updates);
		UpdateEngagements(batchRequest, updatedEngagements, updatedSegments, createdComments, replaceDraft, engagementUidsForSubmit, replaceCommited, callback);
	}

	private void UpdateEngagements(ISqlBatchRequest batchRequest, IEnumerable<EngagementDataSet.EngagementsRow> updatedEngagements, IEnumerable<EngagementDataSet.EngagementSegmentsRow> updatedSegments, IEnumerable<EngagementDataSet.EngagementCommentsRow> createdComments, ISet<Guid> replaceDraft, ISet<Guid> engagementUidsForSubmit, ISet<Guid> replaceCommited, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		EngagementTranslation.SliceSegmentsByDay(updatedEngagements, ref updatedSegments, DataEdit, _dal.Context.ResId);
		IEnumerable<EngagementSegmentsUdtRecord> updatedSegments2 = updatedSegments.Select((EngagementDataSet.EngagementSegmentsRow seg) => seg.ToEngagementsSegmentUDT());
		IEnumerable<Engagements3UdtRecord> updatedEngagements2 = updatedEngagements.Select((EngagementDataSet.EngagementsRow c) => c.ToEngagementsUDT(_dal.Context.ResId));
		IEnumerable<EngagementCommentsUdtRecord> insertedComments = createdComments.Select((EngagementDataSet.EngagementCommentsRow c) => c.ToEngagementCommentsUDT(_dal.Context.ResId));
		UpdateEngagements(batchRequest, updatedEngagements2, updatedSegments2, insertedComments, replaceDraft, replaceCommited, engagementUidsForSubmit, _dal.Context.ResId, callback);
		if (CacheEnabled)
		{
			Guid[] engagementUids = updatedEngagements.Select((EngagementDataSet.EngagementsRow r) => r.Field<Guid>("EGMT_UID")).Union(updatedSegments.Select((EngagementDataSet.EngagementSegmentsRow r) => r.Field<Guid>("EGMT_UID"))).Union(createdComments.Select((EngagementDataSet.EngagementCommentsRow r) => r.Field<Guid>("EGMT_UID")))
				.Union(replaceDraft)
				.Union(engagementUidsForSubmit)
				.Union(replaceCommited)
				.Distinct()
				.ToArray();
			InvalidateCache(engagementUids);
		}
	}

	private void AuditEngagementUpdates(IEnumerable<Engagement.EngagementChangeInfo> updates)
	{
		if (updates.Any((Engagement.EngagementChangeInfo c) => c.IsAccept))
		{
			AuditLogger.LogAudit(_dal.Context, (SharePointAuditOperation)200, (ProjectEntity)3);
		}
		if (updates.Any((Engagement.EngagementChangeInfo c) => c.IsReject))
		{
			AuditLogger.LogAudit(_dal.Context, (SharePointAuditOperation)202, (ProjectEntity)3);
		}
		if (updates.Any((Engagement.EngagementChangeInfo c) => !c.IsAccept && !c.IsReject))
		{
			AuditLogger.LogAudit(_dal.Context, (SharePointAuditOperation)201, (ProjectEntity)3);
		}
	}

	internal new void DeleteEngagements(ISqlBatchRequest batchRequest, ISet<Guid> deletedEngagements, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		base.DeleteEngagements(batchRequest, deletedEngagements, callback);
		if (CacheEnabled)
		{
			InvalidateCache(deletedEngagements.ToArray());
		}
	}

	internal new void DeleteEngagementsForProject(Guid projectUid)
	{
		base.DeleteEngagementsForProject(projectUid);
	}

	internal new void DeleteEngagementsForResources(ISqlBatchRequest batchRequest, ISet<Guid> resourceSet, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		base.DeleteEngagementsForResources(batchRequest, resourceSet, callback);
	}

	internal void AddSelectedEngagementSubscription(IEnumerable<EngagementManagersDataSet.EngagementManagersRow> engagementManagers)
	{
		List<EngagementManagersUdtRecord> list = new List<EngagementManagersUdtRecord>();
		foreach (EngagementManagersDataSet.EngagementManagersRow engagementManager in engagementManagers)
		{
			EngagementManagersUdtRecord engagementManagersUdtRecord = new EngagementManagersUdtRecord();
			engagementManagersUdtRecord.RES_MANAGER_UID = engagementManager.RES_MANAGER_UID;
			engagementManagersUdtRecord.TEAM_MEMBER_UID = engagementManager.TEAM_MEMBER_UID;
			EngagementManagersUdtRecord item = engagementManagersUdtRecord;
			list.Add(item);
		}
		AddSelectedEngagementSubscription(list);
	}

	internal new void DeleteSelectedEngagementSubscription(Guid managerUid, ISet<Guid> resourceSet)
	{
		base.DeleteSelectedEngagementSubscription(managerUid, resourceSet);
	}

	internal new void DeleteAllEngagementSubscription(Guid managerUid)
	{
		base.DeleteAllEngagementSubscription(managerUid);
	}

	internal new int UpdateResourcePlanMigrateStatus(Guid projectUid, bool status, string errorInfo)
	{
		return base.UpdateResourcePlanMigrateStatus(projectUid, status, errorInfo);
	}

	internal new void ReplaceEngagementResources(ISet<Guid> resourcesToReplace, Guid replacementResourceUid)
	{
		base.ReplaceEngagementResources(resourcesToReplace, replacementResourceUid);
	}

	internal new void ReplaceEngagementResources(ISqlBatchRequest batchRequest, ISet<Guid> resourcesToReplace, Guid replacementResourceUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		base.ReplaceEngagementResources(batchRequest, resourcesToReplace, replacementResourceUid, callback);
	}

	internal new void ReplaceEngagementResources_Obsolete(ISqlBatchRequest batchRequest, ISet<Guid> resourcesToReplace, Guid replacementResourceUid, Action<BatchResultForQuery<DataSet>> callback = null)
	{
		base.ReplaceEngagementResources_Obsolete(batchRequest, resourcesToReplace, replacementResourceUid, callback);
	}

	private void InvalidateCache(Guid[] engagementUids)
	{
		foreach (Guid key in engagementUids)
		{
			if (EngagementCache.ContainsKey(key))
			{
				EngagementCache.Remove(key);
			}
		}
	}

	internal void PreloadDataEditInformation(EngagementDataSet engagements)
	{
		PreloadDataEditInformation(engagements.Engagements, engagements.EngagementSegments, engagements.EngagementComments);
	}

	internal void PreloadDataEditInformation(DataTable engagementsTable, DataTable engagementSegmentsTable, DataTable engagementCommentsTable)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Preloading required data for Engagement Node Consistency");
		try
		{
			if (!ProjectDal.DataEditCaching.IsCachingEnabledForRequest(_dal.Context))
			{
				return;
			}
			SPMonitoredScope val2 = new SPMonitoredScope("Caching DataEdit information", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				Guid[] projectUids = (from r in engagementsTable.AsEnumerable()
					select r.Field<Guid?>("PROJ_UID") into g
					where g.HasValue
					select g.Value).Distinct().ToArray();
				Guid[] array = (from r in engagementsTable.AsEnumerable()
					select r.Field<Guid?>("RES_UID") into g
					where g.HasValue
					select g.Value).Distinct().ToArray();
				Tuple<Guid, Guid>[] source = (from r in engagementsTable.AsEnumerable()
					select new Tuple<Guid?, Guid?>(r.Field<Guid?>("PROJ_UID"), r.Field<Guid?>("RES_UID")) into t
					where t.Item1.HasValue && t.Item2.HasValue
					select new Tuple<Guid, Guid>(t.Item1.Value, t.Item2.Value)).Distinct().ToArray();
				Guid[] projectUids2 = source.Select((Tuple<Guid, Guid> t) => t.Item1).ToArray();
				Guid[] entityUids = source.Select((Tuple<Guid, Guid> t) => t.Item2).ToArray();
				Guid[] projectUids3 = array.Select((Guid g) => Guid.Empty).ToArray();
				DataAccess.GetProjectData(projectUids, new Guid[0], ProjectDataType.Project);
				DataAccess.GetProjectData(projectUids2, entityUids, ProjectDataType.Resource);
				DataAccess.GetProjectData(projectUids2, entityUids, ProjectDataType.Calendar);
				DalDataAccess dalDataAccess = new DalDataAccess(_dal, DataStoreEnum.PublishedStore);
				dalDataAccess.GetProjectData(projectUids3, array, ProjectDataType.EnterpriseResource);
				dalDataAccess.GetProjectData(projectUids3, array, ProjectDataType.EnterpriseCalendar);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			UpdateEngagementCache(engagementsTable, engagementSegmentsTable, engagementCommentsTable);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void UpdateEngagementCache(EngagementDataSet engagements)
	{
		UpdateEngagementCache(engagements.Engagements, engagements.EngagementSegments, engagements.EngagementComments);
	}

	private void UpdateEngagementCache(DataTable engagementsTable, DataTable engagementSegmentsTable, DataTable engagementCommentsTable)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Caching engagement data sets");
		try
		{
			EngagementDataSet engagementDataSet = null;
			Guid[] enumerable = (from r in engagementsTable.AsEnumerable()
				select r.Field<Guid>("EGMT_UID")).Distinct().ToArray();
			if (engagementSegmentsTable == null || engagementSegmentsTable.Rows.Count == 0 || engagementCommentsTable == null)
			{
				engagementDataSet = base.ReadEngagements((ISet<Guid>)enumerable.ToSet());
			}
			else
			{
				engagementDataSet = new EngagementDataSet();
				engagementDataSet.Merge(engagementsTable);
				engagementDataSet.Merge(engagementSegmentsTable);
				engagementDataSet.Merge(engagementCommentsTable);
			}
			IEnumerable<EngagementDataSet> enumerable2 = engagementDataSet.SplitByEngagement();
			Dictionary<Guid, EngagementDataSet> engagementCache = EngagementCache;
			foreach (EngagementDataSet item in enumerable2)
			{
				engagementCache[item.Engagements[0].EGMT_UID] = item;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public new DataSet ExportUserEngagementList(Guid resUid)
	{
		if (SplitUserDataForExportDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportUserEngagementList(resUid);
		}
		string cmdText = "\r\n    DECLARE @engagmentList pjpub.UniqueGuidArray\r\n\r\n    INSERT INTO @engagmentList(Item)\r\n    SELECT\r\n        E.EGMT_UID\r\n    FROM\r\n        pjpub.MSP_TVF_ENGAGEMENTS(@siteId) AS E\r\n    LEFT JOIN \r\n        pjpub.MSP_TVF_PROJECTS_#NOLOCK(@siteId) AS P\r\n    ON \r\n        E.PROJ_UID = P.PROJ_UID\r\n    WHERE \r\n        E.RES_UID=@res_uid\r\n        OR E.SUBMITTER_RES_UID=@res_uid\r\n        OR E.REVIEWER_RES_UID=@res_uid\r\n        OR E.LAST_MODIFIED_BY_RES_UID=@res_uid\r\n        OR P.WRES_UID=@res_uid\r\n    ORDER BY\r\n        E.CREATED_DATE\r\n        \r\n    SELECT Item FROM @engagmentList\r\n";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@res_uid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		return dataSet;
	}

	public new DataSet ExportUserEngagementsDetails(ISet<Guid> engagmentList)
	{
		if (SplitUserDataForExportDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportUserEngagementsDetails(engagmentList);
		}
		string cmdText = "\r\n    SELECT \r\n        E.[EGMT_UID] AS EngagementUID,\r\n        E.[PROJ_UID] AS ProjectId,\r\n        E.[RES_UID] AS ResourceUID,\r\n        R.[RES_NAME] AS ResourceName,\r\n        E.[EGMT_NAME] AS EngagementName,\r\n        E.[CREATED_DATE] AS CreatedDate,\r\n        E.[SUBMITTED_DATE] AS SubmittedDate,\r\n        E.[REVIEWED_DATE] AS ReviewedDate,\r\n        E.[LAST_MODIFIED_DATE] AS LaStModifiedDate,\r\n        E.[SUBMITTER_RES_UID] AS SubmitterResourceUID,\r\n        E.[SUBMITTER_RES_NAME] AS SubmitterResourceName,\r\n        E.[REVIEWER_RES_UID] AS ReviewerResourceUID,\r\n        ISNULL(E.[REVIEWER_RES_NAME], RR.[RES_NAME])  AS ReviewerResourceName,\r\n        E.[LAST_MODIFIED_BY_RES_UID] AS LastModifiedByResourceUID,\r\n        ISNULL(LMR.[RES_NAME], SR.[RES_NAME]) AS LastModifiedByResourceName,\r\n        E.[STATUS] AS EngagementStatus,\r\n        E.[EGMT_PROPOSED_CUSTOM_CONTOUR] AS ProposedCustomContour,\r\n        E.[EGMT_COMMITTED_CUSTOM_CONTOUR] AS CommittedCustomContour\r\n    FROM \r\n        pjpub.MSP_TVF_ENGAGEMENTS(@siteId) AS E\r\n    INNER JOIN @engagmentList EE \r\n        ON E.EGMT_UID=EE.Item\r\n    LEFT JOIN pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) AS R\r\n        ON E.RES_UID = R.RES_UID\r\n    LEFT JOIN pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) AS LMR\r\n        ON E.RES_UID = LMR.RES_UID\r\n    LEFT JOIN pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) AS RR\r\n        ON E.REVIEWER_RES_UID = RR.RES_UID\r\n    LEFT JOIN pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) AS SR\r\n        ON E.SUBMITTER_RES_UID= SR.RES_UID\r\n\r\n    SELECT\r\n        ES.[EGMT_UID] AS EngagementUID,\r\n        ES.[SEGMENT_TYPE] AS SegmentType,\r\n        ES.[SEGMENT_START_DATE] AS SegmentStartDate,\r\n        ES.[SEGMENT_FINISH_DATE] AS SegmentFinishDate,\r\n        (ES.[SEGMENT_MAX_UNITS] / 100.0) AS SegmentMaxUnits,\r\n        ES.[SEGMENT_WORK] AS SegmentWork\r\n    FROM \r\n        pjpub.MSP_TVF_ENGAGEMENT_SEGMENTS_#NOLOCK(@siteId) AS ES\r\n    INNER JOIN @engagmentList EE ON ES.EGMT_UID=EE.Item\r\n\r\n    SELECT\r\n        EC.[COMMENT_UID] as CommentUID,\r\n        EC.[EGMT_UID] as EngagementUID,\r\n        EC.[COMMENT_CREATED_DATE] as CommentCreatedDate,\r\n        EC.[COMMENT_MESSAGE] as CommentMessage,\r\n        EC.[COMMENT_AUTHOR_RES_UID] as CommentAuthorResourceUID,\r\n        ISNULL(EC.[COMMENT_AUTHOR_RES_NAME], R.[RES_NAME]) AS CommentAuthorResourceName\r\n    FROM \r\n        pjpub.MSP_TVF_ENGAGEMENT_COMMENTS_#NOLOCK(@siteId) AS EC\r\n    INNER JOIN @engagmentList EE \r\n        ON EC.EGMT_UID=EE.Item\r\n    LEFT JOIN pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) AS R\r\n        ON EC.[COMMENT_AUTHOR_RES_UID] = R.RES_UID\r\n";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(CreateStoredProcedureTableParameter("@engagmentList", DAL.SubDal.IEnumerableToSqlDataRecords(engagmentList, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		dataSet.Tables[0].PrimaryKey = new DataColumn[1] { dataSet.Tables[0].Columns["EngagementUID"] };
		dataSet.Tables[1].PrimaryKey = new DataColumn[1] { dataSet.Tables[1].Columns["CommentUID"] };
		dataSet.Tables[0].TableName = "Engagements";
		dataSet.Tables[1].TableName = "EngagementSegments";
		dataSet.Tables[2].TableName = "EngagementComments";
		return dataSet;
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Engagements;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal static class EngagementDataSetDalExtensions
{
	private static readonly Guid collapseSegmentsInParallel = new Guid("2d09bde8-f72b-404f-820e-4f288e8158dc");

	internal static EngagementDalBase.Engagements3UdtRecord ToEngagementsUDT(this EngagementDataSet.EngagementsRow engagementRow, Guid contextResId)
	{
		EngagementDalBase.Engagements3UdtRecord engagements3UdtRecord = new EngagementDalBase.Engagements3UdtRecord();
		engagements3UdtRecord.EGMT_UID = engagementRow.EGMT_UID;
		engagements3UdtRecord.EGMT_NAME = (engagementRow.IsEGMT_NAMENull() ? null : engagementRow.EGMT_NAME);
		engagements3UdtRecord.PROJ_UID = engagementRow.PROJ_UID;
		engagements3UdtRecord.RES_UID = engagementRow.RES_UID;
		engagements3UdtRecord.LAST_MODIFIED_BY_RES_UID = contextResId;
		engagements3UdtRecord.STATUS = engagementRow.STATUS;
		engagements3UdtRecord.DRAFT_REV_COUNTER = engagementRow.DRAFT_REV_COUNTER;
		engagements3UdtRecord.PROPOSED_REV_COUNTER = engagementRow.PROPOSED_REV_COUNTER;
		engagements3UdtRecord.COMMITTED_REV_COUNTER = engagementRow.COMMITTED_REV_COUNTER;
		engagements3UdtRecord.EGMT_DRAFT_CUSTOM_CONTOUR = engagementRow.Field<bool?>("EGMT_DRAFT_CUSTOM_CONTOUR") ?? false;
		engagements3UdtRecord.EGMT_PROPOSED_CUSTOM_CONTOUR = engagementRow.Field<bool?>("EGMT_PROPOSED_CUSTOM_CONTOUR") ?? false;
		engagements3UdtRecord.EGMT_COMMITTED_CUSTOM_CONTOUR = engagementRow.Field<bool?>("EGMT_COMMITTED_CUSTOM_CONTOUR") ?? false;
		return engagements3UdtRecord;
	}

	internal static EngagementDalBase.EngagementSegmentsUdtRecord ToEngagementsSegmentUDT(this EngagementDataSet.EngagementSegmentsRow s)
	{
		EngagementDalBase.EngagementSegmentsUdtRecord engagementSegmentsUdtRecord = new EngagementDalBase.EngagementSegmentsUdtRecord();
		engagementSegmentsUdtRecord.EGMT_UID = s.EGMT_UID;
		engagementSegmentsUdtRecord.SEGMENT_TYPE = s.SEGMENT_TYPE;
		engagementSegmentsUdtRecord.SEGMENT_START_DATE = s.SEGMENT_START_DATE;
		engagementSegmentsUdtRecord.SEGMENT_FINISH_DATE = s.SEGMENT_FINISH_DATE;
		engagementSegmentsUdtRecord.SEGMENT_MAX_UNITS = s.SEGMENT_MAX_UNITS;
		engagementSegmentsUdtRecord.SEGMENT_WORK = s.SEGMENT_WORK;
		return engagementSegmentsUdtRecord;
	}

	internal static EngagementDalBase.EngagementCommentsUdtRecord ToEngagementCommentsUDT(this EngagementDataSet.EngagementCommentsRow r, Guid contextResId)
	{
		EngagementDalBase.EngagementCommentsUdtRecord engagementCommentsUdtRecord = new EngagementDalBase.EngagementCommentsUdtRecord();
		engagementCommentsUdtRecord.COMMENT_UID = r.COMMENT_UID;
		engagementCommentsUdtRecord.EGMT_UID = r.EGMT_UID;
		engagementCommentsUdtRecord.COMMENT_MESSAGE = r.COMMENT_MESSAGE;
		engagementCommentsUdtRecord.COMMENT_AUTHOR_RES_UID = contextResId;
		return engagementCommentsUdtRecord;
	}

	internal static void CollapseSegments(this EngagementDataSet engagementDataSet, Microsoft.Office.Project.SvrDataEdit.SvrDataEdit dataedit, Dictionary<Guid, SvrDoc> svrDocs)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Collapsing segments in Engagement data set", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (engagementDataSet.EngagementSegments.Count == 0)
			{
				return;
			}
			Dictionary<Guid, List<IEngagementData>> dictionary = engagementDataSet.ToDictionary();
			engagementDataSet.EngagementSegments.Rows.Clear();
			engagementDataSet.EngagementSegments.AcceptChanges();
			foreach (KeyValuePair<Guid, List<IEngagementData>> item in dictionary)
			{
				Guid key = item.Key;
				List<IEngagementData> value = item.Value;
				SvrDoc svrDoc = null;
				if (svrDocs.ContainsKey(key))
				{
					svrDoc = svrDocs[key];
				}
				else
				{
					SPMonitoredScope val2 = new SPMonitoredScope("Initializing SvrDoc for project " + key);
					try
					{
						svrDoc = dataedit.InitSvrEditForDoc(key, useProjectResources: false) as SvrDoc;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				EngagementContainer engagementContainer = svrDoc.GetEngagementContainer();
				if (!SPKillSwitch.IsActivated(collapseSegmentsInParallel, "11/6/2017", "ProjectServer_CollapseSegmentsInParallel"))
				{
					List<EngagementNode> list = new List<EngagementNode>();
					SPMonitoredScope val3 = new SPMonitoredScope("Initializing engagement nodes");
					try
					{
						foreach (IEngagementData item2 in value)
						{
							EngagementNode engagementNode = engagementContainer.CreateEngagement(item2.engagementGuid, item2.resourceGuid, item2.projectGuid);
							engagementContainer.SetEngagementData(engagementNode, item2, computeContours: false);
							list.Add(engagementNode);
							EngagementCalendarFunctionality calendarFunctionality = engagementContainer.GetCalendarFunctionality(item2.resourceGuid);
							_ = calendarFunctionality.StandardCalendar;
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					SPMonitoredScope val4 = new SPMonitoredScope("Compute contours");
					try
					{
						int num = ((Environment.ProcessorCount <= 1) ? 1 : (Environment.ProcessorCount * 3 / 4));
						ULS.SendTraceTag(25286160u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Computing contours with {0} max threads out of {1} logical processors", num, Environment.ProcessorCount);
						Parallel.ForEach(list, new ParallelOptions
						{
							MaxDegreeOfParallelism = num
						}, delegate(EngagementNode node2)
						{
							EngagementContainer.ComputeContours(node2);
						});
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
					foreach (EngagementNode item3 in list)
					{
						engagementDataSet.AppendNode(item3);
					}
				}
				else
				{
					foreach (IEngagementData item4 in value)
					{
						EngagementNode node = engagementContainer.CreateEngagement(item4.engagementGuid, item4.resourceGuid, item4.projectGuid);
						engagementContainer.SetEngagementData(node, item4);
						engagementDataSet.AppendNode(node);
					}
				}
				engagementDataSet.AcceptChanges();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static Dictionary<Guid, List<IEngagementData>> ToDictionary(this EngagementDataSet eds)
	{
		List<IEngagementData> source = eds.ToList();
		return (from e in source
			group e by e.projectGuid).ToDictionary((IGrouping<Guid, IEngagementData> grp) => grp.Key, (IGrouping<Guid, IEngagementData> grp) => grp.ToList());
	}

	internal static void AppendNode(this EngagementDataSet eds, EngagementNode node)
	{
		Guid guid = node.guid;
		AppendNodeInternal(eds, guid, node.GetVersion(EngagementDataType.Draft), ResourceEngagements.Status.Draft);
		AppendNodeInternal(eds, guid, node.GetVersion(EngagementDataType.Proposed), ResourceEngagements.Status.Proposed);
		AppendNodeInternal(eds, guid, node.GetVersion(EngagementDataType.Committed), ResourceEngagements.Status.Committed);
	}

	private static void AppendNodeInternal(EngagementDataSet eds, Guid engagementGuid, EngagementVersion draftVersion, ResourceEngagements.Status segmentType)
	{
		foreach (EngagementSegment segment in draftVersion.Segments)
		{
			EngagementDataSet.EngagementSegmentsRow engagementSegmentsRow = eds.EngagementSegments.NewEngagementSegmentsRow();
			engagementSegmentsRow.EGMT_UID = engagementGuid;
			engagementSegmentsRow.SEGMENT_TYPE = (byte)segmentType;
			engagementSegmentsRow.SEGMENT_START_DATE = segment.Start;
			engagementSegmentsRow.SEGMENT_FINISH_DATE = segment.Finish;
			engagementSegmentsRow.SEGMENT_MAX_UNITS = (decimal)segment.Units;
			engagementSegmentsRow.SEGMENT_WORK = (decimal)segment.Work;
			eds.EngagementSegments.AddEngagementSegmentsRow(engagementSegmentsRow);
		}
	}

	internal static List<IEngagementData> ToList(this EngagementDataSet combinedEngagementDataSet)
	{
		List<IEngagementData> list = new List<IEngagementData>();
		List<EngagementDataSet> list2 = combinedEngagementDataSet.ExpandByEngagement();
		foreach (EngagementDataSet item2 in list2)
		{
			IEngagementData item = DalDataAccess.CreateIEngagementDataFromEngagementDataSet(item2);
			list.Add(item);
		}
		return list;
	}
}

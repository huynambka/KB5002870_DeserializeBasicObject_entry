using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class EngagementDataSetExtensions
{
	internal static IEnumerable<DataRow> GetDataRowsForEngagements(this EngagementDataSet eds, ISet<Guid> engagementUids)
	{
		if (engagementUids == null || engagementUids.Count == 0)
		{
			return new DataRow[0];
		}
		DataColumn egmtUidCol = eds.Engagements.EGMT_UIDColumn;
		DataColumn segEgmtUidCol = eds.EngagementSegments.EGMT_UIDColumn;
		DataColumn cmtEgmtUidCol = eds.EngagementComments.EGMT_UIDColumn;
		return (from e in Engagement.EnumerateEngagements(eds)
			where engagementUids.Contains((Guid)e[egmtUidCol, (e.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current])
			select e).Cast<DataRow>().Concat((from s in Engagement.EnumerateEngagementSegments(eds)
			where engagementUids.Contains((Guid)s[segEgmtUidCol, (s.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current])
			select s).Cast<DataRow>()).Concat((from c in Engagement.EnumerateEngagementComments(eds)
			where engagementUids.Contains((Guid)c[cmtEgmtUidCol, (c.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Current])
			select c).Cast<DataRow>())
			.ToArray();
	}

	internal static List<EngagementDataSet> ExpandByEngagement(this EngagementDataSet ds)
	{
		List<EngagementDataSet> list = new List<EngagementDataSet>();
		Dictionary<Guid, List<EngagementDataSet.EngagementSegmentsRow>> dictionary = (from s in ds.EngagementSegments.OfType<EngagementDataSet.EngagementSegmentsRow>()
			group s by s.EGMT_UID).ToDictionary((IGrouping<Guid, EngagementDataSet.EngagementSegmentsRow> grp) => grp.Key, (IGrouping<Guid, EngagementDataSet.EngagementSegmentsRow> grp) => grp.ToList());
		foreach (EngagementDataSet.EngagementsRow engagement in ds.Engagements)
		{
			EngagementDataSet engagementDataSet = new EngagementDataSet();
			engagementDataSet.Engagements.ImportRow(engagement);
			if (!dictionary.TryGetValue(engagement.EGMT_UID, out var value))
			{
				value = new List<EngagementDataSet.EngagementSegmentsRow>();
			}
			foreach (EngagementDataSet.EngagementSegmentsRow item in value)
			{
				engagementDataSet.EngagementSegments.ImportRow(item);
			}
			list.Add(engagementDataSet);
		}
		return list;
	}

	internal static IEnumerable<EngagementDataSet> SplitByEngagement(this EngagementDataSet eds)
	{
		return (from egmtRow in Engagement.EnumerateEngagements(eds)
			where egmtRow.RowState != DataRowState.Deleted
			select egmtRow).Select(delegate(EngagementDataSet.EngagementsRow egmtRow)
		{
			EngagementDataSet engagementDataSet = new EngagementDataSet();
			engagementDataSet.EnforceConstraints = false;
			engagementDataSet.Merge(egmtRow.GetEngagementSegmentsRows().Cast<DataRow>().Concat(egmtRow.GetEngagementCommentsRows().Cast<DataRow>())
				.Concat(new DataRow[1] { egmtRow })
				.ToArray());
			return engagementDataSet;
		}).ToArray();
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal class QLogQueryStatistics
{
	public List<SourceStatsRecord> SourceStatsRecords { get; private set; }

	public List<QueryStatsRecord> QueryStatsRecords { get; private set; }

	public Dictionary<string, List<QueryStatsRecord>> AddedQueryToStatsRecords { get; private set; }

	public List<ClickedPropertyStatsRecord> ClickedPropertyStatsRecords { get; private set; }

	public bool IsUnpromising
	{
		get
		{
			if (QueryStatsRecords.Count < 1)
			{
				return AddedQueryToStatsRecords.Count < 1;
			}
			return false;
		}
	}

	internal QLogQueryStatistics()
	{
		SourceStatsRecords = new List<SourceStatsRecord>();
		QueryStatsRecords = new List<QueryStatsRecord>();
		AddedQueryToStatsRecords = new Dictionary<string, List<QueryStatsRecord>>();
		ClickedPropertyStatsRecords = new List<ClickedPropertyStatsRecord>();
	}

	public static QLogQueryStatistics ReadQueryStatistics(string[] queries, IDataReader reader)
	{
		QLogQueryStatistics qLogQueryStatistics = new QLogQueryStatistics();
		using (reader)
		{
			while (reader.Read())
			{
				int @int = reader.GetInt32(0);
				Guid guid = reader.GetGuid(1);
				qLogQueryStatistics.SourceStatsRecords.Add(new SourceStatsRecord
				{
					QueryVolume = @int,
					SourceId = guid
				});
			}
			reader.NextResult();
			while (reader.Read())
			{
				int int2 = reader.GetInt32(0);
				int int3 = reader.GetInt32(1);
				int int4 = reader.GetInt32(2);
				Guid guid2 = reader.GetGuid(3);
				Guid guid3 = reader.GetGuid(4);
				Guid guid4 = reader.GetGuid(5);
				QueryStatsRecord queryStatsRecord = new QueryStatsRecord();
				queryStatsRecord.ClickCount = int3;
				queryStatsRecord.QueryCount = int4;
				queryStatsRecord.SiteId = guid2;
				queryStatsRecord.WebId = guid3;
				queryStatsRecord.SourceId = guid4;
				QueryStatsRecord item = queryStatsRecord;
				if (int2 == 0)
				{
					qLogQueryStatistics.QueryStatsRecords.Add(item);
					continue;
				}
				List<QueryStatsRecord> value = null;
				if (qLogQueryStatistics.AddedQueryToStatsRecords.TryGetValue(queries[int2], out value))
				{
					value.Add(item);
					continue;
				}
				qLogQueryStatistics.AddedQueryToStatsRecords.Add(queries[int2], new List<QueryStatsRecord> { item });
			}
			reader.NextResult();
			while (reader.Read())
			{
				if (reader.GetInt32(0) == 0)
				{
					float smoothedClickCount = reader.GetFloat(1);
					Guid guid5 = reader.GetGuid(2);
					qLogQueryStatistics.ClickedPropertyStatsRecords.Add(new ClickedPropertyStatsRecord
					{
						SmoothedClickCount = smoothedClickCount,
						ResultItemTypeId = guid5
					});
				}
			}
			return qLogQueryStatistics;
		}
	}

	public int GetQueryVolumeBySource(Guid sourceId)
	{
		if (SourceStatsRecords.Count < 1)
		{
			return 0;
		}
		return SourceStatsRecords.FirstOrDefault((SourceStatsRecord r) => r.SourceId == sourceId)?.QueryVolume ?? 0;
	}

	private static int GetQueryCountBySourceAtLevel(List<QueryStatsRecord> queryStatsRecords, Guid sourceId, Guid siteId, Guid webId, SearchObjectLevel level)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		if (queryStatsRecords == null || queryStatsRecords.Count < 1)
		{
			return 0;
		}
		int num = 0;
		return (int)level switch
		{
			0 => (from r in queryStatsRecords
				where r.SourceId == sourceId && r.SiteId == siteId && r.WebId == webId
				select r.QueryCount).Sum(), 
			1 => (from r in queryStatsRecords
				where r.SourceId == sourceId && r.SiteId == siteId
				select r.QueryCount).Sum(), 
			_ => (from r in queryStatsRecords
				where r.SourceId == sourceId
				select r.QueryCount).Sum(), 
		};
	}

	public int GetTotalClickCount(Guid sourceId, Guid siteId, Guid webId)
	{
		if (QueryStatsRecords.Count < 1)
		{
			return 0;
		}
		return (from r in QueryStatsRecords
			where r.SourceId == sourceId && r.SiteId == siteId && r.WebId == webId
			select r.ClickCount).Sum();
	}

	public float GetSmoothedClickCount(ISet<Guid> resultItemTypeIds)
	{
		if (ClickedPropertyStatsRecords.Count < 1)
		{
			return 0f;
		}
		return (from r in ClickedPropertyStatsRecords
			where resultItemTypeIds.Contains(r.ResultItemTypeId)
			select r.SmoothedClickCount).Sum();
	}

	public int GetQueryCountBySourceAtLevel(Guid sourceId, Guid siteId, Guid webId, SearchObjectLevel level)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return GetQueryCountBySourceAtLevel(QueryStatsRecords, sourceId, siteId, webId, level);
	}

	public int GetQueryCountBySourceAtLevel(string query, Guid sourceId, Guid siteId, Guid webId, SearchObjectLevel level, string addition, ref string bestAddition, ref string bestFullQuery, ref int bestQueryCount)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (AddedQueryToStatsRecords.TryGetValue(query, out var value))
		{
			num = GetQueryCountBySourceAtLevel(value, sourceId, siteId, webId, level);
			if (num > bestQueryCount)
			{
				bestQueryCount = num;
				bestFullQuery = query;
				bestAddition = addition;
			}
		}
		return num;
	}
}

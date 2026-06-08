using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Portability;

[DataContract]
public sealed class SearchQueryConfigurationSettings : ISearchConfiguration
{
	private sealed class QueryRuleComparer : IEqualityComparer<QueryRule>
	{
		public bool Equals(QueryRule x, QueryRule y)
		{
			if (x.Id == y.Id && x.DisplayName == y.DisplayName && x.LastModified == y.LastModified)
			{
				return x.CreationDate == y.CreationDate;
			}
			return false;
		}

		public int GetHashCode(QueryRule obj)
		{
			return obj.Id.GetHashCode();
		}
	}

	private sealed class QueryRuleGroupComparer : IEqualityComparer<QueryRuleGroup>
	{
		public bool Equals(QueryRuleGroup x, QueryRuleGroup y)
		{
			if (x.Id == y.Id && x.Name == y.Name && x.LastModified == y.LastModified)
			{
				return x.CreationDate == y.CreationDate;
			}
			return false;
		}

		public int GetHashCode(QueryRuleGroup obj)
		{
			return obj.Id.GetHashCode();
		}
	}

	private sealed class SourceRecordComparer : IEqualityComparer<SourceRecord>
	{
		public bool Equals(SourceRecord x, SourceRecord y)
		{
			if (x.Id == y.Id && x.Name == y.Name && x.LastModifiedDate == y.LastModifiedDate)
			{
				return x.CreatedDate == y.CreatedDate;
			}
			return false;
		}

		public int GetHashCode(SourceRecord obj)
		{
			return obj.Id.GetHashCode();
		}
	}

	private sealed class ResultItemTypeComparer : IEqualityComparer<ResultItemType>
	{
		public bool Equals(ResultItemType x, ResultItemType y)
		{
			if (x.ID == y.ID && x.Name == y.Name)
			{
				return x.LastModifiedDate == y.LastModifiedDate;
			}
			return false;
		}

		public int GetHashCode(ResultItemType obj)
		{
			return obj.ID.GetHashCode();
		}
	}

	private sealed class BestBetComparer : IEqualityComparer<Microsoft.Office.Server.Search.Query.Rules.BestBet>
	{
		public bool Equals(Microsoft.Office.Server.Search.Query.Rules.BestBet x, Microsoft.Office.Server.Search.Query.Rules.BestBet y)
		{
			if (x.Id == y.Id && x.Title == y.Title && x.Url == y.Url)
			{
				return x.LastModified == y.LastModified;
			}
			return false;
		}

		public int GetHashCode(Microsoft.Office.Server.Search.Query.Rules.BestBet obj)
		{
			return obj.Id.GetHashCode();
		}
	}

	private sealed class UserSegmentComparer : IEqualityComparer<UserSegment>
	{
		public bool Equals(UserSegment x, UserSegment y)
		{
			if (x.Id == y.Id && x.DisplayName == y.DisplayName)
			{
				return x.LastModified == y.LastModified;
			}
			return false;
		}

		public int GetHashCode(UserSegment obj)
		{
			return obj.Id.GetHashCode();
		}
	}

	[DataMember]
	internal bool DeployToParent { get; set; }

	[DataMember]
	internal List<QueryRule> QueryRules { get; set; }

	[DataMember]
	internal List<QueryRuleGroup> QueryRuleGroups { get; set; }

	[DataMember]
	internal List<SourceRecord> Sources { get; set; }

	[DataMember]
	internal List<ResultItemType> ResultTypes { get; set; }

	[DataMember]
	internal List<Microsoft.Office.Server.Search.Query.Rules.BestBet> BestBets { get; set; }

	[DataMember]
	internal List<UserSegment> UserSegments { get; set; }

	[DataMember]
	internal Guid DefaultSourceId { get; set; }

	[DataMember]
	internal bool DefaultSourceIdSet { get; set; }

	[DataMember]
	internal bool DisableInheritanceOnImport { get; set; }

	public SearchQueryConfigurationSettings()
	{
		Clear();
	}

	internal void Clear()
	{
		DeployToParent = false;
		QueryRules = new List<QueryRule>();
		Sources = new List<SourceRecord>();
		ResultTypes = new List<ResultItemType>();
		QueryRuleGroups = new List<QueryRuleGroup>();
		BestBets = new List<Microsoft.Office.Server.Search.Query.Rules.BestBet>();
		UserSegments = new List<UserSegment>();
		DefaultSourceId = Guid.Empty;
		DefaultSourceIdSet = false;
		DisableInheritanceOnImport = false;
	}

	internal List<SearchQueryConfigurationSettings> Split(int chunkSize)
	{
		List<SearchQueryConfigurationSettings> list = new List<SearchQueryConfigurationSettings>();
		SearchQueryConfigurationSettings chunk = new SearchQueryConfigurationSettings();
		int count = 0;
		list.Add(chunk);
		BestBets.Sort((Microsoft.Office.Server.Search.Query.Rules.BestBet x1, Microsoft.Office.Server.Search.Query.Rules.BestBet x2) => x1.Id.CompareTo(x2.Id));
		foreach (Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet in BestBets)
		{
			CheckChunkSize(chunkSize, list, ref chunk, ref count);
			chunk.BestBets.Add(bestBet);
			count++;
		}
		UserSegments.Sort((UserSegment x1, UserSegment x2) => x1.Id.CompareTo(x2.Id));
		foreach (UserSegment userSegment in UserSegments)
		{
			CheckChunkSize(chunkSize, list, ref chunk, ref count);
			chunk.UserSegments.Add(userSegment);
			count++;
		}
		Sources.Sort((SourceRecord x1, SourceRecord x2) => x1.Id.CompareTo(x2.Id));
		foreach (SourceRecord source in Sources)
		{
			CheckChunkSize(chunkSize, list, ref chunk, ref count);
			chunk.Sources.Add(source);
			count++;
		}
		ResultTypes.Sort((ResultItemType x1, ResultItemType x2) => x1.InternalID.CompareTo(x2.InternalID));
		foreach (ResultItemType resultType in ResultTypes)
		{
			CheckChunkSize(chunkSize, list, ref chunk, ref count);
			chunk.ResultTypes.Add(resultType);
			count++;
		}
		QueryRules.Sort((QueryRule x1, QueryRule x2) => x1.Id.CompareTo(x2.Id));
		foreach (QueryRule queryRule in QueryRules)
		{
			CheckChunkSize(chunkSize, list, ref chunk, ref count);
			chunk.QueryRules.Add(queryRule);
			count++;
		}
		QueryRuleGroups.Sort((QueryRuleGroup x1, QueryRuleGroup x2) => x1.Id.CompareTo(x2.Id));
		foreach (QueryRuleGroup queryRuleGroup2 in QueryRuleGroups)
		{
			CheckChunkSize(chunkSize, list, ref chunk, ref count);
			QueryRuleGroup queryRuleGroup = MakeEmptyGroup(queryRuleGroup2);
			chunk.QueryRuleGroups.Add(queryRuleGroup);
			count++;
			List<QueryRule> list2 = new List<QueryRule>(queryRuleGroup2.QueryRules);
			list2.Sort((QueryRule x1, QueryRule x2) => x1.Id.CompareTo(x2.Id));
			foreach (QueryRule item in list2)
			{
				if (CheckChunkSize(chunkSize, list, ref chunk, ref count))
				{
					queryRuleGroup = MakeEmptyGroup(queryRuleGroup2);
					chunk.QueryRuleGroups.Add(queryRuleGroup);
					count++;
				}
				queryRuleGroup.QueryRules.AddInternal(item);
				count++;
			}
		}
		chunk.DefaultSourceId = DefaultSourceId;
		chunk.DefaultSourceIdSet = DefaultSourceIdSet;
		chunk.DisableInheritanceOnImport = DisableInheritanceOnImport;
		return list;
	}

	internal void AssembleFrom(List<SearchQueryConfigurationSettings> chunks)
	{
		Clear();
		foreach (SearchQueryConfigurationSettings chunk in chunks)
		{
			foreach (QueryRule queryRule in chunk.QueryRules)
			{
				QueryRules.Add(queryRule);
			}
			foreach (QueryRuleGroup group in chunk.QueryRuleGroups)
			{
				List<QueryRuleGroup> queryRuleGroups = QueryRuleGroups;
				Func<QueryRuleGroup, bool> predicate = (QueryRuleGroup g) => g.Id == group.Id;
				QueryRuleGroup queryRuleGroup = queryRuleGroups.Where(predicate).FirstOrDefault();
				if (queryRuleGroup != null)
				{
					foreach (QueryRule queryRule2 in group.QueryRules)
					{
						queryRuleGroup.QueryRules.Add(queryRule2);
					}
				}
				else
				{
					QueryRuleGroups.Add(group);
				}
			}
			foreach (SourceRecord source in chunk.Sources)
			{
				Sources.Add(source);
			}
			foreach (ResultItemType resultType in chunk.ResultTypes)
			{
				ResultTypes.Add(resultType);
			}
			foreach (Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet in chunk.BestBets)
			{
				BestBets.Add(bestBet);
			}
			foreach (UserSegment userSegment in chunk.UserSegments)
			{
				UserSegments.Add(userSegment);
			}
			if (chunk.DefaultSourceIdSet)
			{
				DefaultSourceIdSet = true;
				DefaultSourceId = chunk.DefaultSourceId;
			}
			DisableInheritanceOnImport = chunk.DisableInheritanceOnImport;
		}
	}

	private static QueryRuleGroup MakeEmptyGroup(QueryRuleGroup group)
	{
		QueryRuleGroupRecord queryRuleGroupRecord = new QueryRuleGroupRecord();
		queryRuleGroupRecord.Id = group.Id;
		queryRuleGroupRecord.Name = group.Name;
		queryRuleGroupRecord.Owner = group.Owner;
		queryRuleGroupRecord.QueryRules = null;
		queryRuleGroupRecord.LastModified = group.LastModified;
		queryRuleGroupRecord.IsStoredInSql = group.IsStoredInSql;
		QueryRuleGroupRecord record = queryRuleGroupRecord;
		return new QueryRuleGroup(group.Manager, group.Consumer, record, isReadOnly: false);
	}

	private static bool CheckChunkSize(int chunkSize, List<SearchQueryConfigurationSettings> chunks, ref SearchQueryConfigurationSettings chunk, ref int count)
	{
		if (count >= chunkSize)
		{
			chunk = new SearchQueryConfigurationSettings();
			chunks.Add(chunk);
			count = 0;
			return true;
		}
		return false;
	}

	void ISearchConfiguration.Import(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext, SearchObjectOwner configurationOwner)
	{
		Import(searchConfigurationPortabilityContext.ExportImportManager, configurationOwner, searchConfigurationPortabilityContext.IsFullTenantImport);
	}

	internal void Import(ISearchQueryConfigurationPortabilityHandler exportImportManager, SearchObjectOwner configurationOwner, bool isFullTenantImport)
	{
		exportImportManager.ImportQueryConfigurationFull(DeployToParent ? configurationOwner.GetParentScope() : configurationOwner, this, null, isFullTenantImport);
	}

	bool ISearchConfiguration.IsEquivalentConfiguration(ISearchConfiguration other)
	{
		if (other is SearchQueryConfigurationSettings searchQueryConfigurationSettings && DeployToParent == searchQueryConfigurationSettings.DeployToParent && !QueryRules.Except(searchQueryConfigurationSettings.QueryRules, new QueryRuleComparer()).Any() && !QueryRuleGroups.Except(searchQueryConfigurationSettings.QueryRuleGroups, new QueryRuleGroupComparer()).Any() && !Sources.Except(searchQueryConfigurationSettings.Sources, new SourceRecordComparer()).Any() && !ResultTypes.Except(searchQueryConfigurationSettings.ResultTypes, new ResultItemTypeComparer()).Any() && !BestBets.Except(searchQueryConfigurationSettings.BestBets, new BestBetComparer()).Any() && !UserSegments.Except(searchQueryConfigurationSettings.UserSegments, new UserSegmentComparer()).Any() && DefaultSourceId == searchQueryConfigurationSettings.DefaultSourceId && DefaultSourceIdSet == searchQueryConfigurationSettings.DefaultSourceIdSet)
		{
			return DisableInheritanceOnImport == searchQueryConfigurationSettings.DisableInheritanceOnImport;
		}
		return false;
	}

	public int GetConfigurationEqivalenceConsistentHash()
	{
		return QueryRules.Aggregate(0, (int current, QueryRule queryRule) => current ^ queryRule.Id.GetHashCode());
	}
}

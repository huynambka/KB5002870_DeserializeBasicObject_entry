using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public sealed class SearchTaxonomySets
{
	[DataMember]
	private HashSet<Guid> sharedTermSets = new HashSet<Guid>();

	[DataMember]
	private HashSet<Tuple<Guid, Guid>> termSets = new HashSet<Tuple<Guid, Guid>>();

	public static TimeSpan TermRefreshTime = TimeSpan.FromDays(2.0);

	[DataMember]
	public DateTime LastUseTime { get; set; }

	public int TotalCount => sharedTermSets.Count + termSets.Count;

	public void AddSharedTermSet(Guid termSetId)
	{
		sharedTermSets.Add(termSetId);
	}

	public void AddTermSet(Guid siteSubscriptionId, Guid termSetId)
	{
		Guid guid = new Guid("0C37852B-34D0-418E-91C6-2AC25AF4BE5B");
		termSets.Add(new Tuple<Guid, Guid>((siteSubscriptionId == Guid.Empty) ? guid : siteSubscriptionId, termSetId));
	}

	private bool Contains(Guid partitionId, Guid termSetId)
	{
		if (!sharedTermSets.Contains(termSetId))
		{
			return termSets.Contains(new Tuple<Guid, Guid>(partitionId, termSetId));
		}
		return true;
	}

	internal bool ContainsAnyTermSetChange(IEnumerable<DataAccessManager.TermSetChange> termSetChanges)
	{
		foreach (DataAccessManager.TermSetChange termSetChange in termSetChanges)
		{
			if (Contains(termSetChange.PartitionId, termSetChange.TermSetId))
			{
				ULS.SendTraceTag(23377346u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Detected changes in TermSet ({0},{1}) at {2}.", termSetChange.PartitionId, termSetChange.TermSetId, termSetChange.ChangedTime);
				return true;
			}
			ULS.SendTraceTag(23377347u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "TermSet ({0},{1}) changed at {2} is not used for query classification.", termSetChange.PartitionId, termSetChange.TermSetId, termSetChange.ChangedTime);
		}
		return false;
	}

	public IEnumerable<Guid> GetTermsSetIds(Guid partitionId)
	{
		List<Guid> list = new List<Guid>(sharedTermSets);
		list.AddRange(from tuple in termSets
			where tuple.Item1 == partitionId
			select tuple.Item2);
		return list;
	}

	public IEnumerable<Guid> GetTerms()
	{
		List<Guid> list = new List<Guid>(sharedTermSets);
		list.AddRange(termSets.Select((Tuple<Guid, Guid> tuple) => tuple.Item2));
		return list;
	}

	public static SearchTaxonomySets GetTaxonomyDictionariesForUpdate(SearchServiceApplication application)
	{
		SearchTaxonomySets searchTaxonomySets = new SearchTaxonomySets();
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetTaxonomyDictionariesForUpdateCheck");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@LastUseTime", SqlDbType.DateTime).Direction = ParameterDirection.Output;
		using (SqlDataReader sqlDataReader = application.SearchSettingsStoreSqlSession.ExecuteReader(sqlCommand))
		{
			while (sqlDataReader.Read())
			{
				if (sqlDataReader.IsDBNull(0))
				{
					searchTaxonomySets.AddSharedTermSet(sqlDataReader.GetGuid(1));
				}
				else
				{
					searchTaxonomySets.AddTermSet(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1));
				}
			}
		}
		searchTaxonomySets.LastUseTime = Convert.ToDateTime(sqlCommand.Parameters["@LastUseTime"].Value);
		return searchTaxonomySets;
	}
}

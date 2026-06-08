using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal abstract class SqlDataAccessReadOnly : TaxonomyDatabaseAdapterBase
{
	internal const string ResultSetSeparatorName = "NextResult";

	private static readonly Regex SQLSpecialChars = new Regex("[%_[]", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal int CommandTimeOut => 600;

	internal SqlDataAccessReadOnly(ITaxonomyDatabaseConnectionInfo connectionInfo)
		: base(connectionInfo)
	{
	}

	internal bool ContainsValidSchema()
	{
		TaxonomySqlSession taxonomySqlSession = CreateSqlSession(TaxonomyDatabaseConnectionType.SnapshotIsolation);
		Collection<string> collection = new Collection<string>();
		string[] tables = SqlDefinition.Tables;
		foreach (string item in tables)
		{
			collection.Add(item);
		}
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_RetrieveTableNames");
			using SqlDataReader sqlDataReader = taxonomySqlSession.ExecuteReader(sqlCommand);
			string text = null;
			while (sqlDataReader.Read())
			{
				text = sqlDataReader.GetString(0);
				if (collection.Contains(text))
				{
					collection.Remove(text);
				}
			}
		}
		return collection.Count == 0;
	}

	public string GetServiceSettings(Guid partitionId)
	{
		ULS.SendTraceTag(963864939u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting service settings data");
		string result = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetServiceSettings");
			sqlCommand.CommandTimeout = CommandTimeOut;
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = partitionId;
			result = GetResultXML(sqlCommand, SqlDefinition.GetServiceSettings.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		}
		ULS.SendTraceTag(963864940u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got service settings data");
		return result;
	}

	public string GetServiceApplicationSettings()
	{
		ULS.SendTraceTag(1668112696u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting service settings data");
		string result = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetServiceSettings");
			sqlCommand.CommandTimeout = CommandTimeOut;
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = Guid.Empty;
			result = GetResultXML(sqlCommand, SqlDefinition.GetServiceSettings.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		}
		ULS.SendTraceTag(1668112697u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got service settings data");
		return result;
	}

	public string GetReadOnlyMode(Guid partitionId)
	{
		ULS.SendTraceTag(7909853u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting service read only flag");
		string result = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetPartitionReadOnly");
			sqlCommand.CommandTimeout = CommandTimeOut;
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = partitionId;
			result = GetResultXML(sqlCommand, SqlDefinition.GetServiceSettings.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		}
		ULS.SendTraceTag(7909854u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got service read only flag");
		return result;
	}

	public string GetSessionData(Guid partitionId)
	{
		ULS.SendTraceTag(825505903u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting session data");
		string result = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetSessionData");
			sqlCommand.CommandTimeout = CommandTimeOut;
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = partitionId;
			result = GetResultXML(sqlCommand, SqlDefinition.GetSessionData.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		}
		ULS.SendTraceTag(825505904u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got session data");
		return result;
	}

	public string GetGroupByGuid(Guid partitionId, Guid groupGuid)
	{
		ULS.SendTraceTag(825505905u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting Group by guid");
		string result = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetGroupByGuid");
			sqlCommand.CommandTimeout = CommandTimeOut;
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = partitionId;
			sqlCommand.Parameters.Add(new SqlParameter("@GroupGuid", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@GroupGuid"].Value = groupGuid;
			result = GetResultXML(sqlCommand, SqlDefinition.GetGroupByGuid.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		}
		ULS.SendTraceTag(825505906u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got Group by guid");
		return result;
	}

	public string GetGroups(Guid partitionId, List<int> groupIds)
	{
		ULS.SendTraceTag(825505907u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting Groups by a list of Ids");
		string result = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetGroups");
			sqlCommand.CommandTimeout = CommandTimeOut;
			sqlCommand.Parameters.Add(new SqlParameter("@GroupIdList", SqlDbType.VarChar, int.MaxValue));
			sqlCommand.Parameters["@GroupIdList"].Value = CommonUtilities.GetListString(groupIds);
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = partitionId;
			result = GetResultXML(sqlCommand, SqlDefinition.GetGroups.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		}
		ULS.SendTraceTag(825505908u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got Groups by a list of Ids");
		return result;
	}

	public string GetSitesContainingTerms(Guid partitionId, Dictionary<Guid, List<Guid>> termSetIdMappings)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetSitesContainingTerms");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermSetTermIdList", SqlDbType.VarChar, int.MaxValue));
		sqlCommand.Parameters["@TermSetTermIdList"].Value = CommonUtilities.GetDualTokenGuidString(termSetIdMappings);
		return GetResultXML(sqlCommand, SqlDefinition.GetSitesContainingTerms.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
	}

	public string GetTerm(Guid partitionId, Guid termGuid, int termSetId)
	{
		ULS.SendTraceTag(825505909u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting Term by guid");
		string result = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetTermInTermSetByGuid");
			sqlCommand.CommandTimeout = CommandTimeOut;
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = partitionId;
			sqlCommand.Parameters.Add(new SqlParameter("@TermGUID", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@TermGUID"].Value = termGuid;
			sqlCommand.Parameters.Add(new SqlParameter("@TermSetId", SqlDbType.Int));
			sqlCommand.Parameters["@TermSetId"].Value = termSetId;
			result = GetResultXML(sqlCommand, SqlDefinition.GetTermInTermSetByGuid.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		}
		ULS.SendTraceTag(825505910u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got Term by guid");
		return result;
	}

	public string GetTerms(Guid partitionId, ICollection<int> termIds)
	{
		ULS.SendTraceTag(825505911u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting Terms by a list of Ids");
		CommonUtilities.ConfirmNotNull(termIds, "termIds");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetTerms");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermIdList", SqlDbType.VarChar, int.MaxValue));
		sqlCommand.Parameters["@TermIdList"].Value = CommonUtilities.GetListString(termIds);
		text = GetResultXML(sqlCommand, SqlDefinition.GetTerms.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(825505912u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got Terms by a list of Ids");
		return text;
	}

	public string GetTerms(Guid partitionId, ICollection<Guid> termGuids)
	{
		ULS.SendTraceTag(825505913u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting Terms by a list of Ids");
		CommonUtilities.ConfirmNotNull(termGuids, "termGuids");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetTerms");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermIdList", SqlDbType.VarChar, int.MaxValue));
		sqlCommand.Parameters["@TermIdList"].Value = CommonUtilities.GetListString(termGuids);
		sqlCommand.Parameters.Add(new SqlParameter("@IsGuidList", SqlDbType.Bit));
		sqlCommand.Parameters["@IsGuidList"].Value = 1;
		sqlCommand.Parameters.Add(new SqlParameter("@GetTermSet", SqlDbType.Bit));
		sqlCommand.Parameters["@GetTermSet"].Value = 1;
		sqlCommand.Parameters.Add(new SqlParameter("@TermCount", SqlDbType.Int));
		sqlCommand.Parameters["@TermCount"].Value = termGuids.Count;
		string[] tableNameList = MergeTableNames(SqlDefinition.GetGroups.Tables, MergeTableNames(SqlDefinition.GetTermSets.Tables, SqlDefinition.GetTerms.Tables));
		text = GetResultXML(sqlCommand, tableNameList, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(825505914u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got Terms by a list of Ids");
		return text;
	}

	public string GetTermSets(Guid partitionId, ICollection<Guid> termSetGuids)
	{
		ULS.SendTraceTag(825506145u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting TermSet by Id");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetTermSets");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermSetIdList", SqlDbType.VarChar, int.MaxValue));
		sqlCommand.Parameters["@TermSetIdList"].Value = CommonUtilities.GetListString(termSetGuids);
		sqlCommand.Parameters.Add(new SqlParameter("@IsGuidList", SqlDbType.Bit));
		sqlCommand.Parameters["@IsGuidList"].Value = true;
		sqlCommand.Parameters.Add(new SqlParameter("@GetGroup", SqlDbType.Bit));
		sqlCommand.Parameters["@GetGroup"].Value = true;
		string[] tableNameList = MergeTableNames(SqlDefinition.GetGroups.Tables, SqlDefinition.GetTermSets.Tables);
		text = GetResultXML(sqlCommand, tableNameList, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(825506146u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got TermSets by a list of Ids");
		return text;
	}

	public string GetTermSets(Guid partitionId, ICollection<int> termSetIds)
	{
		ULS.SendTraceTag(825506147u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting TermSets by a list of Ids");
		CommonUtilities.ConfirmNotNull(termSetIds, "termSetIds");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetTermSets");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermSetIdList", SqlDbType.VarChar, int.MaxValue));
		sqlCommand.Parameters["@TermSetIdList"].Value = CommonUtilities.GetListString(termSetIds);
		text = GetResultXML(sqlCommand, SqlDefinition.GetTermSets.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(825506148u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got TermSets by a list of Ids");
		return text;
	}

	public string GetSortedChildTermIds(Guid partitionId, int termSetId, int parentTermId, int locale)
	{
		ULS.SendTraceTag(862155642u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting sorted child Term Ids");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetSortedChildTermIds");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermSetId", SqlDbType.Int));
		sqlCommand.Parameters["@TermSetId"].Value = termSetId;
		sqlCommand.Parameters.Add(new SqlParameter("@ParentTermId", SqlDbType.Int));
		sqlCommand.Parameters["@ParentTermId"].Value = parentTermId;
		sqlCommand.Parameters.Add(new SqlParameter("@Locale", SqlDbType.Int));
		sqlCommand.Parameters["@Locale"].Value = locale;
		text = GetResultXML(sqlCommand, SqlDefinition.GetSortedChildTermIds.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(862155824u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got sorted child Term Ids");
		return text;
	}

	public string GetTermSetWithAllTerms(Guid partitionId, Guid termSetGuid, bool limitMembershipInfo)
	{
		ULS.SendTraceTag(825506151u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting a TermSet and all Terms");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetAllTerms");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermSetId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@TermSetId"].Value = termSetGuid;
		sqlCommand.Parameters.Add(new SqlParameter("@LimitMembership", SqlDbType.Bit));
		sqlCommand.Parameters["@LimitMembership"].Value = limitMembershipInfo;
		text = GetResultXML(sqlCommand, SqlDefinition.GetTermSetAndAllTerms.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(830040369u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got a TermSet and all Terms");
		return text;
	}

	public string GetChangesForListSync(DateTime sinceTime, Guid webAppId)
	{
		ULS.SendTraceTag(1668112944u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting changes for List Sync");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetChangesForListSync");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@SinceTime", SqlDbType.DateTime));
		sqlCommand.Parameters["@SinceTime"].Value = sinceTime;
		sqlCommand.Parameters.Add(new SqlParameter("@WebAppId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@WebAppId"].Value = webAppId;
		text = GetResultXML(sqlCommand, SqlDefinition.GetChangesForListSync.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(1668112945u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got changes for list sync");
		return text;
	}

	public string GetChangesForFullListSync(DateTime sinceTime)
	{
		ULS.SendTraceTag(1714845543u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting changes for Full List Sync");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetChangesForFullListSync");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@SinceTime", SqlDbType.DateTime));
		sqlCommand.Parameters["@SinceTime"].Value = sinceTime;
		text = GetResultXML(sqlCommand, SqlDefinition.GetChangesForFullListSync.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(1714845544u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got changes for Full list sync");
		return text;
	}

	public string GetDescendentTerms(Guid partitionId, int termSetId, int termId)
	{
		ULS.SendTraceTag(830040370u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting descendent Terms.");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetDescendentTerms");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermSetId", SqlDbType.Int));
		sqlCommand.Parameters["@TermSetId"].Value = termSetId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermId", SqlDbType.Int));
		sqlCommand.Parameters["@TermId"].Value = termId;
		text = GetResultXML(sqlCommand, SqlDefinition.GetDescendentTerms.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(830040371u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got descendent Terms.");
		return text;
	}

	public string GetChangesOverInterval(Guid partitionId, TimeSpan sinceTimeAgo)
	{
		DateTime time = DateTime.Now.Subtract(sinceTimeAgo);
		return GetChanges(partitionId, CommonValidator.GetValidDBTime(time), null, null, null, null);
	}

	public string GetChanges(Guid? partitionId, DateTime sinceTime, int? groupId, int? termSetId, ChangedItemType? changedItemType, ChangedOperationType? changedOperationType)
	{
		ULS.SendTraceTag(825506153u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting changes");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetChanges");
		sqlCommand.CommandTimeout = CommandTimeOut;
		if (partitionId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = partitionId.Value;
		}
		sqlCommand.Parameters.Add(new SqlParameter("@SinceTime", SqlDbType.DateTime));
		sqlCommand.Parameters["@SinceTime"].Value = sinceTime;
		if (groupId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@GroupId", SqlDbType.Int));
			sqlCommand.Parameters["@GroupId"].Value = groupId.Value;
		}
		if (termSetId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@TermSetId", SqlDbType.Int));
			sqlCommand.Parameters["@TermSetId"].Value = termSetId.Value;
		}
		if (changedItemType.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@ChangedItemType", SqlDbType.Int));
			sqlCommand.Parameters["@ChangedItemType"].Value = (int)changedItemType.Value;
		}
		if (changedOperationType.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@ChangedOperationType", SqlDbType.Int));
			sqlCommand.Parameters["@ChangedOperationType"].Value = (int)changedOperationType.Value;
		}
		text = GetResultXML(sqlCommand, SqlDefinition.GetChanges.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(825506154u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got changes");
		return text;
	}

	public string GetChangeTime(Guid partitionId, Guid? groupGuid, Guid? termSetGuid)
	{
		ULS.SendTraceTag(825506155u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Getting change time");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetChangeTime");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		if (groupGuid.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@GroupId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@GroupId"].Value = groupGuid.Value;
		}
		if (termSetGuid.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@TermSetId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@TermSetId"].Value = termSetGuid.Value;
		}
		text = GetResultXML(sqlCommand, SqlDefinition.GetChangeTime.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(825506156u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Got change time");
		return text;
	}

	public string SearchTermByLabel(Guid partitionId, int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, bool getFullPath, int? defaultLcid, bool isOptimized, bool getAllLocalTermSets, int? siteGroupId)
	{
		string collationForLcid = string.Empty;
		return SearchTermByLabel(partitionId, termSetId, anchorId, label, lcid, defaultLabelOnly, includeIdPath, stringMatchOption, resultCollectionSize, getFullPath, defaultLcid, isOptimized, getAllLocalTermSets, siteGroupId, ref collationForLcid, ref collationForLcid);
	}

	internal string SearchTermByLabel(Guid partitionId, int? termSetId, int? anchorId, string label, int? lcid, bool defaultLabelOnly, bool includeIdPath, StringMatchOption stringMatchOption, int resultCollectionSize, bool getFullPath, int? defaultLcid, bool isOptimized, bool getAllLocalTermSets, int? siteGroupId, ref string collationForLcid, ref string collationForDefaultLcid)
	{
		ULS.SendTraceTag(825506157u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finding Terms by label");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_SearchByLabel");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		if (termSetId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@TermSetId", SqlDbType.Int));
			sqlCommand.Parameters["@TermSetId"].Value = termSetId.Value;
		}
		if (anchorId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@AnchorId", SqlDbType.Int));
			sqlCommand.Parameters["@AnchorId"].Value = anchorId.Value;
		}
		sqlCommand.Parameters.Add(new SqlParameter("@Label", SqlDbType.NVarChar, 255));
		sqlCommand.Parameters["@Label"].Value = GetSQLEscapedString(label, stringMatchOption);
		if (lcid.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@Lcid", SqlDbType.Int));
			sqlCommand.Parameters["@Lcid"].Value = lcid.Value;
		}
		sqlCommand.Parameters.Add(new SqlParameter("@DefaultLabelOnly", SqlDbType.Bit));
		sqlCommand.Parameters["@DefaultLabelOnly"].Value = defaultLabelOnly;
		sqlCommand.Parameters.Add(new SqlParameter("@IncludeIdPath", SqlDbType.Bit));
		sqlCommand.Parameters["@IncludeIdPath"].Value = includeIdPath;
		sqlCommand.Parameters.Add(new SqlParameter("@MatchOption", SqlDbType.SmallInt));
		sqlCommand.Parameters["@MatchOption"].Value = checked((short)stringMatchOption);
		sqlCommand.Parameters.Add(new SqlParameter("@ResultSize", SqlDbType.Int));
		sqlCommand.Parameters["@ResultSize"].Value = resultCollectionSize;
		if (getFullPath)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@GetFullPath", SqlDbType.Bit));
			sqlCommand.Parameters["@GetFullPath"].Value = getFullPath;
		}
		if (defaultLcid.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@DefaultLcid", SqlDbType.Int));
			sqlCommand.Parameters["@DefaultLcid"].Value = defaultLcid.Value;
		}
		if (isOptimized)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@IsOptimized", SqlDbType.Bit));
			sqlCommand.Parameters["@IsOptimized"].Value = isOptimized;
		}
		if (getAllLocalTermSets)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@GetAllLocalTermSets", SqlDbType.Bit));
			sqlCommand.Parameters["@GetAllLocalTermSets"].Value = getAllLocalTermSets;
		}
		if (siteGroupId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("SiteGroupId", SqlDbType.Int));
			sqlCommand.Parameters["SiteGroupId"].Value = siteGroupId.Value;
		}
		SqlParameter sqlParameter = null;
		sqlParameter = new SqlParameter("@CollationForLcid", SqlDbType.NVarChar, 128);
		sqlParameter.Direction = ParameterDirection.InputOutput;
		sqlParameter.Value = collationForLcid;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = null;
		sqlParameter2 = new SqlParameter("@CollationForDefaultLcid", SqlDbType.NVarChar, 128);
		sqlParameter2.Direction = ParameterDirection.InputOutput;
		sqlParameter2.Value = collationForLcid;
		sqlCommand.Parameters.Add(sqlParameter2);
		string[] searchedTermsTableNames = GetSearchedTermsTableNames(termSetId.HasValue, isOptimized);
		text = GetResultXML(sqlCommand, searchedTermsTableNames, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		if (!Convert.IsDBNull(sqlParameter.Value))
		{
			collationForLcid = (string)sqlParameter.Value;
		}
		else
		{
			collationForLcid = null;
		}
		if (!Convert.IsDBNull(sqlParameter2.Value))
		{
			collationForDefaultLcid = (string)sqlParameter2.Value;
		}
		else
		{
			collationForDefaultLcid = null;
		}
		ULS.SendTraceTag(825506158u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found Terms by label");
		return text;
	}

	public string SearchTermSetByName(Guid partitionId, string termSetName, int lcid)
	{
		ULS.SendTraceTag(879714938u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Searching TermSet by name");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_SearchTermSetByName");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@TermSetName", SqlDbType.NVarChar, 255));
		sqlCommand.Parameters["@TermSetName"].Value = termSetName;
		sqlCommand.Parameters.Add(new SqlParameter("@Lcid", SqlDbType.Int));
		sqlCommand.Parameters["@Lcid"].Value = lcid;
		string[] tableNameList = MergeTableNames(SqlDefinition.GetGroups.Tables, SqlDefinition.GetTermSets.Tables);
		text = GetResultXML(sqlCommand, tableNameList, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(879715120u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found TermSet by name");
		return text;
	}

	public string SearchTermSetsByProperty(Guid partitionId, int? groupId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		ULS.SendTraceTag(284105u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finding TermSets by property");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_SearchTermSetsByProperty");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@ResultSize", SqlDbType.Int));
		sqlCommand.Parameters["@ResultSize"].Value = resultCollectionSize;
		sqlCommand.Parameters.Add(new SqlParameter("@PropertyName", SqlDbType.NVarChar, 255));
		sqlCommand.Parameters["@PropertyName"].Value = propertyName;
		if (!string.IsNullOrEmpty(propertyValue))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@PropertyValue", SqlDbType.NVarChar, 10240));
			sqlCommand.Parameters["@PropertyValue"].Value = GetSQLEscapedString(propertyValue, stringMatchOption);
		}
		if (groupId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@GroupId", SqlDbType.Int));
			sqlCommand.Parameters["@GroupId"].Value = groupId.Value;
		}
		sqlCommand.Parameters.Add(new SqlParameter("@MatchOption", SqlDbType.SmallInt));
		sqlCommand.Parameters["@MatchOption"].Value = checked((short)stringMatchOption);
		string[] array = null;
		array = ((!groupId.HasValue) ? MergeTableNames(SqlDefinition.GetGroups.Tables, SqlDefinition.GetTermSets.Tables) : SqlDefinition.GetTermSets.Tables);
		text = GetResultXML(sqlCommand, array, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(284106u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found TermSets by property");
		return text;
	}

	public string GetChangedTermSets(DateTime sinceTime, string propertyName, string propertyValue)
	{
		ULS.SendTraceTag(857934u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finding TermSets by since time");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetChangedTermsets");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@SinceTime", SqlDbType.DateTime));
		sqlCommand.Parameters["@SinceTime"].Value = sinceTime;
		if (!string.IsNullOrEmpty(propertyName))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@PropertyName", SqlDbType.NVarChar, 255));
			sqlCommand.Parameters["@PropertyName"].Value = propertyName;
		}
		if (!string.IsNullOrEmpty(propertyValue))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@PropertyValue", SqlDbType.NVarChar, 10240));
			sqlCommand.Parameters["@PropertyValue"].Value = propertyValue;
		}
		string[] array = null;
		array = SqlDefinition.GetChanges.Tables;
		text = GetResultXML(sqlCommand, array, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(857935u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found TermSets by since time");
		return text;
	}

	public string SearchAllTermSetsByProperty(string propertyName, string propertyValue, int resultSize, int startId, Guid? partitionId)
	{
		ULS.SendTraceTag(1585808u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finding TermSets matching property = '{0}', result size = {1}, startId = {2}", (propertyName == null) ? string.Empty : propertyName, resultSize, startId);
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		if (!partitionId.HasValue || partitionId.Value == Guid.Empty)
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyMinDbPreMigrationUnexperiment))
			{
				ULS.SendTraceTag(6960978u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "PartitionID is null or Empty");
				throw new ArgumentNullException("partitionId");
			}
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_SearchAllTermSetsByProperty");
		}
		else
		{
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_SearchAllTermSetsByPropertyWithPartition");
			sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@PartitionId"].Value = partitionId.Value;
		}
		sqlCommand.CommandTimeout = CommandTimeOut;
		if (!string.IsNullOrEmpty(propertyName))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@PropertyName", SqlDbType.NVarChar, 255));
			sqlCommand.Parameters["@PropertyName"].Value = propertyName;
		}
		if (!string.IsNullOrEmpty(propertyValue))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@PropertyValue", SqlDbType.NVarChar, 255));
			sqlCommand.Parameters["@PropertyValue"].Value = propertyValue;
		}
		sqlCommand.Parameters.Add(new SqlParameter("@ResultSize", SqlDbType.Int));
		sqlCommand.Parameters["@ResultSize"].Value = resultSize;
		sqlCommand.Parameters.Add(new SqlParameter("@StartId", SqlDbType.Int));
		sqlCommand.Parameters["@StartId"].Value = startId;
		string[] array = null;
		array = SqlDefinition.SearchAllTermSetsByProperty.Tables;
		text = GetResultXML(sqlCommand, array, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(1585809u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found TermSets matching requested property.");
		return text;
	}

	public string GetTermSetsByLabel(Guid partitionId, string[] labels, int? lcid)
	{
		ULS.SendTraceTag(825506159u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finding TermSets by label");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetTermSetsByLabel");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@Labels", SqlDbType.NVarChar, int.MaxValue));
		sqlCommand.Parameters["@Labels"].Value = GetSQLEscapedString(CommonUtilities.GetListString(new Collection<string>(labels), ';'), StringMatchOption.StartsWith);
		if (lcid.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@Lcid", SqlDbType.Int));
			sqlCommand.Parameters["@Lcid"].Value = lcid.Value;
		}
		string[] tableNameList = MergeTableNames(SqlDefinition.GetGroups.Tables, SqlDefinition.GetTermSets.Tables);
		text = GetResultXML(sqlCommand, tableNameList, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(825506160u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found TermSets by label");
		return text;
	}

	public string SearchTermByProperty(Guid partitionId, int? termSetId, string propertyName, string propertyValue, StringMatchOption stringMatchOption, int resultCollectionSize)
	{
		ULS.SendTraceTag(862155825u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finding Terms by property");
		string text = null;
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_SearchByProperty");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add(new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add(new SqlParameter("@ResultSize", SqlDbType.Int));
		sqlCommand.Parameters["@ResultSize"].Value = resultCollectionSize;
		sqlCommand.Parameters.Add(new SqlParameter("@PropertyName", SqlDbType.NVarChar, 255));
		sqlCommand.Parameters["@PropertyName"].Value = propertyName;
		if (!string.IsNullOrEmpty(propertyValue))
		{
			sqlCommand.Parameters.Add(new SqlParameter("@PropertyValue", SqlDbType.NVarChar, 10240));
			sqlCommand.Parameters["@PropertyValue"].Value = GetSQLEscapedString(propertyValue, stringMatchOption);
		}
		if (termSetId.HasValue)
		{
			sqlCommand.Parameters.Add(new SqlParameter("@TermSetId", SqlDbType.Int));
			sqlCommand.Parameters["@TermSetId"].Value = termSetId.Value;
		}
		sqlCommand.Parameters.Add(new SqlParameter("@MatchOption", SqlDbType.SmallInt));
		sqlCommand.Parameters["@MatchOption"].Value = checked((short)stringMatchOption);
		string[] searchedTermsTableNames = GetSearchedTermsTableNames(termSetId.HasValue, isOptimized: false);
		text = GetResultXML(sqlCommand, searchedTermsTableNames, TaxonomyDatabaseConnectionType.SnapshotIsolation);
		ULS.SendTraceTag(862155827u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found Terms by property");
		return text;
	}

	internal byte[] GetPackage(Guid partitionId, string packageId, Guid packageType)
	{
		byte[] array = null;
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetPackage");
			sqlCommand.CommandTimeout = CommandTimeOut;
			sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier);
			sqlCommand.Parameters["@PartitionId"].Value = partitionId;
			sqlCommand.Parameters.Add("@Id", SqlDbType.VarChar, 512);
			sqlCommand.Parameters["@Id"].Value = packageId;
			sqlCommand.Parameters.Add("@Type", SqlDbType.UniqueIdentifier);
			sqlCommand.Parameters["@Type"].Value = packageType;
			TaxonomySqlSession taxonomySqlSession = CreateSqlSession(TaxonomyDatabaseConnectionType.ReadCommitted);
			using SqlDataReader sqlDataReader = taxonomySqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				int @int = sqlDataReader.GetInt32(0);
				if (!sqlDataReader.IsDBNull(1))
				{
					array = new byte[@int];
					sqlDataReader.GetBytes(1, 0L, array, 0, @int);
				}
			}
		}
		return array;
	}

	internal MemoryStream GetUpdatedPackagesInformation(Guid partitionId, DateTime lastUpdateTime)
	{
		MemoryStream memoryStream = new MemoryStream();
		DateTime validDBTime = CommonValidator.GetValidDBTime(lastUpdateTime);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_GetPackagesInformation");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		sqlCommand.Parameters.Add("@LastUpdateTime", SqlDbType.DateTime);
		sqlCommand.Parameters["@LastUpdateTime"].Value = validDBTime;
		TaxonomySqlSession taxonomySqlSession = CreateSqlSession(TaxonomyDatabaseConnectionType.ReadCommitted);
		using SqlDataReader reader = taxonomySqlSession.ExecuteReader(sqlCommand);
		GeneratePackageMetaFile(reader, memoryStream);
		return memoryStream;
	}

	internal string GetApplicationLog(Guid partitionId)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = GetScopedProcedureName("proc_ECM_RetrieveApplicationLog");
		sqlCommand.CommandTimeout = CommandTimeOut;
		sqlCommand.Parameters.Add("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters["@PartitionId"].Value = partitionId;
		return GetResultXML(sqlCommand, SqlDefinition.RetrieveApplicationLog.Tables, TaxonomyDatabaseConnectionType.SnapshotIsolation);
	}

	private string GetResultXML(SqlCommand command, string[] tableNameList, TaxonomyDatabaseConnectionType connectionType)
	{
		CommonUtilities.ConfirmNotNull(command, "command");
		CommonUtilities.ConfirmNotNull(tableNameList, "tableNameList");
		TaxonomySqlSession taxonomySqlSession = CreateSqlSession(connectionType);
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriter xmlWriter = null;
		checked
		{
			try
			{
				xmlWriter = XmlWriter.Create(stringBuilder);
				xmlWriter.WriteStartDocument();
				xmlWriter.WriteStartElement("Root");
				bool flag = true;
				using (SqlDataReader sqlDataReader = taxonomySqlSession.ExecuteReader(command))
				{
					int num = 0;
					do
					{
						if (!flag)
						{
							xmlWriter.WriteElementString("NextResult", null);
						}
						flag = false;
						while (sqlDataReader.Read())
						{
							xmlWriter.WriteStartElement(tableNameList[num]);
							for (int i = 0; i < sqlDataReader.FieldCount; i++)
							{
								if (!sqlDataReader.IsDBNull(i))
								{
									object obj = sqlDataReader[i];
									xmlWriter.WriteAttributeString(value: (!(obj is DateTime)) ? obj.ToString() : XmlConvert.ToString((DateTime)obj, XmlDateTimeSerializationMode.Utc), localName: TaxonomyProtocolConstants.GetColumnShortName(sqlDataReader.GetName(i)));
								}
							}
							xmlWriter.WriteEndElement();
						}
						num++;
					}
					while (sqlDataReader.NextResult());
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndDocument();
				xmlWriter.Flush();
				return stringBuilder.ToString();
			}
			finally
			{
				xmlWriter?.Close();
			}
		}
	}

	private static string[] MergeTableNames(string[] firstNames, string[] secondNames)
	{
		CommonUtilities.ConfirmNotNull(firstNames, "firstNames");
		CommonUtilities.ConfirmNotNull(secondNames, "secondNames");
		string[] array = new string[checked(firstNames.Length + secondNames.Length)];
		firstNames.CopyTo(array, 0);
		secondNames.CopyTo(array, firstNames.Length);
		return array;
	}

	private static string[] GetSearchedTermsTableNames(bool isTermSetScoped, bool isOptimized)
	{
		string[] array = null;
		if (isTermSetScoped)
		{
			return SqlDefinition.GetTerms.Tables;
		}
		if (isOptimized)
		{
			return MergeTableNames(new string[1] { "TS" }, SqlDefinition.GetTerms.Tables);
		}
		return MergeTableNames(SqlDefinition.GetGroups.Tables, MergeTableNames(SqlDefinition.GetTermSets.Tables, SqlDefinition.GetTerms.Tables));
	}

	private static string GetSQLEscapedString(string inputString, StringMatchOption matchOption)
	{
		string text = inputString;
		if (!string.IsNullOrEmpty(text) && matchOption == StringMatchOption.StartsWith && SQLSpecialChars.IsMatch(inputString))
		{
			text = text.Replace("[", "[[]");
			text = text.Replace("%", "[%]");
			text = text.Replace("_", "[_]");
		}
		return text;
	}

	private static void GeneratePackageMetaFile(SqlDataReader reader, MemoryStream stream)
	{
		DateTime dateTime = DateTime.MinValue;
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stream, Encoding.UTF8);
		xmlTextWriter.WriteStartDocument();
		xmlTextWriter.WriteStartElement("Root");
		while (reader.Read())
		{
			string value = reader.GetString(0);
			Guid guid = reader.GetGuid(1);
			DateTime dateTime2 = reader.GetDateTime(2);
			bool boolean = reader.GetBoolean(3);
			if (dateTime2 > dateTime)
			{
				dateTime = dateTime2;
			}
			if (!(guid == CommonUtilities.AllPartitionsId))
			{
				xmlTextWriter.WriteStartElement("P");
				xmlTextWriter.WriteAttributeString("PId", value);
				xmlTextWriter.WriteAttributeString("PType", XmlConvert.ToString(guid));
				xmlTextWriter.WriteAttributeString("PP", XmlConvert.ToString(boolean));
				xmlTextWriter.WriteEndElement();
			}
		}
		xmlTextWriter.WriteElementString("T", XmlConvert.ToString(dateTime, XmlDateTimeSerializationMode.Utc));
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndDocument();
		xmlTextWriter.Flush();
		stream.Position = 0L;
	}
}

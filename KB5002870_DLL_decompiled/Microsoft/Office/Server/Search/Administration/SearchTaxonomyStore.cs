using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.Office.Server.Search.Administration;

internal class SearchTaxonomyStore
{
	private const string StoredProcedurePushTaxonomySets = "proc_MSS_AddSearchTaxonomyTerms";

	private const string StoredProcedureGetTaxonomySets = "proc_MSS_GetSearchTaxonomyTerms";

	private const string StoredProcedureGetLatestStamp = "proc_MSS_GetLastSearchTaxonomyTermsChanged";

	private const string StoredProcedureRemoveOldTerms = "proc_MSS_RemoveSearchTaxonomyTerms";

	private const string StoredProcedureTenantId = "TenantId";

	private const string StoredProcedureTermSetId = "TermSetId";

	private const string StoredProcedureTerms = "Terms";

	private const string StoredProcedureDateTime = "LastUpdated";

	private readonly IDbSession sqlDbSession;

	private static Guid GetSsaId()
	{
		SearchService service = SearchService.Service;
		if ((SPPersistedObject)(object)service != (SPPersistedObject)null)
		{
			foreach (SearchServiceApplication searchServiceApplication in service.SearchServiceApplications)
			{
				if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
				{
					return ((SPPersistedObject)searchServiceApplication).Id;
				}
			}
		}
		return Guid.Empty;
	}

	private static List<SharedTerm> DeserializeTerms(Microsoft.SharePoint.Taxonomy.Internal.IDataReader dataReader)
	{
		CommonUtilities.ConfirmNotNull(dataReader, "dataReader");
		SharedObjectFactory sharedObjectFactory = new SharedObjectFactory();
		while (true)
		{
			if (dataReader.Read())
			{
				sharedObjectFactory.ProcessTerm(dataReader);
			}
			else if (!dataReader.NextResult())
			{
				break;
			}
		}
		return sharedObjectFactory.SharedTermList;
	}

	private IEnumerable<byte[]> GetTaxonomySet(Guid partitionId, Guid termSetId)
	{
		List<byte[]> list = new List<byte[]>();
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetSearchTaxonomyTerms");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = partitionId;
			sqlCommand.Parameters.Add("TermSetId", SqlDbType.UniqueIdentifier).Value = termSetId;
			using System.Data.IDataReader dataReader = sqlDbSession.ExecuteReader(sqlCommand);
			while (dataReader.Read())
			{
				long bytes = dataReader.GetBytes(dataReader.GetOrdinal("Terms"), 0L, null, 0, 0);
				byte[] array = new byte[bytes];
				long bytes2 = dataReader.GetBytes(dataReader.GetOrdinal("Terms"), 0L, array, 0, (int)bytes);
				if (bytes2 != bytes)
				{
					ULS.SendTraceTag(23377349u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Read from database expected to be {0} bytes, but was {1} bytes when actually read.", bytes, bytes2);
				}
				else
				{
					list.Add(array);
				}
			}
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return list;
	}

	private List<SharedTerm> DeserializeTaxonomyTerms(byte[] buffer)
	{
		if (buffer != null)
		{
			try
			{
				string xmlData = SearchTaxonomyUpdate.UnpackPayload(buffer);
				using Microsoft.SharePoint.Taxonomy.Internal.IDataReader dataReader = new XmlDataReader(xmlData);
				return DeserializeTerms(dataReader);
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(23377350u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.Monitorable, "Unable to deserialize payload: {0}", Logs.ExceptionInfo(ex2));
			}
		}
		return new List<SharedTerm>();
	}

	private void PushNewTaxonomySets(Guid partitionId, Guid termSetId, byte[] payload)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_AddSearchTaxonomyTerms");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("TenantId", SqlDbType.UniqueIdentifier).Value = partitionId;
			sqlCommand.Parameters.Add("TermSetId", SqlDbType.UniqueIdentifier).Value = termSetId;
			sqlCommand.Parameters.Add("Terms", SqlDbType.VarBinary).Value = payload;
			ULS.SendTraceTag(23377351u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PushNewTaxonomySets: partition: {0}, termset: {1}", partitionId, termSetId);
			sqlDbSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal void RemoveOldTaxonomySets()
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RemoveSearchTaxonomyTerms");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlDbSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	internal static bool IsTaxonomyPushFeatureEnabled()
	{
		Flighting.InitializeSharePointFlighting();
		return Flighting.IsFeatureEnabled("TWSPushBasedQueryClassification", TimeSpan.FromMinutes(10.0));
	}

	internal SearchTaxonomyStore(Guid searchAppId)
	{
		if (searchAppId == Guid.Empty)
		{
			throw new ArgumentException("SSA's id could not be empty");
		}
		sqlDbSession = new SqlSessionWrapper(SearchServiceApplication.GetApplication(searchAppId).SearchSettingsDatabaseConnectionString);
	}

	internal SearchTaxonomyStore()
		: this(GetSsaId())
	{
	}

	internal List<SharedTerm> GetTaxonomyTerms(Guid siteSubscriptionId, Guid termSetId)
	{
		List<SharedTerm> list = new List<SharedTerm>();
		foreach (byte[] item in GetTaxonomySet(siteSubscriptionId, termSetId))
		{
			list.AddRange(DeserializeTaxonomyTerms(item));
		}
		return list;
	}

	internal void PushSearchTaxonomyUpdate(IEnumerable<SearchTaxonomyUpdate> updates)
	{
		ULS.SendTraceTag(23377352u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PushSearchTaxonomyUpdate: {0} updates", updates.Count());
		foreach (SearchTaxonomyUpdate update in updates)
		{
			PushNewTaxonomySets(update.PartitionId, update.TermSetId, update.ZipedPayload);
		}
	}

	internal DateTime GetLatestChangeTimestamp()
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetLastSearchTaxonomyTermsChanged");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using System.Data.IDataReader dataReader = sqlDbSession.ExecuteReader(sqlCommand);
			if (dataReader.Read())
			{
				return dataReader.GetDateTime(0);
			}
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		return DateTime.UtcNow;
	}
}

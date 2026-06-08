using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Compliance;

public class ClassificationConfigurationDBStorage : IClassificationConfigurationStorage
{
	private Guid searchServiceApplicationId;

	private SearchDatabase searchDatabase;

	private bool SearchDatabaseSupportsSaveClassificationContext
	{
		get
		{
			if (SearchAdminUtils.IsSpo())
			{
				SearchSettingsDatabase searchSettingsDatabase = searchDatabase as SearchSettingsDatabase;
				if ((SPPersistedObject)(object)searchSettingsDatabase != (SPPersistedObject)null)
				{
					return searchSettingsDatabase.SupportsSaveClassificationContext;
				}
			}
			else
			{
				SearchAdminDatabase searchAdminDatabase = searchDatabase as SearchAdminDatabase;
				if ((SPPersistedObject)(object)searchAdminDatabase != (SPPersistedObject)null)
				{
					return searchAdminDatabase.SupportsSaveClassificationContext;
				}
			}
			ULS.SendTraceTag(19718733u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "No search database backs classification configuration.");
			return false;
		}
	}

	private SqlSession SearchSettingsStoreSqlSession
	{
		get
		{
			SqlSession searchSettingsStoreSqlSession = SearchServiceApplication.GetApplication(searchServiceApplicationId).SearchSettingsStoreSqlSession;
			if (searchSettingsStoreSqlSession == null)
			{
				throw new InvalidOperationException("Search settings SQL session cannot be retrieved.");
			}
			return searchSettingsStoreSqlSession;
		}
	}

	public ClassificationConfigurationDBStorage(SearchServiceApplication searchServiceApplication)
	{
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchServiceApplication");
		}
		searchServiceApplicationId = ((SPPersistedObject)searchServiceApplication).Id;
		searchDatabase = (SearchAdminUtils.IsSpo() ? ((SearchDatabase)searchServiceApplication.SearchSettingsDatabase) : ((SearchDatabase)searchServiceApplication.SearchAdminDatabase));
	}

	public TenantClassificationConfiguration GetConfiguration(Guid tenantId, Guid siteSubscriptionId)
	{
		if (SearchAdminUtils.IsSpo() && tenantId.Equals(Guid.Empty) && siteSubscriptionId.Equals(Guid.Empty))
		{
			throw new ArgumentException("Either tenantId or siteSubscriptionId must be set.");
		}
		if (!SearchDatabaseSupportsSaveClassificationContext)
		{
			throw new NotSupportedException();
		}
		TenantClassificationConfiguration result = null;
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetTenantClassification"))
		{
			sqlCommand.CommandTimeout = SearchUnifiedComplianceSettings.Defaults_SqlCommandTimeoutInSeconds;
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.AddWithValue("@TenantId", tenantId);
			sqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", siteSubscriptionId);
			try
			{
				using SqlDataReader sqlDataReader = SearchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
				if (sqlDataReader.Read())
				{
					Guid guid = sqlDataReader.GetGuid(0);
					Guid guid2 = sqlDataReader.GetGuid(1);
					bool boolean = sqlDataReader.GetBoolean(2);
					DateTime lastUpdateTime = DateTime.SpecifyKind(sqlDataReader.GetDateTime(3), DateTimeKind.Utc);
					TenantClassificationConfiguration tenantClassificationConfiguration = new TenantClassificationConfiguration();
					tenantClassificationConfiguration.TenantId = guid;
					tenantClassificationConfiguration.SiteSubscriptionId = guid2;
					tenantClassificationConfiguration.SaveContext = boolean;
					tenantClassificationConfiguration.LastUpdateTime = lastUpdateTime;
					result = tenantClassificationConfiguration;
				}
			}
			catch (InvalidOperationException ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "[InvalidOperation] Failed to get classification configuration for tenant {0} with site subscription {1}.", new object[2] { tenantId, siteSubscriptionId });
				ULS.SendExceptionTag(19718734u, ULSCat.msoulscat_SEARCH_Admin, ex, text);
				throw new StorageException(text, ex);
			}
			catch (SqlException ex2)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "[SqlException] Failed to get classification configuration for tenant {0} with site subscription {1}.", new object[2] { tenantId, siteSubscriptionId });
				ULS.SendExceptionTag(19718735u, ULSCat.msoulscat_SEARCH_Admin, ex2, text2);
				throw new StorageException(text2, ex2);
			}
		}
		return result;
	}

	public void UpdateConfiguration(TenantClassificationConfiguration config)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (SearchAdminUtils.IsSpo())
		{
			if (config.TenantId.Equals(Guid.Empty))
			{
				throw new ArgumentException("Missing tenantId.");
			}
			if (config.SiteSubscriptionId.Equals(Guid.Empty))
			{
				throw new ArgumentException("Missing siteSubscriptionId.");
			}
		}
		if (SearchDatabaseSupportsSaveClassificationContext)
		{
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_UpdateTenantClassification"))
			{
				sqlCommand.CommandTimeout = SearchUnifiedComplianceSettings.Defaults_SqlCommandTimeoutInSeconds;
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@TenantId", config.TenantId);
				sqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", config.SiteSubscriptionId);
				sqlCommand.Parameters.AddWithValue("@SaveContext", config.SaveContext);
				try
				{
					SearchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
					return;
				}
				catch (InvalidOperationException ex)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "[InvalidOperation] Failed to update classification configuration for tenant {0} with site subscription {1}.", new object[2] { config.TenantId, config.SiteSubscriptionId });
					ULS.SendExceptionTag(19718736u, ULSCat.msoulscat_SEARCH_Admin, ex, text);
					throw new StorageException(text, ex);
				}
				catch (SqlException ex2)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "[SqlException] Failed to update classification configuration for tenant {0} with site subscription {1}.", new object[2] { config.TenantId, config.SiteSubscriptionId });
					ULS.SendExceptionTag(19718737u, ULSCat.msoulscat_SEARCH_Admin, ex2, text2);
					throw new StorageException(text2, ex2);
				}
			}
		}
		ULS.SendTraceTag(19718738u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search database [{0}] does not support saving classification configuration.", searchDatabase.FullName);
	}

	public void DeleteConfiguration(Guid tenantId, Guid siteSubscriptionId)
	{
		if (SearchAdminUtils.IsSpo() && tenantId.Equals(Guid.Empty) && siteSubscriptionId.Equals(Guid.Empty))
		{
			throw new ArgumentException("Either tenantId or siteSubscriptionId must be set.");
		}
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteTenantClassification");
		sqlCommand.CommandTimeout = SearchUnifiedComplianceSettings.Defaults_SqlCommandTimeoutInSeconds;
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@TenantId", tenantId);
		sqlCommand.Parameters.AddWithValue("@SiteSubscriptionId", siteSubscriptionId);
		try
		{
			SearchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (InvalidOperationException ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "[InvalidOperation] Failed to delete classification configuration for tenant {0} with site subscription {1}.", new object[2] { tenantId, siteSubscriptionId });
			ULS.SendExceptionTag(19718739u, ULSCat.msoulscat_SEARCH_Admin, ex, text);
			throw new StorageException(text, ex);
		}
		catch (SqlException ex2)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "[SqlException] Failed to delete classification configuration for tenant {0} with site subscription {1}.", new object[2] { tenantId, siteSubscriptionId });
			ULS.SendExceptionTag(19718740u, ULSCat.msoulscat_SEARCH_Admin, ex2, text2);
			throw new StorageException(text2, ex2);
		}
	}
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal class NickNamesLookupService
{
	private Guid m_searchServiceApplicationId;

	internal Guid TenantId { get; private set; }

	private SqlSession SqlSession => SearchServiceApplication.SearchSettingsStoreSqlSession;

	internal Guid SearchServiceApplicationId
	{
		get
		{
			return m_searchServiceApplicationId;
		}
		private set
		{
			m_searchServiceApplicationId = value;
		}
	}

	internal SearchServiceApplication SearchServiceApplication
	{
		get
		{
			if (!m_searchServiceApplicationId.Equals(Guid.Empty))
			{
				return SearchServiceApplication.GetApplication(SearchServiceApplicationId);
			}
			return null;
		}
	}

	public NickNamesLookupService(Guid tenantId, Guid serviceApplicationId)
	{
		TenantId = tenantId;
		SearchServiceApplicationId = serviceApplicationId;
	}

	public TriState BuildContainerResource(int locale, ref PhraseMappingCollection coreIndexContainer, out int stringCount, out string errMessage)
	{
		stringCount = -1;
		errMessage = null;
		if (coreIndexContainer == null)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "BuildContainerResource failed for Tenant:{0} SearchServiceApplicationId: {1} as memory reference passed is null", new object[2] { TenantId, SearchServiceApplicationId });
			return TriState.Fail;
		}
		ULS.SendTraceTag(1393111u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Invoking Nicknames Container Build Resource from database: {0} for language:{1} Tenant:{2} - Start Time: {3}. ", ((SearchDatabase)SearchServiceApplication.SearchAdminDatabase).FullName, locale, TenantId, DateTime.UtcNow));
		bool flag = BuildContainer(locale, ref coreIndexContainer, out stringCount, out errMessage);
		ULS.SendTraceTag(1393112u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "{0} completed building Nicknames Container Resource from database:{1} for language:{2} Tenant:{3} - End Time: {4}. ", flag ? "Successfully" : "Unsuccessfully", ((SearchDatabase)SearchServiceApplication.SearchAdminDatabase).FullName, locale, TenantId, DateTime.UtcNow, flag));
		if (!flag)
		{
			return TriState.Fail;
		}
		return TriState.Success;
	}

	private bool BuildContainer(int locale, ref PhraseMappingCollection containerRef, out int stringCount, out string errMessage)
	{
		bool flag = true;
		stringCount = -1;
		errMessage = null;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(Constants.StoreProcedureName_GetPeopleNickNames);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@Locale", SqlDbType.Int).Value = locale;
			sqlCommand.Parameters.Add("@Type", SqlDbType.Int).Value = (object)(LanguageResourceType)5;
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = TenantId;
			try
			{
				using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					string key = (string)sqlDataReader[0];
					string value = (string)sqlDataReader[1];
					containerRef.Insert(key, value);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1393113u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Exception: {0} encountered while attempting to retrieve nicknames from database: {1} for language:{2} Tenant:{3}. ", ex.Message, ((SearchDatabase)SearchServiceApplication.SearchAdminDatabase).FullName, locale, TenantId));
				QueryPipelineErrorHandler.TranslateSqlException(ex);
			}
		}
		catch (Exception ex2)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "Exception: {0} encountered while attempting to build container for Language: {1} Tenant:{2} SearchServiceApplicationId: {3}. ", ex2.Message, locale, TenantId, SearchServiceApplicationId);
			flag = false;
		}
		if (flag)
		{
			stringCount = containerRef.Count;
			errMessage = string.Format(CultureInfo.InvariantCulture, "Successfully built container for Language: {0} Tenant:{1} SearchServiceApplicationId: {2}. ", new object[3] { locale, TenantId, SearchServiceApplicationId });
		}
		return flag;
	}
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration;

internal static class CustomClassificationOM
{
	private const uint CustomSensitiveTypeDefinitionFileIdSizeInBytes = 96u;

	private const int SQL_ERRORCODE_NOERROR = 0;

	private static readonly Guid BugFixForDifferentTenantIdKillSwitch = new Guid("E001E3B1-02B5-43EF-83DA-22A961DD13B1");

	public static string GetCustomSensitiveTypeDefinition(SearchServiceApplication ssa, Guid spSiteSubscriptionId)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CustomClassification.Search.RetrieveSensitiveTypes", TaggingUtilities.ReserveTag(18407490u), TaggingUtilities.ReserveTag(18407491u), TaggingUtilities.ReserveTag(18407492u), (SPLogType)1);
		string cmdText = "SELECT [RulePackagesFileId],[RulePackagesContent],[RulePackagesLastUpdated] FROM [MSSTenantCustomClassification] WHERE [TenantId]=@TenantId";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = GetSqlCommandTimeoutInSeconds(ssa);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.AddWithValue("@TenantId", spSiteSubscriptionId);
		string text = null;
		string text2 = null;
		DateTime? dateTime = null;
		SqlSession sqlSession = GetSqlSession(ssa);
		try
		{
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				if (sqlDataReader.Read())
				{
					CheckDbNullAndThrow(sqlDataReader, 0, 2, "GetCustomSensitiveTypeDefinition");
					text = sqlDataReader.GetString(0);
					text2 = sqlDataReader.GetString(1);
					dateTime = sqlDataReader.GetDateTime(2);
				}
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(18407493u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCustomSensitiveTypeDefinition completed for tenant {0} with no results.", spSiteSubscriptionId);
				text2 = null;
			}
			else
			{
				ULS.SendTraceTag(18407494u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetCustomSensitiveTypeDefinition completed for tenant {0} with definition returned. [Size:{1}, FileId:{2}, LastUpdatedUtc:{3}]", spSiteSubscriptionId, text2.Length, text, dateTime.HasValue ? dateTime.Value.ToString("O", CultureInfo.InvariantCulture) : "NoValue");
			}
			sPReliabilityMonitor.Success();
			return text2;
		}
		catch (SqlException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18407495u), ex);
			throw;
		}
	}

	public static bool GetChangedCustomSensitiveTypeDefinition(SearchServiceApplication ssa, Guid spSiteSubscriptionId, string fileId, out string definitionContent)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		if (string.IsNullOrWhiteSpace(fileId))
		{
			throw new ArgumentNullException("fileId");
		}
		string text = null;
		DateTime? dateTime = null;
		bool? flag = null;
		definitionContent = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CustomClassification.Search.RetrieveChangedSensitiveTypes", TaggingUtilities.ReserveTag(18491165u), TaggingUtilities.ReserveTag(18491166u), TaggingUtilities.ReserveTag(18491167u), (SPLogType)1);
		string cmdText = "SELECT [RulePackagesFileId],null AS [RulePackagesContent],[RulePackagesLastUpdated],0 AS [IsChanged] FROM [MSSTenantCustomClassification] WHERE [TenantId]=@TenantId AND [RulePackagesFileId]=@FileId UNION SELECT [RulePackagesFileId],[RulePackagesContent],[RulePackagesLastUpdated],1 AS [IsChanged] FROM [MSSTenantCustomClassification] WHERE [TenantId]=@TenantId AND [RulePackagesFileId]!=@FileId ";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = GetSqlCommandTimeoutInSeconds(ssa);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.AddWithValue("@TenantId", spSiteSubscriptionId);
		sqlCommand.Parameters.AddWithValue("@FileId", fileId);
		SqlSession sqlSession = GetSqlSession(ssa);
		try
		{
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				if (sqlDataReader.Read())
				{
					CheckDbNullAndThrow(sqlDataReader, 0, "GetChangedCustomSensitiveTypeDefinition");
					CheckDbNullAndThrow(sqlDataReader, 2, 3, "GetChangedCustomSensitiveTypeDefinition");
					text = sqlDataReader.GetString(0);
					definitionContent = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1));
					dateTime = sqlDataReader.GetDateTime(2);
					flag = sqlDataReader.GetInt32(3) == 1;
				}
			}
			if (!flag.HasValue)
			{
				ULS.SendTraceTag(18491168u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetChangedCustomSensitiveTypeDefinition completed for tenant {0} with no results.", spSiteSubscriptionId);
				definitionContent = null;
			}
			else if (flag.Value)
			{
				if (string.IsNullOrWhiteSpace(definitionContent))
				{
					string message = string.Format(CultureInfo.InvariantCulture, "GetChangedCustomSensitiveTypeDefinition completed for tenant {0} with changed results, but definition is empty. [FileId:{1}, LastUpdatedUtc:{2}]", new object[3]
					{
						spSiteSubscriptionId,
						text,
						dateTime.HasValue ? dateTime.Value.ToString("O", CultureInfo.InvariantCulture) : "NoValue"
					});
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18491169u), message);
					throw new InvalidOperationException(message);
				}
				ULS.SendTraceTag(18491170u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetChangedCustomSensitiveTypeDefinition completed for tenant {0} with result. [Size:{1}, FileId:{2}, LastUpdatedUtc:{3}]", spSiteSubscriptionId, definitionContent.Length, text, dateTime.HasValue ? dateTime.Value.ToString("O", CultureInfo.InvariantCulture) : "NoValue");
			}
			else
			{
				ULS.SendTraceTag(18491171u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetChangedCustomSensitiveTypeDefinition completed for tenant {0} with no change. [FileId:{1}, LastUpdatedUtc:{2}]", spSiteSubscriptionId, text, dateTime.HasValue ? dateTime.Value.ToString("O", CultureInfo.InvariantCulture) : "NoValue");
				definitionContent = null;
			}
			sPReliabilityMonitor.Success();
			return !flag.HasValue || flag.Value;
		}
		catch (SqlException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18491200u), ex);
			throw;
		}
	}

	public static void SaveCustomSensitiveTypeDefinition(SearchServiceApplication ssa, Guid spSiteSubScriptionId, string definition)
	{
		SaveCustomSensitiveTypeDefinition(ssa, spSiteSubScriptionId, definition, forceUpdate: false);
	}

	public static void SaveCustomSensitiveTypeDefinition(SearchServiceApplication ssa, Guid spSiteSubscriptionId, string definition, bool forceUpdate)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		if (definition == null)
		{
			throw new ArgumentNullException("definition");
		}
		if (string.IsNullOrWhiteSpace(definition))
		{
			throw new ArgumentException("definition cannot be empty string.");
		}
		if (!SPKillSwitch.IsActivated(BugFixForDifferentTenantIdKillSwitch, "09/15/2016", "Fix custom sensitive type sync file when tenant id is different from site subscription id"))
		{
			ULS.SendTraceTag(20067170u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Attempt to fix different tenant id and site subscription id in sync file.");
			definition = ClassificationSyncFileMetaData.ReplaceTenantElement(definition, spSiteSubscriptionId);
		}
		else
		{
			ULS.SendTraceTag(20067171u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Killswitch was activated, hence will not attempt to fix different tenant id and site subscription id in sync file.");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "CustomClassification.Search.SaveDefinition [ForceUpdate:{0}, TenantId:{1}]", new object[2] { forceUpdate, spSiteSubscriptionId }), TaggingUtilities.ReserveTag(18407496u), TaggingUtilities.ReserveTag(18407497u), TaggingUtilities.ReserveTag(18407498u), (SPLogType)1);
		ClassificationSyncFileMetaData classificationSyncFileMetaData;
		try
		{
			classificationSyncFileMetaData = ClassificationSyncFileMetaData.CreateFromDefinitionString(definition);
		}
		catch (InvalidDataException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18491201u), ex);
			return;
		}
		if ((long)classificationSyncFileMetaData.FileId.Length != 96)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Expected size for custom sensitive types definition file id is {0}, actual {1}. [FileId: {2}]", new object[3]
			{
				96u,
				classificationSyncFileMetaData.FileId.Length,
				classificationSyncFileMetaData.FileId
			});
			ULS.SendTraceTag(18407499u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text);
			throw new InvalidOperationException(text);
		}
		int num = GetDefinitionMaxSizeInKb(ssa) * 1024;
		if (definition.Length > num)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "Custom sensitive types definition cannot exceed {0} bytes.", new object[1] { num });
			ULS.SendTraceTag(18407500u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, text2);
			throw new InvalidOperationException(text2);
		}
		string cmdText = "proc_MSS_SaveCustomSensitiveTypeDefinition";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = GetSqlCommandTimeoutInSeconds(ssa);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@TenantId", spSiteSubscriptionId);
		sqlCommand.Parameters.AddWithValue("@RulePackagesFileId", classificationSyncFileMetaData.FileId);
		sqlCommand.Parameters.AddWithValue("@RulePackagesContent", definition);
		SqlParameter sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ForceUpdate";
		sqlParameter.DbType = DbType.Boolean;
		sqlParameter.Value = forceUpdate;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.ReturnValue;
		SqlSession sqlSession = GetSqlSession(ssa);
		try
		{
			sqlSession.ExecuteNonQuery(sqlCommand);
			int num2 = Convert.ToInt32(sqlParameter2.Value, CultureInfo.InvariantCulture);
			if (num2 == 0)
			{
				ULS.SendTraceTag(18407501u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SaveCustomSensitiveTypeDefinition completed without error");
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18407502u), string.Format(CultureInfo.InvariantCulture, "Save operation returned error code {0} for tenant {1}", new object[2] { num2, spSiteSubscriptionId }));
			}
		}
		catch (SqlException ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18407503u), ex2);
			throw;
		}
	}

	public static void DeleteCustomSensitiveTypeDefinition(SearchServiceApplication ssa, Guid spSiteSubscriptionId)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("CustomClassification.Search.DeleteDefinition", TaggingUtilities.ReserveTag(18407504u), TaggingUtilities.ReserveTag(18407505u), TaggingUtilities.ReserveTag(18407506u), (SPLogType)1);
		string cmdText = "proc_MSS_DeleteCustomSensitiveTypeDefinition";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandTimeout = GetSqlCommandTimeoutInSeconds(ssa);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@TenantId", spSiteSubscriptionId);
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ErrorCode", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		SqlSession sqlSession = GetSqlSession(ssa);
		try
		{
			sqlSession.ExecuteNonQuery(sqlCommand);
			int num = Convert.ToInt32(sqlParameter.Value, CultureInfo.InvariantCulture);
			if (num == 0)
			{
				ULS.SendTraceTag(18407507u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DeleteCustomSensitiveTypeDefinition completed without error.");
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18407508u), string.Format(CultureInfo.InvariantCulture, "Delete operation returned error code {0} for tenant {1}", new object[2] { num, spSiteSubscriptionId }));
			}
		}
		catch (SqlException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18407509u), ex);
			throw;
		}
	}

	private static int GetDefinitionMaxSizeInKb(SearchServiceApplication ssa)
	{
		SearchUnifiedComplianceSettings complianceSettings = ssa.ComplianceSettings;
		if (complianceSettings == null)
		{
			ULS.SendTraceTag(18416858u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "SearchUnifiedComplianceSettings object is null. Return default value.");
			return SearchUnifiedComplianceSettings.Defaults_CustomClassification_DefinitionMaxSizeInKb;
		}
		int setting = complianceSettings.GetSetting<int>("CustomClassifition_DefinitionMaxSizeInKb");
		if (setting <= 0)
		{
			ULS.SendTraceTag(18416859u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Maximum size for definition is {0}, expected to be a positive number. Return default value.", setting);
			return SearchUnifiedComplianceSettings.Defaults_CustomClassification_DefinitionMaxSizeInKb;
		}
		return setting;
	}

	private static int GetSqlCommandTimeoutInSeconds(SearchServiceApplication ssa)
	{
		SearchUnifiedComplianceSettings complianceSettings = ssa.ComplianceSettings;
		if (complianceSettings == null)
		{
			ULS.SendTraceTag(18407511u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "SearchUnifiedComplianceSettings object is null. Return default value.");
			return SearchUnifiedComplianceSettings.Defaults_SqlCommandTimeoutInSeconds;
		}
		int setting = complianceSettings.GetSetting<int>("UnifiedCompliance_SqlCommandTimeoutInSeconds");
		if (setting <= 0)
		{
			ULS.SendTraceTag(18416860u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Sql command timeout is {0}, expected to be a positive number. Return default value.", setting);
			return SearchUnifiedComplianceSettings.Defaults_SqlCommandTimeoutInSeconds;
		}
		return setting;
	}

	private static SqlSession GetSqlSession(SearchServiceApplication ssa)
	{
		SqlSession searchSettingsStoreSqlSession = ssa.SearchSettingsStoreSqlSession;
		if (searchSettingsStoreSqlSession == null)
		{
			throw new InvalidOperationException("SqlSession is null.");
		}
		return searchSettingsStoreSqlSession;
	}

	private static void CheckDbNullAndThrow(SqlDataReader reader, int start, int end, string logString)
	{
		for (int i = start; i <= end; i++)
		{
			CheckDbNullAndThrow(reader, i, logString);
		}
	}

	private static void CheckDbNullAndThrow(SqlDataReader reader, int index, string logString)
	{
		if (reader.IsDBNull(index))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0} return unexpected NULL value for column {1}", new object[2] { logString, index }));
		}
	}
}

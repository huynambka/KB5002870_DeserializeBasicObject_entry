using System;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DbLiteralInfo
{
	private const int OLEDBLoginFailed = -2147217843;

	private const int OLEDBUnspecifiedError = -2147467259;

	private string m_bstrCatalogSeparator;

	private string m_bstrSchemaSeparator;

	private string m_bstrQuotedIdPrefix;

	private string m_bstrQuotedIdSuffix;

	private bool _isJet;

	private bool _isAccess;

	private bool _isSql;

	internal string QuotedIdPrefix => m_bstrQuotedIdPrefix;

	internal string QuotedIdSuffix => m_bstrQuotedIdSuffix;

	internal string CatalogSeparator => m_bstrCatalogSeparator;

	internal string SchemaSeparator => m_bstrSchemaSeparator;

	internal bool IsAccess => _isAccess;

	internal bool IsJet => _isJet;

	internal bool IsSql => _isSql;

	internal void Init(DataAdapterInformation adapterInformation, string connectionString, DataAdapterCredentials credentials)
	{
		DataTable literals = null;
		DataTable dataSourceInformation = null;
		ProxyDatabaseOperationArgs proxyDatabaseOperationArgs = new ProxyDatabaseOperationArgs(typeof(SqlParserCallbackStructure), credentials, adapterInformation, connectionString);
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			ProxyExecutorHelper.InvokeDatabaseAdapterInfo(proxyDatabaseOperationArgs, out literals, out dataSourceInformation);
		}
		else
		{
			InitDatabaseInfo(proxyDatabaseOperationArgs, out literals, out dataSourceInformation);
		}
		DataRow dataRow = null;
		string text = string.Empty;
		if (dataSourceInformation != null)
		{
			dataRow = dataSourceInformation.Rows[0];
			text = (string)dataRow[DbMetaDataColumnNames.DataSourceProductName];
		}
		_isJet = text.IndexOf("MS Jet", StringComparison.OrdinalIgnoreCase) != -1;
		_isAccess = text.IndexOf("ACCESS", StringComparison.OrdinalIgnoreCase) != -1;
		_isSql = text.IndexOf("SQL Server", StringComparison.OrdinalIgnoreCase) != -1;
		foreach (DataRow row in literals.Rows)
		{
			switch ((string)row[0])
			{
			case "Quote_Prefix":
				m_bstrQuotedIdPrefix = (string)row[1];
				break;
			case "Quote_Suffix":
				m_bstrQuotedIdSuffix = (string)row[1];
				break;
			case "Schema_Separator":
				m_bstrSchemaSeparator = (string)row[1];
				break;
			case "Catalog_Separater":
				m_bstrCatalogSeparator = (string)row[1];
				break;
			}
		}
		if (string.IsNullOrEmpty(m_bstrQuotedIdPrefix))
		{
			m_bstrQuotedIdPrefix = "\"";
		}
		if (string.IsNullOrEmpty(m_bstrQuotedIdSuffix))
		{
			m_bstrQuotedIdSuffix = m_bstrQuotedIdPrefix;
		}
		if (string.IsNullOrEmpty(m_bstrSchemaSeparator))
		{
			m_bstrSchemaSeparator = ".";
		}
		if (string.IsNullOrEmpty(m_bstrCatalogSeparator))
		{
			m_bstrCatalogSeparator = ".";
		}
	}

	internal static void InitDatabaseInfo(ProxyDatabaseOperationArgs databaseInfoArgs, out DataTable literals, out DataTable dataSourceInformation)
	{
		DataAdapterCredentials credentials = databaseInfoArgs.Credentials;
		OleDbConnection dbConnection = null;
		literals = null;
		dataSourceInformation = null;
		try
		{
			using (dbConnection = new OleDbConnection(databaseInfoArgs.ModifiedConnectionString))
			{
				if (databaseInfoArgs.Credentials != null && !string.IsNullOrEmpty(databaseInfoArgs.Credentials.UserName) && databaseInfoArgs.Credentials.CredentialTypeEnum != CredentialType.Sql)
				{
					DataAdapterUtil.Impersonate(databaseInfoArgs.AdapterInfo, credentials.UserName, credentials.Password, delegate
					{
						dbConnection.Open();
					});
				}
				else
				{
					dbConnection.Open();
				}
				literals = dbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.DbInfoLiterals, null);
				dataSourceInformation = dbConnection.GetSchema(DbMetaDataCollectionNames.DataSourceInformation);
			}
		}
		catch (OleDbException ex)
		{
			DataAdapterException ex2 = new DataAdapterException(databaseInfoArgs.AdapterInfo, DataAdapterExceptionType.Internal, ex, InfoPathResourceManager.Ids.DataAdapterDatabaseQueryConnectionError);
			if (ex.ErrorCode == -2147217843)
			{
				ex2.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionDatabaseAccessDenied);
			}
			if (ex.ErrorCode == -2147467259)
			{
				ex2.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionDatabaseNotFound);
			}
			throw ex2;
		}
		finally
		{
			if (dbConnection != null)
			{
				dbConnection.Close();
			}
		}
	}
}

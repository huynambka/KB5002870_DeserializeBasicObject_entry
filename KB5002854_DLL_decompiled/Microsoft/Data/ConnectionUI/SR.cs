using System.Globalization;
using System.Resources;
using System.Threading;

namespace Microsoft.Data.ConnectionUI;

internal sealed class SR
{
	internal const string AccessConnectionUIControl_BrowseFileDefaultExt = "AccessConnectionUIControl_BrowseFileDefaultExt";

	internal const string AccessConnectionUIControl_BrowseFileFilter = "AccessConnectionUIControl_BrowseFileFilter";

	internal const string AccessConnectionUIControl_BrowseFileTitle = "AccessConnectionUIControl_BrowseFileTitle";

	internal const string AccessConnectionUIControl_InvalidConnectionProperties = "AccessConnectionUIControl_InvalidConnectionProperties";

	internal const string AdoDotNetConnectionProperties_NoProperties = "AdoDotNetConnectionProperties_NoProperties";

	internal const string DataConnectionAdvancedDialog_Add = "DataConnectionAdvancedDialog_Add";

	internal const string DataConnectionAdvancedDialog_Description = "DataConnectionAdvancedDialog_Description";

	internal const string DataConnectionAdvancedDialog_Remove = "DataConnectionAdvancedDialog_Remove";

	internal const string DataConnectionAdvancedDialog_Reset = "DataConnectionAdvancedDialog_Reset";

	internal const string DataConnectionDialog_CannotChangeSingleDataProvider = "DataConnectionDialog_CannotChangeSingleDataProvider";

	internal const string DataConnectionDialog_CannotChangeSingleDataSource = "DataConnectionDialog_CannotChangeSingleDataSource";

	internal const string DataConnectionDialog_ChangeDataSourceTitle = "DataConnectionDialog_ChangeDataSourceTitle";

	internal const string DataConnectionDialog_ShowDialogNotSupported = "DataConnectionDialog_ShowDialogNotSupported";

	internal const string DataConnectionDialog_CannotModifyState = "DataConnectionDialog_CannotModifyState";

	internal const string DataConnectionDialog_DataSourceNoAssociation = "DataConnectionDialog_DataSourceNoAssociation";

	internal const string DataConnectionDialog_DataSourceNotFound = "DataConnectionDialog_DataSourceNotFound";

	internal const string DataConnectionDialog_DataSourceWithShortProvider = "DataConnectionDialog_DataSourceWithShortProvider";

	internal const string DataConnectionDialog_NoDataProviderSelected = "DataConnectionDialog_NoDataProviderSelected";

	internal const string DataConnectionDialog_NoDataProvidersForDataSource = "DataConnectionDialog_NoDataProvidersForDataSource";

	internal const string DataConnectionDialog_NoDataSourceSelected = "DataConnectionDialog_NoDataSourceSelected";

	internal const string DataConnectionDialog_NoDataSourcesAvailable = "DataConnectionDialog_NoDataSourcesAvailable";

	internal const string DataConnectionDialog_NoHelpAvailable = "DataConnectionDialog_NoHelpAvailable";

	internal const string DataConnectionDialog_TestConnectionSucceeded = "DataConnectionDialog_TestConnectionSucceeded";

	internal const string DataConnectionDialog_TestResults = "DataConnectionDialog_TestResults";

	internal const string DataProvider_Odbc = "DataProvider_Odbc";

	internal const string DataProvider_Odbc_DataSource_Description = "DataProvider_Odbc_DataSource_Description";

	internal const string DataProvider_Odbc_Description = "DataProvider_Odbc_Description";

	internal const string DataProvider_Odbc_Short = "DataProvider_Odbc_Short";

	internal const string DataProvider_OleDB = "DataProvider_OleDB";

	internal const string DataProvider_OleDB_AccessDataSource_Description = "DataProvider_OleDB_AccessDataSource_Description";

	internal const string DataProvider_OleDB_Description = "DataProvider_OleDB_Description";

	internal const string DataProvider_OleDB_OracleDataSource_Description = "DataProvider_OleDB_OracleDataSource_Description";

	internal const string DataProvider_OleDB_Short = "DataProvider_OleDB_Short";

	internal const string DataProvider_OleDB_SqlDataSource_Description = "DataProvider_OleDB_SqlDataSource_Description";

	internal const string DataProvider_Oracle = "DataProvider_Oracle";

	internal const string DataProvider_Oracle_DataSource_Description = "DataProvider_Oracle_DataSource_Description";

	internal const string DataProvider_Oracle_Description = "DataProvider_Oracle_Description";

	internal const string DataProvider_Oracle_Short = "DataProvider_Oracle_Short";

	internal const string DataProvider_Sql = "DataProvider_Sql";

	internal const string DataProvider_Sql_DataSource_Description = "DataProvider_Sql_DataSource_Description";

	internal const string DataProvider_Sql_Description = "DataProvider_Sql_Description";

	internal const string DataProvider_Sql_FileDataSource_Description = "DataProvider_Sql_FileDataSource_Description";

	internal const string DataProvider_Sql_Short = "DataProvider_Sql_Short";

	internal const string DataSource_CannotChangeSingleDataProvider = "DataSource_CannotChangeSingleDataProvider";

	internal const string DataSource_DataProviderNotFound = "DataSource_DataProviderNotFound";

	internal const string DataSource_MicrosoftAccess = "DataSource_MicrosoftAccess";

	internal const string DataSource_MicrosoftOdbcDsn = "DataSource_MicrosoftOdbcDsn";

	internal const string DataSource_MicrosoftSqlServer = "DataSource_MicrosoftSqlServer";

	internal const string DataSource_MicrosoftSqlServerFile = "DataSource_MicrosoftSqlServerFile";

	internal const string DataSource_Oracle = "DataSource_Oracle";

	internal const string DataSource_UnspecifiedDisplayName = "DataSource_UnspecifiedDisplayName";

	internal const string OdbcConnectionUIControl_SQLAllocEnvFailed = "OdbcConnectionUIControl_SQLAllocEnvFailed";

	internal const string OdbcConnectionUIControl_SQLAllocConnectFailed = "OdbcConnectionUIControl_SQLAllocConnectFailed";

	internal const string OdbcConnectionUIControl_SQLDriverConnectFailed = "OdbcConnectionUIControl_SQLDriverConnectFailed";

	internal const string OdbcConnectionUIControl_InvalidConnectionProperties = "OdbcConnectionUIControl_InvalidConnectionProperties";

	internal const string OleDBConnectionUIControl_InvalidConnectionProperties = "OleDBConnectionUIControl_InvalidConnectionProperties";

	internal const string OracleConnectionUIControl_InvalidConnectionProperties = "OracleConnectionUIControl_InvalidConnectionProperties";

	internal const string SqlConnectionProperties_MustSpecifyDataSource = "SqlConnectionProperties_MustSpecifyDataSource";

	internal const string SqlConnectionProperties_UnsupportedSqlVersion = "SqlConnectionProperties_UnsupportedSqlVersion";

	internal const string SqlConnectionUIControl_BrowseFileDefaultExt = "SqlConnectionUIControl_BrowseFileDefaultExt";

	internal const string SqlConnectionUIControl_BrowseFileFilter = "SqlConnectionUIControl_BrowseFileFilter";

	internal const string SqlConnectionUIControl_BrowseFileTitle = "SqlConnectionUIControl_BrowseFileTitle";

	internal const string SqlConnectionProperties_CannotTestNonExistentDatabase = "SqlConnectionProperties_CannotTestNonExistentDatabase";

	internal const string SqlConnectionUIControl_InvalidConnectionProperties = "SqlConnectionUIControl_InvalidConnectionProperties";

	internal const string SqlFileConnectionProperties_CannotTestNonExistentMdf = "SqlFileConnectionProperties_CannotTestNonExistentMdf";

	internal const string SqlFileConnectionProperties_NoFileSpecified = "SqlFileConnectionProperties_NoFileSpecified";

	internal const string SqlFileConnectionProperties_TimeoutReasons = "SqlFileConnectionProperties_TimeoutReasons";

	internal const string SqlFileConnectionUIControl_InvalidConnectionProperties = "SqlFileConnectionUIControl_InvalidConnectionProperties";

	private static SR loader;

	private ResourceManager resources;

	private static object s_InternalSyncObject;

	private static object InternalSyncObject
	{
		get
		{
			if (s_InternalSyncObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref s_InternalSyncObject, value, null);
			}
			return s_InternalSyncObject;
		}
	}

	private static CultureInfo Culture => null;

	public static ResourceManager Resources => GetLoader().resources;

	internal SR()
	{
		resources = new ResourceManager("SR", GetType().Assembly);
	}

	private static SR GetLoader()
	{
		if (loader == null)
		{
			lock (InternalSyncObject)
			{
				if (loader == null)
				{
					loader = new SR();
				}
			}
		}
		return loader;
	}

	public static string GetString(string name, params object[] args)
	{
		SR sR = GetLoader();
		if (sR == null)
		{
			return null;
		}
		string text = sR.resources.GetString(name, Culture);
		if (args != null && args.Length > 0)
		{
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] is string { Length: >1024 } text2)
				{
					args[i] = text2.Substring(0, 1021) + "...";
				}
			}
			return string.Format(CultureInfo.CurrentCulture, text, args);
		}
		return text;
	}

	public static string GetString(string name)
	{
		return GetLoader()?.resources.GetString(name, Culture);
	}

	public static object GetObject(string name)
	{
		return GetLoader()?.resources.GetObject(name, Culture);
	}
}

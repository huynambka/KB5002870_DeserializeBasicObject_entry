using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class DataConnectivityUtilities : IDisposable
{
	internal const int MaxFirewallRules = 120;

	private List<object[]> data = new List<object[]>();

	private List<string> Columns = new List<string>();

	private Dictionary<string, string> ColumnTargetMap = new Dictionary<string, string>();

	private Dictionary<string, string> ColumnTypesMap = new Dictionary<string, string>();

	private AccessObjectSchemaStore ObjectSchemaStore = new AccessObjectSchemaStore(ContextScope.Current.Application, ContextScope.Current.User);

	private static XName ColumnElementName = XName.Get("Column", "http://schemas.microsoft.com/office/Access/2010/11/Server/WebServices/ApplicationDesignService");

	private static XName RowElementName = XName.Get("R", "http://schemas.microsoft.com/office/Access/2010/11/Server/WebServices/ApplicationDesignService");

	private static XName ColumnNameAttribute = "Name";

	private static XName ColumnTargetAttribute = "Target";

	private static XName ColumnTypeAttribute = "Type";

	internal static ConnectivityStatusInformation SetDataConnectivityStatus(Application app, ConnectivityPermissionLevel permissionLevel, bool enable)
	{
		PreExecuteActions();
		if (!SPKillSwitch.IsActivated(new Guid("16396C9E-A68C-4352-BE37-2392E053FF72"), "3/16/2018", "Access_DataConnectivityUtilies_DisableExternalConnection") && enable && IsFlightedBlockExternalConnection(app))
		{
			ULS.SendTraceTag(36566983u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Monitorable, "DataConnectivityUtilities.SetDataConnectivityStatus: Overriding Data Connectivity as disabled for App ID: {0}, Server: {1}, Database: {2}", app.ID, app.DatabaseConfiguration.ServerName, app.DatabaseConfiguration.DatabaseName);
			enable = false;
		}
		if (enable)
		{
			SqlString databaseName = null;
			SqlString sqlString = null;
			SecureString secureString = PasswordManager.GeneratePassword();
			LoginConfiguration loginConfiguration = null;
			using (SecureSqlConnection secureSqlConnection = ConnectToMaster(app, out databaseName, out loginConfiguration))
			{
				ULS.SendTraceTag(1365633u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DataConnectivityUtilities.SetDataConnectivityStatus: Setting Data Connectivity Status for Server: {0}, Database: {1}, Role: {2} ", secureSqlConnection.DataSource, databaseName, permissionLevel);
				sqlString = SqlString.Constant(LoginConfiguration.ExternalLoginNameFromDatabaseName(databaseName.ToString(), permissionLevel));
				using SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
				secureSqlCommand.CommandType = CommandType.Text;
				secureSqlCommand.CommandText = SqlString.Format("SELECT name, is_disabled FROM sys.sql_logins WHERE name = {0}", SqlString.Value(sqlString));
				using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "SetDataConnectivityStatus");
				monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
				using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					bool flag = (bool)sqlDataReader.GetValue(1);
					sqlDataReader.Close();
					if (flag)
					{
						secureSqlCommand.CommandText = SqlString.Format("ALTER LOGIN {0} ENABLE;", sqlString);
						secureSqlCommand.ExecuteNonQueryLogged();
					}
					else
					{
						secureSqlCommand.CommandText = SqlString.Format("ALTER LOGIN {0} WITH PASSWORD = {1}{2}", sqlString, SqlString.Value(secureString.ToInsecureString()), DataHost.GetLoginOptions(secureSqlConnection));
						secureSqlCommand.ExecuteNonQuery();
						ApplicationHost.GetSecureStoreManager(LoginType.ApplicationLogin).CreateLogin(loginConfiguration.LoginTargetApplicationId + "_External" + permissionLevel, sqlString.ToString(), secureString);
					}
				}
				else
				{
					byte[] sid = null;
					using (SecureSqlConnection secureSqlConnection2 = ConnectToAppDatabase(app))
					{
						sid = GetSidForLogin(secureSqlConnection2, sqlString.ToString());
					}
					secureSqlCommand.CommandText = SqlString.Format("CREATE LOGIN {0} WITH PASSWORD = {1}{2}", sqlString, SqlString.Value(secureString.ToInsecureString()), DataHost.GetLoginOptions(secureSqlConnection, sid));
					sqlDataReader.Close();
					secureSqlCommand.ExecuteNonQuery();
					ApplicationHost.GetSecureStoreManager(LoginType.ApplicationLogin).CreateLogin(loginConfiguration.LoginTargetApplicationId + "_External" + permissionLevel, sqlString.ToString(), secureString);
				}
			}
			using SecureSqlConnection secureSqlConnection3 = ConnectToAppDatabase(app);
			SqlString sqlString2 = sqlString + SqlString.Constant("_User");
			using SecureSqlCommand secureSqlCommand2 = secureSqlConnection3.CreateCommand();
			secureSqlCommand2.CommandType = CommandType.Text;
			secureSqlCommand2.CommandText = SqlString.Format("SELECT * FROM sys.sysusers WHERE name = {0}", SqlString.Value(sqlString2));
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData2 = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "ConnectToAppDataBase");
			monitoredScopeToLogResponseData2.AppendNote(secureSqlCommand2);
			using SqlDataReader sqlDataReader2 = secureSqlCommand2.ExecuteReaderLogged();
			if (!sqlDataReader2.HasRows)
			{
				bool flag2 = SetDatabaseReadWriteState(app, DatabaseReadWriteState.ReadWrite);
				try
				{
					secureSqlCommand2.CommandText = SqlString.Format(" CREATE USER {0} FROM LOGIN {1} WITH DEFAULT_SCHEMA = {2}", sqlString2, sqlString, SqlString.Identifier("Access"));
					sqlDataReader2.Close();
					secureSqlCommand2.ExecuteNonQueryLogged();
					secureSqlCommand2.CommandText = SqlString.Format(" EXEC sp_addrolemember {0}, {1} ", SqlString.Value(permissionLevel.ToString()), SqlString.Value(sqlString2));
					secureSqlCommand2.ExecuteNonQueryLogged();
				}
				finally
				{
					if (flag2)
					{
						SetDatabaseReadWriteState(app, DatabaseReadWriteState.Read);
					}
				}
			}
		}
		else
		{
			SqlString appDBName = null;
			using SecureSqlConnection secureSqlConnection4 = ConnectToMaster(app, out appDBName);
			ULS.SendTraceTag(1365634u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DataConnectivityUtilities.SetDataConnectivityStatus: Disabling Data Connectivity Status for Server: {0}, Database: {1}, Role: {2} ", secureSqlConnection4.DataSource, appDBName, permissionLevel);
			SqlString sqlString3 = SqlString.Constant(LoginConfiguration.ExternalLoginNameFromDatabaseName(appDBName.ToString(), permissionLevel));
			using SecureSqlCommand secureSqlCommand3 = secureSqlConnection4.CreateCommand();
			secureSqlCommand3.CommandType = CommandType.Text;
			secureSqlCommand3.CommandText = SqlString.Format("SELECT * FROM sys.sql_logins WHERE name = {0}", SqlString.Value(sqlString3));
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData3 = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "ConnectToAppDataBase");
			monitoredScopeToLogResponseData3.AppendNote(secureSqlCommand3);
			using SqlDataReader sqlDataReader3 = secureSqlCommand3.ExecuteReaderLogged();
			if (sqlDataReader3.HasRows)
			{
				secureSqlCommand3.CommandText = SqlString.Format(" ALTER LOGIN {0} DISABLE", sqlString3);
			}
			sqlDataReader3.Close();
			secureSqlCommand3.ExecuteNonQueryLogged();
		}
		return new ConnectivityStatusInformation(permissionLevel, enable);
	}

	internal static List<ConnectivityStatusInformation> GetDataConnectivityStatus(Application app)
	{
		PreExecuteActions();
		List<ConnectivityStatusInformation> list = new List<ConnectivityStatusInformation>(2);
		list.Add(new ConnectivityStatusInformation(ConnectivityPermissionLevel.Reader, isEnabled: false));
		list.Add(new ConnectivityStatusInformation(ConnectivityPermissionLevel.Writer, isEnabled: false));
		SqlString appDBName = null;
		string text = null;
		using SecureSqlConnection secureSqlConnection = ConnectToMaster(app, out appDBName);
		text = secureSqlConnection.DataSource;
		ULS.SendTraceTag(1365635u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DataConnectivityUtilities.GetDataConnectivityStatus: Getting Data Connectivity Status for Server: {0}, Database: {1} ", text, appDBName);
		using SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Constant(" SELECT name, is_disabled FROM sys.sql_logins WHERE name LIKE @dbName + '_External%'");
		secureSqlCommand.Parameters.Add("@dbName", SqlDbType.NVarChar, 128).Value = appDBName.ToString();
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetDataConnectivityStatus");
		monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
		using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
		while (sqlDataReader.Read())
		{
			if (sqlDataReader.GetValue(0).ToString().Equals(string.Concat(appDBName, "_External", ConnectivityPermissionLevel.Reader.ToString()), StringComparison.OrdinalIgnoreCase))
			{
				list[0].IsEnabled = !(bool)sqlDataReader.GetValue(1);
			}
			if (sqlDataReader.GetValue(0).ToString().Equals(string.Concat(appDBName, "_External", ConnectivityPermissionLevel.Writer.ToString()), StringComparison.OrdinalIgnoreCase))
			{
				list[1].IsEnabled = !(bool)sqlDataReader.GetValue(1);
			}
		}
		return list;
	}

	internal static byte[] GetSidForLogin(SecureSqlConnection secureSqlConnection, string loginName)
	{
		byte[] array = null;
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetSidForLogin"))
		{
			using SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
			string value = loginName + "_User";
			secureSqlCommand.CommandText = SqlString.Format("SELECT [sid] FROM [sys].[database_principals] WHERE name = {0}", SqlString.Value(value));
			using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
			monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
			if (sqlDataReader.Read())
			{
				array = (byte[])sqlDataReader["sid"];
			}
		}
		if (array == null)
		{
			ULS.SendTraceTag(4804755u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DataConnnectivityUtlities.GetSidForLogin: Not found SID for {0}.", loginName);
		}
		return array;
	}

	internal static List<FirewallRule> GetFirewallRules(Application app)
	{
		PreExecuteActions(throwIfNotSqlAzure: true);
		List<FirewallRule> list = new List<FirewallRule>();
		SqlString sqlString = SqlString.SafeVariableName(app.DatabaseName);
		using SecureSqlConnection secureSqlConnection = ConnectToAppDatabase(app);
		ULS.SendTraceTag(1365636u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DataConnectivityUtilities.GetFirewallRules: Getting Firewall Rules for Server: {0}, Database: {1} ", secureSqlConnection.DataSource, sqlString);
		using SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Constant("SELECT name, start_ip_address, end_ip_address FROM sys.database_firewall_rules WHERE name like @dbName + '%'");
		secureSqlCommand.Parameters.Add("@dbName", SqlDbType.NVarChar, 128).Value = sqlString.ToString();
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetFirewallRules");
		monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
		using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
		while (sqlDataReader.Read())
		{
			list.Add(new FirewallRule(sqlDataReader.GetValue(0).ToString(), sqlDataReader.GetValue(1).ToString(), sqlDataReader.GetValue(2).ToString()));
		}
		return list;
	}

	internal static bool FirewallRuleAdded(List<FirewallRule> firewallRules, string startIPAddress, string endIPAddress)
	{
		IPAddress leftIP = IPAddress.Parse(startIPAddress);
		IPAddress rightIP = IPAddress.Parse(endIPAddress);
		foreach (FirewallRule firewallRule in firewallRules)
		{
			if (CompareIPAddress(leftIP, IPAddress.Parse(firewallRule.StartIPAddress)) <= 0 && CompareIPAddress(IPAddress.Parse(firewallRule.EndIPAddress), rightIP) <= 0)
			{
				return true;
			}
		}
		return false;
	}

	internal static void CheckCanAddFirewallRule(Application app, List<FirewallRule> firewallRules = null)
	{
		if (firewallRules == null)
		{
			firewallRules = GetFirewallRules(app);
		}
		ULS.SendTraceTag(3732291u, ULSCat.msoulscat_ACCSRV_Data, (firewallRules.Count > 120) ? ULSTraceLevel.High : ULSTraceLevel.Medium, "AccessServiceSoap.AddFirewallRule : AddFirewallRuleFirewall rules count before adding: {0}", firewallRules.Count);
		if (firewallRules.Count >= 120)
		{
			throw new DataConnectivityException(AccessServerMessageId.DataConnectivity_FirewallRuleLimitExceeded, 120.ToString(app.Collation.Culture));
		}
	}

	internal static string GetUserFirewallRuleName(Application app)
	{
		return GetFirewallRuleName(app);
	}

	internal static string AddFirewallRule(Application app, string startIPAddress, string endIPAddress, string firewallRuleName = null, bool checkCanAddFirewallRule = true)
	{
		PreExecuteActions(throwIfNotSqlAzure: true);
		if (checkCanAddFirewallRule)
		{
			CheckCanAddFirewallRule(app);
		}
		string text = firewallRuleName ?? GetFirewallRuleName(app, startIPAddress, endIPAddress);
		using SecureSqlConnection secureSqlConnection = ConnectToAppDatabase(app);
		ULS.SendTraceTag(1365637u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DataConnectivityUtilities.AddFirewallRule: Adding Firewall Rules for Server: {0}, Database: {1}, {2} - {3} ", secureSqlConnection.DataSource, app.DatabaseName, startIPAddress, endIPAddress);
		using SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
		bool flag = SetDatabaseReadWriteState(app, DatabaseReadWriteState.ReadWrite);
		try
		{
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Constant("EXEC sp_set_database_firewall_rule @ruleName, @startIP, @endIP");
			secureSqlCommand.Parameters.Add("@ruleName", SqlDbType.NVarChar, 128).Value = text;
			secureSqlCommand.Parameters.Add("@startIP", SqlDbType.VarChar, 50).Value = startIPAddress;
			secureSqlCommand.Parameters.Add("@endIP", SqlDbType.VarChar, 50).Value = endIPAddress;
			secureSqlCommand.ExecuteNonQueryLogged();
			return text;
		}
		finally
		{
			if (flag)
			{
				SetDatabaseReadWriteState(app, DatabaseReadWriteState.Read);
			}
		}
	}

	internal static void DeleteFirewallRules(Application app, params FirewallRule[] rules)
	{
		PreExecuteActions(throwIfNotSqlAzure: true);
		SqlString sqlString = SqlString.SafeVariableName(app.DatabaseName);
		using SecureSqlConnection secureSqlConnection = ConnectToAppDatabase(app);
		ULS.SendTraceTag(1365638u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DataConnectivityUtilities.DeleteFirewallRules: Deleting Firewall Rules for Server: {0}, Database: {1} ", secureSqlConnection.DataSource, sqlString);
		using SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
		bool flag = SetDatabaseReadWriteState(app, DatabaseReadWriteState.ReadWrite);
		try
		{
			secureSqlCommand.CommandType = CommandType.Text;
			foreach (FirewallRule firewallRule in rules)
			{
				string value = (string.IsNullOrEmpty(firewallRule.Name) ? GetFirewallRuleName(app, firewallRule.StartIPAddress, firewallRule.EndIPAddress) : firewallRule.Name);
				secureSqlCommand.CommandText += SqlString.Format(" EXEC sp_delete_database_firewall_rule {0} ", SqlString.ParameterizeValue(value, secureSqlCommand.Parameters));
			}
			secureSqlCommand.ExecuteNonQueryLogged();
		}
		finally
		{
			if (flag)
			{
				SetDatabaseReadWriteState(app, DatabaseReadWriteState.Read);
			}
		}
	}

	internal static void DeleteAllFirewallRules(Application app)
	{
		PreExecuteActions(throwIfNotSqlAzure: true);
		SqlString sqlString = SqlString.SafeVariableName(app.DatabaseName);
		using SecureSqlConnection secureSqlConnection = ConnectToAppDatabase(app);
		ULS.SendTraceTag(1365639u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DataConnectivityUtilities.DeleteAllFirewallRules: Deleting Firewall Rules for Server: {0}, Database: {1} ", secureSqlConnection.DataSource, sqlString);
		using SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Constant(" SELECT name FROM sys.database_firewall_rules WHERE name like @dbName + '%' ");
		secureSqlCommand.Parameters.Add("@dbName", SqlDbType.NVarChar, 128).Value = sqlString.ToString();
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "DeleteAllFirewallRules");
		monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
		using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
		if (!sqlDataReader.HasRows)
		{
			return;
		}
		bool flag = SetDatabaseReadWriteState(app, DatabaseReadWriteState.ReadWrite);
		try
		{
			while (sqlDataReader.Read())
			{
				secureSqlCommand.CommandText += SqlString.Format(" EXEC sp_delete_database_firewall_rule {0} ", SqlString.Value(sqlDataReader.GetString(0)));
			}
			sqlDataReader.Close();
			secureSqlCommand.ExecuteNonQueryLogged();
		}
		finally
		{
			if (flag)
			{
				SetDatabaseReadWriteState(app, DatabaseReadWriteState.Read);
			}
		}
	}

	internal static SqlServerAuthMode GetSqlServerAuthMode()
	{
		if (ContextScope.Current.Application.DatabaseConfiguration.DatabaseLogin == null)
		{
			return SqlServerAuthMode.WindowsAuthentication;
		}
		return SqlServerAuthMode.SQLAuthentication;
	}

	internal static SqlServerSKU GetSqlServerSKU()
	{
		IDatabaseConfiguration databaseConfiguration = ContextScope.Current.Application.DatabaseConfiguration;
		using SecureSqlConnection connection = DataHost.OpenConnectionForDatabaseManagement(databaseConfiguration, databaseConfiguration.DatabaseName).Connection;
		if (DataHost.ServerIsSQLAzure(connection))
		{
			return SqlServerSKU.SQLAzure;
		}
		return SqlServerSKU.SQLOnPrem;
	}

	internal static bool IsDataConnectivitySupported()
	{
		return GetSqlServerAuthMode() != SqlServerAuthMode.WindowsAuthentication;
	}

	internal static GetDataConnectivityResult GetDataConnectivity(Application app, ConnectivityPermissionLevel permissionLevel)
	{
		PreExecuteActions();
		SqlString databaseName = null;
		LoginConfiguration loginConfiguration = null;
		GetDataConnectivityResult getDataConnectivityResult = new GetDataConnectivityResult();
		try
		{
			using SecureSqlConnection secureSqlConnection = ConnectToMaster(app, out databaseName, out loginConfiguration);
			ULS.SendTraceTag(1409817u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DataConnectivityUtilities.GetDataConnectivity: Getting Data Connectivity Information for Server: {0}, Database: {1}, Role: {2} ", secureSqlConnection.DataSource, databaseName, permissionLevel);
			LoginConfiguration dataConnectivityLogin = GetDataConnectivityLogin(loginConfiguration.LoginTargetApplicationId, permissionLevel);
			getDataConnectivityResult.UserName = dataConnectivityLogin.UserName;
			getDataConnectivityResult.Password = dataConnectivityLogin.Password;
		}
		catch (DataConnectivityException ex)
		{
			ULS.SendTraceTag(1409818u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "DataConnectivityUtilities.GetDataConnectivity: Failed. {{{0}}}", ex);
			getDataConnectivityResult.Error = new ServiceError(ex);
		}
		return getDataConnectivityResult;
	}

	internal int ProcessXmlAndInsertData(string dataXml, string tableName)
	{
		ParseXml(dataXml);
		return InsertRows(tableName);
	}

	public void Dispose()
	{
		ObjectSchemaStore.Dispose();
	}

	public static LoginConfiguration GetDataConnectivityLogin(string dboLoginTargetApplicationId, ConnectivityPermissionLevel permissionLevel)
	{
		return RequestCache.GetSecureStoreLogin(GetDataConnectivityLoginTargetApplicationId(dboLoginTargetApplicationId, permissionLevel), LoginType.ApplicationLogin);
	}

	public static bool TryGetDataConnectivityLogin(string dboLoginTargetApplicationId, ConnectivityPermissionLevel permissionLevel, out LoginConfiguration loginConfiguration)
	{
		string dataConnectivityLoginTargetApplicationId = GetDataConnectivityLoginTargetApplicationId(dboLoginTargetApplicationId, permissionLevel);
		if (RequestCache.SecureStoreLoginExists(dataConnectivityLoginTargetApplicationId, LoginType.ApplicationLogin))
		{
			loginConfiguration = RequestCache.GetSecureStoreLogin(dataConnectivityLoginTargetApplicationId, LoginType.ApplicationLogin);
			return true;
		}
		loginConfiguration = null;
		return false;
	}

	private static string GetDataConnectivityLoginTargetApplicationId(string dboLoginTargetApplicationId, ConnectivityPermissionLevel permissionLevel)
	{
		return dboLoginTargetApplicationId + "_External" + permissionLevel;
	}

	private static SecureSqlConnection ConnectToMaster(Application application, out SqlString appDBName)
	{
		LoginConfiguration loginConfiguration = null;
		return ConnectToMaster(application, out appDBName, out loginConfiguration);
	}

	private static SecureSqlConnection ConnectToMaster(Application application, out SqlString databaseName, out LoginConfiguration loginConfiguration)
	{
		databaseName = SqlString.SafeVariableName(application.DatabaseName);
		loginConfiguration = application.DatabaseConfiguration.DatabaseLogin;
		return DataHost.OpenConnectionForDatabaseManagement(application.DatabaseConfiguration).Connection;
	}

	private static SecureSqlConnection ConnectToAppDatabase(Application application)
	{
		if (application.DatabaseConfiguration.DatabaseLogin == null)
		{
			throw new DataConnectivityException(AccessServerMessageId.DataConnectivity_FunctionalityDisabled);
		}
		return DataHost.OpenConnectionForDatabaseManagement(application.DatabaseConfiguration, application.DatabaseConfiguration.DatabaseName).Connection;
	}

	private static void PreExecuteActions()
	{
		PreExecuteActions(throwIfNotSqlAzure: false);
	}

	private static void PreExecuteActions(bool throwIfNotSqlAzure)
	{
		if (!IsDataConnectivitySupported())
		{
			throw new DataConnectivityException(AccessServerMessageId.DataConnectivity_FunctionalityDisabled);
		}
		if (throwIfNotSqlAzure && GetSqlServerSKU() != SqlServerSKU.SQLAzure)
		{
			throw new DataConnectivityException(AccessServerMessageId.DataConnectivity_FunctionalityDisabled);
		}
	}

	private void ParseXml(string dataXml)
	{
		XElement xElement = XElement.Parse(dataXml);
		IEnumerable<XElement> enumerable = xElement.Descendants(ColumnElementName);
		foreach (XElement item in enumerable)
		{
			Columns.Add(item.Attribute(ColumnNameAttribute).Value);
			ColumnTargetMap.Add(item.Attribute(ColumnNameAttribute).Value, item.Attribute(ColumnTargetAttribute).Value);
			ColumnTypesMap.Add(item.Attribute(ColumnNameAttribute).Value, item.Attribute(ColumnTypeAttribute).Value);
		}
		int num = 0;
		IEnumerable<XElement> enumerable2 = xElement.Descendants(RowElementName);
		foreach (XElement item2 in enumerable2)
		{
			data.Add(new object[Columns.Count]);
			foreach (XElement item3 in item2.Elements())
			{
				data[num][Columns.IndexOf(item3.Name.LocalName.ToString())] = ProcessValue(item3);
			}
			num++;
		}
	}

	private object ProcessValue(XElement rowValue)
	{
		switch (DesignUtilities.GetTypeInformationFromAxlTypeAttribute(ColumnTypesMap[rowValue.Name.LocalName]).Type)
		{
		case SqlDbType.Int:
			return (int)rowValue;
		case SqlDbType.BigInt:
			return (long)rowValue;
		case SqlDbType.Decimal:
			return (decimal)rowValue;
		case SqlDbType.Float:
			return (double)rowValue;
		case SqlDbType.NVarChar:
		case SqlDbType.VarChar:
			return (string)rowValue;
		case SqlDbType.Bit:
			return (bool)rowValue;
		case SqlDbType.Date:
		case SqlDbType.Time:
		case SqlDbType.DateTime2:
		{
			if (DateTime.TryParse(rowValue.Value, CultureInfo.InvariantCulture, DateTimeStyles.NoCurrentDateDefault, out var result) && result.Year == 1 && result.Day == 1 && result.Month == 1)
			{
				return new DateTime(1899, 12, 30, result.Hour, result.Minute, result.Second);
			}
			return result;
		}
		case SqlDbType.Timestamp:
			return (ulong)rowValue;
		default:
			throw new InvalidOperationException("This datatype is not supported");
		}
	}

	private int InsertRows(string tableName)
	{
		if (data.Count == 0)
		{
			return data.Count;
		}
		string[] array = new string[Columns.Count];
		ColumnTargetMap.Values.CopyTo(array, 0);
		object[][] array2 = new object[data.Count][];
		data.CopyTo(array2, 0);
		IDataProvider dataProvider = new SqlDataProvider();
		return dataProvider.Append(ContextScope.Current.Application, ContextScope.Current.User, ObjectSchemaStore.GetObjectSchema(tableName), tableName, array, array2);
	}

	private static int CompareIPAddress(IPAddress leftIP, IPAddress rightIP)
	{
		if (leftIP.AddressFamily != AddressFamily.InterNetwork || rightIP.AddressFamily != AddressFamily.InterNetwork)
		{
			return 0;
		}
		long num = leftIP.GetAddressBytes().Aggregate(0, (int s, byte b) => s * 256 + b);
		long value = rightIP.GetAddressBytes().Aggregate(0, (int s, byte b) => s * 256 + b);
		return num.CompareTo(value);
	}

	private static string GetFirewallRuleName(Application app, string startIPAddress = null, string endIPAddress = null)
	{
		SqlString sqlString = SqlString.SafeVariableName(app.DatabaseName);
		if (startIPAddress == null || endIPAddress == null)
		{
			SqlString sqlString2 = SqlString.SafeVariableName(Math.Abs(ContextScope.Current.User.Name.GetHashCode()).ToString(CultureInfo.InvariantCulture));
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { sqlString, sqlString2 });
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}", new object[3] { sqlString, startIPAddress, endIPAddress });
	}

	private static bool SetDatabaseReadWriteState(Application app, DatabaseReadWriteState state)
	{
		bool result = false;
		if (!SPKillSwitch.IsActivated(new Guid("F2AD9736-C8F0-44ED-A17C-39B3DEB3BC0E"), "2/28/2018", "Access_DataConnectivityUtilies_AllowChangesOnReadOnlyDatabases"))
		{
			try
			{
				IDatabaseServerConfiguration configuration = new DatabaseServerConfiguration(app.ServerReferenceId);
				using IServer server = ServerFactory.Create(configuration);
				using IDatabase database = server.Databases.Get(app.DatabaseConfiguration);
				DatabaseReadWriteState databaseReadWriteState = ((!database.IsReadOnly()) ? DatabaseReadWriteState.ReadWrite : DatabaseReadWriteState.Read);
				if (state != databaseReadWriteState)
				{
					database.SetReadWrite(state);
					result = true;
					ULS.SendTraceTag(36444288u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "DataConnectivityUtilities.SetDatabaseAsReadWrite: Database state changed. Server: {0}, Database: {1}, old State: {2}, new State: {3}", app.DatabaseConfiguration.ServerName, app.DatabaseConfiguration.DatabaseName, databaseReadWriteState, state);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(36444289u, ULSCat.msoulscat_ACCSRV_Data, ex, "DataConnectivityUtilities.SetDatabaseAsReadWrite: Failed to change database state. Server: {0}, Database: {1}, new State: {2}", app.DatabaseConfiguration.ServerName, app.DatabaseConfiguration.DatabaseName, state);
			}
		}
		return result;
	}

	private static bool IsFlightedBlockExternalConnection(Application app)
	{
		return false;
	}
}

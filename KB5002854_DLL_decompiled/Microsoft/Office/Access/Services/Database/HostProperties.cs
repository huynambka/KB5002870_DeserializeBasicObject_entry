using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class HostProperties
{
	public const string hostPropertiesTable = "HostProperties";

	public const string propertyValueColumnName = "PropertyValue";

	public const string propertyNameColumnName = "PropertyName";

	private Dictionary<string, string> m_cachedPropertyValues = new Dictionary<string, string>();

	public string Select(HostProperty property)
	{
		return Select(property, ContextScope.Current.Application.GetCommandScope(UserPrivileges.ReadMetadata).Connection);
	}

	public string Select(HostProperty property, SecureSqlConnection connection)
	{
		if (m_cachedPropertyValues.Count == 0)
		{
			SelectAll(connection);
		}
		if (!m_cachedPropertyValues.TryGetValue(property.ToString(), out var value))
		{
			return null;
		}
		return value;
	}

	public IDictionary<string, string> SelectAll()
	{
		SecureSqlConnection connection = ContextScope.Current.Application.GetCommandScope(UserPrivileges.ReadMetadata).Connection;
		return SelectAll(connection);
	}

	public IDictionary<string, string> SelectAll(SecureSqlConnection connection)
	{
		if (m_cachedPropertyValues.Count == 0)
		{
			ReloadHostPropertiesToCache(connection);
		}
		return m_cachedPropertyValues;
	}

	public void UpdateOrInsert(HostProperty property, string value)
	{
		SecureSqlConnection connection = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author).Connection;
		UpdateOrInsert(property, value, connection);
	}

	public void UpdateOrInsert(HostProperty property, string value, SecureSqlConnection connection)
	{
		ExecuteModifyingStoredProc("HostPropertiesUpdate", property, value, connection);
	}

	public void UpdatePackingInfo(string appTitleValue, string appVersionValue, bool isLockedValue)
	{
		Version version = null;
		if (TemplateManager.IsValidAppVersion(appVersionValue, out version))
		{
			ULS.SendTraceTag(4470363u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "HostProperties.UpdateDeployInfo: Updating the Deployment info in HostProperties. PackageTitle: {0}; PackageVersion: {1}; PackageIsLocked {2}.", appTitleValue, version.ToString(), isLockedValue);
			UpdateOrInsert(HostProperty.PackageTitle, appTitleValue);
			UpdateOrInsert(HostProperty.PackageVersion, version.ToString());
			UpdateOrInsert(HostProperty.PackageType, isLockedValue ? "AccessLocked" : "Access");
			return;
		}
		ULS.SendTraceTag(4470364u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "HostProperties.UpdateDeployInfo: The version specified cannot be parsed. PackageTitle: {0}; PackageVersion: {1}.", appTitleValue, appVersionValue);
		throw new TemplateException(AccessServerMessageId.TemplateFailedToParseVersion, appVersionValue);
	}

	public static void ValidateIsUpgradable(ElevatedSqlConnectionScope connectionScope)
	{
		HostProperties hostProperties = new HostProperties();
		string a = hostProperties.Select(HostProperty.IsEdited, connectionScope.Connection);
		if (string.Equals(a, "True", StringComparison.Ordinal))
		{
			ULS.SendTraceTag(5608786u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "HostProperties.ValidateIsUpgradable: The app instance has already been edited, so couldn't be upgraded to newer version.");
			throw new ApplicationDesignException(AccessServerMessageId.AccessEditedAppCantUpgrade);
		}
	}

	public static void AttachHostInfoForAlchemyApp(SecureSqlConnection connection, DatabaseContext dbContext)
	{
		using SecureSqlCommand command = connection.CreateCommand();
		using HostPropertiesInfo hostPropertiesInfo = new HostPropertiesInfo();
		hostPropertiesInfo.HostProperties.Add(HostProperty.SiteId, dbContext.SiteId.ToString());
		hostPropertiesInfo.HostProperties.Add(HostProperty.SiteSubscriptionId, dbContext.SiteSubscriptionId.ToString());
		hostPropertiesInfo.HostProperties.Add(HostProperty.AppInstanceId, dbContext.AppInstanceId.ToString());
		hostPropertiesInfo.HostProperties.Add(HostProperty.PackageSource, dbContext.PackageSource.ToString());
		hostPropertiesInfo.HostProperties.Add(HostProperty.PackageType, dbContext.PackageType.ToString());
		hostPropertiesInfo.HostProperties.Add(HostProperty.ProductId, dbContext.ProductId.ToString());
		hostPropertiesInfo.HostProperties.Add(HostProperty.PackageVersion, dbContext.AppVersion.ToString());
		hostPropertiesInfo.HostProperties.Add(HostProperty.PackageTitle, dbContext.AppTitle);
		hostPropertiesInfo.HostProperties.Add(HostProperty.DacId, dbContext.DacId.ToString());
		foreach (KeyValuePair<string, string> appProperty in dbContext.AppProperties)
		{
			if (Enum.TryParse<HostProperty>(appProperty.Key, out var result))
			{
				hostPropertiesInfo.HostProperties.Add(result, appProperty.Value);
			}
		}
		AttachHostInfoForAlchemyApp(command, hostPropertiesInfo);
	}

	private static void AttachHostInfoForAlchemyApp(SecureSqlCommand command, HostPropertiesInfo hostPropertiesInfo)
	{
		ULS.SendTraceTag(4576469u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, hostPropertiesInfo.GetULSEntry());
		command.CommandType = CommandType.Text;
		command.CommandText = hostPropertiesInfo.GetSQLCommandTextToCreateHostPropertiesTable();
		command.ExecuteNonQueryLogged();
	}

	public static void AttachHostInfo(SecureSqlConnection connection, DatabaseContext dbContext, bool installFromPackage)
	{
		using SecureSqlCommand command = connection.CreateCommand();
		AttachHostInfo(command, dbContext.SiteId.ToString(), dbContext.SiteSubscriptionId.ToString(), dbContext.AppInstanceId.ToString(), dbContext.PackageSource, dbContext.PackageType, dbContext.ProductId.ToString(), dbContext.AppVersion.ToString(), dbContext.AppTitle, dbContext.DacId.ToString(), installFromPackage);
	}

	public static void AttachHostInfo(SecureSqlCommand command, string siteId, string siteSubscriptionId, string appInstanceId, PackageSource packageSource, string packageType, string productIdValue, string appVersionValue, string appTitleValue, string dacIdValue, bool installFromPackage)
	{
		bool flag = string.Equals(packageType, "AccessLocked", StringComparison.Ordinal);
		ULS.SendTraceTag(7440350u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "HostProperties.AttachHostInfo: AppInstanceID: {0}; PackageSource: {1}; PackageType: {2}; IsLocked: {3}; ProductId: {4}; AppVersion: {5}; AppTitle: {6}; DacId: {7}.", appInstanceId, packageSource, packageType, flag, productIdValue, appVersionValue, appTitleValue, dacIdValue);
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Format("IF OBJECT_ID(N'{0}') IS NOT NULL INSERT INTO {0} VALUES ({1}, {2}),        ({3}, {4}),        ({5}, {6}),        ({7}, {8}),        ({9}, {10}),        ({11}, {12}),        ({13}, {14}),        ({15}, {16}),        ({17}, {18}),        ({19}, {20}); ", SqlString.QualifiedIdentifier("AccessSystem", "HostProperties"), SqlString.Value(HostProperty.SiteId), SqlString.Value(siteId), SqlString.Value(HostProperty.SiteSubscriptionId), SqlString.Value(siteSubscriptionId), SqlString.Value(HostProperty.AppInstanceId), SqlString.Value(appInstanceId), SqlString.Value(HostProperty.PackageSource), SqlString.Value(packageSource.ToString()), SqlString.Value(HostProperty.IsLocked), SqlString.Value(flag.ToString()), SqlString.Value(HostProperty.ProductId), SqlString.Value(productIdValue), SqlString.Value(HostProperty.DacId), SqlString.Value(dacIdValue), SqlString.Value(HostProperty.PackageVersion), SqlString.Value(appVersionValue), SqlString.Value(HostProperty.PackageTitle), SqlString.Value(appTitleValue), SqlString.Value(HostProperty.PackageType), (packageType.Equals("Alchemy", StringComparison.Ordinal) || installFromPackage) ? SqlString.Value(packageType) : SqlString.Value("AccessLocked"));
		command.ExecuteNonQueryLogged();
	}

	public static void UpdateHostInfo(SecureSqlConnection connection, DatabaseContext dbContext)
	{
		using SecureSqlCommand secureSqlCommand = connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("SELECT {0}, {1} FROM {2}", SqlString.Identifier("PropertyName"), SqlString.Identifier("PropertyValue"), SqlString.QualifiedIdentifier("AccessSystem", "HostProperties"));
		using (SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged())
		{
			while (sqlDataReader.Read())
			{
				ULS.SendTraceTag(4576471u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "HostProperties.UpdateHostInfo: Check existing property value before update host info. {0}: {1}", sqlDataReader["PropertyName"].ToString(), sqlDataReader["PropertyValue"].ToString());
			}
		}
		UpdateHostInfo(secureSqlCommand, dbContext.PackageSource, dbContext.PackageType, dbContext.AppVersion.ToString(), dbContext.AppTitle);
	}

	public static void UpdateHostInfo(SecureSqlCommand command, PackageSource packageSource, string packageType, string appVersionValue, string appTitleValue)
	{
		bool flag = string.Equals(packageType, "AccessLocked", StringComparison.Ordinal);
		ULS.SendTraceTag(4576472u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "HostProperties.UpdateHostInfo: PackageSource: {0}; PackageType: {1}; IsLocked: {2}; AppVersion: {3}; AppTitle: {4}.", packageSource, packageType, flag, appVersionValue, appTitleValue);
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Format("IF OBJECT_ID(N'{0}') IS NOT NULL BEGIN {1} {2} {3} {4} {5} END", SqlString.QualifiedIdentifier("AccessSystem", "HostProperties"), GetHostPropertyUpdateStatement(HostProperty.PackageSource, packageSource.ToString()), GetHostPropertyUpdateStatement(HostProperty.IsLocked, flag.ToString()), GetHostPropertyUpdateStatement(HostProperty.PackageVersion, appVersionValue), GetHostPropertyUpdateStatement(HostProperty.PackageTitle, appTitleValue), GetHostPropertyUpdateStatement(HostProperty.PackageType, packageType));
		command.ExecuteNonQueryLogged();
	}

	private static SqlString GetHostPropertyUpdateStatement(HostProperty propertyName, string propertyValue)
	{
		return SqlString.Format("UPDATE {0} SET {1} = {2} WHERE {3} = {4} ", SqlString.QualifiedIdentifier("AccessSystem", "HostProperties"), SqlString.Identifier("PropertyValue"), SqlString.Value(propertyValue), SqlString.Identifier("PropertyName"), SqlString.Value(propertyName));
	}

	private int ExecuteModifyingStoredProc(string storedProcName, HostProperty property, object value, SecureSqlConnection connection)
	{
		int result;
		using (SecureSqlCommand secureSqlCommand = connection.CreateCommand())
		{
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", storedProcName);
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			secureSqlCommand.Parameters.Add("@name", SqlDbType.NVarChar, 128).Value = property.ToString();
			secureSqlCommand.Parameters.Add("@value", SqlDbType.NVarChar, -1).Value = value ?? DBNull.Value;
			result = secureSqlCommand.ExecuteNonQueryLogged();
		}
		ResetPropertyValueCache();
		return result;
	}

	private void ResetPropertyValueCache()
	{
		m_cachedPropertyValues.Clear();
	}

	private void ReloadHostPropertiesToCache(SecureSqlConnection connection)
	{
		ResetPropertyValueCache();
		using SecureSqlCommand secureSqlCommand = connection.CreateCommand();
		secureSqlCommand.CommandText = SqlString.Format("SELECT {0}, {1} FROM {2}", SqlString.Identifier("PropertyName"), SqlString.Identifier("PropertyValue"), SqlString.QualifiedIdentifier("AccessSystem", "HostProperties"));
		using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
		while (sqlDataReader.Read())
		{
			m_cachedPropertyValues[sqlDataReader["PropertyName"].ToString()] = sqlDataReader["PropertyValue"].ToString();
		}
	}

	internal static string GetPropertyValue(IDictionary<string, string> properties, HostProperty propertyName)
	{
		if (!properties.TryGetValue(propertyName.ToString(), out var value))
		{
			return null;
		}
		return value;
	}
}

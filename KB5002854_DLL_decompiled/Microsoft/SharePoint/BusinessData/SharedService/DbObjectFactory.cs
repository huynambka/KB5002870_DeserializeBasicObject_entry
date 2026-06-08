using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class DbObjectFactory
{
	private static SqlClientPermission sqlPermission = new SqlClientPermission(PermissionState.Unrestricted);

	private static DbObjectFactory value;

	private static object syncRoot = new object();

	private DbAccessProvider dbAccessProvider;

	public static DbObjectFactory Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new DbObjectFactory();
					}
				}
			}
			return value;
		}
	}

	public int MaxVariantStringSize
	{
		get
		{
			if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return 4000;
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
		}
	}

	public int MaxVariantByteArraySize
	{
		get
		{
			if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return 8000;
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
		}
	}

	public string WildcardCharacter
	{
		get
		{
			if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return "%";
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
		}
	}

	public string WildcardEscapeSequence
	{
		get
		{
			if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return "[{0}]";
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
		}
	}

	private DbObjectFactory()
	{
		dbAccessProvider = DbAccessProvider.SqlServer;
	}

	public static List<SPContentDatabase> GetServiceDataDsn(Guid partitionId)
	{
		if (!BdcDatabaseExtension.IsExtensionEnabled(partitionId))
		{
			return null;
		}
		return SPServiceDataMap.GetServiceDataDsn(partitionId, ServiceExtensionType.BDC);
	}

	public static IEnumerable<SPContentDatabase> GetAllServiceDataDsn()
	{
		if (!BdcDatabaseExtension.IsExtensionEnabled())
		{
			yield break;
		}
		foreach (SPContentDatabase item in SPServiceDataMap.GetAllServiceDataDsn(ServiceExtensionType.BDC))
		{
			yield return item;
		}
	}

	public static IEnumerable<SPContentDatabase> GetAllExtensionEnabledDatabases()
	{
		if (!BdcDatabaseExtension.IsExtensionEnabled())
		{
			yield break;
		}
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			foreach (SPContentDatabase contentDb in webApplication.ContentDatabases)
			{
				bool bFound = false;
				try
				{
					if (BdcDatabaseExtension.IsExtensionSchemaProvisioned(contentDb))
					{
						bFound = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7738947u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Failed to check {0}; exception is:\n{1}", contentDb.Name, ex.ToString());
					continue;
				}
				if (bFound)
				{
					yield return contentDb;
				}
			}
		}
	}

	public static SPContentDatabase GetRootContentDatabase()
	{
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			if (!(webApplication != null) || webApplication.IsAdministrationWebApplication)
			{
				continue;
			}
			foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
			{
				if (contentDatabase != null && contentDatabase.Name.StartsWith("RootContent", StringComparison.OrdinalIgnoreCase))
				{
					return contentDatabase;
				}
			}
		}
		return null;
	}

	public IDbConnection CreateProviderConnection(string connectionString)
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return new SqlConnection(connectionString);
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
	}

	public IDbCommand CreateProviderCommand(string commandText, DbSessionWrapper sessionWrapper)
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			string cmdText = ((sessionWrapper == null || string.IsNullOrEmpty(sessionWrapper.DatabaseSchema)) ? commandText : string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}]", new object[2] { sessionWrapper.DatabaseSchema, commandText }));
			SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			return sqlCommand;
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
	}

	public IDbDataParameter CreateProviderDataParameter(string name, DbType type, object value, IDbCommand cmd)
	{
		return CreateProviderDataParameter(name, type, value, ParameterDirection.Input, cmd);
	}

	public IDbDataParameter CreateProviderDataParameter(string name, DbType type, object value, ParameterDirection direction, IDbCommand cmd)
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			SqlParameter sqlParameter = new SqlParameter();
			sqlParameter.ParameterName = name;
			if (type != DbType.Object)
			{
				sqlParameter.DbType = type;
			}
			else
			{
				sqlParameter.SqlDbType = SqlDbType.Variant;
			}
			sqlParameter.Value = ((value != null) ? value : DBNull.Value);
			sqlParameter.Direction = direction;
			cmd.Parameters.Add(sqlParameter);
			return sqlParameter;
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
	}

	public CodeAccessPermission GetProviderCasPermission()
	{
		if (dbAccessProvider.Equals(DbAccessProvider.SqlServer))
		{
			return sqlPermission;
		}
		throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider")));
	}
}

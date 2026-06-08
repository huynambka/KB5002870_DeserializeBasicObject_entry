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

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200387F RID: 14463
	internal class DbObjectFactory
	{
		// Token: 0x06021708 RID: 136968 RVA: 0x00BA2263 File Offset: 0x00BA0463
		private DbObjectFactory()
		{
			this.dbAccessProvider = DbAccessProvider.SqlServer;
		}

		// Token: 0x1700A87F RID: 43135
		// (get) Token: 0x06021709 RID: 136969 RVA: 0x00BA2274 File Offset: 0x00BA0474
		public static DbObjectFactory Value
		{
			get
			{
				if (DbObjectFactory.value == null)
				{
					lock (DbObjectFactory.syncRoot)
					{
						if (DbObjectFactory.value == null)
						{
							DbObjectFactory.value = new DbObjectFactory();
						}
					}
				}
				return DbObjectFactory.value;
			}
		}

		// Token: 0x0602170A RID: 136970 RVA: 0x00BA22CC File Offset: 0x00BA04CC
		public static List<SPContentDatabase> GetServiceDataDsn(Guid partitionId)
		{
			if (!BdcDatabaseExtension.IsExtensionEnabled(partitionId))
			{
				return null;
			}
			return SPServiceDataMap.GetServiceDataDsn(partitionId, ServiceExtensionType.BDC, ServiceExtensionOption.QueryExisting);
		}

		// Token: 0x0602170B RID: 136971 RVA: 0x00BA2464 File Offset: 0x00BA0664
		public static IEnumerable<SPContentDatabase> GetAllServiceDataDsn()
		{
			if (BdcDatabaseExtension.IsExtensionEnabled())
			{
				foreach (SPContentDatabase db in SPServiceDataMap.GetAllServiceDataDsn(ServiceExtensionType.BDC, ServiceExtensionOption.QueryExisting))
				{
					yield return db;
				}
			}
			yield break;
		}

		// Token: 0x0602170C RID: 136972 RVA: 0x00BA2724 File Offset: 0x00BA0924
		public static IEnumerable<SPContentDatabase> GetAllExtensionEnabledDatabases()
		{
			if (BdcDatabaseExtension.IsExtensionEnabled())
			{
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
							ULS.SendTraceTag(7738947U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Failed to check {0}; exception is:\n{1}", new object[]
							{
								contentDb.Name,
								ex.ToString()
							});
							continue;
						}
						if (bFound)
						{
							yield return contentDb;
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x0602170D RID: 136973 RVA: 0x00BA273C File Offset: 0x00BA093C
		public static SPContentDatabase GetRootContentDatabase()
		{
			foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
			{
				if (spwebApplication != null && !spwebApplication.IsAdministrationWebApplication)
				{
					foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
					{
						if (spcontentDatabase != null && spcontentDatabase.Name.StartsWith("RootContent", StringComparison.OrdinalIgnoreCase))
						{
							return spcontentDatabase;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x1700A880 RID: 43136
		// (get) Token: 0x0602170E RID: 136974 RVA: 0x00BA27F4 File Offset: 0x00BA09F4
		public int MaxVariantStringSize
		{
			get
			{
				if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
				{
					return 4000;
				}
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
			}
		}

		// Token: 0x1700A881 RID: 43137
		// (get) Token: 0x0602170F RID: 136975 RVA: 0x00BA2844 File Offset: 0x00BA0A44
		public int MaxVariantByteArraySize
		{
			get
			{
				if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
				{
					return 8000;
				}
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
			}
		}

		// Token: 0x06021710 RID: 136976 RVA: 0x00BA2894 File Offset: 0x00BA0A94
		public IDbConnection CreateProviderConnection(string connectionString)
		{
			if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return new SqlConnection(connectionString);
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
		}

		// Token: 0x06021711 RID: 136977 RVA: 0x00BA28E4 File Offset: 0x00BA0AE4
		public IDbCommand CreateProviderCommand(string commandText, DbSessionWrapper sessionWrapper)
		{
			if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				string text = ((sessionWrapper == null || string.IsNullOrEmpty(sessionWrapper.DatabaseSchema)) ? commandText : string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}]", new object[] { sessionWrapper.DatabaseSchema, commandText }));
				return new SqlCommand(text)
				{
					CommandType = CommandType.StoredProcedure
				};
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
		}

		// Token: 0x06021712 RID: 136978 RVA: 0x00BA2975 File Offset: 0x00BA0B75
		public IDbDataParameter CreateProviderDataParameter(string name, DbType type, object value, IDbCommand cmd)
		{
			return this.CreateProviderDataParameter(name, type, value, ParameterDirection.Input, cmd);
		}

		// Token: 0x06021713 RID: 136979 RVA: 0x00BA2984 File Offset: 0x00BA0B84
		public IDbDataParameter CreateProviderDataParameter(string name, DbType type, object value, ParameterDirection direction, IDbCommand cmd)
		{
			if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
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
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
		}

		// Token: 0x06021714 RID: 136980 RVA: 0x00BA2A1C File Offset: 0x00BA0C1C
		public CodeAccessPermission GetProviderCasPermission()
		{
			if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
			{
				return DbObjectFactory.sqlPermission;
			}
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
		}

		// Token: 0x1700A882 RID: 43138
		// (get) Token: 0x06021715 RID: 136981 RVA: 0x00BA2A6C File Offset: 0x00BA0C6C
		public string WildcardCharacter
		{
			get
			{
				if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
				{
					return "%";
				}
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
			}
		}

		// Token: 0x1700A883 RID: 43139
		// (get) Token: 0x06021716 RID: 136982 RVA: 0x00BA2ABC File Offset: 0x00BA0CBC
		public string WildcardEscapeSequence
		{
			get
			{
				if (this.dbAccessProvider.Equals(DbAccessProvider.SqlServer))
				{
					return "[{0}]";
				}
				throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_UnknownDbAccessProvider"), new object[0]));
			}
		}

		// Token: 0x0401B01E RID: 110622
		private static SqlClientPermission sqlPermission = new SqlClientPermission(PermissionState.Unrestricted);

		// Token: 0x0401B01F RID: 110623
		private static DbObjectFactory value;

		// Token: 0x0401B020 RID: 110624
		private static object syncRoot = new object();

		// Token: 0x0401B021 RID: 110625
		private DbAccessProvider dbAccessProvider;
	}
}

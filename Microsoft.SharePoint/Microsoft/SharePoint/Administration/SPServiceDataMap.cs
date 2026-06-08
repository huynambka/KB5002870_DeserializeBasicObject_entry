using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009C6 RID: 2502
	public sealed class SPServiceDataMap
	{
		// Token: 0x17001D59 RID: 7513
		// (get) Token: 0x06006777 RID: 26487 RVA: 0x0030C850 File Offset: 0x0030AA50
		private static SPConfigurationDatabase ConfigurationDatabase
		{
			get
			{
				return SPConfigurationDatabase.Local;
			}
		}

		// Token: 0x06006778 RID: 26488 RVA: 0x0030C857 File Offset: 0x0030AA57
		private static bool ExtensionIndexHasDefaultDatabase(int index)
		{
			return SPServiceDataMap.ExtensionIndexContainsType(index, ServiceExtensionType.DefaultDatabase);
		}

		// Token: 0x06006779 RID: 26489 RVA: 0x0030C860 File Offset: 0x0030AA60
		internal static int ExtensionIndexAddDefaultDatabase(int index)
		{
			return SPServiceDataMap.ExtensionIndexFromType(index, ServiceExtensionType.DefaultDatabase);
		}

		// Token: 0x0600677A RID: 26490 RVA: 0x0030C86C File Offset: 0x0030AA6C
		internal static SPContentDatabaseExtension GetExtensionFromServiceType(SPContentDatabase contentDatabase, ServiceExtensionType serviceType)
		{
			if (contentDatabase == null)
			{
				throw new ArgumentNullException("contentDatabase");
			}
			SPContentDatabaseExtensionCollection databaseExtensions = contentDatabase.DatabaseExtensions;
			if (databaseExtensions != null)
			{
				foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)databaseExtensions))
				{
					if (SPServiceDataMap.ObjectTypeMatchServiceType(spcontentDatabaseExtension, serviceType))
					{
						ULS.SendTraceTag(5309528U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found extension of type '{0}' for service type '{1}' in content database '{2}'", new object[]
						{
							spcontentDatabaseExtension.GetType().FullName,
							serviceType,
							contentDatabase.DisplayName
						});
						return spcontentDatabaseExtension;
					}
				}
			}
			ULS.SendTraceTag(5309529U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Could not find extension for service type '{0}' in content database '{1}'", new object[] { serviceType, contentDatabase.DisplayName });
			return null;
		}

		// Token: 0x0600677B RID: 26491 RVA: 0x0030C954 File Offset: 0x0030AB54
		private static int ExtensionIndexFromType(int index, ServiceExtensionType type)
		{
			return index | (int)type;
		}

		// Token: 0x0600677C RID: 26492 RVA: 0x0030C95C File Offset: 0x0030AB5C
		private static int ExtensionIndexFromTypes(List<ServiceExtensionType> types)
		{
			int num = 0;
			foreach (ServiceExtensionType serviceExtensionType in types)
			{
				num = SPServiceDataMap.ExtensionIndexFromType(num, serviceExtensionType);
			}
			return num;
		}

		// Token: 0x0600677D RID: 26493 RVA: 0x0030C9B0 File Offset: 0x0030ABB0
		private static bool ExtensionIndexContainsType(int index, ServiceExtensionType type)
		{
			return (index & (int)type) == (int)type;
		}

		// Token: 0x0600677E RID: 26494 RVA: 0x0030C9B8 File Offset: 0x0030ABB8
		private static List<ServiceExtensionType> ExtensionTypesFromIndex(int index)
		{
			List<ServiceExtensionType> list = new List<ServiceExtensionType>();
			foreach (object obj in Enum.GetValues(typeof(ServiceExtensionType)))
			{
				ServiceExtensionType serviceExtensionType = (ServiceExtensionType)obj;
				if (SPServiceDataMap.ExtensionIndexContainsType(index, serviceExtensionType))
				{
					list.Add(serviceExtensionType);
				}
			}
			return list;
		}

		// Token: 0x0600677F RID: 26495 RVA: 0x0030CA2C File Offset: 0x0030AC2C
		private static bool ObjectTypeMatchServiceType(SPContentDatabaseExtension ex, ServiceExtensionType servicetype)
		{
			string text = ex.GetType().ToString();
			if (servicetype <= ServiceExtensionType.BDC)
			{
				switch (servicetype)
				{
				case ServiceExtensionType.Project:
					return text == "Microsoft.Office.Project.Server.Database.Extension.ProjectDatabaseExtension";
				case (ServiceExtensionType)3:
					break;
				case ServiceExtensionType.UserProfile:
					return text == "Microsoft.Office.Server.ProfileDatabaseExtension";
				default:
					if (servicetype == ServiceExtensionType.BDC)
					{
						return text == "Microsoft.SharePoint.BusinessData.SharedService.BdcDatabaseExtension";
					}
					break;
				}
			}
			else
			{
				if (servicetype == ServiceExtensionType.Securityobjects)
				{
					return text == "Microsoft.Office.SecureStoreService.Server.SecureStoreServiceDatabaseExtension";
				}
				if (servicetype == ServiceExtensionType.AppManagement)
				{
					return text == "Microsoft.SharePoint.Administration.SPAppManagementExtension";
				}
				if (servicetype == ServiceExtensionType.SPSearch)
				{
					return text == "Microsoft.SharePoint.Administration.SPSearchDatabaseExtension";
				}
			}
			return false;
		}

		// Token: 0x06006780 RID: 26496 RVA: 0x0030CAC8 File Offset: 0x0030ACC8
		private static string GetKey(Guid siteSubscriptionId, ServiceExtensionType servicetype)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
			{
				siteSubscriptionId,
				servicetype.ToString()
			});
		}

		// Token: 0x06006781 RID: 26497 RVA: 0x0030CB04 File Offset: 0x0030AD04
		internal static void InvalidateInMemCache(Guid siteSubscriptionId)
		{
			string text = siteSubscriptionId.ToString();
			List<string> list = new List<string>();
			foreach (string text2 in SPServiceDataMap.g_cacheServiceDsn.Keys)
			{
				if (text2.StartsWith(text))
				{
					list.Add(text2);
				}
			}
			foreach (string text3 in list)
			{
				SPServiceDataMap.g_cacheServiceDsn.Invalidate(text3);
			}
		}

		// Token: 0x06006782 RID: 26498 RVA: 0x0030CBA4 File Offset: 0x0030ADA4
		internal static void FlushInMemCache()
		{
			SPServiceDataMap.g_cacheServiceDsn.Clear();
		}

		// Token: 0x06006783 RID: 26499 RVA: 0x0030CBB0 File Offset: 0x0030ADB0
		private static List<SPContentDatabase> GetFromInMemCache(Guid siteSubscriptionId, ServiceExtensionType servicetype)
		{
			string key = SPServiceDataMap.GetKey(siteSubscriptionId, servicetype);
			SPServiceDataMap.TenantServiceDataEntry tenantServiceDataEntry = SPServiceDataMap.g_cacheServiceDsn[key];
			if (tenantServiceDataEntry != null)
			{
				if ((DateTime.Now - tenantServiceDataEntry.TimeStamp).TotalSeconds <= (double)SPServiceDataMap.g_ServiceDsnCacheTTLSeconds)
				{
					return tenantServiceDataEntry.Databases;
				}
				SPServiceDataMap.g_cacheServiceDsn[key] = null;
			}
			return null;
		}

		// Token: 0x06006784 RID: 26500 RVA: 0x0030CC0C File Offset: 0x0030AE0C
		private static void RefreshInMemCache(Guid siteSubscriptionId, ServiceExtensionType servicetype, SPContentDatabase database)
		{
			SPServiceDataMap.RefreshInMemCache(siteSubscriptionId, servicetype, new List<SPContentDatabase> { database });
		}

		// Token: 0x06006785 RID: 26501 RVA: 0x0030CC30 File Offset: 0x0030AE30
		private static void RefreshInMemCache(Guid siteSubscriptionId, ServiceExtensionType servicetype, List<SPContentDatabase> databases)
		{
			string key = SPServiceDataMap.GetKey(siteSubscriptionId, servicetype);
			SPServiceDataMap.TenantServiceDataEntry tenantServiceDataEntry = new SPServiceDataMap.TenantServiceDataEntry(databases);
			SPServiceDataMap.g_cacheServiceDsn[key] = tenantServiceDataEntry;
		}

		// Token: 0x06006786 RID: 26502 RVA: 0x0030CC58 File Offset: 0x0030AE58
		private static Dictionary<int, string> EnsureServiceTypeToColumnDict()
		{
			if (SPServiceDataMap.s_dictServiceTypeToColumn == null)
			{
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				dictionary[2] = "Project";
				dictionary[4] = "UserProfile";
				dictionary[8] = "SiteSubscription";
				dictionary[16] = "BDC";
				dictionary[32] = "SecureStore";
				dictionary[64] = "Taxonomy";
				dictionary[128] = "AppManagement";
				dictionary[256] = "SPSearch";
				Interlocked.CompareExchange<Dictionary<int, string>>(ref SPServiceDataMap.s_dictServiceTypeToColumn, dictionary, null);
			}
			return SPServiceDataMap.s_dictServiceTypeToColumn;
		}

		// Token: 0x06006787 RID: 26503 RVA: 0x0030CCF0 File Offset: 0x0030AEF0
		private static string GlobalSchemaUpdateClauseFromServiceType(ServiceExtensionType serviceExtensionType, SubscriptionMapFlags flags, bool set)
		{
			string text = null;
			Dictionary<int, string> dictionary = SPServiceDataMap.EnsureServiceTypeToColumnDict();
			bool flag = false;
			foreach (object obj in Enum.GetValues(typeof(ServiceExtensionType)))
			{
				ServiceExtensionType serviceExtensionType2 = (ServiceExtensionType)obj;
				if (dictionary.ContainsKey((int)serviceExtensionType2) && (serviceExtensionType2 & serviceExtensionType) != (ServiceExtensionType)0)
				{
					if (flag)
					{
						text += ", ";
					}
					else
					{
						flag = true;
					}
					if (set)
					{
						text += string.Format(CultureInfo.InvariantCulture, "{0} = CASE WHEN {0} IS NULL THEN ({1}) ELSE {0} | ({1}) END", new object[]
						{
							dictionary[(int)serviceExtensionType2],
							(int)flags
						});
					}
					else
					{
						text += string.Format(CultureInfo.InvariantCulture, "{0} = {0} & ~({1})", new object[]
						{
							dictionary[(int)serviceExtensionType2],
							(int)flags
						});
					}
				}
			}
			return text;
		}

		// Token: 0x06006788 RID: 26504 RVA: 0x0030CDFC File Offset: 0x0030AFFC
		private static string GlobalSchemaColumnsFromServiceType(ServiceExtensionType serviceExtensionType)
		{
			string text = null;
			Dictionary<int, string> dictionary = SPServiceDataMap.EnsureServiceTypeToColumnDict();
			bool flag = false;
			foreach (object obj in Enum.GetValues(typeof(ServiceExtensionType)))
			{
				ServiceExtensionType serviceExtensionType2 = (ServiceExtensionType)obj;
				if (dictionary.ContainsKey((int)serviceExtensionType2) && (serviceExtensionType2 & serviceExtensionType) != (ServiceExtensionType)0)
				{
					if (flag)
					{
						text += ", ";
					}
					else
					{
						flag = true;
					}
					text += dictionary[(int)serviceExtensionType2];
				}
			}
			return text;
		}

		// Token: 0x06006789 RID: 26505 RVA: 0x0030CE98 File Offset: 0x0030B098
		private static int ExtensionMapValueFromSubscriptionMapValue(int project, int bdc, int secureStore, int appManagement, int userProfile, int taxonomy, int sitesubscription, int spSearch)
		{
			int num = 0;
			if ((project & 1) != 0)
			{
				num |= 2;
			}
			if ((bdc & 1) != 0)
			{
				num |= 16;
			}
			if ((secureStore & 1) != 0)
			{
				num |= 32;
			}
			if ((appManagement & 1) != 0)
			{
				num |= 128;
			}
			if ((userProfile & 1) != 0)
			{
				num |= 4;
			}
			if ((taxonomy & 1) != 0)
			{
				num |= 64;
			}
			if ((sitesubscription & 1) != 0)
			{
				num |= 8;
			}
			if ((spSearch & 1) != 0)
			{
				num |= 256;
			}
			return num;
		}

		// Token: 0x0600678A RID: 26506 RVA: 0x0030CF00 File Offset: 0x0030B100
		internal static void SetSubscriptionMap(SqlSession sqlSession, Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SubscriptionMapFlags flags)
		{
			string text = string.Format(CultureInfo.InvariantCulture, SPServiceDsnSqlstr.SetSubscriptionMap, new object[]
			{
				SPServiceDataMap.GlobalSchemaUpdateClauseFromServiceType(serviceExtensionType, flags, true),
				SPServiceDataMap.GlobalSchemaColumnsFromServiceType(serviceExtensionType)
			});
			try
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetQuery(text);
					spsqlCommand.Parameters.AddWithValue("@SubscriptionId", siteSubscriptionId);
					spsqlCommand.Parameters.AddWithValue("@Flags", (int)flags);
					sqlSession.ExecuteNonQuery(spsqlCommand);
					ULS.SendTraceTag(6571351U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SUCCESS: SetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}]", new object[]
					{
						sqlSession.ConnectionString,
						serviceExtensionType.ToString(),
						siteSubscriptionId,
						flags.ToString()
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5611738U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling SetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}] query [{4}]: {5}", new object[]
				{
					sqlSession.ConnectionString,
					serviceExtensionType.ToString(),
					siteSubscriptionId,
					flags.ToString(),
					text,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x0600678B RID: 26507 RVA: 0x0030D064 File Offset: 0x0030B264
		internal static void ResetSubscriptionMap(SqlSession sqlSession, Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SubscriptionMapFlags flags)
		{
			try
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, SPServiceDsnSqlstr.ResetSubscriptionMap, new object[] { SPServiceDataMap.GlobalSchemaUpdateClauseFromServiceType(serviceExtensionType, flags, false) }));
					spsqlCommand.Parameters.AddWithValue("@SubscriptionId", siteSubscriptionId);
					sqlSession.ExecuteNonQuery(spsqlCommand);
				}
				ULS.SendTraceTag(6571352U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SUCCESS: ResetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}]", new object[]
				{
					sqlSession.ConnectionString,
					serviceExtensionType.ToString(),
					siteSubscriptionId,
					flags.ToString()
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5611739U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling ResetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}]: {4}", new object[]
				{
					sqlSession.ConnectionString,
					serviceExtensionType.ToString(),
					siteSubscriptionId,
					flags.ToString(),
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x0600678C RID: 26508 RVA: 0x0030D198 File Offset: 0x0030B398
		internal static bool GetSubscriptionMap(SqlSession sqlSession, Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SubscriptionMapFlags flags)
		{
			bool flag = false;
			try
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, SPServiceDsnSqlstr.GetSubscriptionMap, new object[] { SPServiceDataMap.GlobalSchemaColumnsFromServiceType(serviceExtensionType) }));
					spsqlCommand.Parameters.AddWithValue("@SubscriptionId", siteSubscriptionId);
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							int @int = sqlDataReader.GetInt32(0);
							flag = (@int & (int)flags) == (int)flags;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5611740U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling GetSubscriptionMap on content database [{0}] extention [{1}] sub [{2}] flags [{3}]: {4}", new object[]
				{
					sqlSession.ConnectionString,
					serviceExtensionType.ToString(),
					siteSubscriptionId,
					flags.ToString(),
					ex.ToString()
				});
				throw;
			}
			return flag;
		}

		// Token: 0x0600678D RID: 26509 RVA: 0x0030D2B8 File Offset: 0x0030B4B8
		internal static int GetExtensionMapFromGlobalSchema(SqlSession sqlSession, Dictionary<Guid, int> dict)
		{
			int num = 0;
			try
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetQuery(SPServiceDsnSqlstr.GetExtensionMapFromGlobalSchema);
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = sqlDataReader.GetGuid(0);
							int num2 = (sqlDataReader.IsDBNull(1) ? 0 : sqlDataReader.GetInt32(1));
							int num3 = (sqlDataReader.IsDBNull(2) ? 0 : sqlDataReader.GetInt32(2));
							int num4 = (sqlDataReader.IsDBNull(3) ? 0 : sqlDataReader.GetInt32(3));
							int num5 = (sqlDataReader.IsDBNull(4) ? 0 : sqlDataReader.GetInt32(4));
							int num6 = (sqlDataReader.IsDBNull(5) ? 0 : sqlDataReader.GetInt32(5));
							int num7 = (sqlDataReader.IsDBNull(6) ? 0 : sqlDataReader.GetInt32(6));
							int num8 = (sqlDataReader.IsDBNull(7) ? 0 : sqlDataReader.GetInt32(7));
							int num9 = (sqlDataReader.IsDBNull(8) ? 0 : sqlDataReader.GetInt32(8));
							int num10 = SPServiceDataMap.ExtensionMapValueFromSubscriptionMapValue(num2, num3, num4, num5, num6, num7, num8, num9);
							dict[guid] = num10;
							num |= num10;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5611741U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Error calling GetExtensionMapFromGlobalSchema on content database [{0}] : {1}", new object[]
				{
					sqlSession.ConnectionString,
					ex.ToString()
				});
				throw;
			}
			return num;
		}

		// Token: 0x0600678E RID: 26510 RVA: 0x0030D46C File Offset: 0x0030B66C
		public static List<Guid> GetServiceDataSubscription(ServiceExtensionType servicetype, SPContentDatabase db)
		{
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			SPServiceDataMap.GetExtensionMapFromGlobalSchema(db.SqlSession, dictionary);
			List<Guid> list = new List<Guid>();
			foreach (KeyValuePair<Guid, int> keyValuePair in dictionary)
			{
				if (SPServiceDataMap.ExtensionIndexContainsType(keyValuePair.Value, servicetype))
				{
					list.Add(keyValuePair.Key);
				}
			}
			return list;
		}

		// Token: 0x0600678F RID: 26511 RVA: 0x0030D4EC File Offset: 0x0030B6EC
		public static void SetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db)
		{
			SPServiceDataMap.SetServiceDataDsn(siteSubscriptionId, serviceExtensionType, db, false);
		}

		// Token: 0x06006790 RID: 26512 RVA: 0x0030D4F8 File Offset: 0x0030B6F8
		internal static void SetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db, bool skipContentDatabaseUpdate)
		{
			ULS.SendTraceTag(6571353U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SetServiceDataDsn called with site subscription [{0}] extention [{1}] and database [{2}]", new object[]
			{
				siteSubscriptionId,
				serviceExtensionType.ToString(),
				db.ToString()
			});
			int num = SPServiceDataMap.ExtensionIndexFromType(0, serviceExtensionType);
			ISPSiteLookupProviderExtensionMap ispsiteLookupProviderExtensionMap = SPServiceDataMap.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
			List<SPContentDatabase> serviceDataDsn = SPServiceDataMap.GetServiceDataDsn(siteSubscriptionId, serviceExtensionType, ServiceExtensionOption.NoCache);
			if (serviceDataDsn != null && serviceDataDsn.Count > 0)
			{
				bool flag = false;
				foreach (SPContentDatabase spcontentDatabase in serviceDataDsn)
				{
					if (spcontentDatabase.Id == db.Id)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					string text = string.Format("Site Subscription [{0}] already has service data type [{1}] stored in a database different than [{2}]", siteSubscriptionId, serviceExtensionType, db.Id);
					throw new InvalidOperationException(text);
				}
			}
			if (!skipContentDatabaseUpdate)
			{
				SPServiceDataMap.SetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.AddData);
			}
			ispsiteLookupProviderExtensionMap.SetExtensionMap(siteSubscriptionId, db.Id, num);
			SPServiceDataMap.RefreshInMemCache(siteSubscriptionId, serviceExtensionType, db);
		}

		// Token: 0x06006791 RID: 26513 RVA: 0x0030D620 File Offset: 0x0030B820
		internal static void ResetDsnAndDeleteServiceData(Guid siteSubscriptionId)
		{
			ULS.SendTraceTag(7868810U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering ResetServiceData for subid [{0}]", new object[] { siteSubscriptionId });
			ISPSiteLookupProviderExtensionMap ispsiteLookupProviderExtensionMap = SPServiceDataMap.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
			Dictionary<Guid, int> extensionMap = ispsiteLookupProviderExtensionMap.GetExtensionMap(siteSubscriptionId);
			if (extensionMap != null)
			{
				foreach (KeyValuePair<Guid, int> keyValuePair in extensionMap)
				{
					SPContentDatabase contentDatabase = SPServiceDsnObjectProvider.GetContentDatabase(keyValuePair.Key);
					if (contentDatabase == null)
					{
						ULS.SendTraceTag(7868811U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Content database [{0}] does not exist. Most likely the clean up on detach was not done properly.", new object[] { keyValuePair.Key });
					}
					else
					{
						contentDatabase.RemoveOneSubscriptionMap(siteSubscriptionId);
						SPServiceDataMap.ResetServiceDataDsn(siteSubscriptionId, ServiceExtensionType.All, contentDatabase);
					}
				}
			}
			ULS.SendTraceTag(7868812U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Leaving ResetServiceData for subid [{0}]", new object[] { siteSubscriptionId });
		}

		// Token: 0x06006792 RID: 26514 RVA: 0x0030D738 File Offset: 0x0030B938
		public static void ResetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db)
		{
			ULS.SendTraceTag(7868813U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering ResetServiceData for subid [{0}], database [{1}]", new object[] { siteSubscriptionId, db });
			int num = SPServiceDataMap.ExtensionIndexFromType(0, serviceExtensionType);
			ISPSiteLookupProviderExtensionMap ispsiteLookupProviderExtensionMap = SPServiceDataMap.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
			SPServiceDataMap.ResetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.AddData);
			ispsiteLookupProviderExtensionMap.ResetExtensionMap(siteSubscriptionId, db.Id, num);
			ULS.SendTraceTag(7868814U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Leaving ResetServiceData for subid [{0}], database [{1}]", new object[] { siteSubscriptionId, db });
			SPServiceDataMap.InvalidateInMemCache(siteSubscriptionId);
		}

		// Token: 0x06006793 RID: 26515 RVA: 0x0030D7D5 File Offset: 0x0030B9D5
		public static void SetServiceDataLock(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db, bool setLock)
		{
			if (setLock)
			{
				SPServiceDataMap.SetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.Lock);
				return;
			}
			SPServiceDataMap.ResetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.Lock);
		}

		// Token: 0x06006794 RID: 26516 RVA: 0x0030D7F7 File Offset: 0x0030B9F7
		public static bool GetServiceDataLock(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, SPContentDatabase db)
		{
			return SPServiceDataMap.GetSubscriptionMap(db.SqlSession, siteSubscriptionId, serviceExtensionType, SubscriptionMapFlags.Lock);
		}

		// Token: 0x06006795 RID: 26517 RVA: 0x0030D808 File Offset: 0x0030BA08
		public static void SetServiceDataLock(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType, bool setLock)
		{
			List<SPContentDatabase> serviceDataDsn = SPServiceDataMap.GetServiceDataDsn(siteSubscriptionId, serviceExtensionType, ServiceExtensionOption.NoCache);
			foreach (SPContentDatabase spcontentDatabase in serviceDataDsn)
			{
				SPServiceDataMap.SetServiceDataLock(siteSubscriptionId, serviceExtensionType, spcontentDatabase, setLock);
			}
		}

		// Token: 0x06006796 RID: 26518 RVA: 0x0030D864 File Offset: 0x0030BA64
		public static bool GetServiceDataLock(Guid siteSubscriptionId, ServiceExtensionType serviceExtensionType)
		{
			List<SPContentDatabase> serviceDataDsn = SPServiceDataMap.GetServiceDataDsn(siteSubscriptionId, serviceExtensionType, ServiceExtensionOption.NoCache);
			bool? flag = null;
			foreach (SPContentDatabase spcontentDatabase in serviceDataDsn)
			{
				bool serviceDataLock = SPServiceDataMap.GetServiceDataLock(siteSubscriptionId, serviceExtensionType, spcontentDatabase);
				if (flag == null)
				{
					flag = new bool?(serviceDataLock);
				}
				else if (flag != serviceDataLock)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Inconsistent lock state for subscription [{0}]", new object[] { siteSubscriptionId }));
				}
			}
			if (flag == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "No lock state found for subscription [{0}]", new object[] { siteSubscriptionId }));
			}
			return flag == true;
		}

		// Token: 0x06006797 RID: 26519 RVA: 0x0030D970 File Offset: 0x0030BB70
		public static List<SPContentDatabase> GetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType servicetype, ServiceExtensionOption option = ServiceExtensionOption.QueryExisting)
		{
			SPExtensionMapCacheType spextensionMapCacheType;
			return SPServiceDataMap.GetServiceDataDsn(siteSubscriptionId, servicetype, option, out spextensionMapCacheType);
		}

		// Token: 0x06006798 RID: 26520 RVA: 0x0030D988 File Offset: 0x0030BB88
		internal static List<SPContentDatabase> GetServiceDataDsn(Guid siteSubscriptionId, ServiceExtensionType servicetype, ServiceExtensionOption option, out SPExtensionMapCacheType cacheType)
		{
			List<SPContentDatabase> list = null;
			Guid guid = Guid.Empty;
			Dictionary<Guid, int> dictionary = null;
			bool isFileSystemCacheEnabled = SPExtensionMapCache.Local.IsFileSystemCacheEnabled;
			ISPSiteLookupProviderExtensionMap ispsiteLookupProviderExtensionMap = SPServiceDataMap.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
			cacheType = SPExtensionMapCacheType.Miss;
			if ((option & ServiceExtensionOption.NoCache) == ServiceExtensionOption.QueryExisting)
			{
				ULS.SendTraceTag(5611742U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Entering GetServiceDataDsn for subid [{0}], extension [{1}]", new object[]
				{
					siteSubscriptionId,
					servicetype.ToString()
				});
				list = SPServiceDataMap.GetFromInMemCache(siteSubscriptionId, servicetype);
				cacheType = SPExtensionMapCacheType.InMemory;
				if (list == null && isFileSystemCacheEnabled)
				{
					dictionary = SPExtensionMapCache.Local.GetFromCache(siteSubscriptionId);
					cacheType = SPExtensionMapCacheType.FileSystem;
					if (dictionary != null)
					{
						ULS.SendTraceTag(7868815U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetServiceDataDsn for subid [{0}], extension [{1}] returned from file system cache", new object[]
						{
							siteSubscriptionId,
							servicetype.ToString()
						});
					}
				}
			}
			else
			{
				ULS.SendTraceTag(7903364U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering GetServiceDataDsn for subid [{0}], extension [{1}] with NO CACHE option", new object[]
				{
					siteSubscriptionId,
					servicetype.ToString()
				});
			}
			if (list == null && (dictionary == null || dictionary.Count == 0))
			{
				dictionary = ispsiteLookupProviderExtensionMap.GetExtensionMap(siteSubscriptionId);
				cacheType = SPExtensionMapCacheType.Database;
			}
			if (dictionary != null)
			{
				int count = dictionary.Count;
				list = new List<SPContentDatabase>();
				foreach (KeyValuePair<Guid, int> keyValuePair in dictionary)
				{
					SPContentDatabase contentDatabase = SPServiceDsnObjectProvider.GetContentDatabase(keyValuePair.Key);
					if (contentDatabase == null)
					{
						ULS.SendTraceTag(4542621U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Content database [{0}] does not exist. Most likely the clean up on detach was not done properly.", new object[] { keyValuePair.Key });
					}
					else
					{
						if (SPServiceDataMap.ExtensionIndexHasDefaultDatabase(keyValuePair.Value))
						{
							guid = keyValuePair.Key;
						}
						if (SPServiceDataMap.ExtensionIndexContainsType(keyValuePair.Value, servicetype))
						{
							SPContentDatabaseExtensionCollection databaseExtensions = contentDatabase.DatabaseExtensions;
							bool flag = false;
							if ((option & ServiceExtensionOption.TypeVerification) != ServiceExtensionOption.QueryExisting)
							{
								if (databaseExtensions != null)
								{
									foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)databaseExtensions))
									{
										if (SPServiceDataMap.ObjectTypeMatchServiceType(spcontentDatabaseExtension, servicetype))
										{
											ULS.SendTraceTag(5611743U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetServiceDataDsn found a match for subid [{0}], extension [{1}] in database [{2}]", new object[]
											{
												siteSubscriptionId,
												servicetype.ToString(),
												spcontentDatabaseExtension.ToString()
											});
											flag = true;
											break;
										}
									}
								}
								if (!flag)
								{
									throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Content database [{0}] contains service type [{1}] according to the extension map. But the class is not properly registered", new object[] { contentDatabase.DisplayName, servicetype }));
								}
							}
							list.Add(contentDatabase);
						}
					}
				}
				if (list.Count > 0)
				{
					SPServiceDataMap.RefreshInMemCache(siteSubscriptionId, servicetype, list);
				}
			}
			if ((option & ServiceExtensionOption.CreateIsolate) != ServiceExtensionOption.QueryExisting)
			{
				throw new InvalidOperationException("Not currently supported. the caller must create the db and call SetTenantServiceDataDsn");
			}
			if ((option & ServiceExtensionOption.CreateNew) != ServiceExtensionOption.QueryExisting)
			{
				if (list.Count > 0)
				{
					throw new InvalidOperationException("This service data type already exists. Do not support create multiple isolated db. the caller must create the db and call SetTenantServiceDataDsn");
				}
				if (guid == Guid.Empty)
				{
					guid = ispsiteLookupProviderExtensionMap.GetDefaultExtensionDataHost(siteSubscriptionId);
					if (guid == Guid.Empty)
					{
						throw new InvalidOperationException("The extension map does not contain a default database id");
					}
				}
				SPContentDatabase contentDatabase2 = SPServiceDsnObjectProvider.GetContentDatabase(guid);
				if (contentDatabase2 != null)
				{
					list.Add(contentDatabase2);
				}
			}
			return list;
		}

		// Token: 0x06006799 RID: 26521 RVA: 0x0030E0CC File Offset: 0x0030C2CC
		public static IEnumerable<SPContentDatabase> GetAllServiceDataDsn(ServiceExtensionType servicetype, ServiceExtensionOption option = ServiceExtensionOption.QueryExisting)
		{
			ISPSiteLookupProviderExtensionMap provider = SPServiceDataMap.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderExtensionMap;
			ULS.SendTraceTag(5611744U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Entering GetAllServiceDataDsn for extension [{0}]", new object[] { servicetype.ToString() });
			int index = SPServiceDataMap.ExtensionIndexFromType(0, servicetype);
			Dictionary<Guid, int> extensionmap = provider.GetAllExtensionMap(index);
			foreach (KeyValuePair<Guid, int> kv in extensionmap)
			{
				KeyValuePair<Guid, int> keyValuePair = kv;
				SPContentDatabase contentDatabase = SPServiceDsnObjectProvider.GetContentDatabase(keyValuePair.Key);
				bool foundMatch = false;
				if (contentDatabase == null)
				{
					uint num = 4542622U;
					ULSCatBase msoulscat_WSS_Database = ULSCat.msoulscat_WSS_Database;
					ULSTraceLevel ulstraceLevel = ULSTraceLevel.Medium;
					string text = "Content database [{0}] does not exist. Most likely the clean up on detach was not done properly.";
					object[] array = new object[1];
					object[] array2 = array;
					int num2 = 0;
					KeyValuePair<Guid, int> keyValuePair2 = kv;
					array2[num2] = keyValuePair2.Key;
					ULS.SendTraceTag(num, msoulscat_WSS_Database, ulstraceLevel, text, array);
				}
				else
				{
					KeyValuePair<Guid, int> keyValuePair3 = kv;
					if (!SPServiceDataMap.ExtensionIndexContainsType(keyValuePair3.Value, servicetype))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Content database [{0}] does not contains service type [{1}]", new object[] { contentDatabase.DisplayName, servicetype }));
					}
					if ((option & ServiceExtensionOption.TypeVerification) != ServiceExtensionOption.QueryExisting)
					{
						SPContentDatabaseExtensionCollection databaseExtensions = contentDatabase.DatabaseExtensions;
						if (databaseExtensions != null)
						{
							foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)databaseExtensions))
							{
								if (SPServiceDataMap.ObjectTypeMatchServiceType(spcontentDatabaseExtension, servicetype))
								{
									ULS.SendTraceTag(5611745U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "GetAllServiceDataDsn found a match for extension [{0}] in database [{1}]", new object[]
									{
										servicetype.ToString(),
										spcontentDatabaseExtension.ToString()
									});
									foundMatch = true;
									break;
								}
							}
						}
						if (!foundMatch)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Content database [{0}] contains service type [{1}] according to the extension map. But the class is not properly registered", new object[] { contentDatabase.DisplayName, servicetype }));
						}
					}
					yield return contentDatabase;
				}
			}
			yield break;
		}

		// Token: 0x04003D96 RID: 15766
		private static SPVolatileCache<string, SPServiceDataMap.TenantServiceDataEntry> g_cacheServiceDsn = new SPVolatileCache<string, SPServiceDataMap.TenantServiceDataEntry>();

		// Token: 0x04003D97 RID: 15767
		private static int g_ServiceDsnCacheTTLSeconds = 60;

		// Token: 0x04003D98 RID: 15768
		private static Dictionary<int, string> s_dictServiceTypeToColumn = null;

		// Token: 0x020009C7 RID: 2503
		private class TenantServiceDataEntry
		{
			// Token: 0x17001D5A RID: 7514
			// (get) Token: 0x0600679C RID: 26524 RVA: 0x0030E111 File Offset: 0x0030C311
			// (set) Token: 0x0600679D RID: 26525 RVA: 0x0030E119 File Offset: 0x0030C319
			public DateTime TimeStamp { get; set; }

			// Token: 0x17001D5B RID: 7515
			// (get) Token: 0x0600679E RID: 26526 RVA: 0x0030E122 File Offset: 0x0030C322
			// (set) Token: 0x0600679F RID: 26527 RVA: 0x0030E12A File Offset: 0x0030C32A
			public List<SPContentDatabase> Databases { get; set; }

			// Token: 0x060067A0 RID: 26528 RVA: 0x0030E133 File Offset: 0x0030C333
			public TenantServiceDataEntry(List<SPContentDatabase> databases)
			{
				this.TimeStamp = DateTime.Now;
				this.Databases = databases;
			}
		}
	}
}

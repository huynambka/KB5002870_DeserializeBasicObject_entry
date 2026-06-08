using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.ServiceModel;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x0200389C RID: 14492
	[Guid("daf07d10-0947-4b74-9efd-9abfb40b8da5")]
	[IisWebServiceApplicationProxyBackupBehavior]
	internal class AppManagementServiceApplicationProxy : SPServiceApplicationProxyBase<IAppManagementServiceApplication>, ISPScaleOutDatabaseMapProvider
	{
		// Token: 0x060218E3 RID: 137443 RVA: 0x00BB3988 File Offset: 0x00BB1B88
		public AppManagementServiceApplicationProxy()
		{
		}

		// Token: 0x060218E4 RID: 137444 RVA: 0x00BB3990 File Offset: 0x00BB1B90
		internal AppManagementServiceApplicationProxy(string name, AppManagementServiceProxy serviceProxy, Uri serviceApplicationAddress, SPPartitionOptions partitionOptions)
			: base(name, serviceProxy, serviceApplicationAddress)
		{
			this.m_loadBalancer = new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
			base.Properties["Microsoft.SharePoint.Utilities.SPPartitionOptions"] = partitionOptions;
		}

		// Token: 0x1700A8CC RID: 43212
		// (get) Token: 0x060218E5 RID: 137445 RVA: 0x00BB39BE File Offset: 0x00BB1BBE
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationProxyTypeName", new object[0]);
			}
		}

		// Token: 0x1700A8CD RID: 43213
		// (get) Token: 0x060218E6 RID: 137446 RVA: 0x00BB39D5 File Offset: 0x00BB1BD5
		protected override SPRoundRobinServiceLoadBalancer LoadBalancer
		{
			get
			{
				return this.m_loadBalancer;
			}
		}

		// Token: 0x1700A8CE RID: 43214
		// (get) Token: 0x060218E7 RID: 137447 RVA: 0x00BB39E0 File Offset: 0x00BB1BE0
		protected int PartitionKeySize
		{
			get
			{
				if (AppManagementServiceApplicationProxy.partitionKeySize == -1)
				{
					using (AppManagementServiceApplicationProxy.schemaLock.AcquireWriterLock())
					{
						if (AppManagementServiceApplicationProxy.partitionKeySize == -1)
						{
							AppManagementServiceApplicationProxy.partitionKeySize = SPAppManagementSqlSchema.SchemaLatest.PartitionKeySize;
						}
					}
				}
				return AppManagementServiceApplicationProxy.partitionKeySize;
			}
		}

		// Token: 0x060218E8 RID: 137448 RVA: 0x00BB3A38 File Offset: 0x00BB1C38
		protected override string GetEndpointConfigurationName(Uri address)
		{
			if (null == address)
			{
				throw new ArgumentNullException("address");
			}
			string text;
			if (address.Scheme == Uri.UriSchemeHttp)
			{
				text = "http";
			}
			else
			{
				if (!(address.Scheme == Uri.UriSchemeHttps))
				{
					throw new ArgumentOutOfRangeException("address");
				}
				text = "https";
			}
			return text;
		}

		// Token: 0x060218E9 RID: 137449 RVA: 0x00BB3A9B File Offset: 0x00BB1C9B
		protected override string GetClientConfigurationPath()
		{
			return SPUtility.GetCurrentGenericSetupPath("WebClients\\appmng");
		}

		// Token: 0x060218EA RID: 137450 RVA: 0x00BB3AA8 File Offset: 0x00BB1CA8
		protected override Exception ProcessServiceCallException(Exception exception, SPServiceLoadBalancerContext context)
		{
			FaultException<AppManagementServiceFault> faultException = exception as FaultException<AppManagementServiceFault>;
			Exception ex;
			if (faultException != null)
			{
				ex = faultException.Detail.GetAppManagementServiceException();
			}
			else
			{
				ex = base.ProcessServiceCallException(exception, context);
			}
			return ex;
		}

		// Token: 0x060218EB RID: 137451 RVA: 0x00BB3AD9 File Offset: 0x00BB1CD9
		internal static AppManagementServiceApplicationProxy GetProxy(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			return serviceContext.GetDefaultProxy(typeof(AppManagementServiceApplicationProxy)) as AppManagementServiceApplicationProxy;
		}

		// Token: 0x060218EC RID: 137452 RVA: 0x00BB3B04 File Offset: 0x00BB1D04
		internal static IEnumerable<AppManagementServiceApplicationProxy> GetAll(SPFarm farm)
		{
			return SPUtility.GetAllServiceApplicationProxies<AppManagementServiceApplicationProxy>(farm);
		}

		// Token: 0x060218ED RID: 137453 RVA: 0x00BB3B0C File Offset: 0x00BB1D0C
		internal static bool IsAppManagementSubscriptionSPDBDataQueryEnabled()
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppManagementSubscriptionSPDBDataQuery) && SPGlobal.IsSPO;
		}

		// Token: 0x060218EE RID: 137454 RVA: 0x00BB3B24 File Offset: 0x00BB1D24
		internal static object Execute(SPScaleOutDatabaseCommandExecutor.ExecuteDelegate operation, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKey)
		{
			SPContentDatabase spcontentDatabase = null;
			string empty = string.Empty;
			string empty2 = string.Empty;
			AppManagementServiceApplicationProxy.GetSiteSubscriptionLoggingStrings(compositeKey, out empty, out empty2);
			if (AppManagementServiceApplicationProxy.IsAppManagementSubscriptionSPDBDataQueryEnabled())
			{
				spcontentDatabase = AppManagementServiceApplicationProxy.GetSPDBForCurrentSubscription();
			}
			object obj;
			if (spcontentDatabase != null)
			{
				obj = AppManagementServiceApplicationProxy.ExecuteOnSPDB(operation, spcontentDatabase, command);
			}
			else
			{
				ULS.SendTraceTag(5787929U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing query: {0} on Legacy db with context subId: {1} and compositeKeyId: {2}", new object[]
				{
					command.GetQuery(),
					empty,
					empty2
				});
				obj = SPScaleOutDatabaseCommandExecutor.Execute(operation, mapProvider, command, compositeKey);
			}
			return obj;
		}

		// Token: 0x060218EF RID: 137455 RVA: 0x00BB3BAC File Offset: 0x00BB1DAC
		internal static SPContentDatabase GetSPDBForCurrentSubscription()
		{
			SPContentDatabase spcontentDatabase = null;
			string empty = string.Empty;
			string empty2 = string.Empty;
			AppManagementServiceApplicationProxy.GetSiteSubscriptionLoggingStrings(null, out empty, out empty2);
			if (SPServiceContext.Current == null)
			{
				ULS.SendTraceTag(5787930U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: Should never get here because this should be checked before calling into here. Current siteSubscriptionId: {0}", new object[] { empty });
				return null;
			}
			List<SPContentDatabase> serviceDataDsn = SPServiceDataMap.GetServiceDataDsn(SPServiceContext.Current.SiteSubscriptionId, ServiceExtensionType.AppManagement, ServiceExtensionOption.QueryExisting);
			if (serviceDataDsn != null && serviceDataDsn.Count == 1)
			{
				ULS.SendTraceTag(5787931U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Found exactly one content database where this subscription: {0} lives.", new object[] { empty });
				spcontentDatabase = serviceDataDsn[0];
			}
			else if (serviceDataDsn != null && serviceDataDsn.Count > 1)
			{
				ULS.SendTraceTag(5787932U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "AppMngMinDb: Found {0} app management databases for sitesubscription: {1}. There should only be one database.", new object[]
				{
					serviceDataDsn.Count.ToString(CultureInfo.InvariantCulture),
					empty
				});
			}
			else
			{
				ULS.SendTraceTag(5787933U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Could not find database registered for sitesubscription {0}.", new object[] { empty });
			}
			return spcontentDatabase;
		}

		// Token: 0x060218F0 RID: 137456 RVA: 0x00BB3CCC File Offset: 0x00BB1ECC
		internal static object ExecuteOnMultipleDatabases(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords executeAndReturnRecords, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, int partitionKeySize)
		{
			SPContentDatabase spcontentDatabase = null;
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			AppManagementServiceApplicationProxy.GetSiteSubscriptionLoggingStrings(compositeKeyStart, compositeKeyEnd, out empty, out empty2, out empty3);
			if (AppManagementServiceApplicationProxy.IsAppManagementSubscriptionSPDBDataQueryEnabled())
			{
				spcontentDatabase = AppManagementServiceApplicationProxy.GetSPDBForCurrentSubscription();
			}
			object obj;
			if (spcontentDatabase != null)
			{
				ULS.SendTraceTag(6571344U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query on SPDB Db {0}.  SitesubscriptionId: {1} and compositeStart: {2}  compositeEnd: {3}", new object[]
				{
					command.GetQuery(),
					empty,
					empty2,
					empty3
				});
				obj = AppManagementServiceApplicationProxy.ExecuteMultiQueryOnSPDB(executeAndReturnRecords, updateState, spcontentDatabase, command, compositeKeyStart, compositeKeyEnd, true);
			}
			else
			{
				ULS.SendTraceTag(5787934U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query on Legacy Scaleout Db {0}.  SitesubscriptionId: {1} and compositeStart: {2}  compositeEnd: {3}", new object[]
				{
					command.GetQuery(),
					empty,
					empty2,
					empty3
				});
				obj = SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults, partitionKeySize);
			}
			return obj;
		}

		// Token: 0x060218F1 RID: 137457 RVA: 0x00BB3DB0 File Offset: 0x00BB1FB0
		private static byte[] IncrementByOneIfNeeded(byte[] partitionKey, int partitionKeySize)
		{
			byte[] array = SPScaleOutDatabaseCommandExecutor.IncrementByteArray(partitionKey, partitionKeySize);
			if (array != null)
			{
				return array;
			}
			return partitionKey;
		}

		// Token: 0x060218F2 RID: 137458 RVA: 0x00BB3DCC File Offset: 0x00BB1FCC
		private static void SetRangeParametersIfExistForMinDb(SPSqlCommand command, byte[] queryRangeStart, byte[] queryRangeEnd)
		{
			bool flag = false;
			if (command.Parameters.Contains("@RangeStart"))
			{
				command.Parameters["@RangeStart"].Value = queryRangeStart ?? DBNull.Value;
				command.Parameters["@RangeStart"].Direction = ParameterDirection.InputOutput;
			}
			else
			{
				flag = true;
			}
			if (command.Parameters.Contains("@RangeEnd"))
			{
				command.Parameters["@RangeEnd"].Value = queryRangeEnd ?? DBNull.Value;
				command.Parameters["@RangeEnd"].Direction = ParameterDirection.InputOutput;
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				ULS.SendTraceTag(8435922U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: Missing range parameter for stored procedure {0} which was initiated to run on mindb.", new object[] { command.CommandText });
				return;
			}
			ULS.SendTraceTag(8435923U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Both Parameters set for procedure {0} which was initiated to run on mindb.", new object[] { command.CommandText });
		}

		// Token: 0x060218F3 RID: 137459 RVA: 0x00BB3EC4 File Offset: 0x00BB20C4
		internal static object ExecuteOnMultipleDatabasesReportGaps(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords executeAndReturnRecords, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, bool isGapRetrial, Guid retrialMappingsTicket, out Guid mappingsTicket, SPContentDatabase contentDatabase)
		{
			mappingsTicket = Guid.Empty;
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			AppManagementServiceApplicationProxy.GetSiteSubscriptionLoggingStrings(compositeKeyStart, compositeKeyEnd, out empty, out empty2, out empty3);
			object obj;
			if (contentDatabase != null)
			{
				ULS.SendTraceTag(6571345U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query report gaps on SPDB {0} with subid: {1} and compositeStart: {2}  compositeEnd: {3}", new object[]
				{
					command.GetQuery(),
					empty,
					empty2,
					empty3
				});
				obj = AppManagementServiceApplicationProxy.ExecuteMultiQueryOnSPDB(executeAndReturnRecords, updateState, contentDatabase, command, compositeKeyStart, compositeKeyEnd, !isGapRetrial);
			}
			else
			{
				ULS.SendTraceTag(6386117U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query report gaps on Legacy Scaleout Db {0} with subid: {1} and compositeStart: {2}  compositeEnd: {3}", new object[]
				{
					command.GetQuery(),
					empty,
					empty2,
					empty3
				});
				obj = SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabasesReportGaps(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, partitionKeySize, skippedRanges, isGapRetrial, retrialMappingsTicket, out mappingsTicket);
			}
			return obj;
		}

		// Token: 0x060218F4 RID: 137460 RVA: 0x00BB3FAC File Offset: 0x00BB21AC
		internal static void ConvertSprocToAMSchema(SPSqlCommand command)
		{
			string text = command.GetQuery();
			if (text.StartsWith("dbo.", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(4);
			}
			text = text.Replace("proc_", "am.proc_");
			command.SetStoredProcedure(text);
			foreach (object obj in command.Parameters)
			{
				SqlParameter sqlParameter = (SqlParameter)obj;
				if (sqlParameter.TypeName != null && sqlParameter.TypeName.StartsWith("[dbo]"))
				{
					sqlParameter.TypeName = "[am]" + sqlParameter.TypeName.Substring(5);
				}
			}
		}

		// Token: 0x060218F5 RID: 137461 RVA: 0x00BB406C File Offset: 0x00BB226C
		private static void ConvertSprocToAMSchemaIfNecessary(SPSqlCommand command, SPDatabase database)
		{
			if (database is SPContentDatabase)
			{
				AppManagementServiceApplicationProxy.ConvertSprocToAMSchema(command);
			}
		}

		// Token: 0x060218F6 RID: 137462 RVA: 0x00BB407C File Offset: 0x00BB227C
		private static object ExecuteOnSPDB(SPScaleOutDatabaseCommandExecutor.ExecuteDelegate operation, SPContentDatabase db, SPSqlCommand command)
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			AppManagementServiceApplicationProxy.GetSiteSubscriptionLoggingStrings(null, out empty, out empty2);
			ULS.SendTraceTag(5787936U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing query on SPDB with command: {0} and siteSubId: {1}", new object[]
			{
				command.GetQuery(),
				empty
			});
			SqlSession sqlSession = new SqlSession(db.DatabaseConnectionString, null);
			AppManagementServiceApplicationProxy.ConvertSprocToAMSchema(command);
			ULS.SendTraceTag(5787938U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Fixed sproc {0} to use [am] schema with siteSubId: {1}", new object[]
			{
				command.GetQuery(),
				empty
			});
			SPScaleOutDatabaseQueryErrorCode spscaleOutDatabaseQueryErrorCode = SPScaleOutDatabaseQueryErrorCode.None;
			object obj = operation(sqlSession, command, out spscaleOutDatabaseQueryErrorCode);
			if (spscaleOutDatabaseQueryErrorCode != SPScaleOutDatabaseQueryErrorCode.None)
			{
				ULS.SendTraceTag(5787939U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: This operation returned a scaleout error code even though we are not calling a scale out db.  This is unexpected.  Code: {0}  SiteSubscriptionId: {1}", new object[]
				{
					spscaleOutDatabaseQueryErrorCode.ToString(),
					empty
				});
			}
			return obj;
		}

		// Token: 0x060218F7 RID: 137463 RVA: 0x00BB415C File Offset: 0x00BB235C
		private static object ExecuteMultiQueryOnSPDB(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords operation, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, SPContentDatabase db, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool incrementEndOfRange)
		{
			ULS.SendTraceTag(5787968U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query on SPDB with command: {0}.", new object[] { command.GetQuery() });
			SqlSession sqlSession = new SqlSession(db.DatabaseConnectionString, null);
			AppManagementServiceApplicationProxy.ConvertSprocToAMSchema(command);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppManagementSetRange))
			{
				try
				{
					if (incrementEndOfRange)
					{
						compositeKeyEnd = AppManagementServiceApplicationProxy.IncrementByOneIfNeeded(compositeKeyEnd, AppManagementServiceApplicationProxy.partitionKeySize);
					}
					AppManagementServiceApplicationProxy.SetRangeParametersIfExistForMinDb(command, compositeKeyStart, compositeKeyEnd);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8435924U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Error while trying to set range for ranged mindb query e.Message: {0}", new object[] { ex.Message });
				}
			}
			object obj = operation(sqlSession, command, null);
			bool flag = false;
			return updateState(obj, null, out flag);
		}

		// Token: 0x060218F8 RID: 137464 RVA: 0x00BB4224 File Offset: 0x00BB2424
		internal static void DeleteSiteSubscriptionData(Guid siteSubscriptionId, SPDatabase database)
		{
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_DeleteSiteSubscriptionData(new Guid?(siteSubscriptionId)))
			{
				AppManagementServiceApplicationProxy.ConvertSprocToAMSchemaIfNecessary(spsqlCommand, database);
				SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString, null);
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					ULS.SendTraceTag(6038914U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: proc_AM_DeleteSiteSubscriptionData failed in database: {0} databaseId: {1} error: {2}.", new object[] { database.Name, database.Id, returnValue });
					throw new SPException(string.Format("proc_AM_DeleteSiteSubscriptionData failed with error: {0}", returnValue));
				}
			}
		}

		// Token: 0x060218F9 RID: 137465 RVA: 0x00BB42EC File Offset: 0x00BB24EC
		internal static bool DoesSiteSubscriptionDataExist(Guid siteSubscriptionId, SPDatabase database)
		{
			SqlParameter sqlParameter = null;
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			bool flag;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_DoesSiteSubscriptionDataExist(new Guid?(siteSubscriptionId), out sqlParameter))
			{
				AppManagementServiceApplicationProxy.ConvertSprocToAMSchemaIfNecessary(spsqlCommand, database);
				SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString, null);
				sqlSession.ExecuteNonQuery(spsqlCommand);
				flag = (bool)sqlParameter.Value;
			}
			return flag;
		}

		// Token: 0x060218FA RID: 137466 RVA: 0x00BB4368 File Offset: 0x00BB2568
		internal static int CountSiteSubscriptionDataRows(Guid siteSubscriptionId, SPDatabase database)
		{
			SqlParameter sqlParameter = null;
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			int num;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_CountSiteSubscriptionDataRows(new Guid?(siteSubscriptionId), out sqlParameter))
			{
				AppManagementServiceApplicationProxy.ConvertSprocToAMSchemaIfNecessary(spsqlCommand, database);
				SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString, null);
				sqlSession.ExecuteNonQuery(spsqlCommand);
				num = (int)sqlParameter.Value;
			}
			return num;
		}

		// Token: 0x060218FB RID: 137467 RVA: 0x00BB43E4 File Offset: 0x00BB25E4
		internal static Dictionary<string, List<string>> GetSiteSubscriptionData(Guid siteSubscriptionId, SPDatabase database)
		{
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			Dictionary<string, List<string>> dictionary2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetSiteSubscriptionData(new Guid?(siteSubscriptionId)))
			{
				AppManagementServiceApplicationProxy.ConvertSprocToAMSchemaIfNecessary(spsqlCommand, database);
				SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString, null);
				using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(spsqlCommand))
				{
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_AppPrincipalAppInstances");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_AppPrincipalPerm");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_AppPrincipals");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_AppPrincipalUserPerms");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_AppPrincipalUserRevocations");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_ApprovedApps");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_DeploymentIds");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_LicensedAppInfo");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_LicenseDirectors");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_Licenses");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_ProductOAuthRegistration");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_SiteSubscriptionAppSeatData");
					spsqlDataReader.NextResult();
					AppManagementServiceApplicationProxy.HandleTableRowset(spsqlDataReader, dictionary, "AM_UserAssignments");
					dictionary2 = dictionary;
				}
			}
			return dictionary2;
		}

		// Token: 0x060218FC RID: 137468 RVA: 0x00BB4578 File Offset: 0x00BB2778
		private static void HandleTableRowset(SPSqlDataReader reader, Dictionary<string, List<string>> rows, string tableName)
		{
			List<string> list = new List<string>();
			while (reader.Read())
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < reader.FieldCount; i++)
				{
					object obj = reader.GetValue(i);
					if (obj is byte[])
					{
						obj = new SoapHexBinary((byte[])obj).ToString();
					}
					stringBuilder.Append(string.Format("{0}", obj).Replace(",", "\\,"));
					if (i < reader.FieldCount)
					{
						stringBuilder.Append(",");
					}
				}
				list.Add(stringBuilder.ToString());
			}
			rows[tableName] = list;
		}

		// Token: 0x060218FD RID: 137469 RVA: 0x00BB461C File Offset: 0x00BB281C
		internal static void ChangeSiteSubscriptionId(Guid siteSubscriptionId, Guid newSiteSubscriptionId, SPDatabase database)
		{
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_ChangeSiteSubscriptionId(new Guid?(siteSubscriptionId), new Guid?(newSiteSubscriptionId)))
			{
				AppManagementServiceApplicationProxy.ConvertSprocToAMSchemaIfNecessary(spsqlCommand, database);
				SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString, null);
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					ULS.SendTraceTag(6038915U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: proc_AM_ChangeSiteSubscriptionId failed in database: {0} databaseId: {1} error: {2}.", new object[] { database.Name, database.Id, returnValue });
					throw new SPException(string.Format("proc_AM_ChangeSiteSubscriptionId failed with error: {0}", returnValue));
				}
			}
		}

		// Token: 0x060218FE RID: 137470 RVA: 0x00BB46EC File Offset: 0x00BB28EC
		internal static List<Guid> GetSiteSubscriptionIds(SPDatabase database)
		{
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetSiteSubscriptionIds())
			{
				AppManagementServiceApplicationProxy.ConvertSprocToAMSchemaIfNecessary(spsqlCommand, database);
				SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString, null);
				using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(spsqlCommand))
				{
					while (spsqlDataReader.Read())
					{
						list.Add(spsqlDataReader.GetGuid(0));
					}
				}
			}
			return list;
		}

		// Token: 0x060218FF RID: 137471 RVA: 0x00BB4788 File Offset: 0x00BB2988
		private Guid GetRawPartitionId(SPServiceContext context)
		{
			if (context == null)
			{
				context = SPServiceContext.Current;
			}
			Guid guid = Guid.Empty;
			if (null != context)
			{
				guid = context.SiteSubscriptionId;
			}
			return SPServiceApplicationProxyUtilities.GetRawPartitionId(this, guid);
		}

		// Token: 0x06021900 RID: 137472 RVA: 0x00BB47C8 File Offset: 0x00BB29C8
		internal static Guid GetGuidFromCompositePartitionIdPrefix(byte[] compositePartitionId)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableAdditionalAppProxyLogging))
			{
				return Guid.Empty;
			}
			if (compositePartitionId == null)
			{
				ULS.SendTraceTag(6571346U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: compositePartitionId should not be null");
				return Guid.Empty;
			}
			if (compositePartitionId.Length < 16)
			{
				ULS.SendTraceTag(6571347U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: compositePartitionId should not have a length of less than 16.");
				return Guid.Empty;
			}
			byte[] array = new byte[16];
			Buffer.BlockCopy(compositePartitionId, 0, array, 0, 16);
			Guid guid = new Guid(array);
			string text = AppManagementServiceApplicationProxy.ServiceContextNull;
			if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null)
			{
				text = SPServiceContext.Current.SiteSubscriptionId.ToString("D");
			}
			ULS.SendTraceTag(6571348U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Got SubscriptionId {0} from partion key.  SubscriptionId {1} is in the SPServiceContext.", new object[]
			{
				guid.ToString("D"),
				text
			});
			return guid;
		}

		// Token: 0x06021901 RID: 137473 RVA: 0x00BB48BC File Offset: 0x00BB2ABC
		internal static void GetSiteSubscriptionLoggingStrings(byte[] compositeKey, out string contextString, out string compositeString)
		{
			string text = null;
			AppManagementServiceApplicationProxy.GetSiteSubscriptionLoggingStrings(compositeKey, null, out contextString, out compositeString, out text);
		}

		// Token: 0x06021902 RID: 137474 RVA: 0x00BB48D8 File Offset: 0x00BB2AD8
		internal static void GetSiteSubscriptionLoggingStrings(byte[] compositeKeyStart, byte[] compositeKeyEnd, out string contextString, out string compositeStringStart, out string compositeStringEnd)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableAdditionalAppProxyLogging))
			{
				contextString = string.Empty;
				compositeStringStart = string.Empty;
				compositeStringEnd = string.Empty;
				return;
			}
			contextString = AppManagementServiceApplicationProxy.ServiceContextNull;
			if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null)
			{
				Guid id = SPServiceContext.Current.SiteSubscriptionId.Id;
				contextString = SPServiceContext.Current.SiteSubscriptionId.Id.ToString("D");
			}
			compositeStringStart = AppManagementServiceApplicationProxy.NoCompositeKey;
			if (compositeKeyStart != null)
			{
				compositeStringStart = AppManagementServiceApplicationProxy.GetGuidFromCompositePartitionIdPrefix(compositeKeyStart).ToString("D");
			}
			compositeStringEnd = AppManagementServiceApplicationProxy.NoCompositeKey;
			if (compositeKeyEnd != null)
			{
				compositeStringEnd = AppManagementServiceApplicationProxy.GetGuidFromCompositePartitionIdPrefix(compositeKeyEnd).ToString("D");
			}
		}

		// Token: 0x06021903 RID: 137475 RVA: 0x00BB49B0 File Offset: 0x00BB2BB0
		public IList<SPScaleOutDatabaseMapEntry> GetScaleOutDatabaseMap()
		{
			AppMngMapEntryData[] mapEntries = null;
			using (new SPSimpleUsageMonitoredScope("AppManagementServiceApplicationProxy.GetAppManagementDatabaseMap"))
			{
				base.ExecuteOnChannel(false, delegate(IAppManagementServiceApplication channel)
				{
					mapEntries = channel.GetAppManagementDatabaseMap();
				});
			}
			return this.ConvertMapEntries(mapEntries);
		}

		// Token: 0x06021904 RID: 137476 RVA: 0x00BB4A18 File Offset: 0x00BB2C18
		private List<SPScaleOutDatabaseMapEntry> ConvertMapEntries(AppMngMapEntryData[] mapEntries)
		{
			List<SPScaleOutDatabaseMapEntry> list = new List<SPScaleOutDatabaseMapEntry>();
			foreach (AppMngMapEntryData appMngMapEntryData in mapEntries)
			{
				list.Add(new SPScaleOutDatabaseMapEntry(base.Id, appMngMapEntryData.CompositeKeyStart, appMngMapEntryData.CompositeKeyEnd, new SPScaleOutDatabaseConnectionInformation(appMngMapEntryData.ConnectionString, appMngMapEntryData.IsSqlAzure)));
			}
			return list;
		}

		// Token: 0x06021905 RID: 137477 RVA: 0x00BB4A70 File Offset: 0x00BB2C70
		private IEnumerable<UserSpecificDataType> GetLicensingUserDataForInMemoryOperations<UserSpecificDataType>(SPSqlCommand sqlCommand, int maxItemCountToFetch, AppManagementServiceApplicationProxy.CreateObjectFromReader<UserSpecificDataType> objectReaderFromDb) where UserSpecificDataType : IQueryableAppRelatedInfo
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty);
			byte[] array2 = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, AppManagementServiceApplicationProxy.MaxGuid);
			List<UserSpecificDataType> list = this.CommonGetUserDataForInMemoryOperations<UserSpecificDataType>(array, array2, sqlCommand, maxItemCountToFetch, objectReaderFromDb);
			for (int i = 0; i < list.Count; i++)
			{
				UserSpecificDataType userSpecificDataType = list[i];
			}
			return list;
		}

		// Token: 0x06021906 RID: 137478 RVA: 0x00BB4BDC File Offset: 0x00BB2DDC
		private List<UserSpecificDataType> CommonGetUserDataForInMemoryOperations<UserSpecificDataType>(byte[] compositeKeyStart, byte[] compositeKeyEnd, SPSqlCommand sqlCommand, int maxItemCountToFetch, AppManagementServiceApplicationProxy.CreateObjectFromReader<UserSpecificDataType> objectReaderFromDb)
		{
			AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState = (AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
			{
				AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState2 = stateObject as AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState;
				int num;
				if (executingOverMultipleDatabasesState2 != null)
				{
					num = executingOverMultipleDatabasesState2.MaxItemCountToFetch;
				}
				else
				{
					num = maxItemCountToFetch;
				}
				command.Parameters["@MaxItemCountToFetch"].Value = num;
				object obj;
				using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
				{
					List<UserSpecificDataType> list = new List<UserSpecificDataType>();
					while (spsqlDataReader.Read())
					{
						UserSpecificDataType userSpecificDataType = objectReaderFromDb(spsqlDataReader);
						list.Add(userSpecificDataType);
					}
					obj = list;
				}
				return obj;
			}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
			{
				continueOnNextDatabase = true;
				AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState3 = stateObject as AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState;
				if (executingOverMultipleDatabasesState3 == null)
				{
					executingOverMultipleDatabasesState3 = new AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState(maxItemCountToFetch);
					executingOverMultipleDatabasesState3.Result = new List<UserSpecificDataType>();
				}
				List<UserSpecificDataType> list2 = (List<UserSpecificDataType>)executingOverMultipleDatabasesState3.Result;
				List<UserSpecificDataType> list3 = (List<UserSpecificDataType>)recordsObj;
				list2.AddRange(list3);
				executingOverMultipleDatabasesState3.MaxItemCountToFetch -= list3.Count;
				if (executingOverMultipleDatabasesState3.MaxItemCountToFetch <= 0)
				{
					continueOnNextDatabase = false;
				}
				return executingOverMultipleDatabasesState3;
			}, this, sqlCommand, compositeKeyStart, compositeKeyEnd, true, this.PartitionKeySize);
			return (List<UserSpecificDataType>)executingOverMultipleDatabasesState.Result;
		}

		// Token: 0x06021907 RID: 137479 RVA: 0x00BB4D58 File Offset: 0x00BB2F58
		public SPAppLicense ImportLicense(Guid productId, string appName, SPAppLicenseType licenseType, DateTime expirationDate, string assetId, Guid deploymentId, SPAppLicenseUser user, string purchaserIdentity, int maxUserCount, DateTime licenseAcquisitionDate, DateTime tokenExpiryDate, string contentMarket, string billingMarket, Uri iconUrl, string providerName, string rawXMLEntitlementToken, OfficeMarketplaceLicenseType omexLicenseType, bool isTestLicense, AppSubType appSubType)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SPAppLicense spappLicense = null;
			SqlParameter errorCodeParameter = null;
			AppManagementServiceApplicationProxy.LicenseCounts licenseCounts = new AppManagementServiceApplicationProxy.LicenseCounts(0, 0);
			byte[] array2 = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty);
			byte[] array3 = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, AppManagementServiceApplicationProxy.MaxGuid);
			SqlParameter sqlParameter = null;
			SqlParameter sqlParameter2 = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_CountTenantLicenses(out sqlParameter, out sqlParameter2))
			{
				licenseCounts = (AppManagementServiceApplicationProxy.LicenseCounts)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						AppManagementServiceApplicationProxy.LicenseCounts licenseCounts2 = new AppManagementServiceApplicationProxy.LicenseCounts(0, 0);
						while (spsqlDataReader.Read())
						{
							licenseCounts2 = AppManagementServiceApplicationProxy.CreateLicenseCountsFromReader(spsqlDataReader);
						}
						obj = licenseCounts2;
					}
					return obj;
				}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
				{
					continueOnNextDatabase = true;
					AppManagementServiceApplicationProxy.LicenseCounts licenseCounts3 = new AppManagementServiceApplicationProxy.LicenseCounts(0, 0);
					if (stateObject != null)
					{
						licenseCounts3 = (AppManagementServiceApplicationProxy.LicenseCounts)stateObject;
					}
					AppManagementServiceApplicationProxy.LicenseCounts licenseCounts4 = (AppManagementServiceApplicationProxy.LicenseCounts)recordsObj;
					licenseCounts3.totalLicenseCount += licenseCounts4.totalLicenseCount;
					licenseCounts3.testLicenseCount += licenseCounts4.testLicenseCount;
					return licenseCounts3;
				}, this, spsqlCommand, array2, array3, true, this.PartitionKeySize);
			}
			if (isTestLicense && licenseCounts.testLicenseCount >= 10)
			{
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementTestLicenseQuotaExceededError", new object[] { 10 }));
			}
			if (licenseCounts.totalLicenseCount >= 10000000)
			{
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseQuotaExceededError", new object[] { 10000000 }));
			}
			using (SPSqlCommand spsqlCommand2 = SPStoredProceduresAppMng.proc_AM_ImportLicense(array, new Guid?(Guid.NewGuid()), appName, user.Identity, user.Key, purchaserIdentity, new byte?((byte)licenseType), new byte?((byte)omexLicenseType), (maxUserCount == -1) ? null : new int?(maxUserCount), (expirationDate == DateTime.MaxValue) ? null : new DateTime?(expirationDate), assetId, new Guid?(deploymentId), new DateTime?(licenseAcquisitionDate), new DateTime?(tokenExpiryDate), contentMarket, billingMarket, iconUrl.OriginalString, providerName, rawXMLEntitlementToken, new bool?(isTestLicense), new long?(SPAppSubtypeHelper.ConvertAppSubTypeToFlag(appSubType)), out errorCodeParameter))
			{
				spappLicense = (SPAppLicense)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj2;
					using (SPSqlDataReader spsqlDataReader2 = sqlSession.ExecuteSPReader(command))
					{
						SPAppLicense spappLicense2 = null;
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj2 = null;
						}
						else
						{
							if (spsqlDataReader2.Read())
							{
								spappLicense2 = AppManagementServiceApplicationProxy.CreateAppLicenseFromReader(spsqlDataReader2, true);
							}
							obj2 = spappLicense2;
						}
					}
					return obj2;
				}, this, spsqlCommand2, array);
			}
			AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
			return spappLicense;
		}

		// Token: 0x06021908 RID: 137480 RVA: 0x00BB4FC8 File Offset: 0x00BB31C8
		public void DeleteLicense(string userKey, Guid productId, Guid licenseId)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			ULS.SendTraceTag(1946632U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "The license with product ID {0} and license ID {0}is being deleted at {2} UTC time", new object[]
			{
				productId,
				licenseId,
				DateTime.UtcNow
			});
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_DeleteLicense(new Guid?(licenseId), array, userKey, out errorCodeParameter))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
					return null;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
		}

		// Token: 0x06021909 RID: 137481 RVA: 0x00BB50F4 File Offset: 0x00BB32F4
		public SPAppLicense[] CheckLicense(Guid productId, string appId, string userKey, bool isExternalCall, out bool appAuthenticationFailed)
		{
			SPAppLicense[] array3;
			using (new SPMonitoredScope("AppManagementServiceApplicationProxy.CheckLicense"))
			{
				Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
				byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
				SPAppLicense[] array2 = null;
				SqlParameter errorCodeParameter = null;
				appAuthenticationFailed = false;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_CheckLicense(userKey, array, appId, new bool?(isExternalCall), out errorCodeParameter))
				{
					array2 = (SPAppLicense[])AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
					{
						object obj;
						using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
						{
							errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
							if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
							{
								obj = null;
							}
							else
							{
								obj = AppManagementServiceApplicationProxy.GetAppLicenseCollectionFromSqlDataReader(spsqlDataReader);
							}
						}
						return obj;
					}, this, spsqlCommand, array);
				}
				if ((int)errorCodeParameter.Value == -11)
				{
					appAuthenticationFailed = true;
				}
				else
				{
					AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
				}
				array3 = array2;
			}
			return array3;
		}

		// Token: 0x0602190A RID: 137482 RVA: 0x00BB5258 File Offset: 0x00BB3458
		public Guid GetDeploymentId()
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.SiteSubscriptionInformation);
			Guid guid = Guid.Empty;
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetDeploymentId(array, out errorCodeParameter))
			{
				guid = (Guid)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = Guid.Empty;
						}
						else if (spsqlDataReader.Read())
						{
							obj = AppManagementServiceApplicationProxy.GetDeploymentIdFromSqlDataReader(spsqlDataReader);
						}
						else
						{
							obj = Guid.Empty;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			return guid;
		}

		// Token: 0x0602190B RID: 137483 RVA: 0x00BB52E0 File Offset: 0x00BB34E0
		public IEnumerable<SPQueryableBasicAppInfo> GetEntitledApps(string currentUserKey, SPAppSubtype subTypeQueryBitMask)
		{
			IEnumerable<SPQueryableBasicAppInfo> licensingUserDataForInMemoryOperations;
			using (new SPMonitoredScope("AppManagementServiceApplicationProxy.GetEntitledApps"))
			{
				SqlParameter sqlParameter = null;
				SqlParameter sqlParameter2 = null;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetEntitledApps(currentUserKey, new int?(2001), new long?((long)subTypeQueryBitMask), out sqlParameter, out sqlParameter2))
				{
					licensingUserDataForInMemoryOperations = this.GetLicensingUserDataForInMemoryOperations<SPQueryableBasicAppInfo>(spsqlCommand, 2001, new AppManagementServiceApplicationProxy.CreateObjectFromReader<SPQueryableBasicAppInfo>(AppManagementServiceApplicationProxy.CreateQueryableBasicAppInfoFromReader));
				}
			}
			return licensingUserDataForInMemoryOperations;
		}

		// Token: 0x0602190C RID: 137484 RVA: 0x00BB5368 File Offset: 0x00BB3568
		public IEnumerable<SPQueryableManageableAppInfo> GetManageableApps(string currentUserKey)
		{
			IEnumerable<SPQueryableManageableAppInfo> licensingUserDataForInMemoryOperations;
			using (new SPMonitoredScope("AppManagementServiceApplicationProxy.GetManageableApps"))
			{
				SqlParameter sqlParameter = null;
				SqlParameter sqlParameter2 = null;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetManageableApps(currentUserKey, new int?(2001), out sqlParameter, out sqlParameter2))
				{
					licensingUserDataForInMemoryOperations = this.GetLicensingUserDataForInMemoryOperations<SPQueryableManageableAppInfo>(spsqlCommand, 2001, new AppManagementServiceApplicationProxy.CreateObjectFromReader<SPQueryableManageableAppInfo>(AppManagementServiceApplicationProxy.CreateQueryableManageableAppInfoFromReader));
				}
			}
			return licensingUserDataForInMemoryOperations;
		}

		// Token: 0x0602190D RID: 137485 RVA: 0x00BB5494 File Offset: 0x00BB3694
		internal IEnumerable<SPDisplayableEntitledAppInfo> BulkGetEntitledAppInfos(Dictionary<Guid, SPQueryableBasicAppInfo> basicInfoFromGetEntitledApps)
		{
			IEnumerable<SPDisplayableEntitledAppInfo> enumerable;
			using (new SPMonitoredScope("AppManagementServiceApplicationProxy.BulkGetEntitledAppInfos"))
			{
				Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
				List<SPDisplayableEntitledAppInfo> list = null;
				SPStoredProceduresAppMng.tvpCompositePartitionKeyList tvpCompositePartitionKeyList = null;
				SqlParameter sqlParameter = null;
				SqlParameter sqlParameter2 = null;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_BulkGetDisplayableAppInfo(out tvpCompositePartitionKeyList, out sqlParameter, out sqlParameter2))
				{
					if (basicInfoFromGetEntitledApps != null)
					{
						foreach (SPQueryableBasicAppInfo spqueryableBasicAppInfo in basicInfoFromGetEntitledApps.Values)
						{
							tvpCompositePartitionKeyList.Add(AppManagementServiceDatabase.GenerateCompositeKey(spqueryableBasicAppInfo.TenantId, AppManagementDataSetType.AppLicensing, spqueryableBasicAppInfo.ProductId));
						}
					}
					list = (List<SPDisplayableEntitledAppInfo>)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
					{
						List<SPDisplayableEntitledAppInfo> list2 = new List<SPDisplayableEntitledAppInfo>();
						object obj;
						using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
						{
							while (spsqlDataReader.Read())
							{
								list2.Add(AppManagementServiceApplicationProxy.CreateDisplayableEntitledAppInfoFromQueryableBasicAppInfoAndReader(basicInfoFromGetEntitledApps, spsqlDataReader));
							}
							obj = list2;
						}
						return obj;
					}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
					{
						continueOnNextDatabase = true;
						List<SPDisplayableEntitledAppInfo> list3 = stateObject as List<SPDisplayableEntitledAppInfo>;
						List<SPDisplayableEntitledAppInfo> list4 = recordsObj as List<SPDisplayableEntitledAppInfo>;
						if (stateObject == null)
						{
							list3 = (stateObject = new List<SPDisplayableEntitledAppInfo>());
						}
						list3.AddRange(list4);
						if (list3.Count >= basicInfoFromGetEntitledApps.Count<KeyValuePair<Guid, SPQueryableBasicAppInfo>>())
						{
							continueOnNextDatabase = false;
						}
						return list3;
					}, this, spsqlCommand, AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty), AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, AppManagementServiceApplicationProxy.MaxGuid), false, this.PartitionKeySize);
				}
				enumerable = list;
			}
			return enumerable;
		}

		// Token: 0x0602190E RID: 137486 RVA: 0x00BB5678 File Offset: 0x00BB3878
		internal IEnumerable<Guid> GetManageableSubsetForProductIds(string currentUserKey, Guid[] productIds)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			List<Guid> list = null;
			SPStoredProceduresAppMng.tvpCompositePartitionKeyList tvpCompositePartitionKeyList = null;
			SqlParameter sqlParameter = null;
			SqlParameter sqlParameter2 = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetManageableSubsetForProductIds(currentUserKey, out tvpCompositePartitionKeyList, out sqlParameter, out sqlParameter2))
			{
				if (productIds != null)
				{
					foreach (Guid guid in productIds)
					{
						tvpCompositePartitionKeyList.Add(AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, guid));
					}
				}
				list = (List<Guid>)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
				{
					List<Guid> list2 = new List<Guid>();
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						while (spsqlDataReader.Read())
						{
							Guid empty = Guid.Empty;
							Guid empty2 = Guid.Empty;
							AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(spsqlDataReader, 0, out empty, out empty2);
							list2.Add(empty2);
						}
						obj = list2;
					}
					return obj;
				}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
				{
					continueOnNextDatabase = true;
					List<Guid> list3 = stateObject as List<Guid>;
					List<Guid> list4 = recordsObj as List<Guid>;
					if (stateObject == null)
					{
						list3 = new List<Guid>();
					}
					list3.AddRange(list4);
					return list3;
				}, this, spsqlCommand, AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty), AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, AppManagementServiceApplicationProxy.MaxGuid), false, this.PartitionKeySize);
			}
			return list;
		}

		// Token: 0x0602190F RID: 137487 RVA: 0x00BB5814 File Offset: 0x00BB3A14
		internal IEnumerable<SPDisplayableManageableAppInfo> BulkGetManageableAppInfos(Dictionary<Guid, SPQueryableManageableAppInfo> basicInfoFromGetManageableApps)
		{
			IEnumerable<SPDisplayableManageableAppInfo> enumerable;
			using (new SPMonitoredScope("AppManagementServiceApplicationProxy.BulkGetManageableAppInfos"))
			{
				Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
				List<SPDisplayableManageableAppInfo> list = null;
				SPStoredProceduresAppMng.tvpCompositePartitionKeyList tvpCompositePartitionKeyList = null;
				SqlParameter sqlParameter = null;
				SqlParameter sqlParameter2 = null;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_BulkGetDisplayableAppInfo(out tvpCompositePartitionKeyList, out sqlParameter, out sqlParameter2))
				{
					if (basicInfoFromGetManageableApps != null)
					{
						foreach (SPQueryableManageableAppInfo spqueryableManageableAppInfo in basicInfoFromGetManageableApps.Values)
						{
							tvpCompositePartitionKeyList.Add(AppManagementServiceDatabase.GenerateCompositeKey(spqueryableManageableAppInfo.TenantId, AppManagementDataSetType.AppLicensing, spqueryableManageableAppInfo.ProductId));
						}
					}
					list = (List<SPDisplayableManageableAppInfo>)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
					{
						List<SPDisplayableManageableAppInfo> list2 = new List<SPDisplayableManageableAppInfo>();
						object obj;
						using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
						{
							while (spsqlDataReader.Read())
							{
								list2.Add(AppManagementServiceApplicationProxy.CreateDisplayableManageableAppInfoFromQueryableManageableAppInfoAndReader(basicInfoFromGetManageableApps, spsqlDataReader));
							}
							obj = list2;
						}
						return obj;
					}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
					{
						continueOnNextDatabase = true;
						List<SPDisplayableManageableAppInfo> list3 = stateObject as List<SPDisplayableManageableAppInfo>;
						List<SPDisplayableManageableAppInfo> list4 = recordsObj as List<SPDisplayableManageableAppInfo>;
						if (list3 == null)
						{
							list3 = (stateObject = new List<SPDisplayableManageableAppInfo>());
						}
						list3.AddRange(list4);
						if (list3.Count >= basicInfoFromGetManageableApps.Count<KeyValuePair<Guid, SPQueryableManageableAppInfo>>())
						{
							continueOnNextDatabase = false;
						}
						return list3;
					}, this, spsqlCommand, AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty), AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, AppManagementServiceApplicationProxy.MaxGuid), false, this.PartitionKeySize);
				}
				enumerable = list;
			}
			return enumerable;
		}

		// Token: 0x06021910 RID: 137488 RVA: 0x00BB5960 File Offset: 0x00BB3B60
		public SPAppLicense[] GetManageableAppLicenses(string currentUserKey)
		{
			SqlParameter sqlParameter = null;
			SqlParameter sqlParameter2 = null;
			IEnumerable<SPAppLicense> enumerable = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetManageableAppLicenses(currentUserKey, new int?(2001), out sqlParameter, out sqlParameter2))
			{
				enumerable = from lic in this.GetLicensingUserDataForInMemoryOperations<SPManageableAppLicense>(spsqlCommand, 2001, new AppManagementServiceApplicationProxy.CreateObjectFromReader<SPManageableAppLicense>(AppManagementServiceApplicationProxy.CreateManageableAppLicenseFromReader))
					select (lic);
			}
			return new List<SPAppLicense>(enumerable).ToArray();
		}

		// Token: 0x06021911 RID: 137489 RVA: 0x00BB5AF8 File Offset: 0x00BB3CF8
		public IEnumerable<SPMarketplaceAppInfo> GetAppsInTenant(Guid siteSubscriptionId, int maxRows)
		{
			Guid rawPartitionId = SPServiceApplicationProxyUtilities.GetRawPartitionId(this, siteSubscriptionId);
			AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState = null;
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty);
			byte[] array2 = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, AppManagementServiceApplicationProxy.MaxGuid);
			SqlParameter sqlParameter = null;
			SqlParameter sqlParameter2 = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetApps(new int?(maxRows), out sqlParameter, out sqlParameter2))
			{
				executingOverMultipleDatabasesState = (AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
				{
					AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState2 = stateObject as AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState;
					int num;
					if (executingOverMultipleDatabasesState2 != null)
					{
						num = executingOverMultipleDatabasesState2.MaxItemCountToFetch;
					}
					else
					{
						num = maxRows + 1;
					}
					command.Parameters["@MaxRows"].Value = num;
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						List<SPMarketplaceAppInfo> list = new List<SPMarketplaceAppInfo>();
						while (spsqlDataReader.Read())
						{
							SPMarketplaceAppInfo spmarketplaceAppInfo = AppManagementServiceApplicationProxy.CreateMarketPlaceAppInfoFromReader(spsqlDataReader);
							list.Add(spmarketplaceAppInfo);
						}
						obj = list;
					}
					return obj;
				}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
				{
					continueOnNextDatabase = true;
					AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState3 = stateObject as AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState;
					if (executingOverMultipleDatabasesState3 == null)
					{
						executingOverMultipleDatabasesState3 = new AppManagementServiceApplicationProxy.ExecutingOverMultipleDatabasesState(maxRows + 1);
						executingOverMultipleDatabasesState3.Result = new List<SPMarketplaceAppInfo>();
					}
					List<SPMarketplaceAppInfo> list2 = (List<SPMarketplaceAppInfo>)executingOverMultipleDatabasesState3.Result;
					List<SPMarketplaceAppInfo> list3 = (List<SPMarketplaceAppInfo>)recordsObj;
					list2.AddRange(list3);
					executingOverMultipleDatabasesState3.MaxItemCountToFetch -= list3.Count;
					if (executingOverMultipleDatabasesState3.MaxItemCountToFetch <= 0)
					{
						continueOnNextDatabase = false;
					}
					return executingOverMultipleDatabasesState3;
				}, this, spsqlCommand, array, array2, true, this.PartitionKeySize);
			}
			return (List<SPMarketplaceAppInfo>)executingOverMultipleDatabasesState.Result;
		}

		// Token: 0x06021912 RID: 137490 RVA: 0x00BB5C44 File Offset: 0x00BB3E44
		public SPManageableAppLicense GetManageableLicenseById(string currentUserKey, Guid licenseId, Guid productId)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SPManageableAppLicense spmanageableAppLicense = null;
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetManageableAppLicenseById(new Guid?(licenseId), array, currentUserKey, out errorCodeParameter))
			{
				spmanageableAppLicense = (SPManageableAppLicense)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						SPManageableAppLicense spmanageableAppLicense2 = null;
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else
						{
							if (spsqlDataReader.Read())
							{
								spmanageableAppLicense2 = AppManagementServiceApplicationProxy.CreateManageableAppLicenseFromReader(spsqlDataReader);
							}
							else
							{
								errorCodeParameter.Value = -4;
							}
							obj = spmanageableAppLicense2;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
			return spmanageableAppLicense;
		}

		// Token: 0x06021913 RID: 137491 RVA: 0x00BB5D6C File Offset: 0x00BB3F6C
		public SPAppLicenseUser[] GetUserAssignmentsForLicenseById(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] searchedUsers, int pageSize, int startingUserNumber, out int userAssignmentCount)
		{
			SPAppLicenseUser[] array2;
			using (new SPMonitoredScope("AppManagementServiceApplicationProxy.GetUserAssignmentsForLicenseById"))
			{
				Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
				byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
				SPStoredProceduresAppMng.tvpUserList tvpUserList = null;
				SqlParameter errorCodeParameter = null;
				AppManagementServiceApplicationProxy.ResultsWithCount resultsWithCount = null;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetUserAssignmentsForLicenseById(new Guid?(licenseId), array, currentUserKey, new int?(pageSize), new int?(startingUserNumber), out tvpUserList, out errorCodeParameter))
				{
					if (searchedUsers != null)
					{
						foreach (SPAppLicenseUser spappLicenseUser in searchedUsers)
						{
							tvpUserList.Add(spappLicenseUser.Identity, spappLicenseUser.Key);
						}
					}
					resultsWithCount = (AppManagementServiceApplicationProxy.ResultsWithCount)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
					{
						object obj;
						using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
						{
							errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
							if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
							{
								obj = null;
							}
							else
							{
								AppManagementServiceApplicationProxy.ResultsWithCount resultsWithCount2 = new AppManagementServiceApplicationProxy.ResultsWithCount();
								List<SPAppLicenseUser> list = new List<SPAppLicenseUser>();
								resultsWithCount2.Result = list;
								while (spsqlDataReader.Read())
								{
									SPAppLicenseUser spappLicenseUser2 = AppManagementServiceApplicationProxy.CreateAppLicenseUserFromReader(spsqlDataReader);
									list.Add(spappLicenseUser2);
								}
								resultsWithCount2.Count = AppManagementServiceApplicationProxy.ReadPageTotalCount(spsqlDataReader);
								obj = resultsWithCount2;
							}
						}
						return obj;
					}, this, spsqlCommand, array);
				}
				AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
				userAssignmentCount = resultsWithCount.Count;
				array2 = ((List<SPAppLicenseUser>)resultsWithCount.Result).ToArray();
			}
			return array2;
		}

		// Token: 0x06021914 RID: 137492 RVA: 0x00BB5F6C File Offset: 0x00BB416C
		public IEnumerable<SPManageableAppLicense> GetManageableAppLicensesForProductIds(Guid siteSubscriptionId, Guid[] productIds)
		{
			IEnumerable<SPManageableAppLicense> enumerable;
			using (new SPMonitoredScope("AppManagementServiceApplicationProxy.GetManageableAppLicensesForProductIds"))
			{
				Guid rawPartitionId = SPServiceApplicationProxyUtilities.GetRawPartitionId(this, siteSubscriptionId);
				AppManagementServiceApplicationProxy.ResultsWithCount resultsWithCount = null;
				byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty);
				byte[] array2 = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, AppManagementServiceApplicationProxy.MaxGuid);
				SqlParameter sqlParameter = null;
				SqlParameter sqlParameter2 = null;
				int requiredCount = productIds.Length;
				SPStoredProceduresAppMng.tvpCompositePartitionKeyList tvpCompositePartitionKeyList;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetManageableAppLicensesForProductIds(out tvpCompositePartitionKeyList, out sqlParameter, out sqlParameter2))
				{
					foreach (Guid guid in productIds)
					{
						tvpCompositePartitionKeyList.Add(AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, guid));
					}
					resultsWithCount = (AppManagementServiceApplicationProxy.ResultsWithCount)AppManagementServiceApplicationProxy.ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
					{
						AppManagementServiceApplicationProxy.ResultsWithCount resultsWithCount2 = new AppManagementServiceApplicationProxy.ResultsWithCount();
						object obj;
						using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
						{
							List<SPManageableAppLicense> list = new List<SPManageableAppLicense>();
							while (spsqlDataReader.Read())
							{
								SPManageableAppLicense spmanageableAppLicense = AppManagementServiceApplicationProxy.CreateManageableAppLicenseFromReader(spsqlDataReader);
								list.Add(spmanageableAppLicense);
							}
							resultsWithCount2.Result = list;
							obj = resultsWithCount2;
						}
						return obj;
					}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
					{
						continueOnNextDatabase = true;
						AppManagementServiceApplicationProxy.ResultsWithCount resultsWithCount3 = recordsObj as AppManagementServiceApplicationProxy.ResultsWithCount;
						List<SPManageableAppLicense> list2 = (List<SPManageableAppLicense>)resultsWithCount3.Result;
						int uniqueProductIdCount = this.GetUniqueProductIdCount(list2);
						continueOnNextDatabase = uniqueProductIdCount < requiredCount;
						AppManagementServiceApplicationProxy.ResultsWithCount resultsWithCount4 = stateObject as AppManagementServiceApplicationProxy.ResultsWithCount;
						if (resultsWithCount4 == null)
						{
							resultsWithCount4 = new AppManagementServiceApplicationProxy.ResultsWithCount();
							resultsWithCount4.Result = new List<SPManageableAppLicense>();
						}
						((List<SPManageableAppLicense>)resultsWithCount4.Result).AddRange(list2);
						return resultsWithCount4;
					}, this, spsqlCommand, array, array2, false, this.PartitionKeySize);
				}
				enumerable = (List<SPManageableAppLicense>)resultsWithCount.Result;
			}
			return enumerable;
		}

		// Token: 0x06021915 RID: 137493 RVA: 0x00BB60A0 File Offset: 0x00BB42A0
		public int GetUniqueProductIdCount(List<SPManageableAppLicense> licenses)
		{
			List<Guid> list = new List<Guid>();
			foreach (SPManageableAppLicense spmanageableAppLicense in licenses)
			{
				if (!list.Contains(spmanageableAppLicense.ProductId))
				{
					list.Add(spmanageableAppLicense.ProductId);
				}
			}
			return list.Count;
		}

		// Token: 0x06021916 RID: 137494 RVA: 0x00BB6180 File Offset: 0x00BB4380
		public SPAppLicenseUser[] AddUserLicenseAssignments(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] users)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SPStoredProceduresAppMng.tvpUserList tvpUserList = null;
			SqlParameter errorCodeParameter = null;
			List<SPAppLicenseUser> list = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_AddUserLicenseAssignments(out tvpUserList, new Guid?(licenseId), array, currentUserKey, out errorCodeParameter))
			{
				if (users != null)
				{
					foreach (SPAppLicenseUser spappLicenseUser in users)
					{
						tvpUserList.Add(spappLicenseUser.Identity, spappLicenseUser.Key);
					}
				}
				list = (List<SPAppLicenseUser>)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						List<SPAppLicenseUser> list2 = new List<SPAppLicenseUser>();
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else
						{
							while (spsqlDataReader.Read())
							{
								list2.Add(AppManagementServiceApplicationProxy.CreateAppLicenseUserFromReader(spsqlDataReader));
							}
							obj = list2;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
			return list.ToArray();
		}

		// Token: 0x06021917 RID: 137495 RVA: 0x00BB62CC File Offset: 0x00BB44CC
		public SPAppLicenseUser[] RemoveUserLicenseAssignments(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] users)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SPStoredProceduresAppMng.tvpUserList tvpUserList = null;
			SqlParameter errorCodeParameter = null;
			List<SPAppLicenseUser> list = new List<SPAppLicenseUser>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_RemoveUserLicenseAssignments(out tvpUserList, new Guid?(licenseId), array, currentUserKey, out errorCodeParameter))
			{
				if (users != null)
				{
					foreach (SPAppLicenseUser spappLicenseUser in users)
					{
						tvpUserList.Add(spappLicenseUser.Identity, spappLicenseUser.Key);
					}
				}
				list = (List<SPAppLicenseUser>)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						List<SPAppLicenseUser> list2 = new List<SPAppLicenseUser>();
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else
						{
							while (spsqlDataReader.Read())
							{
								list2.Add(AppManagementServiceApplicationProxy.CreateAppLicenseUserFromReader(spsqlDataReader));
							}
							obj = list2;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
			return list.ToArray();
		}

		// Token: 0x06021918 RID: 137496 RVA: 0x00BB63D4 File Offset: 0x00BB45D4
		public void RegisterAppIdForProductId(Guid productId, string appId, Guid appInstanceId)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_RegisterOAuthAppIdWithProduct(array, appId, new Guid?(appInstanceId), out errorCodeParameter))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
					return null;
				}, this, spsqlCommand, array);
			}
		}

		// Token: 0x06021919 RID: 137497 RVA: 0x00BB647C File Offset: 0x00BB467C
		public void UnregisterAppIdForProductId(Guid productId, string appId, Guid appInstanceId)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_RemoveRegisteredOAuthAppId(array, appId, new Guid?(appInstanceId), out errorCodeParameter))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
					return null;
				}, this, spsqlCommand, array);
			}
		}

		// Token: 0x0602191A RID: 137498 RVA: 0x00BB658C File Offset: 0x00BB478C
		public IEnumerable<SPAppLicenseUser> GetLicenseDirectorsForLicenseById(string currentUserKey, Guid licenseId, Guid productId, int pageSize, int startingUserNumber)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SqlParameter errorCodeParameter = null;
			AppManagementServiceApplicationProxy.ResultsWithCount resultsWithCount = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetLicenseDirectorsForLicenseById(new Guid?(licenseId), array, currentUserKey, new int?(pageSize), new int?(startingUserNumber), out errorCodeParameter))
			{
				resultsWithCount = (AppManagementServiceApplicationProxy.ResultsWithCount)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else
						{
							AppManagementServiceApplicationProxy.ResultsWithCount resultsWithCount2 = new AppManagementServiceApplicationProxy.ResultsWithCount();
							List<SPAppLicenseUser> list = new List<SPAppLicenseUser>();
							resultsWithCount2.Result = list;
							while (spsqlDataReader.Read())
							{
								SPAppLicenseUser spappLicenseUser = AppManagementServiceApplicationProxy.CreateAppLicenseUserFromReader(spsqlDataReader);
								list.Add(spappLicenseUser);
							}
							resultsWithCount2.Count = AppManagementServiceApplicationProxy.ReadPageTotalCount(spsqlDataReader);
							obj = resultsWithCount2;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
			return (IEnumerable<SPAppLicenseUser>)resultsWithCount.Result;
		}

		// Token: 0x0602191B RID: 137499 RVA: 0x00BB66AC File Offset: 0x00BB48AC
		public IEnumerable<SPAppLicenseUser> AddLicenseDirectors(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] users)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SPStoredProceduresAppMng.tvpUserList tvpUserList = null;
			SqlParameter errorCodeParameter = null;
			List<SPAppLicenseUser> list = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_AddLicenseDirectors(out tvpUserList, new Guid?(licenseId), array, currentUserKey, out errorCodeParameter))
			{
				if (users != null)
				{
					foreach (SPAppLicenseUser spappLicenseUser in users)
					{
						tvpUserList.Add(spappLicenseUser.Identity, spappLicenseUser.Key);
					}
				}
				list = (List<SPAppLicenseUser>)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						List<SPAppLicenseUser> list2 = new List<SPAppLicenseUser>();
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else
						{
							while (spsqlDataReader.Read())
							{
								list2.Add(AppManagementServiceApplicationProxy.CreateAppLicenseUserFromReader(spsqlDataReader));
							}
							obj = list2;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
			return list;
		}

		// Token: 0x0602191C RID: 137500 RVA: 0x00BB67F4 File Offset: 0x00BB49F4
		public IEnumerable<SPAppLicenseUser> RemoveLicenseDirectors(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] users)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SPStoredProceduresAppMng.tvpUserList tvpUserList = null;
			SqlParameter errorCodeParameter = null;
			List<SPAppLicenseUser> list = new List<SPAppLicenseUser>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_RemoveLicenseDirectors(out tvpUserList, new Guid?(licenseId), array, currentUserKey, out errorCodeParameter))
			{
				if (users != null)
				{
					foreach (SPAppLicenseUser spappLicenseUser in users)
					{
						tvpUserList.Add(spappLicenseUser.Identity, spappLicenseUser.Key);
					}
				}
				list = (List<SPAppLicenseUser>)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						List<SPAppLicenseUser> list2 = new List<SPAppLicenseUser>();
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else
						{
							while (spsqlDataReader.Read())
							{
								list2.Add(AppManagementServiceApplicationProxy.CreateAppLicenseUserFromReader(spsqlDataReader));
							}
							obj = list2;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
			return list;
		}

		// Token: 0x0602191D RID: 137501 RVA: 0x00BB6940 File Offset: 0x00BB4B40
		public IList<SPAppLicense> GetManageableAppLicensesForApp(string currentUserKey, Guid productId, int limitCount)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			IList<SPAppLicense> list = null;
			SqlParameter errorCodeParameter = null;
			byte[] array2 = array;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetManageableAppLicensesForApp(currentUserKey, array2, new int?(limitCount), out errorCodeParameter))
			{
				list = (IList<SPAppLicense>)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						List<SPAppLicense> list2 = new List<SPAppLicense>();
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else
						{
							while (spsqlDataReader.Read())
							{
								list2.Add(AppManagementServiceApplicationProxy.CreateManageableAppLicenseFromReader(spsqlDataReader));
							}
							obj = list2;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleLicenseErrorCode(errorCodeParameter);
			return list;
		}

		// Token: 0x0602191E RID: 137502 RVA: 0x00BB69DC File Offset: 0x00BB4BDC
		private static AppManagementServiceApplicationProxy.LicenseCounts CreateLicenseCountsFromReader(SPSqlDataReader reader)
		{
			int num = 0;
			return new AppManagementServiceApplicationProxy.LicenseCounts(reader.GetInt32(num++), reader.GetInt32(num++));
		}

		// Token: 0x0602191F RID: 137503 RVA: 0x00BB6A08 File Offset: 0x00BB4C08
		private static SPManageableAppLicense CreateManageableAppLicenseFromReader(SPSqlDataReader reader)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid guid = Guid.Empty;
			DateTime dateTime = DateTime.MaxValue;
			string text = string.Empty;
			num = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, num, out empty, out empty2);
			guid = reader.GetGuid(num++);
			SPAppLicenseType spappLicenseType = AppManagementServiceApplicationProxy.ConvertByteToLicenseType(reader.GetByte(num++));
			string text2 = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			string text3 = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			int num2 = AppManagementServiceApplicationProxy.ReadCount(reader, num++);
			int num3 = AppManagementServiceApplicationProxy.ReadCount(reader, num++);
			dateTime = AppManagementServiceApplicationProxy.ReadDateTimeReturnMaxIfNull(reader, num++);
			string @string = reader.GetString(num++);
			string text4 = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			string text5 = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			SPAppLicenseRights spappLicenseRights = (reader.IsDBNull(num) ? SPAppLicenseRights.None : ((SPAppLicenseRights)Enum.ToObject(typeof(SPAppLicenseRights), reader.GetByte(num++))));
			OfficeMarketplaceLicenseType officeMarketplaceLicenseType = (OfficeMarketplaceLicenseType)Enum.ToObject(typeof(OfficeMarketplaceLicenseType), reader.GetByte(num++));
			string string2 = reader.GetString(num++);
			string string3 = reader.GetString(num++);
			string string4 = reader.GetString(num++);
			bool boolean = reader.GetBoolean(num++);
			bool boolean2 = reader.GetBoolean(num++);
			int remainingDays = AppManagementServiceApplicationProxy.GetRemainingDays(reader, num++);
			bool boolean3 = reader.GetBoolean(num++);
			if (reader.FieldCount > num)
			{
				text = reader.GetString(num++);
			}
			return new SPManageableAppLicense(guid, empty, empty2, spappLicenseType, text2, text3, num2, num3, dateTime, new SPLicensedAppInfo(@string, empty, empty2, (text4 == null) ? null : new Uri(text4), text5), spappLicenseRights, officeMarketplaceLicenseType, string2, string3, string4, boolean, boolean2, remainingDays, boolean3, text);
		}

		// Token: 0x06021920 RID: 137504 RVA: 0x00BB6BE8 File Offset: 0x00BB4DE8
		private static SPMarketplaceAppInfo CreateMarketPlaceAppInfoFromReader(SPSqlDataReader reader)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			num = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, num, out empty, out empty2);
			return new SPMarketplaceAppInfo(empty, empty2, AppManagementServiceApplicationProxy.ReadString(reader, num++), AppManagementServiceApplicationProxy.ReadString(reader, num++), AppManagementServiceApplicationProxy.ReadString(reader, num++));
		}

		// Token: 0x06021921 RID: 137505 RVA: 0x00BB6C38 File Offset: 0x00BB4E38
		private static SPAppLicense[] GetAppLicenseCollectionFromSqlDataReader(SPSqlDataReader reader)
		{
			List<SPAppLicense> list = new List<SPAppLicense>();
			while (reader.Read())
			{
				SPAppLicense spappLicense = AppManagementServiceApplicationProxy.CreateAppLicenseFromReader(reader, false);
				if (spappLicense != null)
				{
					list.Add(spappLicense);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06021922 RID: 137506 RVA: 0x00BB6C70 File Offset: 0x00BB4E70
		private static SPQueryableBasicAppInfo CreateQueryableBasicAppInfoFromReader(SPSqlDataReader reader)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			num = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, num, out empty, out empty2);
			Guid guid = empty;
			Guid guid2 = empty2;
			return new SPQueryableBasicAppInfo(reader.GetString(num++), reader.GetDateTime(num++), guid, guid2);
		}

		// Token: 0x06021923 RID: 137507 RVA: 0x00BB6CBC File Offset: 0x00BB4EBC
		private static SPQueryableManageableAppInfo CreateQueryableManageableAppInfoFromReader(SPSqlDataReader reader)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			num = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, num, out empty, out empty2);
			Guid guid = empty;
			Guid guid2 = empty2;
			return new SPQueryableManageableAppInfo(reader.GetString(num++), reader.GetDateTime(num++), guid, guid2, AppManagementServiceApplicationProxy.ConvertByteToLicenseType(reader.GetByte(num++)), reader.GetBoolean(num++), reader.GetBoolean(num++));
		}

		// Token: 0x06021924 RID: 137508 RVA: 0x00BB6D2C File Offset: 0x00BB4F2C
		private static SPDisplayableEntitledAppInfo CreateDisplayableEntitledAppInfoFromQueryableBasicAppInfoAndReader(Dictionary<Guid, SPQueryableBasicAppInfo> basicInfoFromGetEntitledApps, SPSqlDataReader reader)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			num = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, num, out empty, out empty2);
			SPQueryableBasicAppInfo spqueryableBasicAppInfo = basicInfoFromGetEntitledApps[empty2];
			Guid guid = empty;
			Guid guid2 = empty2;
			string @string = reader.GetString(num++);
			string string2 = reader.GetString(num++);
			string string3 = reader.GetString(num++);
			return new SPDisplayableEntitledAppInfo(spqueryableBasicAppInfo.AppName, spqueryableBasicAppInfo.AppearanceDate, guid, guid2, new Uri(AppManagementServiceApplicationProxy.ReadString(reader, num++)), reader.GetString(num++), @string, string2, string3, (reader.FieldCount > num) ? reader.GetString(num++) : string.Empty);
		}

		// Token: 0x06021925 RID: 137509 RVA: 0x00BB6DDC File Offset: 0x00BB4FDC
		private static SPDisplayableManageableAppInfo CreateDisplayableManageableAppInfoFromQueryableManageableAppInfoAndReader(Dictionary<Guid, SPQueryableManageableAppInfo> basicInfoFromGetEntitledApps, SPSqlDataReader reader)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			num = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, num, out empty, out empty2);
			SPQueryableManageableAppInfo spqueryableManageableAppInfo = basicInfoFromGetEntitledApps[empty2];
			Guid guid = empty;
			Guid guid2 = empty2;
			string @string = reader.GetString(num++);
			string string2 = reader.GetString(num++);
			string string3 = reader.GetString(num++);
			return new SPDisplayableManageableAppInfo(spqueryableManageableAppInfo.AppName, spqueryableManageableAppInfo.AppearanceDate, guid, guid2, spqueryableManageableAppInfo.LicenseType, spqueryableManageableAppInfo.IsLicenseExpired, spqueryableManageableAppInfo.IsTokenExpired, new Uri(AppManagementServiceApplicationProxy.ReadString(reader, num++)), reader.GetString(num++), @string, string2, string3, (reader.FieldCount > num) ? reader.GetString(num++) : string.Empty);
		}

		// Token: 0x06021926 RID: 137510 RVA: 0x00BB6E9B File Offset: 0x00BB509B
		private static SPAppLicenseUser CreateAppLicenseUserFromReader(SPSqlDataReader reader)
		{
			return new SPAppLicenseUser(AppManagementServiceApplicationProxy.ReadString(reader, 0), AppManagementServiceApplicationProxy.ReadString(reader, 1));
		}

		// Token: 0x06021927 RID: 137511 RVA: 0x00BB6EB0 File Offset: 0x00BB50B0
		private static int ReadPageTotalCount(SPSqlDataReader reader)
		{
			int num = -1;
			if (reader.NextResult() && reader.Read())
			{
				num = reader.GetInt32(0);
			}
			return num;
		}

		// Token: 0x06021928 RID: 137512 RVA: 0x00BB6ED8 File Offset: 0x00BB50D8
		private static DateTime ReadDateTimeReturnMaxIfNull(SPSqlDataReader reader, int ordinal)
		{
			if (reader.IsDBNull(ordinal))
			{
				return DateTime.MaxValue;
			}
			return reader.GetDateTime(ordinal);
		}

		// Token: 0x06021929 RID: 137513 RVA: 0x00BB6EF0 File Offset: 0x00BB50F0
		private static string ReadString(SPSqlDataReader reader, int ordinal)
		{
			if (reader.IsDBNull(ordinal))
			{
				return null;
			}
			return reader.GetString(ordinal);
		}

		// Token: 0x0602192A RID: 137514 RVA: 0x00BB6F04 File Offset: 0x00BB5104
		private static int ReadCount(SPSqlDataReader reader, int ordinal)
		{
			if (reader.IsDBNull(ordinal))
			{
				return -1;
			}
			return reader.GetInt32(ordinal);
		}

		// Token: 0x0602192B RID: 137515 RVA: 0x00BB6F18 File Offset: 0x00BB5118
		private static int ReadByte(SPSqlDataReader reader, int ordinal)
		{
			if (reader.IsDBNull(ordinal))
			{
				return -1;
			}
			return (int)reader.GetByte(ordinal);
		}

		// Token: 0x0602192C RID: 137516 RVA: 0x00BB6F2C File Offset: 0x00BB512C
		private static double ReadDouble(SPSqlDataReader reader, int ordinal)
		{
			if (reader.IsDBNull(ordinal))
			{
				return -1.0;
			}
			return reader.GetDouble(ordinal);
		}

		// Token: 0x0602192D RID: 137517 RVA: 0x00BB6F48 File Offset: 0x00BB5148
		private static int ReadRemainingMinutes(SPSqlDataReader reader, int ordinal)
		{
			if (reader.IsDBNull(ordinal))
			{
				return int.MaxValue;
			}
			return reader.GetInt32(ordinal);
		}

		// Token: 0x0602192E RID: 137518 RVA: 0x00BB6F60 File Offset: 0x00BB5160
		private static int GetRemainingDays(SPSqlDataReader reader, int ordinal)
		{
			int num;
			if ((num = AppManagementServiceApplicationProxy.ReadRemainingMinutes(reader, ordinal)) != 2147483647)
			{
				return num / 1440;
			}
			return int.MaxValue;
		}

		// Token: 0x0602192F RID: 137519 RVA: 0x00BB6F8C File Offset: 0x00BB518C
		private static Guid ReadGuid(SPSqlDataReader reader, int ordinal)
		{
			if (reader.IsDBNull(ordinal))
			{
				return Guid.Empty;
			}
			return reader.GetGuid(ordinal);
		}

		// Token: 0x06021930 RID: 137520 RVA: 0x00BB6FA4 File Offset: 0x00BB51A4
		private static void HandleLicenseErrorCode(SqlParameter errorParameter)
		{
			switch ((int)errorParameter.Value)
			{
			case -17:
				ULS.SendTraceTag(2359510U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "There has been an attempt of addition of managers exceeding the maximum allowed limit on a license.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMaxLicenseDirectorCountExceededError", new object[0]));
			case -16:
				ULS.SendTraceTag(2359509U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A license of multi-user type and with 0 seats has been tried to be imported/updated.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementZeroMaxUserCountOnLicenseError", new object[0]));
			case -14:
				ULS.SendTraceTag(2359508U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A licensing operation supported by only multi user type licenses is inititated on an all users license.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseLicenseTypeIsAllUsersError", new object[0]));
			case -13:
				ULS.SendTraceTag(2359507U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "An expired trial license has been tried to be imported or updated.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentCulture, "AppManagementExpiredLicenseImportedError", new object[0]));
			case -8:
				ULS.SendTraceTag(2359505U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A <license ID, tenant ID, product ID> triple supplied for a licensing operation could not be found in the App Management Service Database.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementNonExistingAppLicensePairError", new object[0]));
			case -7:
				ULS.SendTraceTag(2359504U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Data integrity of App Management Service Database is broken, action is required.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseCatastrophicFailureError", new object[0]));
			case -6:
				ULS.SendTraceTag(2359503U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "There has been an attempt of addition of users exceeding the number of available seats for the multi-user license.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseMaxUserCountExceededError", new object[0]));
			case -5:
				ULS.SendTraceTag(2359502U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A licensing operation targeted a license that does not exist anymore.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoLicenseWithTheGivenConditionError", new object[0]));
			case -4:
				ULS.SendTraceTag(2359501U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A license or users/managers associated with a license is trying to be read, altered or deleted by a user who is not a manager for the license.");
				throw new UnauthorizedAccessException();
			case -3:
				ULS.SendTraceTag(2359500U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "The license currently being imported is of all users type, yet there is a seat limit specified on the license.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseUnexpectedMaxUserCountError", new object[0]));
			case -2:
				ULS.SendTraceTag(2359499U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "The license currently being imported is of multi-user type and seat number is not specified for the license.");
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoMaxUserCountError", new object[0]));
			case 0:
				return;
			}
			ULS.SendTraceTag(2359511U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An unknown and unforeseen error has occured during a licensing operation.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseUnknownError", new object[0]));
		}

		// Token: 0x06021931 RID: 137521 RVA: 0x00BB724C File Offset: 0x00BB544C
		private static SPAppLicenseType ConvertByteToLicenseType(byte byteValue)
		{
			switch (byteValue)
			{
			case 0:
				return SPAppLicenseType.FullMultiUser;
			case 1:
				return SPAppLicenseType.FullAllUsers;
			case 2:
				return SPAppLicenseType.TrialMultiUser;
			case 3:
				return SPAppLicenseType.TrialAllUsers;
			default:
				throw new InvalidOperationException("Value is not a valid license type.");
			}
		}

		// Token: 0x06021932 RID: 137522 RVA: 0x00BB7285 File Offset: 0x00BB5485
		internal static Guid GetDeploymentIdFromSqlDataReader(SPSqlDataReader reader)
		{
			return reader.GetGuid(0);
		}

		// Token: 0x06021933 RID: 137523 RVA: 0x00BB7290 File Offset: 0x00BB5490
		internal static SPAppLicense CreateAppLicenseFromReader(SPSqlDataReader reader, bool skipTokenValidation = false)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			if (skipTokenValidation)
			{
				string @string = reader.GetString(num++);
				string string2 = reader.GetString(num++);
				string string3 = reader.GetString(num++);
				Guid guid = (((num = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, num, out empty, out empty2)) == 0) ? empty : empty);
				Guid guid2 = empty2;
				return new SPAppLicense(reader.GetGuid(num++), guid, guid2, AppManagementServiceApplicationProxy.ConvertByteToLicenseType(reader.GetByte(num++)), reader.GetString(num++), AppManagementServiceApplicationProxy.ReadCount(reader, num++), AppManagementServiceApplicationProxy.ReadCount(reader, num++), AppManagementServiceApplicationProxy.ReadDateTimeReturnMaxIfNull(reader, num++), reader.GetString(num++), reader.GetGuid(num++), reader.GetDateTime(num++), reader.GetDateTime(num++), string2, string3, @string, reader.GetBoolean(num++), reader.GetBoolean(num++), (OfficeMarketplaceLicenseType)Enum.ToObject(typeof(OfficeMarketplaceLicenseType), reader.GetByte(num++)), reader.GetBoolean(num++), AppManagementServiceApplicationProxy.GetRemainingDays(reader, num++));
			}
			SPAppLicense spappLicense = SPAppLicense.CreateAppLicenseFromEntitlementToken(reader.GetString(num++), reader.GetString(num++), reader.GetString(num++), null);
			string rawXMLLicenseToken = spappLicense.RawXMLLicenseToken;
			string contentMarket = spappLicense.ContentMarket;
			string billingMarket = spappLicense.BillingMarket;
			Guid guid3 = (((num = AppManagementServiceApplicationProxy.GetIdsFromCompositePartitionKey(reader, num, out empty, out empty2)) == 0) ? empty : empty);
			Guid guid4 = empty2;
			SPAppLicense spappLicense2 = new SPAppLicense(reader.GetGuid(num++), guid3, guid4, AppManagementServiceApplicationProxy.ConvertByteToLicenseType(reader.GetByte(num++)), reader.GetString(num++), AppManagementServiceApplicationProxy.ReadCount(reader, num++), AppManagementServiceApplicationProxy.ReadCount(reader, num++), AppManagementServiceApplicationProxy.ReadDateTimeReturnMaxIfNull(reader, num++), reader.GetString(num++), reader.GetGuid(num++), reader.GetDateTime(num++), reader.GetDateTime(num++), contentMarket, billingMarket, rawXMLLicenseToken, reader.GetBoolean(num++), reader.GetBoolean(num++), (OfficeMarketplaceLicenseType)Enum.ToObject(typeof(OfficeMarketplaceLicenseType), reader.GetByte(num++)), reader.GetBoolean(num++), AppManagementServiceApplicationProxy.GetRemainingDays(reader, num++));
			if (!spappLicense.ProductId.Equals(spappLicense2.ProductId) || !spappLicense.LicenseType.Equals(spappLicense2.LicenseType) || !spappLicense.OmexLicenseType.Equals(spappLicense2.OmexLicenseType) || !spappLicense.PurchaserIdentity.Equals(spappLicense2.PurchaserIdentity) || !spappLicense.MaxUserCount.Equals(spappLicense2.MaxUserCount) || !SPAppLicense.CheckEqualityForDateTimePropertyOfAppLicenses(spappLicense2.ExpirationDate, spappLicense.ExpirationDate) || !spappLicense.AssetId.Equals(spappLicense2.AssetId) || !spappLicense.DeploymentId.Equals(spappLicense2.DeploymentId) || !SPAppLicense.CheckEqualityForDateTimePropertyOfAppLicenses(spappLicense2.LicenseAcquisitionDate, spappLicense.LicenseAcquisitionDate) || !SPAppLicense.CheckEqualityForDateTimePropertyOfAppLicenses(spappLicense2.TokenExpiryDate, spappLicense.TokenExpiryDate) || !spappLicense.IsTestLicense.Equals(spappLicense2.IsTestLicense))
			{
				ULS.SendTraceTag(1868430U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "One of the licenses in the licensing database seems to be tampered with\nThe row in the license database has the key:\nTenant ID : {0}\nProduct ID : {1}\nPurchaser ID : {2}\n\nThe key identifiers of the license token stored in the row is:\nDeployment ID: {3}\nProduct ID: {4}\nPurchaser ID: {5}\n", new object[] { spappLicense2.TenantId, spappLicense2.ProductId, spappLicense2.PurchaserIdentity, spappLicense.DeploymentId, spappLicense.ProductId, spappLicense.PurchaserIdentity }));
				return null;
			}
			return spappLicense2;
		}

		// Token: 0x06021934 RID: 137524 RVA: 0x00BB7678 File Offset: 0x00BB5878
		internal static SPScaleOutDatabaseQueryErrorCode GetScaleOutDatabaseQueryErrorCode(SqlParameter errorCodeParameter)
		{
			SPScaleOutDatabaseQueryErrorCode spscaleOutDatabaseQueryErrorCode;
			if (errorCodeParameter.Value != null)
			{
				int num = (int)errorCodeParameter.Value;
				if (num == -1000)
				{
					spscaleOutDatabaseQueryErrorCode = SPScaleOutDatabaseQueryErrorCode.MappingError;
				}
				else if (num == -19)
				{
					spscaleOutDatabaseQueryErrorCode = SPScaleOutDatabaseQueryErrorCode.InconsistentAppState;
				}
				else
				{
					spscaleOutDatabaseQueryErrorCode = SPScaleOutDatabaseQueryErrorCode.None;
				}
			}
			else
			{
				spscaleOutDatabaseQueryErrorCode = SPScaleOutDatabaseQueryErrorCode.None;
			}
			return spscaleOutDatabaseQueryErrorCode;
		}

		// Token: 0x06021935 RID: 137525 RVA: 0x00BB76B8 File Offset: 0x00BB58B8
		internal static int GetIdsFromCompositePartitionKey(SPSqlDataReader reader, int index, out Guid tenantId, out Guid productId)
		{
			byte[] array = new byte[16];
			byte[] array2 = new byte[16];
			reader.GetBytes(index, 0L, array, 0, 16);
			reader.GetBytes(index++, 17L, array2, 0, 16);
			tenantId = new Guid(array);
			productId = new Guid(array2);
			return index;
		}

		// Token: 0x06021936 RID: 137526 RVA: 0x00BB77AC File Offset: 0x00BB59AC
		public void PutApp(SPAppPrincipalInfo appInfo)
		{
			if (appInfo == null)
			{
				throw new ArgumentNullException("appInfo");
			}
			if (string.IsNullOrEmpty(appInfo.Name))
			{
				throw SPUtility.GetStandardArgumentException("appInfo.Name");
			}
			if (string.IsNullOrEmpty(appInfo.Title))
			{
				throw SPUtility.GetStandardArgumentException("appInfo.Title");
			}
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, appInfo.Name);
			bool flag = SPAppPrincipalInfoSource.None != (appInfo.Source & SPAppPrincipalInfoSource.AzureConrolService);
			SPUserEngagement.WriteLog("AppPrincipalLifeCyclePutApp", new Dictionary<string, object>
			{
				{ "AppPrincipal", appInfo.Name },
				{ "AppTitle", appInfo.Title }
			});
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_PutAppPrincipal(array, appInfo.Title, (appInfo.RedirectUrl == null) ? null : appInfo.RedirectUrl.ToString(), appInfo.GetCommaSeparatedEndpointAuthorities(), new bool?(flag), new bool?(appInfo.IsInternalDirectoryOnlyApp)))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					if (errorCode == SPScaleOutDatabaseQueryErrorCode.InconsistentAppState)
					{
						string text = "internal directory only app";
						if (appInfo.IsInternalDirectoryOnlyApp)
						{
							text = "not " + text;
						}
						ULS.SendTraceTag(2630371U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "An App Principal exists in App Management Shared Service that's preventing this operation to occur. The existing app principal is {0}. If you want to proceed with this operation, you will have to either delete the existing app principal through app management UI or use a different app id for this operation.", new object[] { text });
						throw new InvalidOperationException();
					}
					return null;
				}, this, spsqlCommand, array);
			}
			if (!string.IsNullOrEmpty(appInfo.DelegateAppId))
			{
				byte[] array2 = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, appInfo.DelegateAppId);
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresAppMng.proc_AM_SetAppPrincipalDelegateAppPartitionKey(array, array2))
				{
					AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
					{
						sqlSession.ExecuteNonQuery(command);
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
						return null;
					}, this, spsqlCommand2, array);
				}
			}
		}

		// Token: 0x06021937 RID: 137527 RVA: 0x00BB79F8 File Offset: 0x00BB5BF8
		public SPAppPrincipalInfo GetApp(string appId)
		{
			byte[] compositePartitionKey = this.GetCompositePartitionKey(appId);
			SPAppPrincipalInfo spappPrincipalInfo = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetAppPrincipal(compositePartitionKey))
			{
				spappPrincipalInfo = (SPAppPrincipalInfo)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					SPAppPrincipalInfo spappPrincipalInfo2 = null;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(spsqlDataReader);
						if (errorCode == SPScaleOutDatabaseQueryErrorCode.None && spsqlDataReader.Read())
						{
							spappPrincipalInfo2 = this.CreateAppInfo(spsqlDataReader);
						}
					}
					return spappPrincipalInfo2;
				}, this, spsqlCommand, compositePartitionKey);
			}
			if (spappPrincipalInfo == null)
			{
				ULS.SendTraceTag(3486622U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot find app with id '{0}'.", new object[] { appId });
			}
			return spappPrincipalInfo;
		}

		// Token: 0x06021938 RID: 137528 RVA: 0x00BB7A7C File Offset: 0x00BB5C7C
		public SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool allowDelegateAppPartitionKey)
		{
			return this.GetAppPermissions(appId, providerTypeId, allowDelegateAppPartitionKey, string.Empty);
		}

		// Token: 0x06021939 RID: 137529 RVA: 0x00BB7A8C File Offset: 0x00BB5C8C
		internal SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool allowDelegateAppPartitionKey, string appPrincipalPerms)
		{
			SPServiceContext spserviceContext = SPServiceContext.Current;
			Guid rawPartitionId = this.GetRawPartitionId(spserviceContext);
			appId = SPAppPrincipalInfo.NormalizeAppIdentifier(spserviceContext, appId);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, appId);
			SPAppPrincipalWithTenantPermissions appPermissions = this.GetAppPermissions(array, providerTypeId, allowDelegateAppPartitionKey, appPrincipalPerms);
			if (appPermissions == null)
			{
				ULS.SendTraceTag(3486623U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot find permissions for app with identity '{0}'.", new object[] { appId });
			}
			return appPermissions;
		}

		// Token: 0x0602193A RID: 137530 RVA: 0x00BB7E9C File Offset: 0x00BB609C
		private SPAppPrincipalWithTenantPermissions GetAppPermissions(byte[] compositePartitionKey, Guid? providerTypeId, bool allowDelegateAppPartitionKey, string appPrincipalPerms)
		{
			byte[] delegateAppPartitionKey = null;
			SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetAppPrincipalPerms(compositePartitionKey, providerTypeId, new bool?(allowDelegateAppPartitionKey));
			SPAppPrincipalWithTenantPermissions spappPrincipalWithTenantPermissions;
			using (spsqlCommand)
			{
				spappPrincipalWithTenantPermissions = (SPAppPrincipalWithTenantPermissions)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					List<SPAppPrincipalTenantPermissionInfo> list = new List<SPAppPrincipalTenantPermissionInfo>();
					SPAppPrincipalInfo spappPrincipalInfo = null;
					SPAppPrincipalInstallationMetadata spappPrincipalInstallationMetadata = null;
					Guid? guid = null;
					string text = null;
					bool flag = false;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(spsqlDataReader);
						if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
						{
							spappPrincipalInfo = null;
							if (!spsqlDataReader.Read())
							{
								return null;
							}
							spappPrincipalInfo = this.CreateAppInfo(spsqlDataReader);
							int num = 5;
							if (!spsqlDataReader.IsDBNull(num))
							{
								guid = new Guid?(spsqlDataReader.GetGuid(num));
							}
							num++;
							text = AppManagementServiceApplicationProxy.ReadString(spsqlDataReader, num++);
							delegateAppPartitionKey = AppManagementServiceApplication.ReadBytes(spsqlDataReader, num++);
							if (!spsqlDataReader.NextResult())
							{
								ULS.SendTraceTag(3486624U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "Unexpected data from proc_AM_GetAppPrincipalPerms stored procedure.");
								throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError", new object[0]));
							}
							if (!string.IsNullOrWhiteSpace(appPrincipalPerms))
							{
								ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = SPAppPermissionProvider.CreateProviders();
								using (IEnumerator<SPAppPermissionProvider> enumerator = readOnlyCollection.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										SPAppPermissionProvider spappPermissionProvider = enumerator.Current;
										SPAppPermissionRequestContext spappPermissionRequestContext = new SPAppPermissionRequestContext();
										spappPermissionRequestContext.PermissionScopeString = appPrincipalPerms;
										spappPermissionProvider.PermissionRequestContext = spappPermissionRequestContext;
										spappPermissionProvider.GrantPermissionsWithoutConsentFromToken(spappPermissionRequestContext);
										if (spappPermissionProvider.PermissionRequestContext.GetTenantScopedPermissions() != null)
										{
											list.Add(new SPAppPrincipalTenantPermissionInfo(spappPrincipalInfo, spappPermissionProvider.GetType().GUID)
											{
												Perm = spappPermissionProvider.PermissionRequestContext.GetTenantScopedPermissions()
											});
											flag = true;
										}
									}
									goto IL_027A;
								}
							}
							string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(spappPrincipalInfo.Name);
							SPWellKnownAppPrincipal spwellKnownAppPrincipal = null;
							bool flag2 = SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal(clientIdFromAppPrincipalEncodedClaim, out spwellKnownAppPrincipal);
							if (flag2)
							{
								ULS.SendTraceTag(4030731U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId {0} is a well known app principal. Returning {1} permissions for it.", new object[]
								{
									spappPrincipalInfo.Name,
									spwellKnownAppPrincipal.Permissions.Count<SPWellKnownAppPermission>()
								});
								foreach (SPWellKnownAppPermission spwellKnownAppPermission in spwellKnownAppPrincipal.Permissions)
								{
									list.Add(new SPAppPrincipalTenantPermissionInfo(spappPrincipalInfo, spwellKnownAppPermission.ProviderTypeId)
									{
										Perm = spwellKnownAppPermission.Permissions
									});
								}
								if (spwellKnownAppPrincipal.AllowAppOnlyPolicy)
								{
									spappPrincipalInfo.Flag |= 4;
								}
							}
							else
							{
								while (spsqlDataReader.Read())
								{
									SPAppPrincipalTenantPermissionInfo spappPrincipalTenantPermissionInfo = this.CreateAppPermissionInfo(spappPrincipalInfo, spsqlDataReader);
									list.Add(spappPrincipalTenantPermissionInfo);
								}
							}
							IL_027A:
							spsqlDataReader.NextResult();
							if (!spsqlDataReader.NextResult())
							{
								ULS.SendTraceTag(3672088U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal instance for app principal {0} is not available.", new object[] { spappPrincipalInfo.Name });
							}
							else if (spsqlDataReader.Read())
							{
								spappPrincipalInstallationMetadata = this.GetAppInstallationMetadata(spsqlDataReader);
							}
							else
							{
								ULS.SendTraceTag(3672089U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal instance for app principal {0} is not available.", new object[] { spappPrincipalInfo.Name });
							}
							if (spappPrincipalInstallationMetadata == null)
							{
								spappPrincipalInstallationMetadata = new SPAppPrincipalInstallationMetadata(Guid.Empty, string.Empty, string.Empty, SPAppSource.InvalidSource);
							}
						}
					}
					return new SPAppPrincipalWithTenantPermissions(spappPrincipalInfo, spappPrincipalInstallationMetadata, list.AsReadOnly(), flag)
					{
						AppInstanceId = guid,
						DeploymentData = text
					};
				}, this, spsqlCommand, compositePartitionKey);
			}
			if (allowDelegateAppPartitionKey && delegateAppPartitionKey != null && !delegateAppPartitionKey.SequenceEqual<byte>(compositePartitionKey))
			{
				return this.GetAppPermissions(delegateAppPartitionKey, providerTypeId, false, appPrincipalPerms);
			}
			return spappPrincipalWithTenantPermissions;
		}

		// Token: 0x0602193B RID: 137531 RVA: 0x00BB7F64 File Offset: 0x00BB6164
		public void RemoveAppPermission(string appId, Guid? providerTypeId)
		{
			byte[] compositePartitionKey = this.GetCompositePartitionKey(appId);
			string text = string.Empty;
			if (SPContext.IsCurrentContextInitialized)
			{
				text = SPUtility.GetUserIdentityForAppPermissions(SPContext.Current.Web);
				if (AppRegistrationAdmin.IsAppAuditEnabled(SPContext.Current.Site))
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "<PermissionRemoved><AppId>{0}</AppId><ProviderId>{1}</ProviderId></PermissionRemoved>", new object[]
					{
						SPHttpUtility.HtmlEncode(appId),
						providerTypeId
					});
					AppRegistrationAdmin.LogAppPermissionInformation(SPContext.Current.Web, text2, SPAuditEventType.AppPermissionDelete);
				}
			}
			SPUserEngagement.WriteLog("AppPrincipalLifeCycleRemoveAppPermission", new Dictionary<string, object> { { "AppPrincipal", appId } });
			ULS.SendTraceTag(7349714U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, ProviderId={1}, User = {2}", new object[] { appId, providerTypeId, text });
			SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_RemoveAppPrincipalPerms(compositePartitionKey, providerTypeId);
			using (spsqlCommand)
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					return null;
				}, this, spsqlCommand, compositePartitionKey);
			}
		}

		// Token: 0x0602193C RID: 137532 RVA: 0x00BB808C File Offset: 0x00BB628C
		internal byte[] GetCompositePartitionKey(string appId)
		{
			if (appId == null)
			{
				throw SPUtility.GetStandardArgumentNullException("appId");
			}
			if (string.IsNullOrWhiteSpace(appId))
			{
				throw SPUtility.GetStandardArgumentException("appId");
			}
			SPServiceContext spserviceContext = SPServiceContext.Current;
			Guid rawPartitionId = this.GetRawPartitionId(spserviceContext);
			appId = SPAppPrincipalInfo.NormalizeAppIdentifier(spserviceContext, appId);
			return AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, appId);
		}

		// Token: 0x0602193D RID: 137533 RVA: 0x00BB815C File Offset: 0x00BB635C
		internal SPAppAttributionData GetAppAttributionData(string appId, CultureInfo curruntUICulture)
		{
			byte[] compositePartitionKey = this.GetCompositePartitionKey(appId);
			SPAppAttributionData spappAttributionData = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetAppAttributionData(compositePartitionKey, curruntUICulture.Name))
			{
				spappAttributionData = (SPAppAttributionData)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(spsqlDataReader);
						SPAppAttributionData spappAttributionData2 = new SPAppAttributionData();
						if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
						{
							if (spsqlDataReader.Read())
							{
								spappAttributionData2.AppInstanceMetadata = this.GetAppInstallationMetadata(spsqlDataReader);
							}
							spsqlDataReader.NextResult();
							if (spsqlDataReader.Read())
							{
								spappAttributionData2.AppPrincipalInfo = this.CreateAppInfo(spsqlDataReader);
							}
						}
						obj = spappAttributionData2;
					}
					return obj;
				}, this, spsqlCommand, compositePartitionKey);
			}
			return spappAttributionData;
		}

		// Token: 0x0602193E RID: 137534 RVA: 0x00BB81C0 File Offset: 0x00BB63C0
		private SPAppPrincipalInstallationMetadata GetAppInstallationMetadata(SPSqlDataReader reader)
		{
			int num = 0;
			Guid guid = AppManagementServiceApplicationProxy.ReadGuid(reader, num++);
			string text = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			string text2 = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			int num2 = AppManagementServiceApplicationProxy.ReadByte(reader, num++);
			SPAppSource spappSource = SPAppSource.InvalidSource;
			if (num2 > -1)
			{
				spappSource = (SPAppSource)Enum.ToObject(typeof(SPAppSource), num2);
			}
			return new SPAppPrincipalInstallationMetadata(guid, text, text2, spappSource);
		}

		// Token: 0x0602193F RID: 137535 RVA: 0x00BB8370 File Offset: 0x00BB6570
		public void PutAppPermission(SPAppPrincipalTenantPermissionInfo permission)
		{
			if (permission == null)
			{
				throw new ArgumentNullException("permission");
			}
			if (permission.AppPrincipal == null)
			{
				throw SPUtility.GetStandardArgumentException("permission.AppPrincipal");
			}
			if (string.IsNullOrEmpty(permission.AppPrincipal.Name))
			{
				throw SPUtility.GetStandardArgumentException("permission.AppPrincipal.Name");
			}
			if (string.IsNullOrEmpty(permission.AppPrincipal.Title))
			{
				throw SPUtility.GetStandardArgumentException("permission.AppPrincipal.Title");
			}
			SPUserEngagement.WriteLog("AppPrincipalLifeCyclePutAppPermission", new Dictionary<string, object>
			{
				{
					"AppPrincipal",
					permission.AppPrincipal.Name
				},
				{
					"AppTitle",
					permission.AppPrincipal.Title
				}
			});
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, permission.AppPrincipal.Name);
			bool flag = SPAppPrincipalInfoSource.None != (permission.AppPrincipal.Source & SPAppPrincipalInfoSource.AzureConrolService);
			string text = string.Empty;
			if (SPContext.IsCurrentContextInitialized)
			{
				text = SPUtility.GetUserIdentityForAppPermissions(SPContext.Current.Web);
				if (AppRegistrationAdmin.IsAppAuditEnabled(SPContext.Current.Site))
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "<PermissionGrant><AppId>{0}</AppId><ProviderId>{1}</ProviderId><Perm>{2}</Perm></PermissionGrant>", new object[]
					{
						SPHttpUtility.HtmlEncode(permission.AppPrincipal.Name),
						permission.ProviderTypeId,
						permission.GetPermBase64String()
					});
					AppRegistrationAdmin.LogAppPermissionInformation(SPContext.Current.Web, text2, SPAuditEventType.AppPermissionGrant);
				}
			}
			ULS.SendTraceTag(7349715U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, ProviderId={1}, Perm = {2}, User = {3}", new object[]
			{
				permission.AppPrincipal.Name,
				permission.ProviderTypeId,
				permission.GetPermBase64String(),
				text
			});
			SqlParameter paramNewVersion;
			SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_PutAppPrincipalPerm(array, permission.AppPrincipal.Title, (permission.AppPrincipal.RedirectUrl == null) ? null : permission.AppPrincipal.RedirectUrl.ToString(), permission.AppPrincipal.GetCommaSeparatedEndpointAuthorities(), new bool?(flag), new Guid?(permission.ProviderTypeId), permission.Perm, permission.Version, out paramNewVersion);
			using (spsqlCommand)
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
					{
						switch ((int)command.ReturnValueParam.Value)
						{
						case -1:
							ULS.SendTraceTag(3486625U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Cannot save permissions for app with id '{0}', permission version '{1}'.", new object[]
							{
								permission.AppPrincipal.Name,
								permission.Version
							});
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SaveConflict", new object[0]));
						case 0:
							permission.Version = new int?((int)paramNewVersion.Value);
							break;
						default:
							ULS.SendTraceTag(3486626U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unexpected return value from proc_AM_PutAppPrincipalPerm stored procedure for app with id '{0}', permission version '{1}'.", new object[]
							{
								permission.AppPrincipal.Name,
								permission.Version
							});
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError", new object[0]));
						}
					}
					return null;
				}, this, spsqlCommand, array);
			}
		}

		// Token: 0x06021940 RID: 137536 RVA: 0x00BB8680 File Offset: 0x00BB6880
		public void UpdateAppPrincipalAppDeploymentData(string appId, Guid? appInstanceId, string deploymentData)
		{
			byte[] compositePartitionKey = this.GetCompositePartitionKey(appId);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_UpdateAppInstanceDeploymentData(compositePartitionKey, appInstanceId, deploymentData))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					return null;
				}, this, spsqlCommand, compositePartitionKey);
			}
		}

		// Token: 0x06021941 RID: 137537 RVA: 0x00BB8700 File Offset: 0x00BB6900
		public void ClearAppPrincipalAppDeploymentData(string appId, Guid appInstanceId)
		{
			byte[] compositePartitionKey = this.GetCompositePartitionKey(appId);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_ClearAppInstanceDeploymentData(compositePartitionKey, new Guid?(appInstanceId)))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					return null;
				}, this, spsqlCommand, compositePartitionKey);
			}
		}

		// Token: 0x06021942 RID: 137538 RVA: 0x00BB87BC File Offset: 0x00BB69BC
		internal string GetAppSiteContexts(byte[] compositePartitionKey, string userIdentity)
		{
			string text = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetAppSiteContexts(compositePartitionKey, userIdentity))
			{
				text = (string)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					string text2 = null;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(spsqlDataReader);
						if (errorCode == SPScaleOutDatabaseQueryErrorCode.None && spsqlDataReader.Read())
						{
							text2 = AppManagementServiceApplicationProxy.ReadString(spsqlDataReader, 0);
						}
					}
					return text2;
				}, this, spsqlCommand, compositePartitionKey);
			}
			return text;
		}

		// Token: 0x06021943 RID: 137539 RVA: 0x00BB886C File Offset: 0x00BB6A6C
		internal void PutAppSiteContexts(byte[] compositePartitionKey, string userIdentity, string siteContexts)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_PutAppSiteContexts(compositePartitionKey, userIdentity, siteContexts))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					ULS.SendTraceTag(9299228U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Stored proc proc_AM_PutAppSiteContexts returned {0}.", new object[] { errorCode });
					return null;
				}, this, spsqlCommand, compositePartitionKey);
			}
		}

		// Token: 0x06021944 RID: 137540 RVA: 0x00BB88E4 File Offset: 0x00BB6AE4
		public void UpdateAppPrincipalFlags(string appId, SPAppPrincipalFlag flag, bool setOrClearFlags)
		{
			byte[] compositePartitionKey = this.GetCompositePartitionKey(appId);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_UpdateAppPrincipalFlags(compositePartitionKey, new int?((int)flag), new bool?(setOrClearFlags)))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					return null;
				}, this, spsqlCommand, compositePartitionKey);
			}
		}

		// Token: 0x06021945 RID: 137541 RVA: 0x00BB8970 File Offset: 0x00BB6B70
		public void PutAppPrincipalAppInstance(string appId, Guid appInstanceId, Guid productId, string assetId, string contentMarket, SPAppSource appSource)
		{
			byte[] compositePartitionKey = this.GetCompositePartitionKey(appId);
			try
			{
				if (!string.IsNullOrEmpty(contentMarket))
				{
					contentMarket = new CultureInfo(contentMarket).Name;
				}
			}
			catch (CultureNotFoundException)
			{
				ULS.SendTraceTag(3547735U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "Unsupported content market: {0}", new object[] { contentMarket });
				throw;
			}
			SPUserEngagement.WriteLog("AppPrincipalLifeCyclePutAppPrincipalAppInstance", new Dictionary<string, object>
			{
				{ "AppPrincipal", appId },
				{ "ProductId", productId },
				{ "AppInstanceId", appInstanceId }
			});
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_PutAppPrincipalAppInstance(compositePartitionKey, new Guid?(appInstanceId), new Guid?(productId), assetId, contentMarket, new byte?((byte)appSource)))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					return null;
				}, this, spsqlCommand, compositePartitionKey);
			}
		}

		// Token: 0x06021946 RID: 137542 RVA: 0x00BB8A90 File Offset: 0x00BB6C90
		public void RemoveAppPrincipalAppInstancePerms(string appId, Guid appInstanceId)
		{
			byte[] compositePartitionKey = this.GetCompositePartitionKey(appId);
			string text = string.Empty;
			if (SPContext.IsCurrentContextInitialized)
			{
				text = SPUtility.GetUserIdentityForAppPermissions(SPContext.Current.Web);
				if (AppRegistrationAdmin.IsAppAuditEnabled(SPContext.Current.Site))
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "<PermissionRemoved><AppId>{0}</AppId><AppInstanceId>{1}</AppInstanceId></PermissionRemoved>", new object[]
					{
						SPHttpUtility.HtmlEncode(appId),
						appInstanceId
					});
					AppRegistrationAdmin.LogAppPermissionInformation(SPContext.Current.Web, text2, SPAuditEventType.AppPermissionDelete);
				}
			}
			SPUserEngagement.WriteLog("AppPrincipalLifeCycleRemoveAppPrincipalAppInstancePerms", new Dictionary<string, object>
			{
				{ "AppPrincipal", appId },
				{ "AppInstanceId", appInstanceId }
			});
			ULS.SendTraceTag(7349716U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, AppInstanceId={1}, User = {2}", new object[] { appId, appInstanceId, text });
			SqlParameter sqlParameter;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_RemoveAppPrincipalAppInstancePerms(compositePartitionKey, new Guid?(appInstanceId), out sqlParameter))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					return null;
				}, this, spsqlCommand, compositePartitionKey);
			}
			if (sqlParameter.Value is bool)
			{
				bool flag = (bool)sqlParameter.Value;
				if (flag)
				{
					ULS.SendTraceTag(2196562U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "All permission of app principal {0} has been removed from App Management service.", new object[] { appId });
					return;
				}
				ULS.SendTraceTag(2196563U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The permission of app principal {0} is not removed from App Management service.", new object[] { appId });
			}
		}

		// Token: 0x06021947 RID: 137543 RVA: 0x00BB8C38 File Offset: 0x00BB6E38
		public ReadOnlyCollection<SPAppPrincipalInfo> GetAppPrincipalsHavingPermissions(int maxItemCountToFetch)
		{
			if (maxItemCountToFetch <= 0)
			{
				throw new ArgumentOutOfRangeException("maxItemCountToFetch");
			}
			SPServiceContext spserviceContext = SPServiceContext.Current;
			Guid rawPartitionId = this.GetRawPartitionId(spserviceContext);
			SqlParameter sqlParameter = null;
			SqlParameter sqlParameter2 = null;
			byte[] array = AppManagementServiceDatabase.GenerateMinCompositeKeyForTenant(rawPartitionId, AppManagementDataSetType.AppRegistry);
			byte[] array2 = AppManagementServiceDatabase.GenerateMaxCompositeKeyForTenant(rawPartitionId, AppManagementDataSetType.AppRegistry);
			List<SPAppPrincipalInfo> list = null;
			SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetAppPrincipalHavingPerms(new int?(maxItemCountToFetch), out sqlParameter, out sqlParameter2);
			using (spsqlCommand)
			{
				list = this.CommonGetUserDataForInMemoryOperations<SPAppPrincipalInfo>(array, array2, spsqlCommand, maxItemCountToFetch, new AppManagementServiceApplicationProxy.CreateObjectFromReader<SPAppPrincipalInfo>(this.CreateAppInfo));
			}
			return list.AsReadOnly();
		}

		// Token: 0x06021948 RID: 137544 RVA: 0x00BB8CD0 File Offset: 0x00BB6ED0
		internal static void DisableAppPrincipals(SPContentDatabase db, IEnumerable<Guid> revokedClientIds)
		{
			SPStoredProceduresAppMng.tvpArrayOfGuids tvpArrayOfGuids = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_DisablePrincipals(out tvpArrayOfGuids, new int?(1)))
			{
				foreach (Guid guid in revokedClientIds)
				{
					tvpArrayOfGuids.Add(guid);
					SPUserEngagement.WriteLog("AppPrincipalLifeCycleDisableAppPrincipals", new Dictionary<string, object> { { "ProductId", guid } });
				}
				AppManagementServiceApplicationProxy.ConvertSprocToAMSchema(spsqlCommand);
				ULS.SendTraceTag(6853637U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Executing sproc to disable principals in [am] {0}  {1} with query: {2}", new object[]
				{
					db.Name,
					db.Id.ToString("D"),
					spsqlCommand.GetQuery()
				});
				db.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06021949 RID: 137545 RVA: 0x00BB8DCC File Offset: 0x00BB6FCC
		private SPAppPrincipalInfo CreateAppInfo(SPSqlDataReader reader)
		{
			int num = 0;
			byte[] array = AppManagementServiceApplication.ReadBytes(reader, num++);
			if (array == null || array.Length < 17)
			{
				throw new InvalidOperationException();
			}
			byte[] array2 = new byte[array.Length - 17];
			Buffer.BlockCopy(array, 17, array2, 0, array2.Length);
			string text = new string(Encoding.Unicode.GetChars(array2));
			SPAppPrincipalInfo spappPrincipalInfo = new SPAppPrincipalInfo(text);
			spappPrincipalInfo.Title = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			string text2 = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			spappPrincipalInfo.RedirectUrl = SPAppPrincipalInfo.CreateUri(text2);
			text2 = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			spappPrincipalInfo.SetEndpointAuthoritiesFromCommaSeparatedEndpointAuthorities(text2);
			spappPrincipalInfo.Flag = reader.GetInt32(num++);
			spappPrincipalInfo.Source = SPAppPrincipalInfoSource.AppManagementDatabase;
			return spappPrincipalInfo;
		}

		// Token: 0x0602194A RID: 137546 RVA: 0x00BB8E88 File Offset: 0x00BB7088
		private SPAppPrincipalTenantPermissionInfo CreateAppPermissionInfo(SPAppPrincipalInfo appInfo, SPSqlDataReader reader)
		{
			int num = 0;
			Guid guid = reader.GetGuid(num++);
			SPAppPrincipalTenantPermissionInfo spappPrincipalTenantPermissionInfo = new SPAppPrincipalTenantPermissionInfo(appInfo, guid);
			spappPrincipalTenantPermissionInfo.Perm = AppManagementServiceApplication.ReadBytes(reader, num++);
			spappPrincipalTenantPermissionInfo.Version = new int?(reader.GetInt32(num++));
			if (reader.FieldCount > num)
			{
				if (!reader.IsDBNull(num))
				{
					spappPrincipalTenantPermissionInfo.Created = new DateTime?(reader.GetDateTime(num));
				}
			}
			else
			{
				ULS.SendTraceTag(3526917U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.VerboseEx, "The Created column is not returned.");
			}
			return spappPrincipalTenantPermissionInfo;
		}

		// Token: 0x0602194B RID: 137547 RVA: 0x00BB8F14 File Offset: 0x00BB7114
		private static SPScaleOutDatabaseQueryErrorCode GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(SPSqlDataReader reader)
		{
			if (reader.Read() && reader.FieldCount == 1)
			{
				SPScaleOutDatabaseQueryErrorCode spscaleOutDatabaseQueryErrorCode;
				if (reader.GetInt32(0) == -1000)
				{
					spscaleOutDatabaseQueryErrorCode = SPScaleOutDatabaseQueryErrorCode.MappingError;
				}
				else
				{
					spscaleOutDatabaseQueryErrorCode = SPScaleOutDatabaseQueryErrorCode.None;
				}
				reader.NextResult();
				return spscaleOutDatabaseQueryErrorCode;
			}
			ULS.SendTraceTag(295428U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "The query does not return a result with scale-db mapp error code.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceDatabaseUnexpectedResult", new object[0]));
		}

		// Token: 0x0602194C RID: 137548 RVA: 0x00BB9014 File Offset: 0x00BB7214
		public List<ApprovedAppInfo> GetApprovedApps()
		{
			List<ApprovedAppInfo> list = null;
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppApproval);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetApprovedApps(array))
			{
				list = (List<ApprovedAppInfo>)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					errorCode = SPScaleOutDatabaseQueryErrorCode.None;
					List<ApprovedAppInfo> list2 = new List<ApprovedAppInfo>();
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(spsqlDataReader);
						if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
						{
							while (spsqlDataReader.Read())
							{
								ApprovedAppInfo approvedAppInfo = this.CreateApprovedApp(spsqlDataReader);
								list2.Add(approvedAppInfo);
							}
						}
						else
						{
							ULS.SendTraceTag(3540814U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "The query returned an SPScaleOutDatabaseQueryErrorCode: {0}", new object[] { errorCode });
						}
						obj = list2;
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			return list;
		}

		// Token: 0x0602194D RID: 137549 RVA: 0x00BB9080 File Offset: 0x00BB7280
		private ApprovedAppInfo CreateApprovedApp(SPSqlDataReader reader)
		{
			ApprovedAppInfo approvedAppInfo = new ApprovedAppInfo();
			int num = 0;
			byte[] array = AppManagementServiceApplication.ReadBytes(reader, num++);
			if (array == null || array.Length < 17)
			{
				throw new InvalidOperationException();
			}
			approvedAppInfo.Id = AppManagementServiceApplicationProxy.ReadGuid(reader, num++);
			approvedAppInfo.ProductId = AppManagementServiceApplicationProxy.ReadGuid(reader, num++);
			approvedAppInfo.AssetId = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			approvedAppInfo.Title = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			approvedAppInfo.Justification = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			approvedAppInfo.PermissionXml = AppManagementServiceApplicationProxy.ReadString(reader, num++);
			return approvedAppInfo;
		}

		// Token: 0x0602194E RID: 137550 RVA: 0x00BB9188 File Offset: 0x00BB7388
		public void AddAppApproval(Guid productId, string assetId, string title, string justification, string permissionXml)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppApproval);
			if (justification == null)
			{
				justification = string.Empty;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_AddApprovedApp(array, new Guid?(productId), assetId, title, justification, permissionXml))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
					{
						ULS.SendTraceTag(3540815U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There was an error while trying to add an app approval. {0}.  ProductId: {1}", new object[]
						{
							errorCode,
							productId.ToString("B")
						});
					}
					return null;
				}, this, spsqlCommand, array);
			}
		}

		// Token: 0x0602194F RID: 137551 RVA: 0x00BB9288 File Offset: 0x00BB7488
		public void RemoveApprovedAppById(Guid approvedAppId)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppApproval);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_RemoveApprovedAppById(array, new Guid?(approvedAppId)))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					sqlSession.ExecuteNonQuery(command);
					errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
					if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
					{
						ULS.SendTraceTag(3540816U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "There was an error while trying to remove the approved app with productId: {0}  errorCode:{1}", new object[]
						{
							approvedAppId.ToString("B"),
							errorCode
						});
					}
					return null;
				}, this, spsqlCommand, array);
			}
		}

		// Token: 0x06021950 RID: 137552 RVA: 0x00BB93CC File Offset: 0x00BB75CC
		public bool IsAppApproved(Guid productId, string fullPermissionXml)
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppApproval);
			bool flag = false;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetApprovedApp(array, new Guid?(productId)))
			{
				flag = (bool)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(spsqlDataReader);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							ULS.SendTraceTag(3540817U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "There was an error while trying to get the approved app for productId: {0} errorCode: {1}", new object[]
							{
								productId.ToString("B"),
								errorCode
							});
							throw new InvalidOperationException("Error while trying to get approved app.");
						}
						if (spsqlDataReader.Read())
						{
							ApprovedAppInfo approvedAppInfo = this.CreateApprovedApp(spsqlDataReader);
							obj = string.Equals(approvedAppInfo.PermissionXml, fullPermissionXml, StringComparison.Ordinal);
						}
						else
						{
							obj = false;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			return flag;
		}

		// Token: 0x06021951 RID: 137553 RVA: 0x00BB94CC File Offset: 0x00BB76CC
		public SPSiteSubscriptionAutoHostedAppLicenseInfo IncrementSiteSubscriptionAppInstanceCounter()
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.SiteSubscriptionInformation);
			SPSiteSubscriptionAutoHostedAppLicenseInfo spsiteSubscriptionAutoHostedAppLicenseInfo = null;
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_IncrementSiteSubscriptionAppInstanceCounter(array, out errorCodeParameter))
			{
				spsiteSubscriptionAutoHostedAppLicenseInfo = (SPSiteSubscriptionAutoHostedAppLicenseInfo)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else if (spsqlDataReader.Read())
						{
							obj = AppManagementServiceApplicationProxy.GetAppSeatInfoFromSqlDataReader(spsqlDataReader);
						}
						else
						{
							obj = null;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleAppSeatManagementErrorCode(errorCodeParameter);
			return spsiteSubscriptionAutoHostedAppLicenseInfo;
		}

		// Token: 0x06021952 RID: 137554 RVA: 0x00BB95C4 File Offset: 0x00BB77C4
		public SPSiteSubscriptionAutoHostedAppLicenseInfo DecrementSiteSubscriptionAppInstanceCounter()
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.SiteSubscriptionInformation);
			SPSiteSubscriptionAutoHostedAppLicenseInfo spsiteSubscriptionAutoHostedAppLicenseInfo = null;
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_DecrementSiteSubscriptionAppInstanceCounter(array, out errorCodeParameter))
			{
				spsiteSubscriptionAutoHostedAppLicenseInfo = (SPSiteSubscriptionAutoHostedAppLicenseInfo)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else if (spsqlDataReader.Read())
						{
							obj = AppManagementServiceApplicationProxy.GetAppSeatInfoFromSqlDataReader(spsqlDataReader);
						}
						else
						{
							obj = null;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleAppSeatManagementErrorCode(errorCodeParameter);
			return spsiteSubscriptionAutoHostedAppLicenseInfo;
		}

		// Token: 0x06021953 RID: 137555 RVA: 0x00BB96BC File Offset: 0x00BB78BC
		public SPSiteSubscriptionAutoHostedAppLicenseInfo GetSiteSubscriptionAppSeatData()
		{
			Guid rawPartitionId = this.GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.SiteSubscriptionInformation);
			SPSiteSubscriptionAutoHostedAppLicenseInfo spsiteSubscriptionAutoHostedAppLicenseInfo = null;
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_GetSiteSubscriptionAppSeatData(array, out errorCodeParameter))
			{
				spsiteSubscriptionAutoHostedAppLicenseInfo = (SPSiteSubscriptionAutoHostedAppLicenseInfo)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else if (spsqlDataReader.Read())
						{
							obj = AppManagementServiceApplicationProxy.GetAppSeatInfoFromSqlDataReader(spsqlDataReader);
						}
						else
						{
							obj = null;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			return spsiteSubscriptionAutoHostedAppLicenseInfo;
		}

		// Token: 0x06021954 RID: 137556 RVA: 0x00BB97A8 File Offset: 0x00BB79A8
		public SPSiteSubscriptionAutoHostedAppLicenseInfo SetSiteSubscriptionAppSeatData(Guid siteSubscriptionId, double appSeatQuota, double appInstanceCountQuota)
		{
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(siteSubscriptionId, AppManagementDataSetType.SiteSubscriptionInformation);
			SPSiteSubscriptionAutoHostedAppLicenseInfo spsiteSubscriptionAutoHostedAppLicenseInfo = null;
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_SetSiteSubscriptionAppSeatData(array, new double?(appSeatQuota), new double?(appInstanceCountQuota), out errorCodeParameter))
			{
				spsiteSubscriptionAutoHostedAppLicenseInfo = (SPSiteSubscriptionAutoHostedAppLicenseInfo)AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (SPSqlDataReader spsqlDataReader = sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
						{
							obj = null;
						}
						else if (spsqlDataReader.Read())
						{
							obj = AppManagementServiceApplicationProxy.GetAppSeatInfoFromSqlDataReader(spsqlDataReader);
						}
						else
						{
							obj = null;
						}
					}
					return obj;
				}, this, spsqlCommand, array);
				ULS.SendTraceTag(2144390U, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "Setting auto hosted app seat data for {0}, [AppSeat Quota {1}], [AppInstanceCountLimit {2}]", new object[]
				{
					siteSubscriptionId.ToString(),
					appSeatQuota,
					appInstanceCountQuota
				});
			}
			AppManagementServiceApplicationProxy.HandleAppSeatManagementErrorCode(errorCodeParameter);
			return spsiteSubscriptionAutoHostedAppLicenseInfo;
		}

		// Token: 0x06021955 RID: 137557 RVA: 0x00BB98C8 File Offset: 0x00BB7AC8
		public void SetSiteSubscriptionAppInstanceCounter(Guid siteSubscriptionId, int count)
		{
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(siteSubscriptionId, AppManagementDataSetType.SiteSubscriptionInformation);
			SqlParameter errorCodeParameter = null;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresAppMng.proc_AM_SetSiteSubscriptionAppInstanceCounter(array, new int?(count), out errorCodeParameter))
			{
				AppManagementServiceApplicationProxy.Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					object obj;
					using (sqlSession.ExecuteSPReader(command))
					{
						errorCode = AppManagementServiceApplicationProxy.GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
						obj = null;
					}
					return obj;
				}, this, spsqlCommand, array);
			}
			AppManagementServiceApplicationProxy.HandleAppSeatManagementErrorCode(errorCodeParameter);
		}

		// Token: 0x06021956 RID: 137558 RVA: 0x00BB9940 File Offset: 0x00BB7B40
		internal static SPSiteSubscriptionAutoHostedAppLicenseInfo GetAppSeatInfoFromSqlDataReader(SPSqlDataReader reader)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			byte[] array = new byte[16];
			reader.GetBytes(num, 0L, array, 0, 16);
			num++;
			empty = new Guid(array);
			return new SPSiteSubscriptionAutoHostedAppLicenseInfo(empty, AppManagementServiceApplicationProxy.ReadDouble(reader, num++), AppManagementServiceApplicationProxy.ReadDouble(reader, num++), AppManagementServiceApplicationProxy.ReadCount(reader, num++));
		}

		// Token: 0x06021957 RID: 137559 RVA: 0x00BB99A0 File Offset: 0x00BB7BA0
		internal static void HandleAppSeatManagementErrorCode(SqlParameter errorParameter)
		{
			int num = (int)errorParameter.Value;
			int num2 = num;
			if (num2 != -18)
			{
				return;
			}
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppInstanceLimitReached", new object[0]));
		}

		// Token: 0x0401B08F RID: 110735
		private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";

		// Token: 0x0401B090 RID: 110736
		private const string RangeStartParameterName = "@RangeStart";

		// Token: 0x0401B091 RID: 110737
		private const string RangeEndParameterName = "@RangeEnd";

		// Token: 0x0401B092 RID: 110738
		private const int ErrorCodeAllWell = 0;

		// Token: 0x0401B093 RID: 110739
		private const int ErrorCodeNoMaxUserCount = -2;

		// Token: 0x0401B094 RID: 110740
		private const int ErrorCodeZeroMaxUserCount = -16;

		// Token: 0x0401B095 RID: 110741
		private const int ErrorCodeUnexpectedMaxUserCount = -3;

		// Token: 0x0401B096 RID: 110742
		private const int ErrorCodeNoRights = -4;

		// Token: 0x0401B097 RID: 110743
		private const int ErrorCodeNoLicenseWithTheGivenCondition = -5;

		// Token: 0x0401B098 RID: 110744
		private const int ErrorCodeMaxUserCountExceeded = -6;

		// Token: 0x0401B099 RID: 110745
		private const int ErrorCodeCatastrophicFailure = -7;

		// Token: 0x0401B09A RID: 110746
		private const int ErrorCodeNonExistingAppLicensePair = -8;

		// Token: 0x0401B09B RID: 110747
		private const int ErrorCodeMappingError = -1000;

		// Token: 0x0401B09C RID: 110748
		private const int ErrorCodeAppIdProductIdMismatchForTenant = -11;

		// Token: 0x0401B09D RID: 110749
		private const int ErrorCodeExpiredLicenseImported = -13;

		// Token: 0x0401B09E RID: 110750
		private const int ErrorCodeLicenseTypeIsAllUsers = -14;

		// Token: 0x0401B09F RID: 110751
		private const int ErrorCodeMaxLicenseDirectorCountExceeded = -17;

		// Token: 0x0401B0A0 RID: 110752
		internal const string PageSizeParameterName = "@PageSize";

		// Token: 0x0401B0A1 RID: 110753
		internal const string StartingLicenseNumberParameterName = "@StartingLicenseNumber";

		// Token: 0x0401B0A2 RID: 110754
		internal const string StartingAppNumberParameterName = "@StartingAppNumber";

		// Token: 0x0401B0A3 RID: 110755
		internal const string MaxItemCountToFetchParameterName = "@MaxItemCountToFetch";

		// Token: 0x0401B0A4 RID: 110756
		internal const string BatchSizeParameterName = "@BatchSize";

		// Token: 0x0401B0A5 RID: 110757
		private const int MaximumNumberOfTestLicensesPerTenant = 10;

		// Token: 0x0401B0A6 RID: 110758
		private const int MaximumNumberOfLicensesPerTenant = 10000000;

		// Token: 0x0401B0A7 RID: 110759
		private const int NumberOfMinutesInDay = 1440;

		// Token: 0x0401B0A8 RID: 110760
		private const int ColumnOrdinalsProcAMGetDeploymentIdSprocResultSetDeploymentId = 0;

		// Token: 0x0401B0A9 RID: 110761
		private const int ErrorCodeVersionConflit = -1;

		// Token: 0x0401B0AA RID: 110762
		private const int ErrorInconsistentAppState = -19;

		// Token: 0x0401B0AB RID: 110763
		private const int ERRORCODE_APPINSTANCE_LIMIT_REACHED = -18;

		// Token: 0x0401B0AC RID: 110764
		[Persisted]
		private SPRoundRobinServiceLoadBalancer m_loadBalancer;

		// Token: 0x0401B0AD RID: 110765
		private static SPReaderWriterLock schemaLock = new SPReaderWriterLock("AppManagementServiceProxySchema", ULSCat.msoulscat_WSS_AppManagement, 20000, LockRecursionPolicy.NoRecursion);

		// Token: 0x0401B0AE RID: 110766
		private static int partitionKeySize = -1;

		// Token: 0x0401B0AF RID: 110767
		private static string ServiceContextNull = "[service context null]";

		// Token: 0x0401B0B0 RID: 110768
		private static string NoCompositeKey = "[no composite key]";

		// Token: 0x0401B0B1 RID: 110769
		internal static readonly Guid MaxGuid = new Guid("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF");

		// Token: 0x0200389D RID: 14493
		// (Invoke) Token: 0x0602196C RID: 137580
		private delegate T CreateObjectFromReader<T>(SPSqlDataReader reader);

		// Token: 0x0200389E RID: 14494
		private class ResultsWithCount
		{
			// Token: 0x1700A8CF RID: 43215
			// (get) Token: 0x0602196F RID: 137583 RVA: 0x00BB9A2C File Offset: 0x00BB7C2C
			// (set) Token: 0x06021970 RID: 137584 RVA: 0x00BB9A34 File Offset: 0x00BB7C34
			public int Count { get; set; }

			// Token: 0x1700A8D0 RID: 43216
			// (get) Token: 0x06021971 RID: 137585 RVA: 0x00BB9A3D File Offset: 0x00BB7C3D
			// (set) Token: 0x06021972 RID: 137586 RVA: 0x00BB9A45 File Offset: 0x00BB7C45
			public object Result { get; set; }
		}

		// Token: 0x0200389F RID: 14495
		internal class ExecutingOverMultipleDatabasesState
		{
			// Token: 0x06021974 RID: 137588 RVA: 0x00BB9A56 File Offset: 0x00BB7C56
			public ExecutingOverMultipleDatabasesState(int maxItemCountToFetch)
			{
				this.MaxItemCountToFetch = maxItemCountToFetch;
			}

			// Token: 0x1700A8D1 RID: 43217
			// (get) Token: 0x06021975 RID: 137589 RVA: 0x00BB9A65 File Offset: 0x00BB7C65
			// (set) Token: 0x06021976 RID: 137590 RVA: 0x00BB9A6D File Offset: 0x00BB7C6D
			public int MaxItemCountToFetch { get; set; }

			// Token: 0x1700A8D2 RID: 43218
			// (get) Token: 0x06021977 RID: 137591 RVA: 0x00BB9A76 File Offset: 0x00BB7C76
			// (set) Token: 0x06021978 RID: 137592 RVA: 0x00BB9A7E File Offset: 0x00BB7C7E
			public object Result { get; set; }
		}

		// Token: 0x020038A0 RID: 14496
		private struct LicenseCounts
		{
			// Token: 0x06021979 RID: 137593 RVA: 0x00BB9A87 File Offset: 0x00BB7C87
			public LicenseCounts(int totalLicenseCount, int testLicenseCount)
			{
				this.totalLicenseCount = totalLicenseCount;
				this.testLicenseCount = testLicenseCount;
			}

			// Token: 0x0401B0C5 RID: 110789
			public int totalLicenseCount;

			// Token: 0x0401B0C6 RID: 110790
			public int testLicenseCount;
		}
	}
}

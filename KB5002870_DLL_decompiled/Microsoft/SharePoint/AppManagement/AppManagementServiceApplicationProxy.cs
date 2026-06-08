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

namespace Microsoft.SharePoint.AppManagement;

[Guid("daf07d10-0947-4b74-9efd-9abfb40b8da5")]
[IisWebServiceApplicationProxyBackupBehavior]
internal class AppManagementServiceApplicationProxy : SPServiceApplicationProxyBase<IAppManagementServiceApplication>, ISPScaleOutDatabaseMapProvider
{
	private delegate T CreateObjectFromReader<T>(SPSqlDataReader reader);

	private class ResultsWithCount
	{
		public int Count { get; set; }

		public object Result { get; set; }
	}

	internal class ExecutingOverMultipleDatabasesState
	{
		public int MaxItemCountToFetch { get; set; }

		public object Result { get; set; }

		public ExecutingOverMultipleDatabasesState(int maxItemCountToFetch)
		{
			MaxItemCountToFetch = maxItemCountToFetch;
		}
	}

	private struct LicenseCounts
	{
		public int totalLicenseCount;

		public int testLicenseCount;

		public LicenseCounts(int totalLicenseCount, int testLicenseCount)
		{
			this.totalLicenseCount = totalLicenseCount;
			this.testLicenseCount = testLicenseCount;
		}
	}

	private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";

	private const string RangeStartParameterName = "@RangeStart";

	private const string RangeEndParameterName = "@RangeEnd";

	private const int ErrorCodeAllWell = 0;

	private const int ErrorCodeNoMaxUserCount = -2;

	private const int ErrorCodeZeroMaxUserCount = -16;

	private const int ErrorCodeUnexpectedMaxUserCount = -3;

	private const int ErrorCodeNoRights = -4;

	private const int ErrorCodeNoLicenseWithTheGivenCondition = -5;

	private const int ErrorCodeMaxUserCountExceeded = -6;

	private const int ErrorCodeCatastrophicFailure = -7;

	private const int ErrorCodeNonExistingAppLicensePair = -8;

	private const int ErrorCodeMappingError = -1000;

	private const int ErrorCodeAppIdProductIdMismatchForTenant = -11;

	private const int ErrorCodeExpiredLicenseImported = -13;

	private const int ErrorCodeLicenseTypeIsAllUsers = -14;

	private const int ErrorCodeMaxLicenseDirectorCountExceeded = -17;

	internal const string PageSizeParameterName = "@PageSize";

	internal const string StartingLicenseNumberParameterName = "@StartingLicenseNumber";

	internal const string StartingAppNumberParameterName = "@StartingAppNumber";

	internal const string MaxItemCountToFetchParameterName = "@MaxItemCountToFetch";

	internal const string BatchSizeParameterName = "@BatchSize";

	private const int MaximumNumberOfTestLicensesPerTenant = 10;

	private const int MaximumNumberOfLicensesPerTenant = 10000000;

	private const int NumberOfMinutesInDay = 1440;

	private const int ColumnOrdinalsProcAMGetDeploymentIdSprocResultSetDeploymentId = 0;

	private const int ErrorCodeVersionConflit = -1;

	private const int ErrorInconsistentAppState = -19;

	private const int ERRORCODE_APPINSTANCE_LIMIT_REACHED = -18;

	[Persisted]
	private SPRoundRobinServiceLoadBalancer m_loadBalancer;

	private static SPReaderWriterLock schemaLock = new SPReaderWriterLock("AppManagementServiceProxySchema", ULSCat.msoulscat_WSS_AppManagement, 20000, LockRecursionPolicy.NoRecursion);

	private static int partitionKeySize = -1;

	private static string ServiceContextNull = "[service context null]";

	private static string NoCompositeKey = "[no composite key]";

	internal static readonly Guid MaxGuid = new Guid("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF");

	public override string TypeName => SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationProxyTypeName");

	protected override SPRoundRobinServiceLoadBalancer LoadBalancer => m_loadBalancer;

	protected int PartitionKeySize
	{
		get
		{
			if (partitionKeySize == -1)
			{
				using (schemaLock.AcquireWriterLock())
				{
					if (partitionKeySize == -1)
					{
						partitionKeySize = SPAppManagementSqlSchema.SchemaLatest.PartitionKeySize;
					}
				}
			}
			return partitionKeySize;
		}
	}

	public AppManagementServiceApplicationProxy()
	{
	}

	internal AppManagementServiceApplicationProxy(string name, AppManagementServiceProxy serviceProxy, Uri serviceApplicationAddress, SPPartitionOptions partitionOptions)
		: base(name, (SPIisWebServiceProxy)serviceProxy, serviceApplicationAddress)
	{
		m_loadBalancer = new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
		base.Properties["Microsoft.SharePoint.Utilities.SPPartitionOptions"] = partitionOptions;
	}

	protected override string GetEndpointConfigurationName(Uri address)
	{
		if (null == address)
		{
			throw new ArgumentNullException("address");
		}
		string text = null;
		if (address.Scheme == Uri.UriSchemeHttp)
		{
			return "http";
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return "https";
		}
		throw new ArgumentOutOfRangeException("address");
	}

	protected override string GetClientConfigurationPath()
	{
		return SPUtility.GetCurrentGenericSetupPath("WebClients\\appmng");
	}

	protected override Exception ProcessServiceCallException(Exception exception, SPServiceLoadBalancerContext context)
	{
		Exception ex = null;
		if (exception is FaultException<AppManagementServiceFault> ex2)
		{
			return ex2.Detail.GetAppManagementServiceException();
		}
		return base.ProcessServiceCallException(exception, context);
	}

	internal static AppManagementServiceApplicationProxy GetProxy(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		return serviceContext.GetDefaultProxy(typeof(AppManagementServiceApplicationProxy)) as AppManagementServiceApplicationProxy;
	}

	internal static IEnumerable<AppManagementServiceApplicationProxy> GetAll(SPFarm farm)
	{
		return SPUtility.GetAllServiceApplicationProxies<AppManagementServiceApplicationProxy>(farm);
	}

	internal static bool IsAppManagementSubscriptionSPDBDataQueryEnabled()
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppManagementSubscriptionSPDBDataQuery))
		{
			return SPGlobal.IsSPO;
		}
		return false;
	}

	internal static object Execute(SPScaleOutDatabaseCommandExecutor.ExecuteDelegate operation, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKey)
	{
		object obj = null;
		SPContentDatabase sPContentDatabase = null;
		string contextString = string.Empty;
		string compositeString = string.Empty;
		GetSiteSubscriptionLoggingStrings(compositeKey, out contextString, out compositeString);
		if (IsAppManagementSubscriptionSPDBDataQueryEnabled())
		{
			sPContentDatabase = GetSPDBForCurrentSubscription();
		}
		if (sPContentDatabase != null)
		{
			return ExecuteOnSPDB(operation, sPContentDatabase, command);
		}
		ULS.SendTraceTag(5787929u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing query: {0} on Legacy db with context subId: {1} and compositeKeyId: {2}", command.GetQuery(), contextString, compositeString);
		return SPScaleOutDatabaseCommandExecutor.Execute(operation, mapProvider, command, compositeKey);
	}

	internal static SPContentDatabase GetSPDBForCurrentSubscription()
	{
		SPContentDatabase result = null;
		string contextString = string.Empty;
		string compositeString = string.Empty;
		GetSiteSubscriptionLoggingStrings(null, out contextString, out compositeString);
		if (SPServiceContext.Current == null)
		{
			ULS.SendTraceTag(5787930u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: Should never get here because this should be checked before calling into here. Current siteSubscriptionId: {0}", contextString);
			return null;
		}
		List<SPContentDatabase> serviceDataDsn = SPServiceDataMap.GetServiceDataDsn(SPServiceContext.Current.SiteSubscriptionId, ServiceExtensionType.AppManagement);
		if (serviceDataDsn != null && serviceDataDsn.Count == 1)
		{
			ULS.SendTraceTag(5787931u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Found exactly one content database where this subscription: {0} lives.", contextString);
			result = serviceDataDsn[0];
		}
		else if (serviceDataDsn != null && serviceDataDsn.Count > 1)
		{
			ULS.SendTraceTag(5787932u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "AppMngMinDb: Found {0} app management databases for sitesubscription: {1}. There should only be one database.", serviceDataDsn.Count.ToString(CultureInfo.InvariantCulture), contextString);
		}
		else
		{
			ULS.SendTraceTag(5787933u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Could not find database registered for sitesubscription {0}.", contextString);
		}
		return result;
	}

	internal static object ExecuteOnMultipleDatabases(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords executeAndReturnRecords, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool parameterValuesDependOnCumulativeResults, int partitionKeySize)
	{
		object obj = null;
		SPContentDatabase sPContentDatabase = null;
		string contextString = string.Empty;
		string compositeStringStart = string.Empty;
		string compositeStringEnd = string.Empty;
		GetSiteSubscriptionLoggingStrings(compositeKeyStart, compositeKeyEnd, out contextString, out compositeStringStart, out compositeStringEnd);
		if (IsAppManagementSubscriptionSPDBDataQueryEnabled())
		{
			sPContentDatabase = GetSPDBForCurrentSubscription();
		}
		if (sPContentDatabase != null)
		{
			ULS.SendTraceTag(6571344u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query on SPDB Db {0}.  SitesubscriptionId: {1} and compositeStart: {2}  compositeEnd: {3}", command.GetQuery(), contextString, compositeStringStart, compositeStringEnd);
			return ExecuteMultiQueryOnSPDB(executeAndReturnRecords, updateState, sPContentDatabase, command, compositeKeyStart, compositeKeyEnd, incrementEndOfRange: true);
		}
		ULS.SendTraceTag(5787934u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query on Legacy Scaleout Db {0}.  SitesubscriptionId: {1} and compositeStart: {2}  compositeEnd: {3}", command.GetQuery(), contextString, compositeStringStart, compositeStringEnd);
		return SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabases(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults, partitionKeySize);
	}

	private static byte[] IncrementByOneIfNeeded(byte[] partitionKey, int partitionKeySize)
	{
		byte[] array = SPScaleOutDatabaseCommandExecutor.IncrementByteArray(partitionKey, partitionKeySize);
		if (array != null)
		{
			return array;
		}
		return partitionKey;
	}

	private static void SetRangeParametersIfExistForMinDb(SPSqlCommand command, byte[] queryRangeStart, byte[] queryRangeEnd)
	{
		bool flag = false;
		if (command.Parameters.Contains("@RangeStart"))
		{
			command.Parameters["@RangeStart"].Value = ((object)queryRangeStart) ?? ((object)DBNull.Value);
			command.Parameters["@RangeStart"].Direction = ParameterDirection.InputOutput;
		}
		else
		{
			flag = true;
		}
		if (command.Parameters.Contains("@RangeEnd"))
		{
			command.Parameters["@RangeEnd"].Value = ((object)queryRangeEnd) ?? ((object)DBNull.Value);
			command.Parameters["@RangeEnd"].Direction = ParameterDirection.InputOutput;
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			ULS.SendTraceTag(8435922u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: Missing range parameter for stored procedure {0} which was initiated to run on mindb.", command.CommandText);
		}
		else
		{
			ULS.SendTraceTag(8435923u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Both Parameters set for procedure {0} which was initiated to run on mindb.", command.CommandText);
		}
	}

	internal static object ExecuteOnMultipleDatabasesReportGaps(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords executeAndReturnRecords, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, ISPScaleOutDatabaseMapProvider mapProvider, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, int partitionKeySize, List<SPScaleOutDataRange> skippedRanges, bool isGapRetrial, Guid retrialMappingsTicket, out Guid mappingsTicket, SPContentDatabase contentDatabase)
	{
		object obj = null;
		mappingsTicket = Guid.Empty;
		string contextString = string.Empty;
		string compositeStringStart = string.Empty;
		string compositeStringEnd = string.Empty;
		GetSiteSubscriptionLoggingStrings(compositeKeyStart, compositeKeyEnd, out contextString, out compositeStringStart, out compositeStringEnd);
		if (contentDatabase != null)
		{
			ULS.SendTraceTag(6571345u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query report gaps on SPDB {0} with subid: {1} and compositeStart: {2}  compositeEnd: {3}", command.GetQuery(), contextString, compositeStringStart, compositeStringEnd);
			return ExecuteMultiQueryOnSPDB(executeAndReturnRecords, updateState, contentDatabase, command, compositeKeyStart, compositeKeyEnd, !isGapRetrial);
		}
		ULS.SendTraceTag(6386117u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query report gaps on Legacy Scaleout Db {0} with subid: {1} and compositeStart: {2}  compositeEnd: {3}", command.GetQuery(), contextString, compositeStringStart, compositeStringEnd);
		return SPScaleOutDatabaseCommandExecutor.ExecuteOnMultipleDatabasesReportGaps(executeAndReturnRecords, updateState, mapProvider, command, compositeKeyStart, compositeKeyEnd, partitionKeySize, skippedRanges, isGapRetrial, retrialMappingsTicket, out mappingsTicket);
	}

	internal static void ConvertSprocToAMSchema(SPSqlCommand command)
	{
		string text = command.GetQuery();
		if (text.StartsWith("dbo.", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(4);
		}
		text = text.Replace("proc_", "am.proc_");
		command.SetStoredProcedure(text);
		foreach (SqlParameter parameter in command.Parameters)
		{
			if (parameter.TypeName != null && parameter.TypeName.StartsWith("[dbo]"))
			{
				parameter.TypeName = "[am]" + parameter.TypeName.Substring(5);
			}
		}
	}

	private static void ConvertSprocToAMSchemaIfNecessary(SPSqlCommand command, SPDatabase database)
	{
		if (database is SPContentDatabase)
		{
			ConvertSprocToAMSchema(command);
		}
	}

	private static object ExecuteOnSPDB(SPScaleOutDatabaseCommandExecutor.ExecuteDelegate operation, SPContentDatabase db, SPSqlCommand command)
	{
		object obj = null;
		string contextString = string.Empty;
		string compositeString = string.Empty;
		GetSiteSubscriptionLoggingStrings(null, out contextString, out compositeString);
		ULS.SendTraceTag(5787936u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing query on SPDB with command: {0} and siteSubId: {1}", command.GetQuery(), contextString);
		SqlSession sqlSession = new SqlSession(db.DatabaseConnectionString);
		ConvertSprocToAMSchema(command);
		ULS.SendTraceTag(5787938u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Fixed sproc {0} to use [am] schema with siteSubId: {1}", command.GetQuery(), contextString);
		SPScaleOutDatabaseQueryErrorCode errorCode = SPScaleOutDatabaseQueryErrorCode.None;
		obj = operation(sqlSession, command, out errorCode);
		if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
		{
			ULS.SendTraceTag(5787939u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: This operation returned a scaleout error code even though we are not calling a scale out db.  This is unexpected.  Code: {0}  SiteSubscriptionId: {1}", errorCode.ToString(), contextString);
		}
		return obj;
	}

	private static object ExecuteMultiQueryOnSPDB(SPScaleOutDatabaseCommandExecutor.ExecuteAndReturnRecords operation, SPScaleOutDatabaseCommandExecutor.UpdateState updateState, SPContentDatabase db, SPSqlCommand command, byte[] compositeKeyStart, byte[] compositeKeyEnd, bool incrementEndOfRange)
	{
		ULS.SendTraceTag(5787968u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Executing Multi query on SPDB with command: {0}.", command.GetQuery());
		SqlSession sqlSession = new SqlSession(db.DatabaseConnectionString);
		ConvertSprocToAMSchema(command);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppManagementSetRange))
		{
			try
			{
				if (incrementEndOfRange)
				{
					compositeKeyEnd = IncrementByOneIfNeeded(compositeKeyEnd, partitionKeySize);
				}
				SetRangeParametersIfExistForMinDb(command, compositeKeyStart, compositeKeyEnd);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8435924u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Error while trying to set range for ranged mindb query e.Message: {0}", ex.Message);
			}
		}
		object records = operation(sqlSession, command, null);
		bool continueWithNextDatabase = false;
		return updateState(records, null, out continueWithNextDatabase);
	}

	internal static void DeleteSiteSubscriptionData(Guid siteSubscriptionId, SPDatabase database)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_DeleteSiteSubscriptionData(siteSubscriptionId);
		ConvertSprocToAMSchemaIfNecessary(sPSqlCommand, database);
		SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		int returnValue = sPSqlCommand.ReturnValue;
		if (returnValue != 0)
		{
			ULS.SendTraceTag(6038914u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: proc_AM_DeleteSiteSubscriptionData failed in database: {0} databaseId: {1} error: {2}.", database.Name, database.Id, returnValue);
			throw new SPException($"proc_AM_DeleteSiteSubscriptionData failed with error: {returnValue}");
		}
	}

	internal static bool DoesSiteSubscriptionDataExist(Guid siteSubscriptionId, SPDatabase database)
	{
		SqlParameter DataExists = null;
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_DoesSiteSubscriptionDataExist(siteSubscriptionId, out DataExists);
		ConvertSprocToAMSchemaIfNecessary(sPSqlCommand, database);
		SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		return (bool)DataExists.Value;
	}

	internal static int CountSiteSubscriptionDataRows(Guid siteSubscriptionId, SPDatabase database)
	{
		SqlParameter RowCount = null;
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_CountSiteSubscriptionDataRows(siteSubscriptionId, out RowCount);
		ConvertSprocToAMSchemaIfNecessary(sPSqlCommand, database);
		SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		return (int)RowCount.Value;
	}

	internal static Dictionary<string, List<string>> GetSiteSubscriptionData(Guid siteSubscriptionId, SPDatabase database)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_GetSiteSubscriptionData(siteSubscriptionId);
		ConvertSprocToAMSchemaIfNecessary(sPSqlCommand, database);
		SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString);
		using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_AppPrincipalAppInstances");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_AppPrincipalPerm");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_AppPrincipals");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_AppPrincipalUserPerms");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_AppPrincipalUserRevocations");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_ApprovedApps");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_DeploymentIds");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_LicensedAppInfo");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_LicenseDirectors");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_Licenses");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_ProductOAuthRegistration");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_SiteSubscriptionAppSeatData");
		sPSqlDataReader.NextResult();
		HandleTableRowset(sPSqlDataReader, dictionary, "AM_UserAssignments");
		return dictionary;
	}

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
				stringBuilder.Append($"{obj}".Replace(",", "\\,"));
				if (i < reader.FieldCount)
				{
					stringBuilder.Append(",");
				}
			}
			list.Add(stringBuilder.ToString());
		}
		rows[tableName] = list;
	}

	internal static void ChangeSiteSubscriptionId(Guid siteSubscriptionId, Guid newSiteSubscriptionId, SPDatabase database)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_ChangeSiteSubscriptionId(siteSubscriptionId, newSiteSubscriptionId);
		ConvertSprocToAMSchemaIfNecessary(sPSqlCommand, database);
		SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		int returnValue = sPSqlCommand.ReturnValue;
		if (returnValue != 0)
		{
			ULS.SendTraceTag(6038915u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: proc_AM_ChangeSiteSubscriptionId failed in database: {0} databaseId: {1} error: {2}.", database.Name, database.Id, returnValue);
			throw new SPException($"proc_AM_ChangeSiteSubscriptionId failed with error: {returnValue}");
		}
	}

	internal static List<Guid> GetSiteSubscriptionIds(SPDatabase database)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		List<Guid> list = new List<Guid>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_GetSiteSubscriptionIds();
		ConvertSprocToAMSchemaIfNecessary(sPSqlCommand, database);
		SqlSession sqlSession = new SqlSession(database.DatabaseConnectionString);
		using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
		while (sPSqlDataReader.Read())
		{
			list.Add(sPSqlDataReader.GetGuid(0));
		}
		return list;
	}

	private Guid GetRawPartitionId(SPServiceContext context)
	{
		if (context == null)
		{
			context = SPServiceContext.Current;
		}
		Guid siteSubscriptionId = Guid.Empty;
		if (null != context)
		{
			siteSubscriptionId = context.SiteSubscriptionId;
		}
		return SPServiceApplicationProxyUtilities.GetRawPartitionId(this, siteSubscriptionId);
	}

	internal static Guid GetGuidFromCompositePartitionIdPrefix(byte[] compositePartitionId)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)110))
		{
			return Guid.Empty;
		}
		if (compositePartitionId == null)
		{
			ULS.SendTraceTag(6571346u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: compositePartitionId should not be null");
			return Guid.Empty;
		}
		if (compositePartitionId.Length < 16)
		{
			ULS.SendTraceTag(6571347u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "AppMngMinDb: compositePartitionId should not have a length of less than 16.");
			return Guid.Empty;
		}
		byte[] array = new byte[16];
		Buffer.BlockCopy(compositePartitionId, 0, array, 0, 16);
		Guid result = new Guid(array);
		string text = ServiceContextNull;
		if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null)
		{
			text = ((Guid)SPServiceContext.Current.SiteSubscriptionId).ToString("D");
		}
		ULS.SendTraceTag(6571348u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppMngMinDb: Got SubscriptionId {0} from partion key.  SubscriptionId {1} is in the SPServiceContext.", result.ToString("D"), text);
		return result;
	}

	internal static void GetSiteSubscriptionLoggingStrings(byte[] compositeKey, out string contextString, out string compositeString)
	{
		string compositeStringEnd = null;
		GetSiteSubscriptionLoggingStrings(compositeKey, null, out contextString, out compositeString, out compositeStringEnd);
	}

	internal static void GetSiteSubscriptionLoggingStrings(byte[] compositeKeyStart, byte[] compositeKeyEnd, out string contextString, out string compositeStringStart, out string compositeStringEnd)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)110))
		{
			contextString = string.Empty;
			compositeStringStart = string.Empty;
			compositeStringEnd = string.Empty;
			return;
		}
		contextString = ServiceContextNull;
		if (SPServiceContext.Current != null && SPServiceContext.Current.SiteSubscriptionId != null)
		{
			_ = SPServiceContext.Current.SiteSubscriptionId.Id;
			contextString = SPServiceContext.Current.SiteSubscriptionId.Id.ToString("D");
		}
		compositeStringStart = NoCompositeKey;
		if (compositeKeyStart != null)
		{
			compositeStringStart = GetGuidFromCompositePartitionIdPrefix(compositeKeyStart).ToString("D");
		}
		compositeStringEnd = NoCompositeKey;
		if (compositeKeyEnd != null)
		{
			compositeStringEnd = GetGuidFromCompositePartitionIdPrefix(compositeKeyEnd).ToString("D");
		}
	}

	public IList<SPScaleOutDatabaseMapEntry> GetScaleOutDatabaseMap()
	{
		AppMngMapEntryData[] mapEntries = null;
		using (new SPSimpleUsageMonitoredScope("AppManagementServiceApplicationProxy.GetAppManagementDatabaseMap"))
		{
			ExecuteOnChannel(requireDelegation: false, delegate(IAppManagementServiceApplication channel)
			{
				mapEntries = channel.GetAppManagementDatabaseMap();
			});
		}
		return ConvertMapEntries(mapEntries);
	}

	private List<SPScaleOutDatabaseMapEntry> ConvertMapEntries(AppMngMapEntryData[] mapEntries)
	{
		List<SPScaleOutDatabaseMapEntry> list = new List<SPScaleOutDatabaseMapEntry>();
		foreach (AppMngMapEntryData appMngMapEntryData in mapEntries)
		{
			list.Add(new SPScaleOutDatabaseMapEntry(base.Id, appMngMapEntryData.CompositeKeyStart, appMngMapEntryData.CompositeKeyEnd, new SPScaleOutDatabaseConnectionInformation(appMngMapEntryData.ConnectionString, appMngMapEntryData.IsSqlAzure)));
		}
		return list;
	}

	private IEnumerable<UserSpecificDataType> GetLicensingUserDataForInMemoryOperations<UserSpecificDataType>(SPSqlCommand sqlCommand, int maxItemCountToFetch, CreateObjectFromReader<UserSpecificDataType> objectReaderFromDb) where UserSpecificDataType : IQueryableAppRelatedInfo
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] compositeKeyStart = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty);
		byte[] compositeKeyEnd = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, MaxGuid);
		List<UserSpecificDataType> list = CommonGetUserDataForInMemoryOperations(compositeKeyStart, compositeKeyEnd, sqlCommand, maxItemCountToFetch, objectReaderFromDb);
		for (int i = 0; i < list.Count; i++)
		{
			_ = list[i];
		}
		return list;
	}

	private List<UserSpecificDataType> CommonGetUserDataForInMemoryOperations<UserSpecificDataType>(byte[] compositeKeyStart, byte[] compositeKeyEnd, SPSqlCommand sqlCommand, int maxItemCountToFetch, CreateObjectFromReader<UserSpecificDataType> objectReaderFromDb)
	{
		ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState = null;
		executingOverMultipleDatabasesState = (ExecutingOverMultipleDatabasesState)ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand command, object stateObject)
		{
			ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState2 = stateObject as ExecutingOverMultipleDatabasesState;
			int num = 0;
			num = executingOverMultipleDatabasesState2?.MaxItemCountToFetch ?? maxItemCountToFetch;
			command.Parameters["@MaxItemCountToFetch"].Value = num;
			using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(command);
			List<UserSpecificDataType> list = new List<UserSpecificDataType>();
			while (sPSqlDataReader.Read())
			{
				UserSpecificDataType item = objectReaderFromDb(sPSqlDataReader);
				list.Add(item);
			}
			return list;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = true;
			ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState2 = stateObject as ExecutingOverMultipleDatabasesState;
			if (executingOverMultipleDatabasesState2 == null)
			{
				executingOverMultipleDatabasesState2 = new ExecutingOverMultipleDatabasesState(maxItemCountToFetch)
				{
					Result = new List<UserSpecificDataType>()
				};
			}
			List<UserSpecificDataType> list = (List<UserSpecificDataType>)executingOverMultipleDatabasesState2.Result;
			List<UserSpecificDataType> list2 = (List<UserSpecificDataType>)recordsObj;
			list.AddRange(list2);
			executingOverMultipleDatabasesState2.MaxItemCountToFetch -= list2.Count;
			if (executingOverMultipleDatabasesState2.MaxItemCountToFetch <= 0)
			{
				continueOnNextDatabase = false;
			}
			return executingOverMultipleDatabasesState2;
		}, this, sqlCommand, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults: true, PartitionKeySize);
		return (List<UserSpecificDataType>)executingOverMultipleDatabasesState.Result;
	}

	public SPAppLicense ImportLicense(Guid productId, string appName, SPAppLicenseType licenseType, DateTime expirationDate, string assetId, Guid deploymentId, SPAppLicenseUser user, string purchaserIdentity, int maxUserCount, DateTime licenseAcquisitionDate, DateTime tokenExpiryDate, string contentMarket, string billingMarket, Uri iconUrl, string providerName, string rawXMLEntitlementToken, OfficeMarketplaceLicenseType omexLicenseType, bool isTestLicense, AppSubType appSubType)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		SPAppLicense result = null;
		SqlParameter errorCodeParameter = null;
		LicenseCounts licenseCounts = new LicenseCounts(0, 0);
		byte[] compositeKeyStart = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty);
		byte[] compositeKeyEnd = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, MaxGuid);
		SqlParameter RangeStart = null;
		SqlParameter RangeEnd = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_CountTenantLicenses(out RangeStart, out RangeEnd))
		{
			licenseCounts = (LicenseCounts)ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, object stateObject)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				LicenseCounts licenseCounts2 = new LicenseCounts(0, 0);
				while (sPSqlDataReader.Read())
				{
					licenseCounts2 = CreateLicenseCountsFromReader(sPSqlDataReader);
				}
				return licenseCounts2;
			}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
			{
				continueOnNextDatabase = true;
				LicenseCounts licenseCounts2 = new LicenseCounts(0, 0);
				if (stateObject != null)
				{
					licenseCounts2 = (LicenseCounts)stateObject;
				}
				LicenseCounts licenseCounts3 = (LicenseCounts)recordsObj;
				licenseCounts2.totalLicenseCount += licenseCounts3.totalLicenseCount;
				licenseCounts2.testLicenseCount += licenseCounts3.testLicenseCount;
				return licenseCounts2;
			}, this, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults: true, PartitionKeySize);
		}
		if (isTestLicense && licenseCounts.testLicenseCount >= 10)
		{
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementTestLicenseQuotaExceededError", 10));
		}
		if (licenseCounts.totalLicenseCount >= 10000000)
		{
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseQuotaExceededError", 10000000));
		}
		using (SPSqlCommand command2 = SPStoredProceduresAppMng.proc_AM_ImportLicense(array, Guid.NewGuid(), appName, user.Identity, user.Key, purchaserIdentity, (byte)licenseType, (byte)omexLicenseType, (maxUserCount == -1) ? ((int?)null) : new int?(maxUserCount), (expirationDate == DateTime.MaxValue) ? ((DateTime?)null) : new DateTime?(expirationDate), assetId, deploymentId, licenseAcquisitionDate, tokenExpiryDate, contentMarket, billingMarket, iconUrl.OriginalString, providerName, rawXMLEntitlementToken, isTestLicense, SPAppSubtypeHelper.ConvertAppSubTypeToFlag(appSubType), out errorCodeParameter))
		{
			result = (SPAppLicense)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				SPAppLicense result2 = null;
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				if (sPSqlDataReader.Read())
				{
					result2 = CreateAppLicenseFromReader(sPSqlDataReader, skipTokenValidation: true);
				}
				return result2;
			}, this, command2, array);
		}
		HandleLicenseErrorCode(errorCodeParameter);
		return result;
	}

	public void DeleteLicense(string userKey, Guid productId, Guid licenseId)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		ULS.SendTraceTag(1946632u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "The license with product ID {0} and license ID {0}is being deleted at {2} UTC time", productId, licenseId, DateTime.UtcNow);
		SqlParameter errorCodeParameter = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_DeleteLicense(licenseId, array, userKey, out errorCodeParameter))
		{
			Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				sqlSession.ExecuteNonQuery(sPSqlCommand);
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				return (object)null;
			}, this, command, array);
		}
		HandleLicenseErrorCode(errorCodeParameter);
	}

	public SPAppLicense[] CheckLicense(Guid productId, string appId, string userKey, bool isExternalCall, out bool appAuthenticationFailed)
	{
		using (new SPMonitoredScope("AppManagementServiceApplicationProxy.CheckLicense"))
		{
			Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SPAppLicense[] result = null;
			SqlParameter errorCodeParameter = null;
			appAuthenticationFailed = false;
			using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_CheckLicense(userKey, array, appId, isExternalCall, out errorCodeParameter))
			{
				result = (SPAppLicense[])Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					using SPSqlDataReader reader = sqlSession.ExecuteSPReader(sPSqlCommand);
					errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
					if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
					{
						return (object)null;
					}
					return GetAppLicenseCollectionFromSqlDataReader(reader);
				}, this, command, array);
			}
			if ((int)errorCodeParameter.Value == -11)
			{
				appAuthenticationFailed = true;
			}
			else
			{
				HandleLicenseErrorCode(errorCodeParameter);
			}
			return result;
		}
	}

	public Guid GetDeploymentId()
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.SiteSubscriptionInformation);
		Guid empty = Guid.Empty;
		SqlParameter errorCodeParameter = null;
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetDeploymentId(array, out errorCodeParameter);
		return (Guid)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
			if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
			{
				return Guid.Empty;
			}
			if (sPSqlDataReader.Read())
			{
				return GetDeploymentIdFromSqlDataReader(sPSqlDataReader);
			}
			return Guid.Empty;
		}, this, command, array);
	}

	public IEnumerable<SPQueryableBasicAppInfo> GetEntitledApps(string currentUserKey, SPAppSubtype subTypeQueryBitMask)
	{
		using (new SPMonitoredScope("AppManagementServiceApplicationProxy.GetEntitledApps"))
		{
			SqlParameter RangeStart = null;
			SqlParameter RangeEnd = null;
			using SPSqlCommand sqlCommand = SPStoredProceduresAppMng.proc_AM_GetEntitledApps(currentUserKey, 2001, (long)subTypeQueryBitMask, out RangeStart, out RangeEnd);
			return GetLicensingUserDataForInMemoryOperations(sqlCommand, 2001, CreateQueryableBasicAppInfoFromReader);
		}
	}

	public IEnumerable<SPQueryableManageableAppInfo> GetManageableApps(string currentUserKey)
	{
		using (new SPMonitoredScope("AppManagementServiceApplicationProxy.GetManageableApps"))
		{
			SqlParameter RangeStart = null;
			SqlParameter RangeEnd = null;
			using SPSqlCommand sqlCommand = SPStoredProceduresAppMng.proc_AM_GetManageableApps(currentUserKey, 2001, out RangeStart, out RangeEnd);
			return GetLicensingUserDataForInMemoryOperations(sqlCommand, 2001, CreateQueryableManageableAppInfoFromReader);
		}
	}

	internal IEnumerable<SPDisplayableEntitledAppInfo> BulkGetEntitledAppInfos(Dictionary<Guid, SPQueryableBasicAppInfo> basicInfoFromGetEntitledApps)
	{
		using (new SPMonitoredScope("AppManagementServiceApplicationProxy.BulkGetEntitledAppInfos"))
		{
			Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
			List<SPDisplayableEntitledAppInfo> result = null;
			SPStoredProceduresAppMng.tvpCompositePartitionKeyList CompositePartitionKeyList = null;
			SqlParameter RangeStart = null;
			SqlParameter RangeEnd = null;
			using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_BulkGetDisplayableAppInfo(out CompositePartitionKeyList, out RangeStart, out RangeEnd))
			{
				if (basicInfoFromGetEntitledApps != null)
				{
					foreach (SPQueryableBasicAppInfo value in basicInfoFromGetEntitledApps.Values)
					{
						CompositePartitionKeyList.Add(AppManagementServiceDatabase.GenerateCompositeKey(value.TenantId, AppManagementDataSetType.AppLicensing, value.ProductId));
					}
				}
				result = (List<SPDisplayableEntitledAppInfo>)ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, object stateObject)
				{
					List<SPDisplayableEntitledAppInfo> list = new List<SPDisplayableEntitledAppInfo>();
					using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
					while (sPSqlDataReader.Read())
					{
						list.Add(CreateDisplayableEntitledAppInfoFromQueryableBasicAppInfoAndReader(basicInfoFromGetEntitledApps, sPSqlDataReader));
					}
					return list;
				}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
				{
					continueOnNextDatabase = true;
					List<SPDisplayableEntitledAppInfo> list = stateObject as List<SPDisplayableEntitledAppInfo>;
					List<SPDisplayableEntitledAppInfo> collection = recordsObj as List<SPDisplayableEntitledAppInfo>;
					if (stateObject == null)
					{
						stateObject = (list = new List<SPDisplayableEntitledAppInfo>());
					}
					list.AddRange(collection);
					if (list.Count >= basicInfoFromGetEntitledApps.Count())
					{
						continueOnNextDatabase = false;
					}
					return list;
				}, this, command, AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty), AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, MaxGuid), parameterValuesDependOnCumulativeResults: false, PartitionKeySize);
			}
			return result;
		}
	}

	internal IEnumerable<Guid> GetManageableSubsetForProductIds(string currentUserKey, Guid[] productIds)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		List<Guid> list = null;
		SPStoredProceduresAppMng.tvpCompositePartitionKeyList CompositePartitionKeyList = null;
		SqlParameter RangeStart = null;
		SqlParameter RangeEnd = null;
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetManageableSubsetForProductIds(currentUserKey, out CompositePartitionKeyList, out RangeStart, out RangeEnd);
		if (productIds != null)
		{
			foreach (Guid partitionKey in productIds)
			{
				CompositePartitionKeyList.Add(AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, partitionKey));
			}
		}
		return (List<Guid>)ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, object stateObject)
		{
			List<Guid> list2 = new List<Guid>();
			using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
			while (sPSqlDataReader.Read())
			{
				Guid tenantId = Guid.Empty;
				Guid productId = Guid.Empty;
				GetIdsFromCompositePartitionKey(sPSqlDataReader, 0, out tenantId, out productId);
				list2.Add(productId);
			}
			return list2;
		}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
		{
			continueOnNextDatabase = true;
			List<Guid> list2 = stateObject as List<Guid>;
			List<Guid> collection = recordsObj as List<Guid>;
			if (stateObject == null)
			{
				list2 = new List<Guid>();
			}
			list2.AddRange(collection);
			return list2;
		}, this, command, AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty), AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, MaxGuid), parameterValuesDependOnCumulativeResults: false, PartitionKeySize);
	}

	internal IEnumerable<SPDisplayableManageableAppInfo> BulkGetManageableAppInfos(Dictionary<Guid, SPQueryableManageableAppInfo> basicInfoFromGetManageableApps)
	{
		using (new SPMonitoredScope("AppManagementServiceApplicationProxy.BulkGetManageableAppInfos"))
		{
			Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
			List<SPDisplayableManageableAppInfo> result = null;
			SPStoredProceduresAppMng.tvpCompositePartitionKeyList CompositePartitionKeyList = null;
			SqlParameter RangeStart = null;
			SqlParameter RangeEnd = null;
			using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_BulkGetDisplayableAppInfo(out CompositePartitionKeyList, out RangeStart, out RangeEnd))
			{
				if (basicInfoFromGetManageableApps != null)
				{
					foreach (SPQueryableManageableAppInfo value in basicInfoFromGetManageableApps.Values)
					{
						CompositePartitionKeyList.Add(AppManagementServiceDatabase.GenerateCompositeKey(value.TenantId, AppManagementDataSetType.AppLicensing, value.ProductId));
					}
				}
				result = (List<SPDisplayableManageableAppInfo>)ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, object stateObject)
				{
					List<SPDisplayableManageableAppInfo> list = new List<SPDisplayableManageableAppInfo>();
					using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
					while (sPSqlDataReader.Read())
					{
						list.Add(CreateDisplayableManageableAppInfoFromQueryableManageableAppInfoAndReader(basicInfoFromGetManageableApps, sPSqlDataReader));
					}
					return list;
				}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
				{
					continueOnNextDatabase = true;
					List<SPDisplayableManageableAppInfo> list = stateObject as List<SPDisplayableManageableAppInfo>;
					List<SPDisplayableManageableAppInfo> collection = recordsObj as List<SPDisplayableManageableAppInfo>;
					if (list == null)
					{
						stateObject = (list = new List<SPDisplayableManageableAppInfo>());
					}
					list.AddRange(collection);
					if (list.Count >= basicInfoFromGetManageableApps.Count())
					{
						continueOnNextDatabase = false;
					}
					return list;
				}, this, command, AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty), AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, MaxGuid), parameterValuesDependOnCumulativeResults: false, PartitionKeySize);
			}
			return result;
		}
	}

	public SPAppLicense[] GetManageableAppLicenses(string currentUserKey)
	{
		SqlParameter RangeStart = null;
		SqlParameter RangeEnd = null;
		IEnumerable<SPAppLicense> collection = null;
		using (SPSqlCommand sqlCommand = SPStoredProceduresAppMng.proc_AM_GetManageableAppLicenses(currentUserKey, 2001, out RangeStart, out RangeEnd))
		{
			collection = GetLicensingUserDataForInMemoryOperations(sqlCommand, 2001, CreateManageableAppLicenseFromReader).Select((Func<SPManageableAppLicense, SPAppLicense>)((SPManageableAppLicense lic) => lic));
		}
		return new List<SPAppLicense>(collection).ToArray();
	}

	public IEnumerable<SPMarketplaceAppInfo> GetAppsInTenant(Guid siteSubscriptionId, int maxRows)
	{
		Guid rawPartitionId = SPServiceApplicationProxyUtilities.GetRawPartitionId(this, siteSubscriptionId);
		ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState = null;
		byte[] compositeKeyStart = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty);
		byte[] compositeKeyEnd = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, MaxGuid);
		SqlParameter RangeStart = null;
		SqlParameter RangeEnd = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetApps(maxRows, out RangeStart, out RangeEnd))
		{
			executingOverMultipleDatabasesState = (ExecutingOverMultipleDatabasesState)ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, object stateObject)
			{
				ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState2 = stateObject as ExecutingOverMultipleDatabasesState;
				int num = 0;
				num = executingOverMultipleDatabasesState2?.MaxItemCountToFetch ?? (maxRows + 1);
				sPSqlCommand.Parameters["@MaxRows"].Value = num;
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				List<SPMarketplaceAppInfo> list = new List<SPMarketplaceAppInfo>();
				while (sPSqlDataReader.Read())
				{
					SPMarketplaceAppInfo item = CreateMarketPlaceAppInfoFromReader(sPSqlDataReader);
					list.Add(item);
				}
				return list;
			}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
			{
				continueOnNextDatabase = true;
				ExecutingOverMultipleDatabasesState executingOverMultipleDatabasesState2 = stateObject as ExecutingOverMultipleDatabasesState;
				if (executingOverMultipleDatabasesState2 == null)
				{
					executingOverMultipleDatabasesState2 = new ExecutingOverMultipleDatabasesState(maxRows + 1)
					{
						Result = new List<SPMarketplaceAppInfo>()
					};
				}
				List<SPMarketplaceAppInfo> list = (List<SPMarketplaceAppInfo>)executingOverMultipleDatabasesState2.Result;
				List<SPMarketplaceAppInfo> list2 = (List<SPMarketplaceAppInfo>)recordsObj;
				list.AddRange(list2);
				executingOverMultipleDatabasesState2.MaxItemCountToFetch -= list2.Count;
				if (executingOverMultipleDatabasesState2.MaxItemCountToFetch <= 0)
				{
					continueOnNextDatabase = false;
				}
				return executingOverMultipleDatabasesState2;
			}, this, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults: true, PartitionKeySize);
		}
		return (List<SPMarketplaceAppInfo>)executingOverMultipleDatabasesState.Result;
	}

	public SPManageableAppLicense GetManageableLicenseById(string currentUserKey, Guid licenseId, Guid productId)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		SPManageableAppLicense result = null;
		SqlParameter errorCodeParameter = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetManageableAppLicenseById(licenseId, array, currentUserKey, out errorCodeParameter))
		{
			result = (SPManageableAppLicense)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				SPManageableAppLicense result2 = null;
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				if (sPSqlDataReader.Read())
				{
					result2 = CreateManageableAppLicenseFromReader(sPSqlDataReader);
				}
				else
				{
					errorCodeParameter.Value = -4;
				}
				return result2;
			}, this, command, array);
		}
		HandleLicenseErrorCode(errorCodeParameter);
		return result;
	}

	public SPAppLicenseUser[] GetUserAssignmentsForLicenseById(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] searchedUsers, int pageSize, int startingUserNumber, out int userAssignmentCount)
	{
		using (new SPMonitoredScope("AppManagementServiceApplicationProxy.GetUserAssignmentsForLicenseById"))
		{
			Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
			SPStoredProceduresAppMng.tvpUserList SearchedUsers = null;
			SqlParameter errorCodeParameter = null;
			ResultsWithCount resultsWithCount = null;
			using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetUserAssignmentsForLicenseById(licenseId, array, currentUserKey, pageSize, startingUserNumber, out SearchedUsers, out errorCodeParameter))
			{
				if (searchedUsers != null)
				{
					foreach (SPAppLicenseUser sPAppLicenseUser in searchedUsers)
					{
						SearchedUsers.Add(sPAppLicenseUser.Identity, sPAppLicenseUser.Key);
					}
				}
				resultsWithCount = (ResultsWithCount)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
				{
					using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
					errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
					if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
					{
						return (object)null;
					}
					ResultsWithCount resultsWithCount2 = new ResultsWithCount();
					List<SPAppLicenseUser> list = (List<SPAppLicenseUser>)(resultsWithCount2.Result = new List<SPAppLicenseUser>());
					while (sPSqlDataReader.Read())
					{
						SPAppLicenseUser item = CreateAppLicenseUserFromReader(sPSqlDataReader);
						list.Add(item);
					}
					resultsWithCount2.Count = ReadPageTotalCount(sPSqlDataReader);
					return resultsWithCount2;
				}, this, command, array);
			}
			HandleLicenseErrorCode(errorCodeParameter);
			userAssignmentCount = resultsWithCount.Count;
			return ((List<SPAppLicenseUser>)resultsWithCount.Result).ToArray();
		}
	}

	public IEnumerable<SPManageableAppLicense> GetManageableAppLicensesForProductIds(Guid siteSubscriptionId, Guid[] productIds)
	{
		using (new SPMonitoredScope("AppManagementServiceApplicationProxy.GetManageableAppLicensesForProductIds"))
		{
			Guid rawPartitionId = SPServiceApplicationProxyUtilities.GetRawPartitionId(this, siteSubscriptionId);
			ResultsWithCount resultsWithCount = null;
			byte[] compositeKeyStart = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, Guid.Empty);
			byte[] compositeKeyEnd = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, MaxGuid);
			SqlParameter RangeStart = null;
			SqlParameter RangeEnd = null;
			int requiredCount = productIds.Length;
			SPStoredProceduresAppMng.tvpCompositePartitionKeyList CompositePartitionKeys;
			using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetManageableAppLicensesForProductIds(out CompositePartitionKeys, out RangeStart, out RangeEnd))
			{
				foreach (Guid partitionKey in productIds)
				{
					CompositePartitionKeys.Add(AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, partitionKey));
				}
				resultsWithCount = (ResultsWithCount)ExecuteOnMultipleDatabases(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, object stateObject)
				{
					ResultsWithCount resultsWithCount2 = new ResultsWithCount();
					using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
					List<SPManageableAppLicense> list = new List<SPManageableAppLicense>();
					while (sPSqlDataReader.Read())
					{
						SPManageableAppLicense item = CreateManageableAppLicenseFromReader(sPSqlDataReader);
						list.Add(item);
					}
					resultsWithCount2.Result = list;
					return resultsWithCount2;
				}, delegate(object recordsObj, object stateObject, out bool continueOnNextDatabase)
				{
					continueOnNextDatabase = true;
					ResultsWithCount resultsWithCount2 = recordsObj as ResultsWithCount;
					List<SPManageableAppLicense> list = (List<SPManageableAppLicense>)resultsWithCount2.Result;
					int uniqueProductIdCount = GetUniqueProductIdCount(list);
					continueOnNextDatabase = uniqueProductIdCount < requiredCount;
					ResultsWithCount resultsWithCount3 = stateObject as ResultsWithCount;
					if (resultsWithCount3 == null)
					{
						resultsWithCount3 = new ResultsWithCount
						{
							Result = new List<SPManageableAppLicense>()
						};
					}
					((List<SPManageableAppLicense>)resultsWithCount3.Result).AddRange(list);
					return resultsWithCount3;
				}, this, command, compositeKeyStart, compositeKeyEnd, parameterValuesDependOnCumulativeResults: false, PartitionKeySize);
			}
			return (List<SPManageableAppLicense>)resultsWithCount.Result;
		}
	}

	public int GetUniqueProductIdCount(List<SPManageableAppLicense> licenses)
	{
		List<Guid> list = new List<Guid>();
		foreach (SPManageableAppLicense license in licenses)
		{
			if (!list.Contains(license.ProductId))
			{
				list.Add(license.ProductId);
			}
		}
		return list.Count;
	}

	public SPAppLicenseUser[] AddUserLicenseAssignments(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] users)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		SPStoredProceduresAppMng.tvpUserList Users = null;
		SqlParameter errorCodeParameter = null;
		List<SPAppLicenseUser> list = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_AddUserLicenseAssignments(out Users, licenseId, array, currentUserKey, out errorCodeParameter))
		{
			if (users != null)
			{
				foreach (SPAppLicenseUser sPAppLicenseUser in users)
				{
					Users.Add(sPAppLicenseUser.Identity, sPAppLicenseUser.Key);
				}
			}
			list = (List<SPAppLicenseUser>)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				List<SPAppLicenseUser> list2 = new List<SPAppLicenseUser>();
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				while (sPSqlDataReader.Read())
				{
					list2.Add(CreateAppLicenseUserFromReader(sPSqlDataReader));
				}
				return list2;
			}, this, command, array);
		}
		HandleLicenseErrorCode(errorCodeParameter);
		return list.ToArray();
	}

	public SPAppLicenseUser[] RemoveUserLicenseAssignments(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] users)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		SPStoredProceduresAppMng.tvpUserList Users = null;
		SqlParameter errorCodeParameter = null;
		List<SPAppLicenseUser> list = new List<SPAppLicenseUser>();
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_RemoveUserLicenseAssignments(out Users, licenseId, array, currentUserKey, out errorCodeParameter))
		{
			if (users != null)
			{
				foreach (SPAppLicenseUser sPAppLicenseUser in users)
				{
					Users.Add(sPAppLicenseUser.Identity, sPAppLicenseUser.Key);
				}
			}
			list = (List<SPAppLicenseUser>)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				List<SPAppLicenseUser> list2 = new List<SPAppLicenseUser>();
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				while (sPSqlDataReader.Read())
				{
					list2.Add(CreateAppLicenseUserFromReader(sPSqlDataReader));
				}
				return list2;
			}, this, command, array);
		}
		HandleLicenseErrorCode(errorCodeParameter);
		return list.ToArray();
	}

	public void RegisterAppIdForProductId(Guid productId, string appId, Guid appInstanceId)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		SqlParameter errorCodeParameter = null;
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_RegisterOAuthAppIdWithProduct(array, appId, appInstanceId, out errorCodeParameter);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
			return (object)null;
		}, this, command, array);
	}

	public void UnregisterAppIdForProductId(Guid productId, string appId, Guid appInstanceId)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		SqlParameter errorCodeParameter = null;
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_RemoveRegisteredOAuthAppId(array, appId, appInstanceId, out errorCodeParameter);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
			return (object)null;
		}, this, command, array);
	}

	public IEnumerable<SPAppLicenseUser> GetLicenseDirectorsForLicenseById(string currentUserKey, Guid licenseId, Guid productId, int pageSize, int startingUserNumber)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		SqlParameter errorCodeParameter = null;
		ResultsWithCount resultsWithCount = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetLicenseDirectorsForLicenseById(licenseId, array, currentUserKey, pageSize, startingUserNumber, out errorCodeParameter))
		{
			resultsWithCount = (ResultsWithCount)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				ResultsWithCount resultsWithCount2 = new ResultsWithCount();
				List<SPAppLicenseUser> list = (List<SPAppLicenseUser>)(resultsWithCount2.Result = new List<SPAppLicenseUser>());
				while (sPSqlDataReader.Read())
				{
					SPAppLicenseUser item = CreateAppLicenseUserFromReader(sPSqlDataReader);
					list.Add(item);
				}
				resultsWithCount2.Count = ReadPageTotalCount(sPSqlDataReader);
				return resultsWithCount2;
			}, this, command, array);
		}
		HandleLicenseErrorCode(errorCodeParameter);
		return (IEnumerable<SPAppLicenseUser>)resultsWithCount.Result;
	}

	public IEnumerable<SPAppLicenseUser> AddLicenseDirectors(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] users)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		SPStoredProceduresAppMng.tvpUserList Users = null;
		SqlParameter errorCodeParameter = null;
		List<SPAppLicenseUser> result = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_AddLicenseDirectors(out Users, licenseId, array, currentUserKey, out errorCodeParameter))
		{
			if (users != null)
			{
				foreach (SPAppLicenseUser sPAppLicenseUser in users)
				{
					Users.Add(sPAppLicenseUser.Identity, sPAppLicenseUser.Key);
				}
			}
			result = (List<SPAppLicenseUser>)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				List<SPAppLicenseUser> list = new List<SPAppLicenseUser>();
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				while (sPSqlDataReader.Read())
				{
					list.Add(CreateAppLicenseUserFromReader(sPSqlDataReader));
				}
				return list;
			}, this, command, array);
		}
		HandleLicenseErrorCode(errorCodeParameter);
		return result;
	}

	public IEnumerable<SPAppLicenseUser> RemoveLicenseDirectors(string currentUserKey, Guid licenseId, Guid productId, SPAppLicenseUser[] users)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		SPStoredProceduresAppMng.tvpUserList Users = null;
		SqlParameter errorCodeParameter = null;
		List<SPAppLicenseUser> result = new List<SPAppLicenseUser>();
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_RemoveLicenseDirectors(out Users, licenseId, array, currentUserKey, out errorCodeParameter))
		{
			if (users != null)
			{
				foreach (SPAppLicenseUser sPAppLicenseUser in users)
				{
					Users.Add(sPAppLicenseUser.Identity, sPAppLicenseUser.Key);
				}
			}
			result = (List<SPAppLicenseUser>)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				List<SPAppLicenseUser> list = new List<SPAppLicenseUser>();
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				while (sPSqlDataReader.Read())
				{
					list.Add(CreateAppLicenseUserFromReader(sPSqlDataReader));
				}
				return list;
			}, this, command, array);
		}
		HandleLicenseErrorCode(errorCodeParameter);
		return result;
	}

	public IList<SPAppLicense> GetManageableAppLicensesForApp(string currentUserKey, Guid productId, int limitCount)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppLicensing, productId);
		IList<SPAppLicense> result = null;
		SqlParameter errorCodeParameter = null;
		byte[] compositePartitionKey = array;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetManageableAppLicensesForApp(currentUserKey, compositePartitionKey, limitCount, out errorCodeParameter))
		{
			result = (IList<SPAppLicense>)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				List<SPAppLicense> list = new List<SPAppLicense>();
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				while (sPSqlDataReader.Read())
				{
					list.Add(CreateManageableAppLicenseFromReader(sPSqlDataReader));
				}
				return list;
			}, this, command, array);
		}
		HandleLicenseErrorCode(errorCodeParameter);
		return result;
	}

	private static LicenseCounts CreateLicenseCountsFromReader(SPSqlDataReader reader)
	{
		int num = 0;
		return new LicenseCounts(reader.GetInt32(num++), reader.GetInt32(num++));
	}

	private static SPManageableAppLicense CreateManageableAppLicenseFromReader(SPSqlDataReader reader)
	{
		int index = 0;
		Guid tenantId = Guid.Empty;
		Guid productId = Guid.Empty;
		string text = null;
		Guid empty = Guid.Empty;
		string text2 = null;
		string text3 = null;
		DateTime maxValue = DateTime.MaxValue;
		string text4 = null;
		string text5 = null;
		SPAppLicenseRights sPAppLicenseRights = SPAppLicenseRights.None;
		string text6 = null;
		string text7 = null;
		string text8 = null;
		int num = 0;
		string rawXMLEntitlementToken = string.Empty;
		index = GetIdsFromCompositePartitionKey(reader, index, out tenantId, out productId);
		empty = reader.GetGuid(index++);
		SPAppLicenseType licenseType = ConvertByteToLicenseType(reader.GetByte(index++));
		text2 = ReadString(reader, index++);
		text3 = ReadString(reader, index++);
		int maxUserCount = ReadCount(reader, index++);
		int currentUserCount = ReadCount(reader, index++);
		maxValue = ReadDateTimeReturnMaxIfNull(reader, index++);
		text4 = reader.GetString(index++);
		text = ReadString(reader, index++);
		text5 = ReadString(reader, index++);
		sPAppLicenseRights = ((!reader.IsDBNull(index)) ? ((SPAppLicenseRights)Enum.ToObject(typeof(SPAppLicenseRights), reader.GetByte(index++))) : SPAppLicenseRights.None);
		OfficeMarketplaceLicenseType omexLicenseType = (OfficeMarketplaceLicenseType)Enum.ToObject(typeof(OfficeMarketplaceLicenseType), reader.GetByte(index++));
		text6 = reader.GetString(index++);
		text7 = reader.GetString(index++);
		text8 = reader.GetString(index++);
		bool boolean = reader.GetBoolean(index++);
		bool boolean2 = reader.GetBoolean(index++);
		num = GetRemainingDays(reader, index++);
		bool boolean3 = reader.GetBoolean(index++);
		if (reader.FieldCount > index)
		{
			rawXMLEntitlementToken = reader.GetString(index++);
		}
		return new SPManageableAppLicense(empty, tenantId, productId, licenseType, text2, text3, maxUserCount, currentUserCount, maxValue, new SPLicensedAppInfo(text4, tenantId, productId, (text == null) ? null : new Uri(text), text5), sPAppLicenseRights, omexLicenseType, text6, text7, text8, boolean, boolean2, num, boolean3, rawXMLEntitlementToken);
	}

	private static SPMarketplaceAppInfo CreateMarketPlaceAppInfoFromReader(SPSqlDataReader reader)
	{
		int index = 0;
		Guid tenantId = Guid.Empty;
		Guid productId = Guid.Empty;
		index = GetIdsFromCompositePartitionKey(reader, index, out tenantId, out productId);
		return new SPMarketplaceAppInfo(tenantId, productId, ReadString(reader, index++), ReadString(reader, index++), ReadString(reader, index++));
	}

	private static SPAppLicense[] GetAppLicenseCollectionFromSqlDataReader(SPSqlDataReader reader)
	{
		List<SPAppLicense> list = new List<SPAppLicense>();
		while (reader.Read())
		{
			SPAppLicense sPAppLicense = CreateAppLicenseFromReader(reader);
			if (sPAppLicense != null)
			{
				list.Add(sPAppLicense);
			}
		}
		return list.ToArray();
	}

	private static SPQueryableBasicAppInfo CreateQueryableBasicAppInfoFromReader(SPSqlDataReader reader)
	{
		int index = 0;
		Guid tenantId = Guid.Empty;
		Guid productId = Guid.Empty;
		index = GetIdsFromCompositePartitionKey(reader, index, out tenantId, out productId);
		Guid tenantId2 = tenantId;
		Guid productId2 = productId;
		return new SPQueryableBasicAppInfo(reader.GetString(index++), reader.GetDateTime(index++), tenantId2, productId2);
	}

	private static SPQueryableManageableAppInfo CreateQueryableManageableAppInfoFromReader(SPSqlDataReader reader)
	{
		int index = 0;
		Guid tenantId = Guid.Empty;
		Guid productId = Guid.Empty;
		index = GetIdsFromCompositePartitionKey(reader, index, out tenantId, out productId);
		Guid tenantId2 = tenantId;
		Guid productId2 = productId;
		return new SPQueryableManageableAppInfo(reader.GetString(index++), reader.GetDateTime(index++), tenantId2, productId2, ConvertByteToLicenseType(reader.GetByte(index++)), reader.GetBoolean(index++), reader.GetBoolean(index++));
	}

	private static SPDisplayableEntitledAppInfo CreateDisplayableEntitledAppInfoFromQueryableBasicAppInfoAndReader(Dictionary<Guid, SPQueryableBasicAppInfo> basicInfoFromGetEntitledApps, SPSqlDataReader reader)
	{
		int index = 0;
		Guid tenantId = Guid.Empty;
		Guid productId = Guid.Empty;
		index = GetIdsFromCompositePartitionKey(reader, index, out tenantId, out productId);
		SPQueryableBasicAppInfo sPQueryableBasicAppInfo = basicInfoFromGetEntitledApps[productId];
		Guid tenantId2 = tenantId;
		Guid productId2 = productId;
		string assetId = reader.GetString(index++);
		string contentMarket = reader.GetString(index++);
		string billingMarket = reader.GetString(index++);
		return new SPDisplayableEntitledAppInfo(sPQueryableBasicAppInfo.AppName, sPQueryableBasicAppInfo.AppearanceDate, tenantId2, productId2, new Uri(ReadString(reader, index++)), reader.GetString(index++), assetId, contentMarket, billingMarket, (reader.FieldCount > index) ? reader.GetString(index++) : string.Empty);
	}

	private static SPDisplayableManageableAppInfo CreateDisplayableManageableAppInfoFromQueryableManageableAppInfoAndReader(Dictionary<Guid, SPQueryableManageableAppInfo> basicInfoFromGetEntitledApps, SPSqlDataReader reader)
	{
		int index = 0;
		Guid tenantId = Guid.Empty;
		Guid productId = Guid.Empty;
		index = GetIdsFromCompositePartitionKey(reader, index, out tenantId, out productId);
		SPQueryableManageableAppInfo sPQueryableManageableAppInfo = basicInfoFromGetEntitledApps[productId];
		Guid tenantId2 = tenantId;
		Guid productId2 = productId;
		string assetId = reader.GetString(index++);
		string contentMarket = reader.GetString(index++);
		string billingMarket = reader.GetString(index++);
		return new SPDisplayableManageableAppInfo(sPQueryableManageableAppInfo.AppName, sPQueryableManageableAppInfo.AppearanceDate, tenantId2, productId2, sPQueryableManageableAppInfo.LicenseType, sPQueryableManageableAppInfo.IsLicenseExpired, sPQueryableManageableAppInfo.IsTokenExpired, new Uri(ReadString(reader, index++)), reader.GetString(index++), assetId, contentMarket, billingMarket, (reader.FieldCount > index) ? reader.GetString(index++) : string.Empty);
	}

	private static SPAppLicenseUser CreateAppLicenseUserFromReader(SPSqlDataReader reader)
	{
		return new SPAppLicenseUser(ReadString(reader, 0), ReadString(reader, 1));
	}

	private static int ReadPageTotalCount(SPSqlDataReader reader)
	{
		int result = -1;
		if (reader.NextResult() && reader.Read())
		{
			result = reader.GetInt32(0);
		}
		return result;
	}

	private static DateTime ReadDateTimeReturnMaxIfNull(SPSqlDataReader reader, int ordinal)
	{
		if (reader.IsDBNull(ordinal))
		{
			return DateTime.MaxValue;
		}
		return reader.GetDateTime(ordinal);
	}

	private static string ReadString(SPSqlDataReader reader, int ordinal)
	{
		if (reader.IsDBNull(ordinal))
		{
			return null;
		}
		return reader.GetString(ordinal);
	}

	private static int ReadCount(SPSqlDataReader reader, int ordinal)
	{
		if (reader.IsDBNull(ordinal))
		{
			return -1;
		}
		return reader.GetInt32(ordinal);
	}

	private static int ReadByte(SPSqlDataReader reader, int ordinal)
	{
		if (reader.IsDBNull(ordinal))
		{
			return -1;
		}
		return reader.GetByte(ordinal);
	}

	private static double ReadDouble(SPSqlDataReader reader, int ordinal)
	{
		if (reader.IsDBNull(ordinal))
		{
			return -1.0;
		}
		return reader.GetDouble(ordinal);
	}

	private static int ReadRemainingMinutes(SPSqlDataReader reader, int ordinal)
	{
		if (reader.IsDBNull(ordinal))
		{
			return int.MaxValue;
		}
		return reader.GetInt32(ordinal);
	}

	private static int GetRemainingDays(SPSqlDataReader reader, int ordinal)
	{
		int num = 0;
		if ((num = ReadRemainingMinutes(reader, ordinal)) != int.MaxValue)
		{
			return num / 1440;
		}
		return int.MaxValue;
	}

	private static Guid ReadGuid(SPSqlDataReader reader, int ordinal)
	{
		if (reader.IsDBNull(ordinal))
		{
			return Guid.Empty;
		}
		return reader.GetGuid(ordinal);
	}

	private static void HandleLicenseErrorCode(SqlParameter errorParameter)
	{
		switch ((int)errorParameter.Value)
		{
		case -2:
			ULS.SendTraceTag(2359499u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "The license currently being imported is of multi-user type and seat number is not specified for the license.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoMaxUserCountError"));
		case -3:
			ULS.SendTraceTag(2359500u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "The license currently being imported is of all users type, yet there is a seat limit specified on the license.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseUnexpectedMaxUserCountError"));
		case -4:
			ULS.SendTraceTag(2359501u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A license or users/managers associated with a license is trying to be read, altered or deleted by a user who is not a manager for the license.");
			throw new UnauthorizedAccessException();
		case -5:
			ULS.SendTraceTag(2359502u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A licensing operation targeted a license that does not exist anymore.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoLicenseWithTheGivenConditionError"));
		case -6:
			ULS.SendTraceTag(2359503u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "There has been an attempt of addition of users exceeding the number of available seats for the multi-user license.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseMaxUserCountExceededError"));
		case -7:
			ULS.SendTraceTag(2359504u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Data integrity of App Management Service Database is broken, action is required.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseCatastrophicFailureError"));
		case -8:
			ULS.SendTraceTag(2359505u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A <license ID, tenant ID, product ID> triple supplied for a licensing operation could not be found in the App Management Service Database.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementNonExistingAppLicensePairError"));
		case -13:
			ULS.SendTraceTag(2359507u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "An expired trial license has been tried to be imported or updated.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentCulture, "AppManagementExpiredLicenseImportedError"));
		case -14:
			ULS.SendTraceTag(2359508u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A licensing operation supported by only multi user type licenses is inititated on an all users license.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseLicenseTypeIsAllUsersError"));
		case -16:
			ULS.SendTraceTag(2359509u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A license of multi-user type and with 0 seats has been tried to be imported/updated.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementZeroMaxUserCountOnLicenseError"));
		case -17:
			ULS.SendTraceTag(2359510u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "There has been an attempt of addition of managers exceeding the maximum allowed limit on a license.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMaxLicenseDirectorCountExceededError"));
		default:
			ULS.SendTraceTag(2359511u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An unknown and unforeseen error has occured during a licensing operation.");
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseUnknownError"));
		case 0:
			break;
		}
	}

	private static SPAppLicenseType ConvertByteToLicenseType(byte byteValue)
	{
		return byteValue switch
		{
			0 => SPAppLicenseType.FullMultiUser, 
			1 => SPAppLicenseType.FullAllUsers, 
			2 => SPAppLicenseType.TrialMultiUser, 
			3 => SPAppLicenseType.TrialAllUsers, 
			_ => throw new InvalidOperationException("Value is not a valid license type."), 
		};
	}

	internal static Guid GetDeploymentIdFromSqlDataReader(SPSqlDataReader reader)
	{
		return reader.GetGuid(0);
	}

	internal static SPAppLicense CreateAppLicenseFromReader(SPSqlDataReader reader, bool skipTokenValidation = false)
	{
		int index = 0;
		Guid tenantId = Guid.Empty;
		Guid productId = Guid.Empty;
		if (skipTokenValidation)
		{
			string rawXMLEntitlementToken = reader.GetString(index++);
			string contentMarket = reader.GetString(index++);
			string billingMarket = reader.GetString(index++);
			Guid tenantId2 = (((index = GetIdsFromCompositePartitionKey(reader, index, out tenantId, out productId)) == 0) ? tenantId : tenantId);
			Guid productId2 = productId;
			return new SPAppLicense(reader.GetGuid(index++), tenantId2, productId2, ConvertByteToLicenseType(reader.GetByte(index++)), reader.GetString(index++), ReadCount(reader, index++), ReadCount(reader, index++), ReadDateTimeReturnMaxIfNull(reader, index++), reader.GetString(index++), reader.GetGuid(index++), reader.GetDateTime(index++), reader.GetDateTime(index++), contentMarket, billingMarket, rawXMLEntitlementToken, reader.GetBoolean(index++), reader.GetBoolean(index++), (OfficeMarketplaceLicenseType)Enum.ToObject(typeof(OfficeMarketplaceLicenseType), reader.GetByte(index++)), reader.GetBoolean(index++), GetRemainingDays(reader, index++));
		}
		SPAppLicense sPAppLicense = SPAppLicense.CreateAppLicenseFromEntitlementToken(reader.GetString(index++), reader.GetString(index++), reader.GetString(index++));
		string rawXMLLicenseToken = sPAppLicense.RawXMLLicenseToken;
		string contentMarket2 = sPAppLicense.ContentMarket;
		string billingMarket2 = sPAppLicense.BillingMarket;
		Guid tenantId3 = (((index = GetIdsFromCompositePartitionKey(reader, index, out tenantId, out productId)) == 0) ? tenantId : tenantId);
		Guid productId3 = productId;
		SPAppLicense sPAppLicense2 = new SPAppLicense(reader.GetGuid(index++), tenantId3, productId3, ConvertByteToLicenseType(reader.GetByte(index++)), reader.GetString(index++), ReadCount(reader, index++), ReadCount(reader, index++), ReadDateTimeReturnMaxIfNull(reader, index++), reader.GetString(index++), reader.GetGuid(index++), reader.GetDateTime(index++), reader.GetDateTime(index++), contentMarket2, billingMarket2, rawXMLLicenseToken, reader.GetBoolean(index++), reader.GetBoolean(index++), (OfficeMarketplaceLicenseType)Enum.ToObject(typeof(OfficeMarketplaceLicenseType), reader.GetByte(index++)), reader.GetBoolean(index++), GetRemainingDays(reader, index++));
		if (!sPAppLicense.ProductId.Equals(sPAppLicense2.ProductId) || !sPAppLicense.LicenseType.Equals(sPAppLicense2.LicenseType) || !sPAppLicense.OmexLicenseType.Equals(sPAppLicense2.OmexLicenseType) || !sPAppLicense.PurchaserIdentity.Equals(sPAppLicense2.PurchaserIdentity) || !sPAppLicense.MaxUserCount.Equals(sPAppLicense2.MaxUserCount) || !SPAppLicense.CheckEqualityForDateTimePropertyOfAppLicenses(sPAppLicense2.ExpirationDate, sPAppLicense.ExpirationDate) || !sPAppLicense.AssetId.Equals(sPAppLicense2.AssetId) || !sPAppLicense.DeploymentId.Equals(sPAppLicense2.DeploymentId) || !SPAppLicense.CheckEqualityForDateTimePropertyOfAppLicenses(sPAppLicense2.LicenseAcquisitionDate, sPAppLicense.LicenseAcquisitionDate) || !SPAppLicense.CheckEqualityForDateTimePropertyOfAppLicenses(sPAppLicense2.TokenExpiryDate, sPAppLicense.TokenExpiryDate) || !sPAppLicense.IsTestLicense.Equals(sPAppLicense2.IsTestLicense))
		{
			ULS.SendTraceTag(1868430u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "One of the licenses in the licensing database seems to be tampered with\nThe row in the license database has the key:\nTenant ID : {0}\nProduct ID : {1}\nPurchaser ID : {2}\n\nThe key identifiers of the license token stored in the row is:\nDeployment ID: {3}\nProduct ID: {4}\nPurchaser ID: {5}\n", sPAppLicense2.TenantId, sPAppLicense2.ProductId, sPAppLicense2.PurchaserIdentity, sPAppLicense.DeploymentId, sPAppLicense.ProductId, sPAppLicense.PurchaserIdentity));
			return null;
		}
		return sPAppLicense2;
	}

	internal static SPScaleOutDatabaseQueryErrorCode GetScaleOutDatabaseQueryErrorCode(SqlParameter errorCodeParameter)
	{
		if (errorCodeParameter.Value != null)
		{
			return (int)errorCodeParameter.Value switch
			{
				-1000 => SPScaleOutDatabaseQueryErrorCode.MappingError, 
				-19 => SPScaleOutDatabaseQueryErrorCode.InconsistentAppState, 
				_ => SPScaleOutDatabaseQueryErrorCode.None, 
			};
		}
		return SPScaleOutDatabaseQueryErrorCode.None;
	}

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
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, appInfo.Name);
		bool value = 0 != (appInfo.Source & SPAppPrincipalInfoSource.AzureConrolService);
		SPUserEngagement.WriteLog("AppPrincipalLifeCyclePutApp", new Dictionary<string, object>
		{
			{ "AppPrincipal", appInfo.Name },
			{ "AppTitle", appInfo.Title }
		});
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_PutAppPrincipal(array, appInfo.Title, (appInfo.RedirectUrl == null) ? null : appInfo.RedirectUrl.ToString(), appInfo.GetCommaSeparatedEndpointAuthorities(), value, appInfo.IsInternalDirectoryOnlyApp))
		{
			Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				sqlSession.ExecuteNonQuery(sPSqlCommand);
				errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
				if (errorCode == SPScaleOutDatabaseQueryErrorCode.InconsistentAppState)
				{
					string text = "internal directory only app";
					if (appInfo.IsInternalDirectoryOnlyApp)
					{
						text = "not " + text;
					}
					ULS.SendTraceTag(2630371u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "An App Principal exists in App Management Shared Service that's preventing this operation to occur. The existing app principal is {0}. If you want to proceed with this operation, you will have to either delete the existing app principal through app management UI or use a different app id for this operation.", text);
					throw new InvalidOperationException();
				}
				return (object)null;
			}, this, command, array);
		}
		if (string.IsNullOrEmpty(appInfo.DelegateAppId))
		{
			return;
		}
		byte[] delegateAppPartitionKey = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, appInfo.DelegateAppId);
		using SPSqlCommand command2 = SPStoredProceduresAppMng.proc_AM_SetAppPrincipalDelegateAppPartitionKey(array, delegateAppPartitionKey);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
			return (object)null;
		}, this, command2, array);
	}

	public SPAppPrincipalInfo GetApp(string appId)
	{
		byte[] compositePartitionKey = GetCompositePartitionKey(appId);
		SPAppPrincipalInfo sPAppPrincipalInfo = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetAppPrincipal(compositePartitionKey))
		{
			sPAppPrincipalInfo = (SPAppPrincipalInfo)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				errorCode = SPScaleOutDatabaseQueryErrorCode.None;
				SPAppPrincipalInfo result = null;
				using (SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand))
				{
					errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sPSqlDataReader);
					if (errorCode == SPScaleOutDatabaseQueryErrorCode.None && sPSqlDataReader.Read())
					{
						result = CreateAppInfo(sPSqlDataReader);
					}
				}
				return result;
			}, this, command, compositePartitionKey);
		}
		if (sPAppPrincipalInfo == null)
		{
			ULS.SendTraceTag(3486622u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot find app with id '{0}'.", appId);
		}
		return sPAppPrincipalInfo;
	}

	public SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool allowDelegateAppPartitionKey)
	{
		return GetAppPermissions(appId, providerTypeId, allowDelegateAppPartitionKey, string.Empty);
	}

	internal SPAppPrincipalWithTenantPermissions GetAppPermissions(string appId, Guid? providerTypeId, bool allowDelegateAppPartitionKey, string appPrincipalPerms)
	{
		SPServiceContext current = SPServiceContext.Current;
		Guid rawPartitionId = GetRawPartitionId(current);
		appId = SPAppPrincipalInfo.NormalizeAppIdentifier(current, appId);
		byte[] compositePartitionKey = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, appId);
		SPAppPrincipalWithTenantPermissions appPermissions = GetAppPermissions(compositePartitionKey, providerTypeId, allowDelegateAppPartitionKey, appPrincipalPerms);
		if (appPermissions == null)
		{
			ULS.SendTraceTag(3486623u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Cannot find permissions for app with identity '{0}'.", appId);
		}
		return appPermissions;
	}

	private SPAppPrincipalWithTenantPermissions GetAppPermissions(byte[] compositePartitionKey, Guid? providerTypeId, bool allowDelegateAppPartitionKey, string appPrincipalPerms)
	{
		byte[] delegateAppPartitionKey = null;
		SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_GetAppPrincipalPerms(compositePartitionKey, providerTypeId, allowDelegateAppPartitionKey);
		SPAppPrincipalWithTenantPermissions result;
		using (sPSqlCommand)
		{
			result = (SPAppPrincipalWithTenantPermissions)Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				errorCode = SPScaleOutDatabaseQueryErrorCode.None;
				List<SPAppPrincipalTenantPermissionInfo> list = new List<SPAppPrincipalTenantPermissionInfo>();
				SPAppPrincipalInfo sPAppPrincipalInfo = null;
				SPAppPrincipalInstallationMetadata sPAppPrincipalInstallationMetadata = null;
				Guid? appInstanceId = null;
				string deploymentData = null;
				bool grantPermissionToCurrentWeb = false;
				using (SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(command))
				{
					errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sPSqlDataReader);
					if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
					{
						sPAppPrincipalInfo = null;
						if (!sPSqlDataReader.Read())
						{
							return (object)null;
						}
						sPAppPrincipalInfo = CreateAppInfo(sPSqlDataReader);
						int num = 5;
						if (!sPSqlDataReader.IsDBNull(num))
						{
							appInstanceId = sPSqlDataReader.GetGuid(num);
						}
						num++;
						deploymentData = ReadString(sPSqlDataReader, num++);
						delegateAppPartitionKey = AppManagementServiceApplication.ReadBytes(sPSqlDataReader, num++);
						if (!sPSqlDataReader.NextResult())
						{
							ULS.SendTraceTag(3486624u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "Unexpected data from proc_AM_GetAppPrincipalPerms stored procedure.");
							throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError"));
						}
						if (!string.IsNullOrWhiteSpace(appPrincipalPerms))
						{
							ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = SPAppPermissionProvider.CreateProviders();
							foreach (SPAppPermissionProvider item2 in readOnlyCollection)
							{
								SPAppPermissionRequestContext permRequestContext = (item2.PermissionRequestContext = new SPAppPermissionRequestContext
								{
									PermissionScopeString = appPrincipalPerms
								});
								item2.GrantPermissionsWithoutConsentFromToken(permRequestContext);
								if (item2.PermissionRequestContext.GetTenantScopedPermissions() != null)
								{
									list.Add(new SPAppPrincipalTenantPermissionInfo(sPAppPrincipalInfo, item2.GetType().GUID)
									{
										Perm = item2.PermissionRequestContext.GetTenantScopedPermissions()
									});
									grantPermissionToCurrentWeb = true;
								}
							}
						}
						else
						{
							string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(sPAppPrincipalInfo.Name);
							SPWellKnownAppPrincipal wellKnownAppPrincipal = null;
							if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal(clientIdFromAppPrincipalEncodedClaim, out wellKnownAppPrincipal))
							{
								ULS.SendTraceTag(4030731u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId {0} is a well known app principal. Returning {1} permissions for it.", sPAppPrincipalInfo.Name, wellKnownAppPrincipal.Permissions.Count());
								foreach (SPWellKnownAppPermission permission in wellKnownAppPrincipal.Permissions)
								{
									list.Add(new SPAppPrincipalTenantPermissionInfo(sPAppPrincipalInfo, permission.ProviderTypeId)
									{
										Perm = permission.Permissions
									});
								}
								if (wellKnownAppPrincipal.AllowAppOnlyPolicy)
								{
									sPAppPrincipalInfo.Flag |= 4;
								}
							}
							else
							{
								while (sPSqlDataReader.Read())
								{
									SPAppPrincipalTenantPermissionInfo item = CreateAppPermissionInfo(sPAppPrincipalInfo, sPSqlDataReader);
									list.Add(item);
								}
							}
						}
						sPSqlDataReader.NextResult();
						if (!sPSqlDataReader.NextResult())
						{
							ULS.SendTraceTag(3672088u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal instance for app principal {0} is not available.", sPAppPrincipalInfo.Name);
						}
						else if (sPSqlDataReader.Read())
						{
							sPAppPrincipalInstallationMetadata = GetAppInstallationMetadata(sPSqlDataReader);
						}
						else
						{
							ULS.SendTraceTag(3672089u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app principal instance for app principal {0} is not available.", sPAppPrincipalInfo.Name);
						}
						if (sPAppPrincipalInstallationMetadata == null)
						{
							sPAppPrincipalInstallationMetadata = new SPAppPrincipalInstallationMetadata(Guid.Empty, string.Empty, string.Empty, SPAppSource.InvalidSource);
						}
					}
				}
				return new SPAppPrincipalWithTenantPermissions(sPAppPrincipalInfo, sPAppPrincipalInstallationMetadata, list.AsReadOnly(), grantPermissionToCurrentWeb)
				{
					AppInstanceId = appInstanceId,
					DeploymentData = deploymentData
				};
			}, this, sPSqlCommand, compositePartitionKey);
		}
		if (allowDelegateAppPartitionKey && delegateAppPartitionKey != null && !delegateAppPartitionKey.SequenceEqual(compositePartitionKey))
		{
			return GetAppPermissions(delegateAppPartitionKey, providerTypeId, allowDelegateAppPartitionKey: false, appPrincipalPerms);
		}
		return result;
	}

	public void RemoveAppPermission(string appId, Guid? providerTypeId)
	{
		byte[] compositePartitionKey = GetCompositePartitionKey(appId);
		string text = string.Empty;
		if (SPContext.IsCurrentContextInitialized)
		{
			text = SPUtility.GetUserIdentityForAppPermissions(SPContext.Current.Web);
			if (AppRegistrationAdmin.IsAppAuditEnabled(SPContext.Current.Site))
			{
				string message = string.Format(CultureInfo.InvariantCulture, "<PermissionRemoved><AppId>{0}</AppId><ProviderId>{1}</ProviderId></PermissionRemoved>", new object[2]
				{
					SPHttpUtility.HtmlEncode(appId),
					providerTypeId
				});
				AppRegistrationAdmin.LogAppPermissionInformation(SPContext.Current.Web, message, SPAuditEventType.AppPermissionDelete);
			}
		}
		SPUserEngagement.WriteLog("AppPrincipalLifeCycleRemoveAppPermission", new Dictionary<string, object> { { "AppPrincipal", appId } });
		ULS.SendTraceTag(7349714u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, ProviderId={1}, User = {2}", appId, providerTypeId, text);
		SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_RemoveAppPrincipalPerms(compositePartitionKey, providerTypeId);
		using (sPSqlCommand)
		{
			Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				errorCode = SPScaleOutDatabaseQueryErrorCode.None;
				sqlSession.ExecuteNonQuery(command);
				errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
				return (object)null;
			}, this, sPSqlCommand, compositePartitionKey);
		}
	}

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
		SPServiceContext current = SPServiceContext.Current;
		Guid rawPartitionId = GetRawPartitionId(current);
		appId = SPAppPrincipalInfo.NormalizeAppIdentifier(current, appId);
		return AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, appId);
	}

	internal SPAppAttributionData GetAppAttributionData(string appId, CultureInfo curruntUICulture)
	{
		byte[] compositePartitionKey = GetCompositePartitionKey(appId);
		SPAppAttributionData sPAppAttributionData = null;
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetAppAttributionData(compositePartitionKey, curruntUICulture.Name);
		return (SPAppAttributionData)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sPSqlDataReader);
			SPAppAttributionData sPAppAttributionData2 = new SPAppAttributionData();
			if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
			{
				if (sPSqlDataReader.Read())
				{
					sPAppAttributionData2.AppInstanceMetadata = GetAppInstallationMetadata(sPSqlDataReader);
				}
				sPSqlDataReader.NextResult();
				if (sPSqlDataReader.Read())
				{
					sPAppAttributionData2.AppPrincipalInfo = CreateAppInfo(sPSqlDataReader);
				}
			}
			return sPAppAttributionData2;
		}, this, command, compositePartitionKey);
	}

	private SPAppPrincipalInstallationMetadata GetAppInstallationMetadata(SPSqlDataReader reader)
	{
		int num = 0;
		Guid productId = ReadGuid(reader, num++);
		string assetId = ReadString(reader, num++);
		string contentMarket = ReadString(reader, num++);
		int num2 = ReadByte(reader, num++);
		SPAppSource appSource = SPAppSource.InvalidSource;
		if (num2 > -1)
		{
			appSource = (SPAppSource)Enum.ToObject(typeof(SPAppSource), num2);
		}
		return new SPAppPrincipalInstallationMetadata(productId, assetId, contentMarket, appSource);
	}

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
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppRegistry, permission.AppPrincipal.Name);
		bool value = 0 != (permission.AppPrincipal.Source & SPAppPrincipalInfoSource.AzureConrolService);
		string text = string.Empty;
		if (SPContext.IsCurrentContextInitialized)
		{
			text = SPUtility.GetUserIdentityForAppPermissions(SPContext.Current.Web);
			if (AppRegistrationAdmin.IsAppAuditEnabled(SPContext.Current.Site))
			{
				string message = string.Format(CultureInfo.InvariantCulture, "<PermissionGrant><AppId>{0}</AppId><ProviderId>{1}</ProviderId><Perm>{2}</Perm></PermissionGrant>", new object[3]
				{
					SPHttpUtility.HtmlEncode(permission.AppPrincipal.Name),
					permission.ProviderTypeId,
					permission.GetPermBase64String()
				});
				AppRegistrationAdmin.LogAppPermissionInformation(SPContext.Current.Web, message, SPAuditEventType.AppPermissionGrant);
			}
		}
		ULS.SendTraceTag(7349715u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, ProviderId={1}, Perm = {2}, User = {3}", permission.AppPrincipal.Name, permission.ProviderTypeId, permission.GetPermBase64String(), text);
		SqlParameter paramNewVersion;
		SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_PutAppPrincipalPerm(array, permission.AppPrincipal.Title, (permission.AppPrincipal.RedirectUrl == null) ? null : permission.AppPrincipal.RedirectUrl.ToString(), permission.AppPrincipal.GetCommaSeparatedEndpointAuthorities(), value, permission.ProviderTypeId, permission.Perm, permission.Version, out paramNewVersion);
		using (sPSqlCommand)
		{
			Execute(delegate(SqlSession sqlSession, SPSqlCommand command, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				errorCode = SPScaleOutDatabaseQueryErrorCode.None;
				sqlSession.ExecuteNonQuery(command);
				errorCode = GetScaleOutDatabaseQueryErrorCode(command.ReturnValueParam);
				if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
				{
					switch ((int)command.ReturnValueParam.Value)
					{
					case 0:
						break;
					case -1:
						ULS.SendTraceTag(3486625u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Cannot save permissions for app with id '{0}', permission version '{1}'.", permission.AppPrincipal.Name, permission.Version);
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SaveConflict"));
					default:
						ULS.SendTraceTag(3486626u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Unexpected return value from proc_AM_PutAppPrincipalPerm stored procedure for app with id '{0}', permission version '{1}'.", permission.AppPrincipal.Name, permission.Version);
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError"));
					}
					permission.Version = (int)paramNewVersion.Value;
				}
				return (object)null;
			}, this, sPSqlCommand, array);
		}
	}

	public void UpdateAppPrincipalAppDeploymentData(string appId, Guid? appInstanceId, string deploymentData)
	{
		byte[] compositePartitionKey = GetCompositePartitionKey(appId);
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_UpdateAppInstanceDeploymentData(compositePartitionKey, appInstanceId, deploymentData);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
			return (object)null;
		}, this, command, compositePartitionKey);
	}

	public void ClearAppPrincipalAppDeploymentData(string appId, Guid appInstanceId)
	{
		byte[] compositePartitionKey = GetCompositePartitionKey(appId);
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_ClearAppInstanceDeploymentData(compositePartitionKey, appInstanceId);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
			return (object)null;
		}, this, command, compositePartitionKey);
	}

	internal string GetAppSiteContexts(byte[] compositePartitionKey, string userIdentity)
	{
		string text = null;
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetAppSiteContexts(compositePartitionKey, userIdentity);
		return (string)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			string result = null;
			using (SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand))
			{
				errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sPSqlDataReader);
				if (errorCode == SPScaleOutDatabaseQueryErrorCode.None && sPSqlDataReader.Read())
				{
					result = ReadString(sPSqlDataReader, 0);
				}
			}
			return result;
		}, this, command, compositePartitionKey);
	}

	internal void PutAppSiteContexts(byte[] compositePartitionKey, string userIdentity, string siteContexts)
	{
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_PutAppSiteContexts(compositePartitionKey, userIdentity, siteContexts);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
			ULS.SendTraceTag(9299228u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Stored proc proc_AM_PutAppSiteContexts returned {0}.", errorCode);
			return (object)null;
		}, this, command, compositePartitionKey);
	}

	public void UpdateAppPrincipalFlags(string appId, SPAppPrincipalFlag flag, bool setOrClearFlags)
	{
		byte[] compositePartitionKey = GetCompositePartitionKey(appId);
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_UpdateAppPrincipalFlags(compositePartitionKey, (int)flag, setOrClearFlags);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
			return (object)null;
		}, this, command, compositePartitionKey);
	}

	public void PutAppPrincipalAppInstance(string appId, Guid appInstanceId, Guid productId, string assetId, string contentMarket, SPAppSource appSource)
	{
		byte[] compositePartitionKey = GetCompositePartitionKey(appId);
		try
		{
			if (!string.IsNullOrEmpty(contentMarket))
			{
				contentMarket = new CultureInfo(contentMarket).Name;
			}
		}
		catch (CultureNotFoundException)
		{
			ULS.SendTraceTag(3547735u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Unexpected, "Unsupported content market: {0}", contentMarket);
			throw;
		}
		SPUserEngagement.WriteLog("AppPrincipalLifeCyclePutAppPrincipalAppInstance", new Dictionary<string, object>
		{
			{ "AppPrincipal", appId },
			{ "ProductId", productId },
			{ "AppInstanceId", appInstanceId }
		});
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_PutAppPrincipalAppInstance(compositePartitionKey, appInstanceId, productId, assetId, contentMarket, (byte)appSource);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
			return (object)null;
		}, this, command, compositePartitionKey);
	}

	public void RemoveAppPrincipalAppInstancePerms(string appId, Guid appInstanceId)
	{
		byte[] compositePartitionKey = GetCompositePartitionKey(appId);
		string text = string.Empty;
		if (SPContext.IsCurrentContextInitialized)
		{
			text = SPUtility.GetUserIdentityForAppPermissions(SPContext.Current.Web);
			if (AppRegistrationAdmin.IsAppAuditEnabled(SPContext.Current.Site))
			{
				string message = string.Format(CultureInfo.InvariantCulture, "<PermissionRemoved><AppId>{0}</AppId><AppInstanceId>{1}</AppInstanceId></PermissionRemoved>", new object[2]
				{
					SPHttpUtility.HtmlEncode(appId),
					appInstanceId
				});
				AppRegistrationAdmin.LogAppPermissionInformation(SPContext.Current.Web, message, SPAuditEventType.AppPermissionDelete);
			}
		}
		SPUserEngagement.WriteLog("AppPrincipalLifeCycleRemoveAppPrincipalAppInstancePerms", new Dictionary<string, object>
		{
			{ "AppPrincipal", appId },
			{ "AppInstanceId", appInstanceId }
		});
		ULS.SendTraceTag(7349716u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "AppId={0}, AppInstanceId={1}, User = {2}", appId, appInstanceId, text);
		SqlParameter AllPermsRemoved;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_RemoveAppPrincipalAppInstancePerms(compositePartitionKey, appInstanceId, out AllPermsRemoved))
		{
			Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				sqlSession.ExecuteNonQuery(sPSqlCommand);
				errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
				return (object)null;
			}, this, command, compositePartitionKey);
		}
		if (AllPermsRemoved.Value is bool)
		{
			if ((bool)AllPermsRemoved.Value)
			{
				ULS.SendTraceTag(2196562u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "All permission of app principal {0} has been removed from App Management service.", appId);
			}
			else
			{
				ULS.SendTraceTag(2196563u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The permission of app principal {0} is not removed from App Management service.", appId);
			}
		}
	}

	public ReadOnlyCollection<SPAppPrincipalInfo> GetAppPrincipalsHavingPermissions(int maxItemCountToFetch)
	{
		if (maxItemCountToFetch <= 0)
		{
			throw new ArgumentOutOfRangeException("maxItemCountToFetch");
		}
		SPServiceContext current = SPServiceContext.Current;
		Guid rawPartitionId = GetRawPartitionId(current);
		SqlParameter RangeStart = null;
		SqlParameter RangeEnd = null;
		byte[] compositeKeyStart = AppManagementServiceDatabase.GenerateMinCompositeKeyForTenant(rawPartitionId, AppManagementDataSetType.AppRegistry);
		byte[] compositeKeyEnd = AppManagementServiceDatabase.GenerateMaxCompositeKeyForTenant(rawPartitionId, AppManagementDataSetType.AppRegistry);
		List<SPAppPrincipalInfo> list = null;
		SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_GetAppPrincipalHavingPerms(maxItemCountToFetch, out RangeStart, out RangeEnd);
		using (sPSqlCommand)
		{
			list = CommonGetUserDataForInMemoryOperations(compositeKeyStart, compositeKeyEnd, sPSqlCommand, maxItemCountToFetch, CreateAppInfo);
		}
		return list.AsReadOnly();
	}

	internal static void DisableAppPrincipals(SPContentDatabase db, IEnumerable<Guid> revokedClientIds)
	{
		SPStoredProceduresAppMng.tvpArrayOfGuids ClientIds = null;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresAppMng.proc_AM_DisablePrincipals(out ClientIds, 1);
		foreach (Guid revokedClientId in revokedClientIds)
		{
			ClientIds.Add(revokedClientId);
			SPUserEngagement.WriteLog("AppPrincipalLifeCycleDisableAppPrincipals", new Dictionary<string, object> { { "ProductId", revokedClientId } });
		}
		ConvertSprocToAMSchema(sPSqlCommand);
		ULS.SendTraceTag(6853637u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Executing sproc to disable principals in [am] {0}  {1} with query: {2}", db.Name, db.Id.ToString("D"), sPSqlCommand.GetQuery());
		db.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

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
		string name = new string(Encoding.Unicode.GetChars(array2));
		SPAppPrincipalInfo sPAppPrincipalInfo = new SPAppPrincipalInfo(name);
		sPAppPrincipalInfo.Title = ReadString(reader, num++);
		string url = ReadString(reader, num++);
		sPAppPrincipalInfo.RedirectUrl = SPAppPrincipalInfo.CreateUri(url);
		url = ReadString(reader, num++);
		sPAppPrincipalInfo.SetEndpointAuthoritiesFromCommaSeparatedEndpointAuthorities(url);
		sPAppPrincipalInfo.Flag = reader.GetInt32(num++);
		sPAppPrincipalInfo.Source = SPAppPrincipalInfoSource.AppManagementDatabase;
		return sPAppPrincipalInfo;
	}

	private SPAppPrincipalTenantPermissionInfo CreateAppPermissionInfo(SPAppPrincipalInfo appInfo, SPSqlDataReader reader)
	{
		int num = 0;
		Guid guid = reader.GetGuid(num++);
		SPAppPrincipalTenantPermissionInfo sPAppPrincipalTenantPermissionInfo = new SPAppPrincipalTenantPermissionInfo(appInfo, guid);
		sPAppPrincipalTenantPermissionInfo.Perm = AppManagementServiceApplication.ReadBytes(reader, num++);
		sPAppPrincipalTenantPermissionInfo.Version = reader.GetInt32(num++);
		if (reader.FieldCount > num)
		{
			if (!reader.IsDBNull(num))
			{
				sPAppPrincipalTenantPermissionInfo.Created = reader.GetDateTime(num);
			}
		}
		else
		{
			ULS.SendTraceTag(3526917u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.VerboseEx, "The Created column is not returned.");
		}
		return sPAppPrincipalTenantPermissionInfo;
	}

	private static SPScaleOutDatabaseQueryErrorCode GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(SPSqlDataReader reader)
	{
		if (reader.Read() && reader.FieldCount == 1)
		{
			SPScaleOutDatabaseQueryErrorCode result = ((reader.GetInt32(0) == -1000) ? SPScaleOutDatabaseQueryErrorCode.MappingError : SPScaleOutDatabaseQueryErrorCode.None);
			reader.NextResult();
			return result;
		}
		ULS.SendTraceTag(295428u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "The query does not return a result with scale-db mapp error code.");
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceDatabaseUnexpectedResult"));
	}

	public List<ApprovedAppInfo> GetApprovedApps()
	{
		List<ApprovedAppInfo> list = null;
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppApproval);
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetApprovedApps(array);
		return (List<ApprovedAppInfo>)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			errorCode = SPScaleOutDatabaseQueryErrorCode.None;
			List<ApprovedAppInfo> list2 = new List<ApprovedAppInfo>();
			using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sPSqlDataReader);
			if (errorCode == SPScaleOutDatabaseQueryErrorCode.None)
			{
				while (sPSqlDataReader.Read())
				{
					ApprovedAppInfo item = CreateApprovedApp(sPSqlDataReader);
					list2.Add(item);
				}
			}
			else
			{
				ULS.SendTraceTag(3540814u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "The query returned an SPScaleOutDatabaseQueryErrorCode: {0}", errorCode);
			}
			return list2;
		}, this, command, array);
	}

	private ApprovedAppInfo CreateApprovedApp(SPSqlDataReader reader)
	{
		ApprovedAppInfo approvedAppInfo = new ApprovedAppInfo();
		int num = 0;
		byte[] array = AppManagementServiceApplication.ReadBytes(reader, num++);
		if (array == null || array.Length < 17)
		{
			throw new InvalidOperationException();
		}
		approvedAppInfo.Id = ReadGuid(reader, num++);
		approvedAppInfo.ProductId = ReadGuid(reader, num++);
		approvedAppInfo.AssetId = ReadString(reader, num++);
		approvedAppInfo.Title = ReadString(reader, num++);
		approvedAppInfo.Justification = ReadString(reader, num++);
		approvedAppInfo.PermissionXml = ReadString(reader, num++);
		return approvedAppInfo;
	}

	public void AddAppApproval(Guid productId, string assetId, string title, string justification, string permissionXml)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppApproval);
		if (justification == null)
		{
			justification = string.Empty;
		}
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_AddApprovedApp(array, productId, assetId, title, justification, permissionXml);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
			if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
			{
				ULS.SendTraceTag(3540815u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "There was an error while trying to add an app approval. {0}.  ProductId: {1}", errorCode, productId.ToString("B"));
			}
			return (object)null;
		}, this, command, array);
	}

	public void RemoveApprovedAppById(Guid approvedAppId)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppApproval);
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_RemoveApprovedAppById(array, approvedAppId);
		Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(sPSqlCommand.ReturnValueParam);
			if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
			{
				ULS.SendTraceTag(3540816u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "There was an error while trying to remove the approved app with productId: {0}  errorCode:{1}", approvedAppId.ToString("B"), errorCode);
			}
			return (object)null;
		}, this, command, array);
	}

	public bool IsAppApproved(Guid productId, string fullPermissionXml)
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.AppApproval);
		bool flag = false;
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetApprovedApp(array, productId);
		return (bool)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCodeFromFirstResultSet(sPSqlDataReader);
			if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
			{
				ULS.SendTraceTag(3540817u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "There was an error while trying to get the approved app for productId: {0} errorCode: {1}", productId.ToString("B"), errorCode);
				throw new InvalidOperationException("Error while trying to get approved app.");
			}
			if (sPSqlDataReader.Read())
			{
				ApprovedAppInfo approvedAppInfo = CreateApprovedApp(sPSqlDataReader);
				return string.Equals(approvedAppInfo.PermissionXml, fullPermissionXml, StringComparison.Ordinal);
			}
			return false;
		}, this, command, array);
	}

	public SPSiteSubscriptionAutoHostedAppLicenseInfo IncrementSiteSubscriptionAppInstanceCounter()
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.SiteSubscriptionInformation);
		SPSiteSubscriptionAutoHostedAppLicenseInfo result = null;
		SqlParameter errorCodeParameter = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_IncrementSiteSubscriptionAppInstanceCounter(array, out errorCodeParameter))
		{
			result = (SPSiteSubscriptionAutoHostedAppLicenseInfo)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				if (sPSqlDataReader.Read())
				{
					return GetAppSeatInfoFromSqlDataReader(sPSqlDataReader);
				}
				return (object)null;
			}, this, command, array);
		}
		HandleAppSeatManagementErrorCode(errorCodeParameter);
		return result;
	}

	public SPSiteSubscriptionAutoHostedAppLicenseInfo DecrementSiteSubscriptionAppInstanceCounter()
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.SiteSubscriptionInformation);
		SPSiteSubscriptionAutoHostedAppLicenseInfo result = null;
		SqlParameter errorCodeParameter = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_DecrementSiteSubscriptionAppInstanceCounter(array, out errorCodeParameter))
		{
			result = (SPSiteSubscriptionAutoHostedAppLicenseInfo)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				if (sPSqlDataReader.Read())
				{
					return GetAppSeatInfoFromSqlDataReader(sPSqlDataReader);
				}
				return (object)null;
			}, this, command, array);
		}
		HandleAppSeatManagementErrorCode(errorCodeParameter);
		return result;
	}

	public SPSiteSubscriptionAutoHostedAppLicenseInfo GetSiteSubscriptionAppSeatData()
	{
		Guid rawPartitionId = GetRawPartitionId(SPServiceContext.Current);
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(rawPartitionId, AppManagementDataSetType.SiteSubscriptionInformation);
		SPSiteSubscriptionAutoHostedAppLicenseInfo sPSiteSubscriptionAutoHostedAppLicenseInfo = null;
		SqlParameter errorCodeParameter = null;
		using SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_GetSiteSubscriptionAppSeatData(array, out errorCodeParameter);
		return (SPSiteSubscriptionAutoHostedAppLicenseInfo)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
		{
			using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
			errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
			if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
			{
				return (object)null;
			}
			if (sPSqlDataReader.Read())
			{
				return GetAppSeatInfoFromSqlDataReader(sPSqlDataReader);
			}
			return (object)null;
		}, this, command, array);
	}

	public SPSiteSubscriptionAutoHostedAppLicenseInfo SetSiteSubscriptionAppSeatData(Guid siteSubscriptionId, double appSeatQuota, double appInstanceCountQuota)
	{
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(siteSubscriptionId, AppManagementDataSetType.SiteSubscriptionInformation);
		SPSiteSubscriptionAutoHostedAppLicenseInfo result = null;
		SqlParameter errorCodeParameter = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_SetSiteSubscriptionAppSeatData(array, appSeatQuota, appInstanceCountQuota, out errorCodeParameter))
		{
			result = (SPSiteSubscriptionAutoHostedAppLicenseInfo)Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using SPSqlDataReader sPSqlDataReader = sqlSession.ExecuteSPReader(sPSqlCommand);
				errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
				if (errorCode != SPScaleOutDatabaseQueryErrorCode.None)
				{
					return (object)null;
				}
				if (sPSqlDataReader.Read())
				{
					return GetAppSeatInfoFromSqlDataReader(sPSqlDataReader);
				}
				return (object)null;
			}, this, command, array);
			ULS.SendTraceTag(2144390u, ULSCat.msoulscat_WSS_AppHostingQuotaManagement, ULSTraceLevel.Verbose, "Setting auto hosted app seat data for {0}, [AppSeat Quota {1}], [AppInstanceCountLimit {2}]", siteSubscriptionId.ToString(), appSeatQuota, appInstanceCountQuota);
		}
		HandleAppSeatManagementErrorCode(errorCodeParameter);
		return result;
	}

	public void SetSiteSubscriptionAppInstanceCounter(Guid siteSubscriptionId, int count)
	{
		byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(siteSubscriptionId, AppManagementDataSetType.SiteSubscriptionInformation);
		SqlParameter errorCodeParameter = null;
		using (SPSqlCommand command = SPStoredProceduresAppMng.proc_AM_SetSiteSubscriptionAppInstanceCounter(array, count, out errorCodeParameter))
		{
			Execute(delegate(SqlSession sqlSession, SPSqlCommand sPSqlCommand, out SPScaleOutDatabaseQueryErrorCode errorCode)
			{
				using (sqlSession.ExecuteSPReader(sPSqlCommand))
				{
					errorCode = GetScaleOutDatabaseQueryErrorCode(errorCodeParameter);
					return (object)null;
				}
			}, this, command, array);
		}
		HandleAppSeatManagementErrorCode(errorCodeParameter);
	}

	internal static SPSiteSubscriptionAutoHostedAppLicenseInfo GetAppSeatInfoFromSqlDataReader(SPSqlDataReader reader)
	{
		int num = 0;
		Guid empty = Guid.Empty;
		byte[] array = new byte[16];
		reader.GetBytes(num, 0L, array, 0, 16);
		num++;
		empty = new Guid(array);
		return new SPSiteSubscriptionAutoHostedAppLicenseInfo(empty, ReadDouble(reader, num++), ReadDouble(reader, num++), ReadCount(reader, num++));
	}

	internal static void HandleAppSeatManagementErrorCode(SqlParameter errorParameter)
	{
		int num = (int)errorParameter.Value;
		int num2 = num;
		if (num2 != -18)
		{
			return;
		}
		throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppInstanceLimitReached"));
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SSContentDatabaseProvider : ISecureStoreDatabaseProvider
{
	private static SqlSession rootSession;

	private static SqlSession adminDatabaseSession;

	private static object syncRoot = new object();

	private SecureStoreServiceApplication application;

	private static SqlSession RootSession
	{
		get
		{
			if (rootSession == null)
			{
				lock (syncRoot)
				{
					if (rootSession == null)
					{
						InitilizeRootSession();
					}
				}
			}
			return rootSession;
		}
	}

	private static SqlSession AdminDatabaseSession
	{
		get
		{
			if (adminDatabaseSession == null)
			{
				lock (syncRoot)
				{
					if (adminDatabaseSession == null)
					{
						SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(SPFarm.Local);
						if ((SPPersistedObject)(object)instanceLocalToFarm == (SPPersistedObject)null)
						{
							throw new SecureStoreServiceException("SSContentDatabaseProvider: fail to get admin application.");
						}
						if (((SPWebApplication)instanceLocalToFarm).ContentDatabases != null && ((SPBaseCollection)((SPWebApplication)instanceLocalToFarm).ContentDatabases).Count == 1)
						{
							SPContentDatabase val = ((SPWebApplication)instanceLocalToFarm).ContentDatabases[0];
							if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
							{
								adminDatabaseSession = new SqlSession(((SPDatabase)val).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
							}
						}
					}
				}
			}
			return adminDatabaseSession;
		}
	}

	public string SchemaName => "sss";

	public SSContentDatabaseProvider(SecureStoreServiceApplication sssApplication)
	{
		application = sssApplication;
	}

	public virtual void GrantAccess(string name)
	{
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)value.WebApplications)
		{
			foreach (SPContentDatabase contentDatabase in item.ContentDatabases)
			{
				GrantAccess(name, contentDatabase);
			}
		}
	}

	internal void GrantAccess(string name, SPContentDatabase db)
	{
		ArgumentValidator.Validate(name, "name");
		try
		{
			SqlDatabaseManager sqlDatabaseManager = SqlDatabaseManager.FromConnectionString(((SPDatabase)db).DatabaseConnectionString);
			if (!sqlDatabaseManager.HasAccess(name))
			{
				sqlDatabaseManager.GrantAccess(name);
			}
			sqlDatabaseManager.AddRoleMember("SPDataAccess", name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6603293u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to grant access to application pool account {0} on database {1} due to exception {2}. Ignore this message if using SQL authentication.", name, ((SPPersistedObject)db).Name, ex);
			if (string.IsNullOrEmpty(name))
			{
				throw;
			}
		}
	}

	internal SqlSession GetRootContentDbSession()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return RootSession;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(26026839u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SSContentDatabaseProvider.GetRootContentDbSession: Failed to get root session. ApplicationStatus: {0}, MinDBEnabled: {1}, Exception:\n{2}", ((SPPersistedObject)application).Status, application.MinDBEnabled, ex);
			return null;
		}
	}

	public virtual SqlSession GetSession(Guid? partitionId, bool forceGetContentDbSession)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(7903387u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "SSContentDatabaseProvider.GetSession invoked.");
		SqlSession sqlSession = null;
		if (!partitionId.HasValue)
		{
			if (!SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "10/22/2017", "Ecosystem_SecureStoreService"))
			{
				try
				{
					return RootSession;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(26026840u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SSContentDatabaseProvider.GetSession: Failed to get root session, return AdminContent session instead. ApplicationStatus: {0}, MinDBEnabled: {1}, Exception:\n{2}", ((SPPersistedObject)application).Status, application.MinDBEnabled, ex);
					if (AdminDatabaseSession == null)
					{
						throw new SecureStoreServiceException("SSContentDatabaseProvider.GetSession: Get empty admin database session.");
					}
					return AdminDatabaseSession;
				}
			}
			return RootSession;
		}
		IList<SPContentDatabase> list = null;
		try
		{
			list = SPServiceDataMap.GetServiceDataDsn(partitionId.Value, (ServiceExtensionType)32, (ServiceExtensionOption)4);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(33633230u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SSContentDatabaseProvider.GetSession: fail to call GetServiceDataDsn. Exception is:\n{0}", ex2);
		}
		if (list != null && list.Count > 0)
		{
			return new SqlSession(((SPDatabase)list[0]).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
		}
		try
		{
			if (!SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceRemovePartialStateCheckKillSwitch, "09/14/2017", "Ecosystem_SecureStoreService"))
			{
				return GetNewContentDBSession(partitionId, forceGetContentDbSession);
			}
			if (!GetIsPartiallyMigratedFromServiceDB())
			{
				return GetNewContentDBSession(partitionId, forceGetContentDbSession);
			}
			if (forceGetContentDbSession || !HaveSSSDataInServiceDB(partitionId))
			{
				return GetNewContentDBSession(partitionId, forceGetContentDbSession);
			}
			return application.Database.SqlSession;
		}
		catch (Exception ex3)
		{
			if (!SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceRemovePartialStateCheckKillSwitch, "09/14/2017", "Ecosystem_SecureStoreService"))
			{
				ULS.SendTraceTag(7352792u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Failed to get database session. Exception may be thrown by GetNewContentDBSession(). partitionId {0}. forceGetContentDbSession: {1}. Exception:{2}. ", partitionId.Value, forceGetContentDbSession, ex3);
			}
			else
			{
				ULS.SendTraceTag(24781836u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Failed to get database session. Exception may be thrown by GetIsPartiallyMigratedFromServiceDB(), GetNewContentDBSession() or HaveSSSDataInServiceDB(). partitionId {0}. forceGetContentDbSession: {1}. Exception:{2}. ", partitionId.Value, forceGetContentDbSession, ex3);
			}
			throw;
		}
	}

	private SqlSession GetNewContentDBSession(Guid? partitionId, bool forceGetContentDbSession)
	{
		try
		{
			IList<SPContentDatabase> serviceDataDsn = SPServiceDataMap.GetServiceDataDsn(partitionId.Value, (ServiceExtensionType)32, (ServiceExtensionOption)5);
			if (serviceDataDsn == null || serviceDataDsn.Count <= 0 || (SPPersistedObject)(object)serviceDataDsn[0] == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6603294u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Could not find Content database for partitionId {0}.", partitionId.Value);
				throw new SecureStoreServiceException(Resources.ResourceManager.GetString("Sss_ParameterNullOrEmpty"));
			}
			SqlSession sqlSession = new SqlSession(((SPDatabase)serviceDataDsn[0]).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
			SecureStoreServiceState state = SecureStoreServiceState.GetState(this, ((SPPersistedObject)application).Id);
			if (!forceGetContentDbSession && state.Status == StateStatus.Pending)
			{
				ULS.SendTraceTag(7903391u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SSContentDatabaseProvider: GetSession: Did not call SetServiceDataDsn and SetEncryptedMasterKey for partitionId {0}, with forceGetContentDbSession = {1}, SSSState in RootContent DB = {2}.", partitionId.Value, forceGetContentDbSession, (int)state.Status);
			}
			else
			{
				if (!MasterSecretKeyExists(sqlSession) && MasterSecretKeyExists())
				{
					GetEncryptedMasterKey(out var encryptedMasterKey, out var initializationVector, out var checksum, out var version);
					SetEncryptedMasterKey(sqlSession, encryptedMasterKey, initializationVector, checksum, version);
					ULS.SendTraceTag(7903390u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SSContentDatabaseProvider: GetSession: Finished calling SetEncryptedMasterKey for partitionId {0}.", partitionId.Value);
				}
				ULS.SendTraceTag(7903388u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SSContentDatabaseProvider: GetSession: Trying to call SetServiceDataDsn for partitionId {0}, with forceGetContentDbSession = {1}, SSSState in RootContent DB = {2}.", partitionId.Value, forceGetContentDbSession, (int)state.Status);
				SPServiceDataMap.SetServiceDataDsn(partitionId.Value, (ServiceExtensionType)32, serviceDataDsn[0]);
				ULS.SendTraceTag(7903389u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SSContentDatabaseProvider: GetSession: Finished calling SetServiceDataDsn for partitionId {0}, with forceGetContentDbSession = {1}.", partitionId.Value, forceGetContentDbSession);
			}
			return sqlSession;
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(6852636u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Could not find a new Content database for partitionId {0} to store secure store extension data. Exception:{1}.", partitionId.Value, ex);
			throw new SecureStoreServiceException(Resources.ResourceManager.GetString("Sss_GenericError"));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(9216646u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Failed to get an available new Content database or failed to SetServiceDataDsn or Get / SetEncryptedMasterKey. partitionId {0}. Exception:{1}. ", partitionId.Value, ex2);
			throw;
		}
	}

	private bool HaveSSSDataInServiceDB(Guid? partitionId)
	{
		if ((SPPersistedObject)(object)application.Database == (SPPersistedObject)null)
		{
			return false;
		}
		bool result = false;
		string cmdText = string.Format(CultureInfo.InvariantCulture, "SELECT DISTINCT(PartitionId) FROM dbo.SSSApplication WHERE PartitionId = @partitionId UNION SELECT DISTINCT(PartitionId) FROM dbo.SSSConnectionSettings WHERE PartitionId = @partitionId");
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.Parameters.Add("@partitionId", SqlDbType.UniqueIdentifier);
			sqlCommand.Parameters["@partitionId"].Value = partitionId.Value;
			using SqlDataReader sqlDataReader = application.Database.SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				result = true;
			}
		}
		return result;
	}

	public virtual IEnumerable<SqlSession> GetAllSessions()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		IList<SqlSession> list = new List<SqlSession>();
		if (!SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "10/22/2017", "Ecosystem_SecureStoreService"))
		{
			try
			{
				if (RootSession != null)
				{
					list.Add(RootSession);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(26026841u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SSContentDatabaseProvider.GetAllSessions: Failed to get root session, return AdminContent session instead. ApplicationStatus: {0}, MinDBEnabled: {1}, Exception:\n{2}", ((SPPersistedObject)application).Status, application.MinDBEnabled, ex);
				if (AdminDatabaseSession == null)
				{
					throw new SecureStoreServiceException("SSContentDatabaseProvider.GetAllSessions: Get empty admin database session.");
				}
				list.Add(AdminDatabaseSession);
				return list;
			}
		}
		else if (RootSession != null)
		{
			list.Add(RootSession);
		}
		try
		{
			foreach (SPContentDatabase item in SPServiceDataMap.GetAllServiceDataDsn((ServiceExtensionType)32, (ServiceExtensionOption)0))
			{
				SqlSession sqlSession = null;
				try
				{
					sqlSession = new SqlSession(((SPDatabase)item).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(7627289u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Cannot get connection for DB {0}. Exception is:\n{1}", ((SPPersistedObject)item).Name, ex2);
					continue;
				}
				list.Add(sqlSession);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(33633231u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SSContentDatabaseProvider.GetAllSessions: fail to call GetAllServiceDataDsn. Exception is:\n{0}", ex3);
		}
		ULS.SendTraceTag(33633232u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "SSContentDatabaseProvider.GetAllSessions: Get {0} sessions.", list.Count);
		return list;
	}

	public SPSqlCommand GetCreateApplicationCommad(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, ISecureStoreCryptoProvider cryptoProvider, byte[] checksum, byte[] secureKey, int maxTargetApplicationsPerTenant)
	{
		return ContentDatabaseCommandBuilder.GetCreateApplicationCommad(partitionId, application, applicationFields, applicationClaims, cryptoProvider, checksum, secureKey, maxTargetApplicationsPerTenant);
	}

	public SPSqlCommand GetUpdateApplicationCommad(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, byte[] credentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, byte[] checksum, ISecureStoreCryptoProvider cryptoProvider, byte[] secureKey)
	{
		return ContentDatabaseCommandBuilder.GetUpdateApplicationCommad(partitionId, application, applicationFields, applicationClaims, credentials, currentUserClaims, verifyAdminClaims, checksum, cryptoProvider, secureKey);
	}

	public SPSqlCommand GetDeleteApplicationCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return ContentDatabaseCommandBuilder.GetDeleteApplicationCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return ContentDatabaseCommandBuilder.GetApplicationClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationGroupClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return ContentDatabaseCommandBuilder.GetApplicationGroupClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationAdminClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return ContentDatabaseCommandBuilder.GetApplicationAdminClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationTicketClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return ContentDatabaseCommandBuilder.GetApplicationTicketClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims)
	{
		return ContentDatabaseCommandBuilder.GetApplicationCommad(partitionId, applicationId, currentUserClaims, userApplication, verifyAdminClaims);
	}

	public SPSqlCommand GetApplicationsForPartitionCommad(Guid partitionId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, bool member)
	{
		return ContentDatabaseCommandBuilder.GetApplicationsForPartitionCommad(partitionId, currentUserClaims, verifyAdminClaims, member);
	}

	public SPSqlCommand GetApplicationFields(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims)
	{
		return ContentDatabaseCommandBuilder.GetApplicationFields(partitionId, applicationId, currentUserClaims, userApplication, verifyAdminClaims);
	}

	public SPSqlCommand GetCredentialsSetCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, byte[] claimValue, byte[] credentials, bool isGroupCredentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, byte[] checksum)
	{
		return ContentDatabaseCommandBuilder.GetCredentialsSetCommand(partitionId, applicationId, claim, claimValue, credentials, isGroupCredentials, currentUserClaims, verifyAdminClaims, checksum);
	}

	public SPSqlCommand GetCredentialsGetCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim identifierClaim, byte[] claimValue, bool restricted, out SqlParameter paramCredentialManagementUrl)
	{
		return ContentDatabaseCommandBuilder.GetCredentialsGetCommand(partitionId, applicationId, identifierClaim, claimValue, restricted, out paramCredentialManagementUrl);
	}

	public SPSqlCommand GetDeleteUserCredentialsCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, byte[] claimValue, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		return ContentDatabaseCommandBuilder.GetDeleteUserCredentialsCommand(partitionId, applicationId, claim, claimValue, currentUserClaims, verifyAdminClaims);
	}

	public SPSqlCommand GetDeleteAllUserCredentialsCommand(Guid partitionId, SecureStoreServiceClaim claim, byte[] claimValue)
	{
		return ContentDatabaseCommandBuilder.GetDeleteAllUserCredentialsCommand(partitionId, claim, claimValue);
	}

	public SPSqlCommand GetUserTicketCommand(Guid partitionId, byte[] ticket, SecureStoreServiceClaim identifierClaim, byte[] checksum)
	{
		return ContentDatabaseCommandBuilder.GetUserTicketCommand(partitionId, ticket, identifierClaim, checksum);
	}

	public SPSqlCommand GetCredentialsUsingTicketCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim identifierClaim, byte[] claimValue, byte[] ticket)
	{
		return ContentDatabaseCommandBuilder.GetCredentialsUsingTicketCommand(partitionId, applicationId, identifierClaim, claimValue, ticket);
	}

	public SPSqlCommand GetInsertAuditItemCommad(SecureStoreServiceClaim claim, AuditAction.AuditActionType actionType, AuditAction.AuditResult actionResult, string applicationId, Guid? partitionId, Guid? subscriptionId, string info1, string info2, string info3, string info4, string info5)
	{
		return ContentDatabaseCommandBuilder.GetInsertAuditItemCommad(claim, actionType, actionResult, applicationId, partitionId, subscriptionId, info1, info2, info3, info4, info5);
	}

	public SPSqlCommand GetPurgeAuditCommand(int purgeAuditDays)
	{
		return ContentDatabaseCommandBuilder.GetPurgeAuditCommand(purgeAuditDays);
	}

	public SPSqlCommand GetPurgeTicketCommand()
	{
		return ContentDatabaseCommandBuilder.GetPurgeTicketCommand();
	}

	public SPSqlCommand GetSetConfigCommand(SecureStoreConfig config)
	{
		return ContentDatabaseCommandBuilder.GetSetConfigCommand(config, ShouldUseTemporaryData(GetSession(null, forceGetContentDbSession: false)));
	}

	public SPSqlCommand GetReadConfigCommand()
	{
		return ContentDatabaseCommandBuilder.GetReadConfigCommand(ShouldUseTemporaryData(GetSession(null, forceGetContentDbSession: false)));
	}

	public SPSqlCommand GetCreateConnectionSettingsCommand(Guid partitionId, ConnectionSettings connectionSettings)
	{
		return ContentDatabaseCommandBuilder.GetCreateConnectionSettingsCommand(partitionId, connectionSettings);
	}

	public SPSqlCommand GetConnectionSettingsCommand(Guid partitionId, string name, bool includeCredentials, SecureStoreServiceClaim identifierClaim, byte[] claimValue, out SqlParameter paramCredentialManagementUrl, out SqlParameter paramTargetCredentialsFound, out SqlParameter paramProxyCredentialsFound)
	{
		return ContentDatabaseCommandBuilder.GetConnectionSettingsCommand(partitionId, name, includeCredentials, identifierClaim, claimValue, out paramCredentialManagementUrl, out paramTargetCredentialsFound, out paramProxyCredentialsFound);
	}

	public SPSqlCommand GetChildConnectionSettingsCommand(Guid partitionId, string parentName)
	{
		return ContentDatabaseCommandBuilder.GetChildConnectionSettingsCommand(partitionId, parentName);
	}

	public SPSqlCommand GetAllConnectionSettingsCommand(Guid partitionId, ConnectionSettingsType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ContentDatabaseCommandBuilder.GetAllConnectionSettingsCommand(partitionId, type);
	}

	public SPSqlCommand GetUpdateConnectionSettingsCommand(Guid partitionId, ConnectionSettings connectionSettings)
	{
		return ContentDatabaseCommandBuilder.GetUpdateConnectionSettingsCommand(partitionId, connectionSettings);
	}

	public SPSqlCommand GetDeleteConnectionSettingsCommand(Guid partitionId, string name)
	{
		return ContentDatabaseCommandBuilder.GetDeleteConnectionSettingsCommand(partitionId, name);
	}

	public SqlCommand GetSetChangeKeyStatusCommand(string keyId, string state, string message, string details)
	{
		return ContentDatabaseCommandBuilder.GetSetChangeKeyStatusCommand(keyId, state, message, details);
	}

	public SqlCommand GetReserveKeyChangeTokenCommand(string token)
	{
		return ContentDatabaseCommandBuilder.GetReserveKeyChangeTokenCommand(token);
	}

	public SqlCommand GetValidateKeyChangeTokenCommand(string token)
	{
		return ContentDatabaseCommandBuilder.GetValidateKeyChangeTokenCommand(token);
	}

	public SqlCommand GetPurgeKeyChangeTokenCommand(string token)
	{
		return ContentDatabaseCommandBuilder.GetPurgeKeyChangeTokenCommand(token);
	}

	public SqlCommand GetPublishPublicKeyCommand(Guid serverId, byte[] publicKey)
	{
		return ContentDatabaseCommandBuilder.GetPublishPublicKeyCommand(serverId, publicKey, ShouldUseTemporaryData(GetSession(null, forceGetContentDbSession: false)));
	}

	public SqlCommand GetGetApplicationServersKeyStatusCommand()
	{
		return ContentDatabaseCommandBuilder.GetGetApplicationServersKeyStatusCommand(ShouldUseTemporaryData(GetSession(null, forceGetContentDbSession: false)));
	}

	public SqlCommand GetUpdateApplicationServersKeyStatusCommand(string updatedStatusXml)
	{
		return ContentDatabaseCommandBuilder.GetUpdateApplicationServersKeyStatusCommand(updatedStatusXml, ShouldUseTemporaryData(GetSession(null, forceGetContentDbSession: false)));
	}

	public SqlCommand GetPrepareSecondaryTables()
	{
		return ContentDatabaseCommandBuilder.GetPrepareSecondaryTables();
	}

	public SqlCommand GetPublishSecondaryTables()
	{
		return ContentDatabaseCommandBuilder.GetPublishSecondaryTables();
	}

	public bool MasterSecretKeyExists()
	{
		foreach (SqlSession allSession in GetAllSessions())
		{
			if (allSession != null && MasterSecretKeyExists(allSession))
			{
				return true;
			}
		}
		return false;
	}

	public byte[] GetChecksum()
	{
		GetEncryptedMasterKey(out var _, out var _, out var checksum, out var _);
		return checksum;
	}

	public void GetEncryptedMasterKey(out byte[] encryptedMasterKey, out byte[] initializationVector, out byte[] checksum, out int version)
	{
		encryptedMasterKey = null;
		initializationVector = null;
		checksum = null;
		version = 0;
		foreach (SqlSession allSession in GetAllSessions())
		{
			if (allSession == null)
			{
				continue;
			}
			try
			{
				GetEncryptedMasterKey(allSession, out encryptedMasterKey, out initializationVector, out checksum, out version);
				if (encryptedMasterKey != null && initializationVector != null && checksum != null)
				{
					return;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7459674u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Exception thrown while trying to get Master Key from Content DB. ConnectionString: {0}. Trying the next Content DB. Exception: {1}.", allSession.ConnectionString, ex);
			}
		}
		throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SecureStore_KM_MasterSecretKeyNotPresent"));
	}

	public void SetEncryptedMasterKey(byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, out int version)
	{
		version = 0;
		foreach (SqlSession allSession in GetAllSessions())
		{
			if (allSession != null)
			{
				SetEncryptedMasterKey(allSession, encryptedMasterKey, initializationVector, checksum, out version);
			}
		}
	}

	public void SetEncryptedMasterKey(SqlSession session, byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, out int version)
	{
		version = GetVersion(session) + 1;
		SetEncryptedMasterKey(session, encryptedMasterKey, initializationVector, checksum, version);
	}

	internal bool MasterSecretKeyExists(SqlSession session)
	{
		GetEncryptedMasterKey(session, out var encryptedMasterKey, out var initializationVector, out var _, out var _);
		if (encryptedMasterKey == null || initializationVector == null)
		{
			return false;
		}
		return true;
	}

	private int GetVersion(SqlSession session)
	{
		GetEncryptedMasterKey(session, out var _, out var _, out var _, out var version);
		return version;
	}

	internal void GetEncryptedMasterKey(SqlSession session, out byte[] encryptedMasterKey, out byte[] initializationVector, out byte[] checksum, out int version)
	{
		encryptedMasterKey = null;
		initializationVector = null;
		checksum = null;
		version = 0;
		bool flag = false;
		SqlCommand masterSecretKeyCommand = ContentDatabaseCommandBuilder.GetMasterSecretKeyCommand(ShouldUseTemporaryData(session));
		SqlParameter sqlParameter = ContentDatabaseCommandBuilder.SetReturnParameter(masterSecretKeyCommand.Parameters);
		try
		{
			using (masterSecretKeyCommand)
			{
				session.ExecuteNonQuery(masterSecretKeyCommand);
			}
			if (sqlParameter.Value != null && (int)sqlParameter.Value == -2140991484)
			{
				flag = true;
			}
		}
		catch (SqlException ex)
		{
			flag = true;
			ULS.SendTraceTag(6603295u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Unexpected exception while executing the sqlcommand : '{0}'.", ex);
		}
		if (!flag)
		{
			try
			{
				encryptedMasterKey = (byte[])masterSecretKeyCommand.Parameters["@EncryptedKey"].Value;
				initializationVector = (byte[])masterSecretKeyCommand.Parameters["@IV"].Value;
				checksum = (byte[])masterSecretKeyCommand.Parameters["@CheckSum"].Value;
				version = (int)masterSecretKeyCommand.Parameters["@Version"].Value;
			}
			catch (SqlException ex2)
			{
				flag = true;
				ULS.SendTraceTag(6603296u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Unexpected exception while reading the key/iv/checksum from database : '{0}'.", ex2);
			}
		}
		if (flag)
		{
			encryptedMasterKey = null;
			initializationVector = null;
			checksum = null;
			version = 0;
		}
	}

	internal void SetEncryptedMasterKey(SqlSession session, byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, int version)
	{
		ArgumentValidator.Validate(session, "session");
		if (encryptedMasterKey == null || encryptedMasterKey.Length == 0)
		{
			throw new ArgumentException("encryptedMasterKey");
		}
		if (initializationVector == null || initializationVector.Length == 0)
		{
			throw new ArgumentException("initializationVector");
		}
		if (checksum == null || checksum.Length == 0)
		{
			throw new ArgumentException("checksum");
		}
		SqlCommand setMasterSecretKeyCommand = ContentDatabaseCommandBuilder.GetSetMasterSecretKeyCommand(encryptedMasterKey, initializationVector, checksum, version, ShouldUseTemporaryData(session));
		session.ExecuteNonQuery(setMasterSecretKeyCommand);
	}

	private static void InitilizeRootSession()
	{
		rootSession = null;
		SPWebService val = null;
		SecureStoreService secureStoreService = null;
		string dbName = null;
		if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null)
		{
			val = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
			secureStoreService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreService>();
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6685077u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SPWebService instance is null.");
				throw new InvalidOperationException("Failed to initilize RootContent database : SPWebService instance is null.");
			}
			if ((SPPersistedObject)(object)secureStoreService == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6685078u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SecureStoreService instance is null.");
				throw new InvalidOperationException("Failed to initilize RootContent database : SecureStoreService instance is null.");
			}
			if (!secureStoreService.GetRootContentDatabaseName(out dbName))
			{
				ULS.SendTraceTag(6685080u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Could not get preconfigured RootContent database name.");
			}
			foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)val.WebApplications)
			{
				if (rootSession != null)
				{
					break;
				}
				if (!((SPPersistedObject)(object)item != (SPPersistedObject)null) || item.IsAdministrationWebApplication)
				{
					continue;
				}
				foreach (SPContentDatabase contentDatabase in item.ContentDatabases)
				{
					if ((SPPersistedObject)(object)contentDatabase != (SPPersistedObject)null && ((dbName != null && ((SPPersistedObject)contentDatabase).Name.Equals(dbName, StringComparison.OrdinalIgnoreCase)) || (dbName == null && ((SPPersistedObject)contentDatabase).Name.StartsWith("RootContent", StringComparison.OrdinalIgnoreCase))))
					{
						rootSession = new SqlSession(((SPDatabase)contentDatabase).DatabaseConnectionString, SPFeatureId.SPDatabase_SecureStore);
						ULS.SendTraceTag(6603297u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Found root content database {0} in farm.", ((SPPersistedObject)contentDatabase).Name);
						break;
					}
				}
			}
			if (rootSession == null)
			{
				ULS.SendTraceTag(6685081u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "RootContent database {0} is not found.", dbName);
				throw new InvalidOperationException("Secure Store failed to initilize root content database for MinDB because no RootContent database is found.");
			}
			return;
		}
		ULS.SendTraceTag(6685079u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SPFarm.Local is null.");
		throw new InvalidOperationException("Failed to initilize RootContent database : SPFarm.Local is null.");
	}

	internal bool GetIsPartiallyMigratedFromServiceDB()
	{
		if ((SPPersistedObject)(object)application.Database == (SPPersistedObject)null || application.Database.SqlSession == null)
		{
			return false;
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(string.Empty);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "dbo.proc_sss_GetState";
			SqlSession sqlSession = application.Database.SqlSession;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader != null && sqlDataReader.Read())
			{
				int num = (int)sqlDataReader["STATUS"];
				if (num == 3 || num == 1)
				{
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7352793u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Error accessing SSS Service DB while attempting to get SSSState. This could be because the SSS Application has been migrated fully to Content DB and working as MinDB mode. Exception : {0}", ex);
			throw;
		}
		return false;
	}

	internal bool IsServiceDBSession(SqlSession session)
	{
		if ((SPPersistedObject)(object)application.Database == (SPPersistedObject)null || application.Database.SqlSession == null)
		{
			return false;
		}
		if ((SPPersistedObject)(object)application.Database != (SPPersistedObject)null && application.Database.SqlSession.ConnectionString == session.ConnectionString)
		{
			return true;
		}
		return false;
	}

	internal SqlCommand FallBackCommandToServiceDBVersion(SqlCommand contentDBCommand)
	{
		if (contentDBCommand != null && GetIsPartiallyMigratedFromServiceDB() && contentDBCommand.CommandType == CommandType.StoredProcedure)
		{
			if (contentDBCommand.CommandText.StartsWith("sss.proc_sss_DeleteAuditRecords"))
			{
				ULS.SendTraceTag(7352794u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Translating proc_sss_DeleteAutidRecords");
				contentDBCommand.Parameters.RemoveAt("@PurgeAuditDays");
			}
			else if (contentDBCommand.CommandText.StartsWith("sss.proc_sss_SetMasterSecretKey"))
			{
				ULS.SendTraceTag(7352795u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Translating proc_SSS_SetMasterSecretKey");
				contentDBCommand.Parameters["@Version"].Direction = ParameterDirection.Output;
			}
			int num = contentDBCommand.CommandText.IndexOf("sss.");
			int num2 = contentDBCommand.CommandText.IndexOf("[sss].");
			if (num > -1)
			{
				contentDBCommand.CommandText = contentDBCommand.CommandText.Remove(num, 4).Insert(num, "dbo.");
				ULS.SendTraceTag(7352796u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Translated sss schema to dbo schema.");
			}
			else if (num2 > -1)
			{
				contentDBCommand.CommandText = contentDBCommand.CommandText.Remove(num2, 6).Insert(num2, "[dbo].");
				ULS.SendTraceTag(7352797u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Translated [sss] schema to [dbo] schema.");
			}
			else
			{
				ULS.SendTraceTag(7352798u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Did not translate sss schema to dbo schema.");
			}
			return contentDBCommand;
		}
		return contentDBCommand;
	}

	internal bool IsAdminDatabaseSession(SqlSession session)
	{
		if (session != null && AdminDatabaseSession != null)
		{
			return AdminDatabaseSession.ConnectionString == session.ConnectionString;
		}
		return false;
	}

	private bool ShouldUseTemporaryData(SqlSession session)
	{
		if (SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)application) == SPPartitionOptions.UniquePartitionPerSubscription && SecureStoreServiceApplication.StopUsingServiceDatabase)
		{
			return IsAdminDatabaseSession(session);
		}
		return false;
	}
}

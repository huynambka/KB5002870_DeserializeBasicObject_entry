using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.SecureStoreService.Server.KeyManagement;

internal class KeyManager
{
	internal static EncryptedTable[] EncryptTables = new EncryptedTable[3]
	{
		SSSTable.Parse("SSSApplicationGroupClaim", "ClaimValueHash", "proc_sss_GetGroupClaimsPage"),
		SSSTable.Parse("SSSApplicationTicketRedeemerClaim", "ClaimValueHash", "proc_sss_GetTicketRedeemerClaimsPage"),
		SSSTable.Parse("SSSCredentials", "Credentials", "proc_GetCredentialsPage")
	};

	private SecureStoreServiceApplication application;

	private SqlSessionWrapper sqlSessionWrapper;

	private SqlSessionWrapper CurrentSqlSessionWrapper => sqlSessionWrapper;

	public KeyManager(SecureStoreServiceApplication application)
	{
		ArgumentValidator.Validate(application, "application");
		this.application = application;
		sqlSessionWrapper = new SqlSessionWrapper(application.DatabaseProvider, 3u);
	}

	public string GetKeyChangeToken()
	{
		DemandUserIsAdmin(KeyManagementOperation.ChangeMasterSecretKey);
		string uniqueEnoughCode = CryptoHelper.GetUniqueEnoughCode();
		int num = 0;
		while (!ReserveToken(uniqueEnoughCode))
		{
			uniqueEnoughCode = CryptoHelper.GetUniqueEnoughCode();
			num++;
			if (num > 4)
			{
				throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SecureStore_KM_TokenReservationFailed"));
			}
		}
		return uniqueEnoughCode;
	}

	public void ChangeMasterSecretKey(string token, byte[] passPhraseHash)
	{
		ArgumentValidator.Validate(passPhraseHash, "passPhraseHash");
		bool flag = false;
		IList<SecureStoreServiceClaim> claims = null;
		SecureStoreServiceClaim identityClaim = null;
		string message = string.Empty;
		try
		{
			ULS.SendTraceTag(1701213239u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ChangeMasterSecretKey called.");
			ClaimsManager.GetClaimsFromContext(out claims, out identityClaim);
			SetChangeKeyStatus(token, ChangeKeyState.Info, Resources.ResourceManager.GetString("SecureStore_KM_KeyChange_Info1"));
			DemandUserIsAdmin(KeyManagementOperation.ChangeMasterSecretKey);
			if (SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceRemovePartialStateCheckKillSwitch, "09/14/2017", "Ecosystem_SecureStoreService") && application.MinDBEnabled && application.DatabaseProvider is SSContentDatabaseProvider sSContentDatabaseProvider && sSContentDatabaseProvider.GetIsPartiallyMigratedFromServiceDB())
			{
				ULS.SendTraceTag(7352799u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ChangeMasterSecretKey should not be called while the farm is in state MinDBPartial. Not executing.");
				throw new InvalidOperationException("ChangeMasterSecretKey should not be called while the farm is in state MinDBPartial.");
			}
			ULS.SendTraceTag(1714911026u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Validating the token.");
			ValidateToken(token);
			ULS.SendTraceTag(1701213240u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Will try to set the state to pending.");
			SecureStoreServiceState state = application.GetState();
			state.SetStatus(StateStatus.Pending);
			try
			{
				if (!application.Registry.IsSecretKeyPopulated)
				{
					application.TickKeyFreshnessTracker();
				}
				if (application.DatabaseProvider.MasterSecretKeyExists())
				{
					ChangeOldMasterSecretKey(passPhraseHash);
					SetChangeKeyStatus(token, ChangeKeyState.Success, Resources.ResourceManager.GetString("SecureStore_KM_KeyChange_Info2"));
				}
				else
				{
					GenerateNewMasterSecretKey(passPhraseHash);
					SetChangeKeyStatus(token, ChangeKeyState.Success, Resources.ResourceManager.GetString("SecureStore_KM_KeyChange_Info3"));
				}
			}
			finally
			{
				SecureStringHelper.ClearBytes(passPhraseHash);
				PurgeToken(token);
				state.SetStatus(StateStatus.Ready);
			}
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701213241u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "ChangeMasterSecretKey failed with exception : {0}", ex.ToString());
			message = ex.Message;
			SetChangeKeyStatus(token, ChangeKeyState.Failed, ex.Message, ex.ToString());
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GenerateMasterSecretKey, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, null, null, null, message, null, CurrentSqlSessionWrapper, ((SPPersistedObject)application).Name);
		}
	}

	public bool IsMasterSecretKeyPopulated()
	{
		try
		{
			return application.DatabaseProvider.MasterSecretKeyExists();
		}
		catch (SecureStoreServiceException ex)
		{
			ULS.SendTraceTag(8009376u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "IsMasterSecretKeyPopulated: MasterSecretKeyExists threw exception: {0}.", ex);
			throw ex.GetFaultException();
		}
	}

	public void ApplicationPoolChanged(SPIisWebServiceApplicationPool oldApplicationPool)
	{
		ArgumentValidator.Validate<SPIisWebServiceApplicationPool>(oldApplicationPool, "oldApplicationPool");
		if (!(oldApplicationPool.GetSecurityIdentifier() == ((SPIisWebServiceApplication)application).ApplicationPool.GetSecurityIdentifier()))
		{
			oldApplicationPool.GetSecurityIdentifier().Translate(typeof(NTAccount));
			NTAccount nTAccount = ((SPIisWebServiceApplication)application).ApplicationPool.GetSecurityIdentifier().Translate(typeof(NTAccount)) as NTAccount;
			application.DatabaseProvider.GrantAccess(nTAccount.Value);
		}
	}

	public void SetMasterSecretKey(byte[] passPhraseHash, bool adminCheck)
	{
		bool flag = false;
		IList<SecureStoreServiceClaim> claims = null;
		SecureStoreServiceClaim identityClaim = null;
		string message = string.Empty;
		try
		{
			ClaimsManager.GetClaimsFromContext(out claims, out identityClaim);
			if (adminCheck)
			{
				DemandUserIsAdmin(KeyManagementOperation.SetMasterSecretKey);
			}
			ArgumentValidator.Validate(passPhraseHash, "passPhraseHash");
			ULS.SendTraceTag(1701213488u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Enter SetMasterSecretKey.");
			byte[] encryptedMasterKey = null;
			byte[] initializationVector = null;
			byte[] checksum = null;
			byte[] array = null;
			int version = 0;
			application.DatabaseProvider.GetEncryptedMasterKey(out encryptedMasterKey, out initializationVector, out checksum, out version);
			array = CryptoHelper.Decrypt(encryptedMasterKey, passPhraseHash, initializationVector);
			application.Registry.Set(array, initializationVector, checksum, version);
			try
			{
				application.TickKeyFreshnessTracker();
			}
			catch (SqlException ex)
			{
				if (ex.Number == 3906)
				{
					ULS.SendTraceTag(1107990u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "DB is in readonly mode. Not updating the database with exchange key for server.");
				}
				else
				{
					ULS.SendTraceTag(1107991u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, ex.Message);
					Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, Guid.Empty, "");
				}
			}
			flag = true;
		}
		catch (SecureStoreServiceException ex2)
		{
			ULSEvent.eventSECURESTORE_RESTORE_MASTER_SECRET_FAILED.Send(((SPPersistedObject)application).Name, ((Exception)(object)ex2).Message);
			ULS.SendTraceTag(1701213490u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SetMasterSecretKey failed with exception : {0}", ((object)ex2).ToString());
			message = ((Exception)(object)ex2).Message;
			throw ex2.GetFaultException();
		}
		catch (Exception ex3)
		{
			ULSEvent.eventSECURESTORE_RESTORE_MASTER_SECRET_FAILED.Send(((SPPersistedObject)application).Name, ex3.Message);
			message = ex3.Message;
			throw;
		}
		finally
		{
			ULS.SendTraceTag(1701213492u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Leaving SetMasterSecretKey.");
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.RefreshMasterSecretKey, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, null, null, null, message, null, CurrentSqlSessionWrapper, ((SPPersistedObject)application).Name);
		}
	}

	public void SetChangeKeyPassphrase(byte[] passPhraseHash)
	{
		DemandUserIsAdmin(KeyManagementOperation.SetChangeKeyPassphrase);
		ArgumentValidator.Validate(passPhraseHash, "passPhraseHash");
		ULS.SendTraceTag(1701213493u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SetChangeKeyPassphrase.");
		try
		{
			application.Registry.SetChangeKeyPassphrase(passPhraseHash);
		}
		catch (SecureStoreServiceException ex)
		{
			ULS.SendTraceTag(1701213494u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SetChangeKeyPassphrase failed with exception : {0}", ((object)ex).ToString());
			throw ex.GetFaultException();
		}
		finally
		{
			ULS.SendTraceTag(1701213495u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Leaving SetChangeKeyPassphrase.");
		}
	}

	internal void DemandUserIsAdmin(KeyManagementOperation operation)
	{
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		try
		{
			application.DemandAdminAccess();
		}
		catch (SecurityException)
		{
			ULS.SendTraceTag(1701213496u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "User [{0}] tried [{1}] operation, user does not have admin privileges to perform the operation.", currentPrincipal.Identity.Name, operation.ToString());
			SecureStoreServiceException ex2 = new SecureStoreServiceException(Resources.ResourceManager.GetString("SecureStore_KM_UserDoesNotHaveAdminRights"));
			throw ex2.GetFaultException();
		}
	}

	private void ChangeOldMasterSecretKey(byte[] passPhraseHash)
	{
		ULS.SendTraceTag(1701213497u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Will be changing the old master secret key to new one.");
		SecureStoreRegistry registry = application.Registry;
		if (registry == null)
		{
			ULS.SendTraceTag(8009377u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SecureStoreRegistry is null.");
		}
		else if (registry.SecretKey == null)
		{
			ULS.SendTraceTag(8009378u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SecretKey is null.");
		}
		else if (registry.SecretKey.SecureKey == null)
		{
			ULS.SendTraceTag(8009379u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SecureKey is null.");
		}
		byte[] secureKey = registry.SecretKey.SecureKey;
		byte[] array = null;
		byte[] array2 = null;
		byte[] iv = null;
		array = CryptoHelper.GenerateMasterKey(out iv);
		try
		{
			array2 = CryptoHelper.EncryptUsingDpApi(array);
			if (!HasApplicationLastestKey())
			{
				ULS.SendTraceTag(1701213744u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Application server has a stale key and cannot be used for changing the master secret key.");
				throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SecureStore_KM_StaleKeyInApplicationServer"));
			}
			byte[] checksum = null;
			ReEncryptDatabase(array2, iv, secureKey, passPhraseHash, out checksum, out var version);
			application.Registry.Set(array, iv, checksum, version);
			application.TickKeyFreshnessTracker();
		}
		finally
		{
			SecureStringHelper.ClearBytes(array);
		}
	}

	private void GenerateNewMasterSecretKey(byte[] passPhraseHash)
	{
		ULS.SendTraceTag(1701213745u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Will be generating a new master secret key.");
		byte[] array = null;
		byte[] iv = null;
		byte[] checksum = null;
		array = CryptoHelper.GenerateEncryptedMasterKey(passPhraseHash, out iv, out checksum);
		application.DatabaseProvider.SetEncryptedMasterKey(array, iv, checksum, out var version);
		byte[] array2 = null;
		try
		{
			array2 = CryptoHelper.Decrypt(array, passPhraseHash, iv);
			application.Registry.Set(array2, iv, checksum, version);
			application.TickKeyFreshnessTracker();
		}
		finally
		{
			SecureStringHelper.ClearBytes(array2);
		}
	}

	private void SetChangeKeyStatus(string keyId, ChangeKeyState status, string message)
	{
		SetChangeKeyStatus(keyId, status, message, string.Empty);
	}

	private void SetChangeKeyStatus(string keyId, ChangeKeyState status, string message, string details)
	{
		SqlCommand setChangeKeyStatusCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetSetChangeKeyStatusCommand(keyId, status.ToString(), message, details);
		using (setChangeKeyStatusCommand)
		{
			CurrentSqlSessionWrapper.ExecuteNonQuery(null, setChangeKeyStatusCommand);
		}
	}

	private void ReEncryptDatabase(byte[] newSecureKey, byte[] newIV, byte[] oldSecureKey, byte[] passPhraseHash, out byte[] checksum, out int version)
	{
		List<TransactionalSqlSession> list = new List<TransactionalSqlSession>();
		foreach (SqlSession allSession in application.DatabaseProvider.GetAllSessions())
		{
			list.Add(TransactionalSqlSession.GetSession(allSession.ConnectionString, allowCommit: true, SPFeatureId.SPDatabase_SecureStore));
		}
		byte[] encryptedMasterKey = null;
		bool flag = false;
		checksum = null;
		byte[] array = CryptoHelper.DecryptUsingDpApi(newSecureKey);
		try
		{
			encryptedMasterKey = CryptoHelper.EncryptMasterKey(array, passPhraseHash, newIV);
			checksum = CryptoHelper.GetChecksum(array, newIV);
		}
		finally
		{
			SecureStringHelper.ClearBytes(array);
		}
		try
		{
			ULS.SendMappedEventTag(1701213746u, ULSEvent.eventSECURESTORE_REENCRYPT_CREDENTIAL_STARTED, ((SPPersistedObject)application).Name);
			ULS.SendTraceTag(1701213747u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Reencrypting the existing data.");
			foreach (TransactionalSqlSession item in list)
			{
				PrepareSecondaryTables(item);
				EncryptedTable[] encryptTables = EncryptTables;
				foreach (EncryptedTable encryptedTable in encryptTables)
				{
					ULS.SendTraceTag(1701213748u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Reencrypting table : {0}", encryptedTable.Name);
					encryptedTable.SchemaName = application.DatabaseProvider.SchemaName;
					encryptedTable.SqlSession = item;
					encryptedTable.Application = application;
					encryptedTable.Reencryt(newSecureKey, oldSecureKey);
					ULS.SendTraceTag(1701213749u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Reencrypting table : {0} done.", encryptedTable.Name);
				}
				PublishSecondaryTables(item);
			}
			flag = true;
			ULS.SendTraceTag(1701213750u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Reencrypting of the existing data done.");
			ULS.SendMappedEventTag(1701213751u, ULSEvent.eventSECURESTORE_REENCRYPT_CREDENTIAL_FINISHED, ((SPPersistedObject)application).Name);
			ULS.SendTraceTag(1701213752u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Storing the new master secret key and its checksum in the database.");
			version = 0;
			foreach (TransactionalSqlSession item2 in list)
			{
				application.DatabaseProvider.SetEncryptedMasterKey(item2, encryptedMasterKey, newIV, checksum, out version);
			}
			ULS.SendTraceTag(1701213753u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "master secret key and its checksum stored.");
			foreach (TransactionalSqlSession item3 in list)
			{
				item3.Commit();
			}
		}
		catch (Exception ex)
		{
			if (!flag)
			{
				ULSEvent.eventSECURESTORE_REENCRYPT_CREDENTIAL_FAILED.Send(((SPPersistedObject)application).Name, ex.Message);
			}
			else
			{
				ULSEvent.eventSECURESTORE_CREATE_MASTER_SECRET_FAILED.Send(((SPPersistedObject)application).Name, ex.Message);
			}
			ULS.SendTraceTag(1701214002u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Exception : {0}", ex);
			foreach (TransactionalSqlSession item4 in list)
			{
				item4.Rollback();
			}
			throw;
		}
		finally
		{
			foreach (TransactionalSqlSession item5 in list)
			{
				item5.Dispose();
			}
		}
	}

	private void PrepareSecondaryTables(SqlSession sqlSession)
	{
		SqlCommand prepareSecondaryTables = application.DatabaseProvider.GetPrepareSecondaryTables();
		using (prepareSecondaryTables)
		{
			sqlSession.ExecuteNonQuery(prepareSecondaryTables);
		}
	}

	private void PublishSecondaryTables(SqlSession sqlSession)
	{
		SqlCommand publishSecondaryTables = application.DatabaseProvider.GetPublishSecondaryTables();
		using (publishSecondaryTables)
		{
			sqlSession.ExecuteNonQuery(publishSecondaryTables);
		}
	}

	private bool HasApplicationLastestKey()
	{
		byte[] checksum = application.DatabaseProvider.GetChecksum();
		byte[] checksum2 = application.Registry.SecretKey.Checksum;
		if (checksum == null && checksum2 == null)
		{
			return true;
		}
		if (checksum == null || checksum2 == null)
		{
			return false;
		}
		if (checksum.Length != checksum2.Length)
		{
			return false;
		}
		for (int i = 0; i < checksum.Length; i++)
		{
			if (checksum[i] != checksum2[i])
			{
				return false;
			}
		}
		return true;
	}

	private bool ReserveToken(string token)
	{
		SqlCommand reserveKeyChangeTokenCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetReserveKeyChangeTokenCommand(token);
		bool result = true;
		using (reserveKeyChangeTokenCommand)
		{
			SqlParameter sqlParameter = CommandBuilder.SetReturnParameter(reserveKeyChangeTokenCommand.Parameters);
			CurrentSqlSessionWrapper.ExecuteNonQuery(null, reserveKeyChangeTokenCommand);
			if ((int)sqlParameter.Value == -2140991482 || (int)sqlParameter.Value == -2140991487)
			{
				throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SecureStore_KM_UnexpiredToken"));
			}
			if ((int)sqlParameter.Value == -2140991480)
			{
				result = false;
			}
		}
		return result;
	}

	private void ValidateToken(string token)
	{
		SqlCommand validateKeyChangeTokenCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetValidateKeyChangeTokenCommand(token);
		using (validateKeyChangeTokenCommand)
		{
			SqlParameter sqlParameter = CommandBuilder.SetReturnParameter(validateKeyChangeTokenCommand.Parameters);
			CurrentSqlSessionWrapper.ExecuteNonQuery(null, validateKeyChangeTokenCommand);
			if ((int)sqlParameter.Value == -2140991481)
			{
				throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SecureStore_KM_ExpiredToken"));
			}
		}
	}

	private void PurgeToken(string token)
	{
		SqlCommand purgeKeyChangeTokenCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetPurgeKeyChangeTokenCommand(token);
		using (purgeKeyChangeTokenCommand)
		{
			CurrentSqlSessionWrapper.ExecuteNonQuery(null, purgeKeyChangeTokenCommand);
		}
	}
}

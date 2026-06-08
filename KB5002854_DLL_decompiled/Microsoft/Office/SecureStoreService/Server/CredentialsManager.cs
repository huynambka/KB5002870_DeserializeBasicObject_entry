using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SecureStoreService.Server;

internal class CredentialsManager : ICredentialsManager
{
	private SqlSessionWrapper sqlSessionWrapper;

	private ISecureStoreCryptoProvider secureStoreCryptoProvider;

	private SecureStoreServiceApplication secureStoreServiceApplication;

	public ISecureStoreCryptoProvider SecureStoreCryptoProvider => secureStoreCryptoProvider;

	private SqlSessionWrapper CurrentSqlSessionWrapper => sqlSessionWrapper;

	public CredentialsManager(SecureStoreServiceApplication secureStoreServiceApplication)
	{
		if ((SPPersistedObject)(object)secureStoreServiceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("secureStoreServiceApplication");
		}
		this.secureStoreServiceApplication = secureStoreServiceApplication;
		sqlSessionWrapper = new SqlSessionWrapper(secureStoreServiceApplication.DatabaseProvider, 3u);
		secureStoreCryptoProvider = new DotNetSecureStoreCryptoProvider();
	}

	public void SetUserCredentials(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, SerializableSecureStoreCredentialCollection credentials, bool verifyAdminClaims)
	{
		bool flag = false;
		string message = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			ValidateCredentials(credentials, SecureStoreThrottler.GetThrottler(secureStoreServiceApplication));
			ClaimsManager.ValidateClaim(claim, canThrow: true);
			SetCredentialsInternal(partitionId, applicationId, claim, credentials, isGroupCredentials: false, currentUserClaims, verifyAdminClaims);
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701211957u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SetUserCredentials failed with the following exception: {0}", ex);
			message = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.SetUserCredentials, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, message, claim, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public void SetGroupCredentials(Guid partitionId, string applicationId, SerializableSecureStoreCredentialCollection credentials, bool verifyAdminClaims)
	{
		bool flag = false;
		string message = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			ValidateCredentials(credentials, SecureStoreThrottler.GetThrottler(secureStoreServiceApplication));
			IList<SecureStoreServiceClaim> applicationGroupClaims = secureStoreServiceApplication.TargetApplicationManager.GetApplicationGroupClaims(partitionId, applicationId, verifyAdminClaims);
			SetCredentialsInternal(partitionId, applicationId, applicationGroupClaims, null, credentials, isGroupCredentials: true, currentUserClaims, verifyAdminClaims);
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701211958u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SetGroupCredentials failed with the following exception: {0}", ex);
			message = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.SetGroupCredentials, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, message, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public void DeleteUserCredentials(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, bool verifyAdminClaims)
	{
		bool flag = false;
		string message = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			ClaimsManager.ValidateClaim(claim, canThrow: true);
			ValidateMasterkey();
			DeleteUserCredentialsInternal(partitionId, applicationId, claim, currentUserClaims, verifyAdminClaims);
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701211959u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "DeleteUserCredentials failed with the following exception: {0}", ex);
			message = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.DeleteUserCredentials, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, message, claim, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public void DeleteAllUserCredentials(Guid partitionId, SecureStoreServiceClaim claim)
	{
		bool flag = false;
		string message = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim);
			ClaimsManager.ValidateClaim(claim, canThrow: true);
			ValidateMasterkey();
			DeleteAllUserCredentialsInternal(partitionId, claim);
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701211960u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "DeleteAllUserCredentials failed with the following exception: {0}", ex);
			message = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.DeleteAllUserCredentials, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, null, partitionId, null, message, claim, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public string IssueTicket(Guid partitionId)
	{
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out var currentUserClaims, out identityClaim);
			return IssueTicketInternal(partitionId, identityClaim, currentUserClaims);
		}
		catch (Exception ex)
		{
			bool flag = !SecureStoreServiceException.IsUserConfigError(ex);
			if (flag)
			{
				ULSEvent.eventSECURESTORE_ISSUE_TICKET_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Message);
			}
			ULS.SendTraceTag(1701212208u, ULSCat.msoulscat_SPS_SecureStoreService, flag ? ULSTraceLevel.Unexpected : ULSTraceLevel.Medium, "IssueTicket failed with the following exception: {0}", ex);
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.IssueTicket, AuditAction.AuditResult.AuditFailed, null, partitionId, null, ex.Message, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
			throw;
		}
	}

	public SerializableSecureStoreCredentialCollection RedeemTicket(Guid partitionId, string applicationId, string base64EncodedTicket)
	{
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out var currentUserClaims, out identityClaim);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			return RedeemTicketInternal(partitionId, applicationId, base64EncodedTicket, currentUserClaims);
		}
		catch (Exception ex)
		{
			bool flag = !SecureStoreServiceException.IsUserConfigError(ex);
			if (flag)
			{
				ULSEvent.eventSECURESTORE_GET_CREDENTIALS_USING_TICKET_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Message);
			}
			ULS.SendTraceTag(1701212210u, ULSCat.msoulscat_SPS_SecureStoreService, flag ? ULSTraceLevel.Monitorable : ULSTraceLevel.Medium, "RedeemTicket failed with the following exception: {0}", ex);
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.RedeemTicket, AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, ex.Message, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
			throw;
		}
	}

	public SerializableSecureStoreCredentialCollection GetCredentials(Guid partitionId, string applicationId)
	{
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			return GetCredentialsInternal(partitionId, applicationId, identityClaim, currentUserClaims, restricted: false);
		}
		catch (Exception ex)
		{
			bool flag = !SecureStoreServiceException.IsUserConfigError(ex);
			if (flag)
			{
				ULSEvent.eventSECURESTORE_GET_CREDENTIALS_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Message);
			}
			ULS.SendTraceTag(1701212212u, ULSCat.msoulscat_SPS_SecureStoreService, flag ? ULSTraceLevel.Monitorable : ULSTraceLevel.Medium, "GetCredentials failed with the following exception: {0}", ex);
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetCredentials, AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, ex.Message, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
			throw;
		}
	}

	public SerializableSecureStoreCredentialCollection GetRestrictedCredentials(Guid partitionId, string applicationId)
	{
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			return GetCredentialsInternal(partitionId, applicationId, identityClaim, currentUserClaims, restricted: true);
		}
		catch (Exception ex)
		{
			bool flag = !SecureStoreServiceException.IsUserConfigError(ex);
			if (flag)
			{
				ULSEvent.eventSECURESTORE_GET_CREDENTIALS_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Message);
			}
			ULS.SendTraceTag(1701212214u, ULSCat.msoulscat_SPS_SecureStoreService, flag ? ULSTraceLevel.Monitorable : ULSTraceLevel.Medium, "GetRestrictedCredentials failed with the following exception: {0}", ex);
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetRestrictedCredentials, AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, ex.Message, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
			throw;
		}
	}

	public void SetCredentials(Guid partitionId, string applicationId, SerializableSecureStoreCredentialCollection credentials)
	{
		bool flag = false;
		string info = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			ValidateCredentials(credentials, SecureStoreThrottler.GetThrottler(secureStoreServiceApplication));
			ClaimsManager.ValidateClaim(identityClaim, canThrow: true);
			SetCredentialsInternal(partitionId, applicationId, identityClaim, credentials, isGroupCredentials: false, null, verifyAdminClaims: false);
			flag = true;
		}
		catch (Exception ex)
		{
			bool flag2 = !SecureStoreServiceException.IsUserConfigError(ex);
			if (flag2)
			{
				ULSEvent.eventSECURESTORE_SET_CREDENTIALS_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Message);
			}
			ULS.SendTraceTag(1701212216u, ULSCat.msoulscat_SPS_SecureStoreService, flag2 ? ULSTraceLevel.Unexpected : ULSTraceLevel.Medium, "SetCredentials failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.SetCredentials, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public void DeleteCredentials(Guid partitionId, string applicationId)
	{
		bool flag = false;
		string message = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			ClaimsManager.ValidateClaim(identityClaim, canThrow: true);
			DeleteUserCredentialsInternal(partitionId, applicationId, identityClaim, currentUserClaims, verifyAdminClaims: false);
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714840945u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "DeleteCredentials failed with the following exception: {0}", ex);
			message = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.DeleteCredentials, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, message, identityClaim, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	internal static void ValidateCredentials(SerializableSecureStoreCredentialCollection credentials, SecureStoreThrottler throttler)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (credentials == null)
		{
			string message = Resources.ResourceManager.GetString("Cred_CredentialsNull");
			throw new SecureStoreServiceException(message).GetFaultException();
		}
		if (credentials.Count < TargetApplicationField.MinApplicationFieldCount || credentials.Count > TargetApplicationField.MaxApplicationFieldCount)
		{
			string message2 = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Cred_CredentialsCountOutOfRange"), new object[3]
			{
				TargetApplicationField.MinApplicationFieldCount,
				TargetApplicationField.MaxApplicationFieldCount,
				credentials.Count
			});
			throw new SecureStoreServiceException(message2).GetFaultException();
		}
		foreach (SerializableSecureStoreCredential credential in credentials)
		{
			int serviceApplicationMaxCredentialLength = throttler.GetServiceApplicationMaxCredentialLength(credential.CredentialType);
			if (credential.Credential.Length > serviceApplicationMaxCredentialLength)
			{
				string message3 = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Cred_CredentialLengthTooLong"), new object[2]
				{
					serviceApplicationMaxCredentialLength,
					credential.Credential.Length
				});
				throw new SecureStoreServiceException(message3).GetFaultException();
			}
		}
	}

	private void SetCredentialsInternal(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, SerializableSecureStoreCredentialCollection credentials, bool isGroupCredentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>();
		list.Add(claim);
		SetCredentialsInternal(partitionId, applicationId, list, claim, credentials, isGroupCredentials, currentUserClaims, verifyAdminClaims);
	}

	private void SetCredentialsInternal(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> claims, SecureStoreServiceClaim identityClaim, SerializableSecureStoreCredentialCollection credentials, bool isGroupCredentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		ValidateMasterkey();
		if (!EncryptAndStoreCredentials(partitionId, applicationId, claims, identityClaim, credentials, isGroupCredentials, currentUserClaims, verifyAdminClaims))
		{
			ULS.SendTraceTag(1701212217u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SetCredentialsInternal - Checksum verification failed before key refresh.");
			RefreshMasterKey();
			if (!EncryptAndStoreCredentials(partitionId, applicationId, claims, identityClaim, credentials, isGroupCredentials, currentUserClaims, verifyAdminClaims))
			{
				ULS.SendTraceTag(1701212464u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SetCredentialsInternal - Checksum verification failed after key refresh.");
				string message = Resources.ResourceManager.GetString("Cred_KeyNotFound");
				throw new SecureStoreServiceException(message).GetFaultException();
			}
		}
		SssPerfCounterWrapper.IncrementCounterInstance(POID.BdcSssCredentials_Obj, PCID.CredentialsSetPerSecond, applicationId);
	}

	private bool EncryptAndStoreCredentials(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> claims, SecureStoreServiceClaim identityClaim, SerializableSecureStoreCredentialCollection credentials, bool isGroupCredentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		byte[] masterSecret = GetMasterSecret();
		byte[] masterSecretChecksum = GetMasterSecretChecksum();
		byte[] credentials2 = SecureStoreCryptoProvider.Encrypt(claims, credentials, masterSecret);
		try
		{
			SecureStoreServiceState state = secureStoreServiceApplication.GetState();
			if (state.Status != StateStatus.Ready)
			{
				string errorMessage = DbErrorCode.GetErrorMessage(-2140991483, applicationId);
				throw new SecureStoreServiceException(errorMessage).GetFaultException();
			}
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetCredentialsSetCommand(partitionId, applicationId, identityClaim, GetClaimValueHash(identityClaim), credentials2, isGroupCredentials, currentUserClaims, verifyAdminClaims, masterSecretChecksum);
			CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			if (sPSqlCommand.ReturnValueParam != null && sPSqlCommand.ReturnValue == -2140995571)
			{
				return false;
			}
			if (sPSqlCommand.ReturnValueParam != null && sPSqlCommand.ReturnValue == -2140991483)
			{
				ULS.SendTraceTag(1701212465u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Unable to set credentials, key change is in progress.");
				throw new SecureStoreServiceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_CredentialsReEncryptionInProgress"))).GetFaultException();
			}
			Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, applicationId);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, applicationId);
		}
		return true;
	}

	private SerializableSecureStoreCredentialCollection GetCredentialsInternal(Guid partitionId, string applicationId, SecureStoreServiceClaim identifierClaim, IList<SecureStoreServiceClaim> groupClaims, bool restricted)
	{
		ValidateMasterkey();
		SerializableSecureStoreCredentialCollection result = null;
		try
		{
			byte[] array = null;
			int applicationType = 0;
			SqlParameter paramCredentialManagementUrl;
			using (SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetCredentialsGetCommand(partitionId, applicationId, identifierClaim, GetClaimValueHash(identifierClaim), restricted, out paramCredentialManagementUrl))
			{
				bool flag = false;
				using (SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default))
				{
					if (sqlDataReader != null && sqlDataReader.HasRows)
					{
						int num = 0;
						while (sqlDataReader.Read())
						{
							if (num++ > 0)
							{
								flag = true;
								break;
							}
							applicationType = DbHelper.GetFieldValue<int>(sqlDataReader, "ApplicationType");
							array = DbHelper.GetFieldValue<byte[]>(sqlDataReader, "Credentials");
						}
					}
				}
				if (flag)
				{
					ULS.SendTraceTag(1701212467u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "GetCredentialsInternal - Access Denied: Matched more than one credentials");
					string message = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
					SecureStoreServiceException ex = new SecureStoreServiceException(message);
					ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
					throw ex.GetFaultException();
				}
				Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, paramCredentialManagementUrl, applicationId);
			}
			if (array != null)
			{
				IList<SecureStoreServiceClaim> claims = null;
				result = DecryptCredentials(identifierClaim, groupClaims, applicationType, array, out claims);
			}
		}
		catch (SqlException ex2)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex2.Server, ex2.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex2, partitionId, applicationId);
		}
		SssPerfCounterWrapper.IncrementCounterInstance(POID.BdcSssCredentials_Obj, PCID.CredentialsRetrievedPerSecond, applicationId);
		return result;
	}

	internal SerializableSecureStoreCredentialCollection DecryptCredentials(SecureStoreServiceClaim identifierClaim, IList<SecureStoreServiceClaim> groupClaims, int applicationType, byte[] encryptedData, out IList<SecureStoreServiceClaim> claims)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		SerializableSecureStoreCredentialCollection credentials = null;
		claims = null;
		if (!SecureStoreCryptoProvider.Decrypt(encryptedData, out claims, out credentials, GetMasterSecret()))
		{
			ULS.SendTraceTag(1701212468u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetCredentialsInternal - Decryption failed before key refresh.");
			RefreshMasterKey();
			if (!SecureStoreCryptoProvider.Decrypt(encryptedData, out claims, out credentials, GetMasterSecret()))
			{
				ULS.SendTraceTag(1701212469u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "GetCredentialsInternal - Decryption failed after key refresh.");
				string message = Resources.ResourceManager.GetString("Cred_InvalidEncryptedCredentials");
				throw new SecureStoreServiceException(message).GetFaultException();
			}
		}
		ValidateCredentialClaims(identifierClaim, groupClaims, claims, TargetApplicationTypeConverter.FromInt(applicationType));
		return credentials;
	}

	public bool GetReencryptedGroupCredentials(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> groupClaims, bool restricted, out byte[] reencryptedData, out byte[] keyChecksum)
	{
		bool result = true;
		reencryptedData = null;
		TargetApplication.ValidateApplicationId(applicationId, "applicationId");
		ValidateMasterkey();
		SerializableSecureStoreCredentialCollection credentials = null;
		byte[] masterSecret = GetMasterSecret();
		keyChecksum = GetMasterSecretChecksum();
		try
		{
			byte[] array = null;
			SqlParameter paramCredentialManagementUrl;
			using (SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetCredentialsGetCommand(partitionId, applicationId, null, null, restricted, out paramCredentialManagementUrl))
			{
				bool flag = false;
				using (SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default))
				{
					if (sqlDataReader != null && sqlDataReader.HasRows)
					{
						int num = 0;
						while (sqlDataReader.Read())
						{
							if (num++ > 0)
							{
								flag = true;
								break;
							}
							array = DbHelper.GetFieldValue<byte[]>(sqlDataReader, "Credentials");
						}
					}
					else
					{
						result = false;
					}
				}
				if (flag)
				{
					ULS.SendTraceTag(1701212471u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "GetReencryptedGroupCredentials - Access Denied: Matched more than one credentials");
					string message = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
					SecureStoreServiceException ex = new SecureStoreServiceException(message);
					ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
					throw ex.GetFaultException();
				}
				if (sPSqlCommand.ReturnValueParam != null && sPSqlCommand.ReturnValue != -2140995583)
				{
					Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, paramCredentialManagementUrl, applicationId);
				}
			}
			if (array != null)
			{
				if (!SecureStoreCryptoProvider.Decrypt(array, out var claims, out credentials, masterSecret))
				{
					ULS.SendTraceTag(1701212472u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetReencryptedGroupCredentials - Decryption failed before key refresh.");
					RefreshMasterKey();
					masterSecret = GetMasterSecret();
					keyChecksum = GetMasterSecretChecksum();
					if (!SecureStoreCryptoProvider.Decrypt(array, out claims, out credentials, masterSecret))
					{
						ULS.SendTraceTag(1701212473u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "GetReencryptedGroupCredentials - Decryption failed after key refresh.");
						string message2 = Resources.ResourceManager.GetString("Cred_InvalidEncryptedCredentials");
						throw new SecureStoreServiceException(message2).GetFaultException();
					}
				}
				reencryptedData = SecureStoreCryptoProvider.Encrypt(groupClaims, credentials, GetMasterSecret());
			}
		}
		catch (SqlException ex2)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex2.Server, ex2.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex2, partitionId, applicationId);
		}
		finally
		{
			credentials?.Dispose();
		}
		return result;
	}

	internal static void ValidateCredentialClaims(SecureStoreServiceClaim identifierClaim, IList<SecureStoreServiceClaim> groupClaims, IList<SecureStoreServiceClaim> credentialClaims, TargetApplicationType applicationType)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (identifierClaim == null)
		{
			ULS.SendTraceTag(1701212721u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ValidateCredentialClaims - Access Denied: Identifier claim is null.");
			string message = Resources.ResourceManager.GetString("Claim_UnableToFindValidIdentityClaim");
			throw new SecureStoreServiceException(message).GetFaultException();
		}
		if (credentialClaims == null || credentialClaims.Count == 0)
		{
			ULS.SendTraceTag(1701212722u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ValidateCredentialClaims - Access Denied: Claims in the credential is null or empty.");
			string message2 = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
			SecureStoreServiceException ex = new SecureStoreServiceException(message2);
			ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
			throw ex.GetFaultException();
		}
		if (!TargetApplicationManager.IsGroupApplication(applicationType))
		{
			if (credentialClaims.Count > 1)
			{
				ULS.SendTraceTag(1701212723u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ValidateCredentialClaims - Access Denied: Cannot have more than one claim in the credentials for an individual app.");
				string message3 = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
				SecureStoreServiceException ex2 = new SecureStoreServiceException(message3);
				ex2.ErrorCode = SecureStoreErrorCode.AccessDenied;
				throw ex2.GetFaultException();
			}
			if (!SecureStoreServiceClaim.Compare(identifierClaim, credentialClaims[0]))
			{
				ULS.SendTraceTag(1701212724u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ValidateCredentialClaims - Access Denied: Claims stored in the credentials did not match with the identifier claim for an individual app.");
				string message4 = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
				SecureStoreServiceException ex3 = new SecureStoreServiceException(message4);
				ex3.ErrorCode = SecureStoreErrorCode.AccessDenied;
				throw ex3.GetFaultException();
			}
		}
		else if (!ClaimsHelper.ContainsCommonClaims(credentialClaims, groupClaims))
		{
			ULS.SendTraceTag(1701212725u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ValidateCredentialClaims - Access Denied: Claims stored in the credentials did not match with the group claim for a group app.");
			string message5 = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
			SecureStoreServiceException ex4 = new SecureStoreServiceException(message5);
			ex4.ErrorCode = SecureStoreErrorCode.AccessDenied;
			throw ex4.GetFaultException();
		}
	}

	private void DeleteUserCredentialsInternal(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetDeleteUserCredentialsCommand(partitionId, applicationId, claim, GetClaimValueHash(claim), currentUserClaims, verifyAdminClaims);
			CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, applicationId);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, applicationId);
		}
	}

	private void DeleteAllUserCredentialsInternal(Guid partitionId, SecureStoreServiceClaim claim)
	{
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetDeleteAllUserCredentialsCommand(partitionId, claim, GetClaimValueHash(claim));
			CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, "");
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex);
		}
	}

	private string IssueTicketInternal(Guid partitionId, SecureStoreServiceClaim identityClaim, IList<SecureStoreServiceClaim> claims)
	{
		string base64EncodedTicket = null;
		ValidateMasterkey();
		if (!IssueAndStoreTicket(partitionId, identityClaim, claims, out base64EncodedTicket))
		{
			ULS.SendTraceTag(1701212728u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "IssueTicketInternal - Checksum verification failed before key refresh.");
			RefreshMasterKey();
			if (!IssueAndStoreTicket(partitionId, identityClaim, claims, out base64EncodedTicket))
			{
				ULS.SendTraceTag(1701212729u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "IssueTicketInternal - Checksum verification failed after key refresh.");
				string message = Resources.ResourceManager.GetString("Cred_KeyNotFound");
				throw new SecureStoreServiceException(message).GetFaultException();
			}
		}
		SssPerfCounterWrapper.IncrementCounter(PCID.TicketsIssuedPerSecond);
		return base64EncodedTicket;
	}

	private bool IssueAndStoreTicket(Guid partitionId, SecureStoreServiceClaim identityClaim, IList<SecureStoreServiceClaim> claims, out string base64EncodedTicket)
	{
		byte[] masterSecret = GetMasterSecret();
		byte[] masterSecretChecksum = GetMasterSecretChecksum();
		byte[] plainTicket = null;
		SecureStoreCryptoProvider.IssueTicket(identityClaim, claims, partitionId, out base64EncodedTicket, out plainTicket, masterSecret);
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetUserTicketCommand(partitionId, plainTicket, identityClaim, masterSecretChecksum);
			CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			if (sPSqlCommand.ReturnValueParam != null && sPSqlCommand.ReturnValue == -2140995571)
			{
				base64EncodedTicket = null;
				return false;
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex);
		}
		finally
		{
			SecureStringHelper.ClearBytes(plainTicket);
		}
		return true;
	}

	private SerializableSecureStoreCredentialCollection RedeemTicketInternal(Guid partitionId, string applicationId, string base64EncodedTicket, IList<SecureStoreServiceClaim> redeemerClaims)
	{
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		SerializableSecureStoreCredentialCollection credentials = null;
		ValidateMasterkey();
		if (!SecureStoreCryptoProvider.DecryptTicket(base64EncodedTicket, out var ticketParitionId, out var plainTicket, out var identityClaim, out var claims, GetMasterSecret()))
		{
			ULS.SendTraceTag(1701212977u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "RedeemTicketInternal - DecryptTicket failed before key refresh.");
			RefreshMasterKey();
			if (!SecureStoreCryptoProvider.DecryptTicket(base64EncodedTicket, out ticketParitionId, out plainTicket, out identityClaim, out claims, GetMasterSecret()))
			{
				ULS.SendTraceTag(1701212978u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "RedeemTicketInternal - DecryptTicket failed after key refresh.");
				string message = Resources.ResourceManager.GetString("Sss_InvalidTicket");
				throw new SecureStoreServiceException(message).GetFaultException();
			}
		}
		try
		{
			if (!ticketParitionId.HasValue || ticketParitionId != partitionId)
			{
				ULS.SendTraceTag(1701212979u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "RedeemTicketInternal - Invalid ticket partition id.");
				string message2 = Resources.ResourceManager.GetString("Sss_InvalidTicket");
				throw new SecureStoreServiceException(message2).GetFaultException();
			}
			if (identityClaim == null)
			{
				ULS.SendTraceTag(1701212980u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "RedeemTicket - Access Denied: GetIdentityClaim failed.");
				string message3 = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
				SecureStoreServiceException ex = new SecureStoreServiceException(message3);
				ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
				throw ex.GetFaultException();
			}
			IList<SecureStoreServiceClaim> groupClaims = claims;
			List<SecureStoreServiceClaim> list = null;
			try
			{
				byte[] array = null;
				int typeValue = 0;
				using (SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetCredentialsUsingTicketCommand(ticketParitionId.Value, applicationId, identityClaim, GetClaimValueHash(identityClaim), plainTicket))
				{
					bool flag = false;
					using (SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default))
					{
						if (sqlDataReader != null && sqlDataReader.HasRows)
						{
							string applicationIdClaimsPrefix = TargetApplicationManager.GetApplicationIdClaimsPrefix(applicationId, partitionId);
							list = TargetApplicationManager.GetTicketClaims(SecureStoreCryptoProvider, GetMasterSecret(), sqlDataReader, applicationIdClaimsPrefix);
							if (sqlDataReader.NextResult() && sqlDataReader.HasRows)
							{
								int num = 0;
								while (sqlDataReader.Read())
								{
									if (num++ > 0)
									{
										flag = true;
										break;
									}
									typeValue = DbHelper.GetFieldValue<int>(sqlDataReader, "ApplicationType");
									array = DbHelper.GetFieldValue<byte[]>(sqlDataReader, "Credentials");
								}
							}
						}
					}
					Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, applicationId);
					if (flag)
					{
						ULS.SendTraceTag(1701212981u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "RedeemTicketInternal - CredsNotFound: Multiple credentials found.");
						string message4 = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
						SecureStoreServiceException ex2 = new SecureStoreServiceException(message4);
						ex2.ErrorCode = SecureStoreErrorCode.AccessDenied;
						throw ex2.GetFaultException();
					}
				}
				if (list == null || !ClaimsHelper.ContainsCommonClaims(redeemerClaims, list))
				{
					ULS.SendTraceTag(1701212982u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "RedeemTicketInternal - Access Denied: Does not contain the issuer claim.");
					string message5 = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
					SecureStoreServiceException ex3 = new SecureStoreServiceException(message5);
					ex3.ErrorCode = SecureStoreErrorCode.AccessDenied;
					throw ex3.GetFaultException();
				}
				if (array != null)
				{
					if (!SecureStoreCryptoProvider.Decrypt(array, out var claims2, out credentials, GetMasterSecret()))
					{
						ULS.SendTraceTag(1701212983u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "RedeemTicketInternal - Decryption failed before key refresh.");
						RefreshMasterKey();
						if (!SecureStoreCryptoProvider.Decrypt(array, out claims2, out credentials, GetMasterSecret()))
						{
							ULS.SendTraceTag(1701212984u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "RedeemTicketInternal - Decryption failed after key refresh.");
							string message6 = Resources.ResourceManager.GetString("Cred_InvalidEncryptedCredentials");
							throw new SecureStoreServiceException(message6).GetFaultException();
						}
					}
					ValidateCredentialClaims(identityClaim, groupClaims, claims2, TargetApplicationTypeConverter.FromInt(typeValue));
				}
			}
			catch (SqlException ex4)
			{
				ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex4.Server, ex4.Message);
				Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex4, ticketParitionId.Value, applicationId);
			}
		}
		finally
		{
			SecureStringHelper.ClearBytes(plainTicket);
		}
		SssPerfCounterWrapper.IncrementCounter(PCID.TicketsRedeemedPerSecond);
		return credentials;
	}

	public byte[] GetMasterSecret()
	{
		if (secureStoreServiceApplication.Registry.SecretKey != null)
		{
			return secureStoreServiceApplication.Registry.SecretKey.SecureKey;
		}
		ULS.SendTraceTag(1701213232u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "GetMasterSecret - Unable to get the master secret.");
		string message = Resources.ResourceManager.GetString("Cred_KeyNotFound");
		throw new SecureStoreServiceException(message).GetFaultException();
	}

	public byte[] GetMasterSecretChecksum()
	{
		if (secureStoreServiceApplication.Registry.SecretKey != null)
		{
			return secureStoreServiceApplication.Registry.SecretKey.Checksum;
		}
		ULS.SendTraceTag(1701213233u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "GetMasterSecret - Unable to get checksum for the master secret.");
		string message = Resources.ResourceManager.GetString("Cred_KeyNotFound");
		throw new SecureStoreServiceException(message).GetFaultException();
	}

	public void RefreshMasterKey()
	{
		ULS.SendTraceTag(1701213234u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "RefreshMasterKey - Refreshing the master key.");
		if (!secureStoreServiceApplication.SyncMasterKey())
		{
			ULS.SendTraceTag(1701213235u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "RefreshMasterKey - Master key refreshed failed.");
			string text = Resources.ResourceManager.GetString("Cred_KeyNotFound");
			ULSEvent.eventSECURESTORE_GET_MASTER_SECRET_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, text);
			throw new SecureStoreServiceException(text).GetFaultException();
		}
		ULS.SendTraceTag(1701213236u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "RefreshMasterKey - Master key refreshed.");
	}

	internal byte[] GetClaimValueHash(SecureStoreServiceClaim claim)
	{
		byte[] result = null;
		if (claim != null && claim.ClaimValue != null)
		{
			result = SecureStoreCryptoProvider.GetHash256(claim.ClaimValue.ToUpperInvariant());
		}
		return result;
	}

	public bool VerifyMasterKey()
	{
		bool result = false;
		byte[] array = null;
		byte[] array2 = null;
		if (secureStoreServiceApplication.Registry.SecretKey != null && secureStoreServiceApplication.Registry.SecretKey.SecureKey != null)
		{
			try
			{
				SecureStoreRegistry registry = secureStoreServiceApplication.Registry;
				array = CryptoHelper.DecryptUsingDpApi(registry.SecretKey.SecureKey);
				array2 = CryptoHelper.GetChecksum(array, registry.SecretKey.IV);
				result = Helper.EqualsByteArray(array2, registry.SecretKey.Checksum);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4214940u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "VerifyMasterkey - Checksum verification failed with the following exception: {0}", ex);
				result = false;
			}
			finally
			{
				SecureStringHelper.ClearBytes(array);
				SecureStringHelper.ClearBytes(array2);
			}
		}
		return result;
	}

	public void ValidateMasterkey()
	{
		if (secureStoreServiceApplication.Registry.SecretKey != null && secureStoreServiceApplication.Registry.SecretKey.SecureKey != null && !VerifyMasterKey())
		{
			ULS.SendTraceTag(4214939u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "ValidateMasterkey - Failed to check master key against checksum. Clearing cached master key.");
			secureStoreServiceApplication.Registry.ClearCachedKeys();
		}
		if (secureStoreServiceApplication.Registry.SecretKey == null || secureStoreServiceApplication.Registry.SecretKey.SecureKey == null)
		{
			ULS.SendTraceTag(1718367593u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "ValidateMasterkey - Refreshing the master key.");
			RefreshMasterKey();
			if (secureStoreServiceApplication.Registry.SecretKey != null && secureStoreServiceApplication.Registry.SecretKey.SecureKey != null && !VerifyMasterKey())
			{
				ULSEvent.eventSECURESTORE_VERIFY_MASTER_SECRET_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name);
				secureStoreServiceApplication.Registry.ClearCachedKeys();
				string message = Resources.ResourceManager.GetString("Cred_KeyNotFound");
				throw new SecureStoreServiceException(message).GetFaultException();
			}
		}
		if (secureStoreServiceApplication.Registry.SecretKey == null || secureStoreServiceApplication.Registry.SecretKey.SecureKey == null)
		{
			string text = Resources.ResourceManager.GetString("Cred_KeyNotFound");
			ULSEvent.eventSECURESTORE_GET_MASTER_SECRET_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, text);
			ULS.SendTraceTag(1701213238u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "ValidateMasterkey - Master key not set.");
			throw new SecureStoreServiceException(text).GetFaultException();
		}
	}
}

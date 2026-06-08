using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SecureStoreService.Server;

internal class TargetApplicationManager : ITargetApplicationManager
{
	private const string applicationIdClaimsSeparator = ":";

	private SecureStoreServiceApplication secureStoreServiceApplication;

	private SqlSessionWrapper sqlSessionWrapper;

	private SqlSessionWrapper CurrentSqlSessionWrapper => sqlSessionWrapper;

	public TargetApplicationManager(SecureStoreServiceApplication secureStoreServiceApplication)
	{
		if ((SPPersistedObject)(object)secureStoreServiceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("secureStoreServiceApplication");
		}
		this.secureStoreServiceApplication = secureStoreServiceApplication;
		sqlSessionWrapper = new SqlSessionWrapper(secureStoreServiceApplication.DatabaseProvider, 3u);
	}

	public void CreateApplication(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			if (application == null)
			{
				throw new FaultException<ArgumentNullException>(new ArgumentNullException("application"));
			}
			application.Validate();
			if (applicationFields == null)
			{
				throw new FaultException<ArgumentNullException>(new ArgumentNullException("applicationFields"));
			}
			ValidateApplicationFields(applicationFields);
			ValidateApplicationClaims(application, applicationClaims);
			if (verifyAdminClaims)
			{
				IList<SecureStoreServiceClaim> administratorClaims;
				if (ClaimsHelper.IsSystemOnlyClaim(applicationClaims.AdministratorClaims))
				{
					if (!application.IsGroup || !application.IsRestricted || !currentUserClaims.Contains(SecureStoreServiceClaim.SystemClaim))
					{
						string message = Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
						SecureStoreServiceException ex = new SecureStoreServiceException(message);
						ex.ErrorCode = SecureStoreErrorCode.AccessDenied;
						throw ex.GetFaultException();
					}
					administratorClaims = new List<SecureStoreServiceClaim>(1);
					administratorClaims.Add(SecureStoreServiceClaim.SystemClaim);
				}
				else
				{
					CreateAdminClaim(out administratorClaims, identityClaim);
				}
				applicationClaims.AdministratorClaims = administratorClaims;
			}
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			SecureStoreThrottler throttler = SecureStoreThrottler.GetThrottler(secureStoreServiceApplication);
			int maxTargetApplicationCountForPartition = throttler.GetMaxTargetApplicationCountForPartition(partitionId);
			CreateApplicationInternal(partitionId, application, applicationFields, applicationClaims, maxTargetApplicationCountForPartition);
			flag = true;
			SQM.DpIncrementOne(SQMDP.DATAID_BCSSECURESTORETARGETAPPCOUNT);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1701210932u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "CreateApplication failed with the following exception: {0}", ex2);
			info = ex2.Message;
			throw;
		}
		finally
		{
			string applicationId = null;
			if (application != null)
			{
				applicationId = application.ApplicationId;
			}
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.CreateApplication, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public void DeleteApplication(Guid partitionId, string applicationId, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			DeleteApplicationInternal(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701210934u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "DeleteApplication failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.DeleteApplication, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public TargetApplication GetApplication(Guid partitionId, string applicationId, bool userApplication, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			TargetApplication applicationInternal = GetApplicationInternal(partitionId, applicationId, currentUserClaims, userApplication, verifyAdminClaims);
			flag = true;
			return applicationInternal;
		}
		catch (Exception ex)
		{
			if (!SecureStoreServiceException.IsUserConfigError(ex) && userApplication)
			{
				ULSEvent.eventSECURESTORE_GET_APPLICATION_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Message);
			}
			ULS.SendTraceTag(1701211186u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetApplication failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetApplication, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public IList<SecureStoreServiceClaim> GetApplicationAdministratorClaims(Guid partitionId, string applicationId, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			IList<SecureStoreServiceClaim> applicationAdministratorClaimsInternal = GetApplicationAdministratorClaimsInternal(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			flag = true;
			return applicationAdministratorClaimsInternal;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701210937u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetApplicationAdministratorClaims failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetApplicationAdministratorClaims, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public TargetApplicationClaims GetApplicationClaims(Guid partitionId, string applicationId, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			TargetApplicationClaims applicationClaimsInternal = GetApplicationClaimsInternal(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			flag = true;
			return applicationClaimsInternal;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701210935u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetApplicationClaims failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetApplicationClaims, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public IList<TargetApplicationField> GetApplicationFields(Guid partitionId, string applicationId, bool userApplication, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			IList<TargetApplicationField> applicationFieldsInternal = GetApplicationFieldsInternal(partitionId, applicationId, currentUserClaims, userApplication, verifyAdminClaims);
			flag = true;
			return applicationFieldsInternal;
		}
		catch (Exception ex)
		{
			if (!SecureStoreServiceException.IsUserConfigError(ex) && userApplication)
			{
				ULSEvent.eventSECURESTORE_GET_APPLICATION_FIELDS_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Message);
			}
			ULS.SendTraceTag(1701211188u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetApplicationFields failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetApplicationFields, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public IList<SecureStoreServiceClaim> GetApplicationGroupClaims(Guid partitionId, string applicationId, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			IList<SecureStoreServiceClaim> applicationGroupClaimsInternal = GetApplicationGroupClaimsInternal(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			flag = true;
			return applicationGroupClaimsInternal;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701210936u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetApplicationGroupClaims failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetApplicationGroupClaims, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public IList<SecureStoreServiceClaim> GetApplicationTicketRedeemerClaims(Guid partitionId, string applicationId, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim);
			TargetApplication.ValidateApplicationId(applicationId, "applicationId");
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			IList<SecureStoreServiceClaim> applicationTicketRedeemerClaimsInternal = GetApplicationTicketRedeemerClaimsInternal(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			flag = true;
			return applicationTicketRedeemerClaimsInternal;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701211184u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetApplicationTicketRedeemerClaims failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetApplicationTicketRedeemerClaims, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public IList<TargetApplication> GetApplications(Guid partitionId, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim);
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			IList<TargetApplication> applicationsInternal = GetApplicationsInternal(partitionId, member: false, currentUserClaims, verifyAdminClaims);
			flag = true;
			return applicationsInternal;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701211189u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetApplications failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetApplications, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, null, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public void GetAuditInfo(out int purgeAuditDays, out bool enable)
	{
		SecureStoreConfig configInternal = GetConfigInternal();
		if (configInternal == null)
		{
			string message = Resources.ResourceManager.GetString("Config_UableToReadConfig");
			throw new SecureStoreServiceException(message);
		}
		purgeAuditDays = configInternal.PurgeAuditDays;
		enable = configInternal.EnableAudit;
	}

	public IList<TargetApplication> GetUserApplications(Guid partitionId)
	{
		bool flag = false;
		string info = null;
		bool verifyAdminClaims = false;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		SecureStoreServiceClaim identityClaim = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim);
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			IList<TargetApplication> applicationsInternal = GetApplicationsInternal(partitionId, member: true, currentUserClaims, verifyAdminClaims);
			flag = true;
			return applicationsInternal;
		}
		catch (Exception ex)
		{
			if (!SecureStoreServiceException.IsUserConfigError(ex))
			{
				ULSEvent.eventSECURESTORE_GET_APPLICATIONS_FAILED.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Message);
			}
			ULS.SendTraceTag(1701211191u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetUserApplications failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.GetApplications, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, null, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public IList<TargetApplication> GetSystemApplications(Guid partitionId)
	{
		bool flag = false;
		string info = null;
		bool verifyAdminClaims = true;
		IList<SecureStoreServiceClaim> list = null;
		SecureStoreServiceClaim claim = null;
		try
		{
			if (!ClaimsManager.CurrentUserIsSystemAccount())
			{
				return new List<TargetApplication>();
			}
			list = new List<SecureStoreServiceClaim>();
			list.Add(SecureStoreServiceClaim.SystemClaim);
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			IList<TargetApplication> applicationsInternal = GetApplicationsInternal(partitionId, member: false, list, verifyAdminClaims);
			flag = true;
			return applicationsInternal;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6100494u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "GetSystemApplications failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			AuditManager.AuditProvider.InsertAudit(claim, AuditAction.AuditActionType.GetApplications, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, null, partitionId, null, info, "ActionSubType:GetSystemApplications", null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	public void SetAuditInfo(int purgeAuditDays, bool enable)
	{
		SetConfigInternal(purgeAuditDays, enable);
	}

	public void UpdateApplication(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, bool verifyAdminClaims)
	{
		bool flag = false;
		string info = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		try
		{
			ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
			if (application == null)
			{
				throw new FaultException<ArgumentNullException>(new ArgumentNullException("application"));
			}
			application.Validate();
			if (applicationFields == null)
			{
				throw new FaultException<ArgumentNullException>(new ArgumentNullException("applicationFields"));
			}
			ValidateApplicationFields(applicationFields);
			ValidateApplicationClaims(application, applicationClaims);
			secureStoreServiceApplication.CredentialsManager.ValidateMasterkey();
			UpdateApplicationInternal(partitionId, application, applicationFields, applicationClaims, currentUserClaims, verifyAdminClaims);
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701210933u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "UpdateApplication failed with the following exception: {0}", ex);
			info = ex.Message;
			throw;
		}
		finally
		{
			string applicationId = null;
			if (application != null)
			{
				applicationId = application.ApplicationId;
			}
			AuditManager.AuditProvider.InsertAudit(identityClaim, AuditAction.AuditActionType.UpdateApplication, flag ? AuditAction.AuditResult.AuditSuccess : AuditAction.AuditResult.AuditFailed, applicationId, partitionId, null, info, null, null, null, null, CurrentSqlSessionWrapper, ((SPPersistedObject)secureStoreServiceApplication).Name);
		}
	}

	internal static void CreateAdminClaim(out IList<SecureStoreServiceClaim> administratorClaims, SecureStoreServiceClaim identityClaim)
	{
		administratorClaims = new List<SecureStoreServiceClaim>(1);
		administratorClaims.Add(identityClaim);
	}

	internal static List<SecureStoreServiceClaim> GetAdminClaims(SqlDataReader reader)
	{
		List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>();
		while (reader.Read())
		{
			string fieldValue = DbHelper.GetFieldValue<string>(reader, "ClaimType");
			string fieldValue2 = DbHelper.GetFieldValue<string>(reader, "ClaimIssuer");
			string fieldValue3 = DbHelper.GetFieldValue<string>(reader, "ClaimValue");
			list.Add(new SecureStoreServiceClaim(fieldValue, fieldValue2, fieldValue3));
		}
		return list;
	}

	internal static string GetApplicationIdClaimsPrefix(string applicationId, Guid partitionId)
	{
		StringBuilder stringBuilder = new StringBuilder(applicationId.Length + 33);
		stringBuilder.AppendFormat("{0}{1}{2}", applicationId, ":", partitionId.ToString("N", CultureInfo.InvariantCulture));
		return stringBuilder.ToString();
	}

	internal static List<SecureStoreServiceClaim> GetGroupClaims(ISecureStoreCryptoProvider cryptoProvider, byte[] secureKey, SqlDataReader reader, string hashPrefix)
	{
		List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>();
		while (reader.Read())
		{
			string fieldValue = DbHelper.GetFieldValue<string>(reader, "ClaimType");
			string fieldValue2 = DbHelper.GetFieldValue<string>(reader, "ClaimIssuer");
			string fieldValue3 = DbHelper.GetFieldValue<string>(reader, "ClaimValue");
			byte[] fieldValue4 = DbHelper.GetFieldValue<byte[]>(reader, "ClaimValueHash");
			SecureStoreServiceClaim secureStoreServiceClaim = new SecureStoreServiceClaim(fieldValue, fieldValue2, fieldValue3);
			if (fieldValue4 == null || !SecureStoreServiceClaim.ValidateEncryptedClaimHash(cryptoProvider, secureKey, secureStoreServiceClaim, fieldValue4, hashPrefix))
			{
				ULS.SendTraceTag(1701211704u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Validation of group claim hash failed for claim: type={0}, value={1}, issuer={2}, HashPrefix={3}", fieldValue, fieldValue3, fieldValue2, hashPrefix);
				throw new SecureStoreServiceException(Resources.ResourceManager.GetString("Sss_GroupClaimHashValidationFailed")).GetFaultException();
			}
			list.Add(secureStoreServiceClaim);
		}
		return list;
	}

	internal static List<SecureStoreServiceClaim> GetTicketClaims(ISecureStoreCryptoProvider cryptoProvider, byte[] secureKey, SqlDataReader reader, string hashPrefix)
	{
		List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>();
		while (reader.Read())
		{
			string fieldValue = DbHelper.GetFieldValue<string>(reader, "ClaimType");
			string fieldValue2 = DbHelper.GetFieldValue<string>(reader, "ClaimIssuer");
			string fieldValue3 = DbHelper.GetFieldValue<string>(reader, "ClaimValue");
			byte[] fieldValue4 = DbHelper.GetFieldValue<byte[]>(reader, "ClaimValueHash");
			SecureStoreServiceClaim secureStoreServiceClaim = new SecureStoreServiceClaim(fieldValue, fieldValue2, fieldValue3);
			if (fieldValue4 == null || !SecureStoreServiceClaim.ValidateEncryptedClaimHash(cryptoProvider, secureKey, secureStoreServiceClaim, fieldValue4, hashPrefix))
			{
				ULS.SendTraceTag(1701211705u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Validation of ticket redeemer claim hash failed for claim: type={0}, value={1}, issuer={2}, HashPrefix={3}", fieldValue, fieldValue3, fieldValue2, hashPrefix);
				throw new SecureStoreServiceException(Resources.ResourceManager.GetString("Sss_TicketRedeemerClaimHashValidationFailed")).GetFaultException();
			}
			list.Add(secureStoreServiceClaim);
		}
		return list;
	}

	internal static bool IsGroupApplication(TargetApplicationType applicationType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if ((applicationType & 1) != 0)
		{
			result = true;
		}
		return result;
	}

	private static TargetApplication ReadApplication(SqlDataReader reader)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		TargetApplication result = null;
		if (reader != null)
		{
			string fieldValue = DbHelper.GetFieldValue<string>(reader, "ApplicationName");
			string fieldValue2 = DbHelper.GetFieldValue<string>(reader, "FriendlyName");
			string fieldValue3 = DbHelper.GetFieldValue<string>(reader, "ContactEmail");
			int fieldValue4 = DbHelper.GetFieldValue<int>(reader, "TicketTimeout");
			string fieldValue5 = DbHelper.GetFieldValue<string>(reader, "CredentialManagementUrl");
			int fieldValue6 = DbHelper.GetFieldValue<byte>(reader, "ApplicationType");
			TargetApplicationType type = TargetApplicationTypeConverter.FromInt(fieldValue6);
			Uri credentialManagementUrl = null;
			if (fieldValue5 != null)
			{
				try
				{
					credentialManagementUrl = new Uri(fieldValue5, UriKind.RelativeOrAbsolute);
				}
				catch (UriFormatException ex)
				{
					ULS.SendTraceTag(1701211702u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, ex.ToString());
				}
			}
			try
			{
				result = new TargetApplication(fieldValue, fieldValue2, fieldValue3, fieldValue4, type, credentialManagementUrl);
			}
			catch (ArgumentException ex2)
			{
				ULS.SendTraceTag(1701211703u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, ex2.ToString());
				throw new SecureStoreServiceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_GenericError")), ex2).GetFaultException();
			}
		}
		return result;
	}

	private static IList<TargetApplicationField> ReadApplicationFields(SqlDataReader reader)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		List<TargetApplicationField> list = new List<TargetApplicationField>();
		while (reader.Read())
		{
			string fieldValue = DbHelper.GetFieldValue<string>(reader, "FieldName");
			bool fieldValue2 = DbHelper.GetFieldValue<bool>(reader, "IsMasked");
			int fieldValue3 = DbHelper.GetFieldValue<int>(reader, "CredentialType");
			list.Add(new TargetApplicationField(fieldValue, fieldValue2, SecureStoreCredentialTypeConverter.FromInt(fieldValue3)));
		}
		return list;
	}

	private static void ValidateApplicationClaims(TargetApplication application, TargetApplicationClaims applicationClaims)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (applicationClaims == null)
		{
			ULS.SendTraceTag(1701211952u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Invalid application claim. Application id : " + application.ApplicationId);
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("applicationClaims"));
		}
		if (applicationClaims.AdministratorClaims == null || applicationClaims.AdministratorClaims.Count == 0)
		{
			ULS.SendTraceTag(1701211953u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Invalid application administrator claim. Application id : " + application.ApplicationId);
			throw new FaultException<ArgumentException>(new ArgumentException(Resources.ResourceManager.GetString("Sss_AdministratorClaimsNullError"), "applicationClaims"));
		}
		if (IsGroupApplication(application.Type) && (applicationClaims.GroupClaims == null || applicationClaims.GroupClaims.Count == 0))
		{
			ULS.SendTraceTag(1701211954u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Invalid application group claim. Application id : " + application.ApplicationId);
			throw new FaultException<ArgumentException>(new ArgumentException(Resources.ResourceManager.GetString("Sss_GroupClaimsNullError"), "applicationClaims"));
		}
		if (application.IsTicketingEnabled() && (applicationClaims.TicketRedeemerClaims == null || applicationClaims.TicketRedeemerClaims.Count == 0))
		{
			ULS.SendTraceTag(1701211955u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Invalid application ticket redeemer claim. Application id : " + application.ApplicationId);
			throw new FaultException<ArgumentException>(new ArgumentException(Resources.ResourceManager.GetString("Sss_TicketRedeemerClaimsNullError"), "applicationClaims"));
		}
	}

	private static void ValidateApplicationFields(IList<TargetApplicationField> applicationFields)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected I4, but got Unknown
		if (applicationFields.Count < TargetApplicationField.MinApplicationFieldCount || applicationFields.Count > TargetApplicationField.MaxApplicationFieldCount)
		{
			throw new FaultException<ArgumentOutOfRangeException>(new ArgumentOutOfRangeException("applicationFields"));
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		foreach (TargetApplicationField applicationField in applicationFields)
		{
			SecureStoreCredentialType credentialType = applicationField.CredentialType;
			switch (credentialType - 5)
			{
			case 0:
				flag = true;
				break;
			case 1:
				flag2 = true;
				break;
			case 2:
				flag3 = true;
				break;
			case 3:
				flag4 = true;
				break;
			}
		}
		if (flag != flag2)
		{
			string message = (flag ? Resources.ResourceManager.GetString("Sss_ApplicationFieldsValidationFailedNoWindowsPassword") : Resources.ResourceManager.GetString("Sss_ApplicationFieldsValidationFailedNoWindowsUserName"));
			throw new SecureStoreServiceException(message).GetFaultException();
		}
		if (flag4 && !flag3)
		{
			string message2 = Resources.ResourceManager.GetString("Sss_ApplicationFieldsValidationFailedNoCertificate");
			throw new SecureStoreServiceException(message2).GetFaultException();
		}
	}

	private void CreateApplicationInternal(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, int maxTargetAppsPerPartition)
	{
		try
		{
			SecureStoreServiceState state = secureStoreServiceApplication.GetState();
			if (state.Status != StateStatus.Ready)
			{
				string errorMessage = DbErrorCode.GetErrorMessage(-2140991483, application.ApplicationId);
				throw new SecureStoreServiceException(errorMessage).GetFaultException();
			}
			for (int i = 0; i < 2; i++)
			{
				byte[] masterSecret = secureStoreServiceApplication.CredentialsManager.GetMasterSecret();
				byte[] masterSecretChecksum = secureStoreServiceApplication.CredentialsManager.GetMasterSecretChecksum();
				using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetCreateApplicationCommad(partitionId, application, applicationFields, applicationClaims, secureStoreServiceApplication.CredentialsManager.SecureStoreCryptoProvider, masterSecretChecksum, masterSecret, maxTargetAppsPerPartition);
				CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
				Helper.ValidateEncryptionStatusReturnValue(sPSqlCommand, "CreateApplication");
				if (i == 0 && sPSqlCommand.ReturnValueParam != null && sPSqlCommand.ReturnValue == -2140995571)
				{
					secureStoreServiceApplication.CredentialsManager.RefreshMasterKey();
					continue;
				}
				Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, application.ApplicationId);
				break;
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, application.ApplicationId);
		}
	}

	private void DeleteApplicationInternal(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetDeleteApplicationCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, applicationId);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, applicationId);
		}
	}

	private IList<SecureStoreServiceClaim> GetApplicationAdministratorClaimsInternal(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		List<SecureStoreServiceClaim> result = null;
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetApplicationAdminClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			using SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default);
			if (sqlDataReader != null)
			{
				result = GetAdminClaims(sqlDataReader);
			}
			else
			{
				ULS.SendTraceTag(1701211449u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unable to read admin claims for applicaltion :" + partitionId.ToString() + " : " + applicationId);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, applicationId);
		}
		return result;
	}

	private TargetApplicationClaims GetApplicationClaimsInternal(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		TargetApplicationClaims result = null;
		TargetApplication targetApplication = TryGetApplication(partitionId, applicationId, userApplication: false, verifyAdminClaims: false);
		if (targetApplication != null)
		{
			applicationId = targetApplication.Name;
		}
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetApplicationClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			bool flag = false;
			using (SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default))
			{
				if (sqlDataReader != null && sqlDataReader.HasRows)
				{
					List<SecureStoreServiceClaim> list = null;
					List<SecureStoreServiceClaim> groupClaims = null;
					List<SecureStoreServiceClaim> ticketRedeemerClaims = null;
					list = GetAdminClaims(sqlDataReader);
					string applicationIdClaimsPrefix = GetApplicationIdClaimsPrefix(applicationId, partitionId);
					if (sqlDataReader.NextResult() && sqlDataReader.HasRows)
					{
						groupClaims = GetGroupClaims(secureStoreServiceApplication.CredentialsManager.SecureStoreCryptoProvider, secureStoreServiceApplication.CredentialsManager.GetMasterSecret(), sqlDataReader, applicationIdClaimsPrefix);
					}
					if (sqlDataReader.NextResult() && sqlDataReader.HasRows)
					{
						ticketRedeemerClaims = GetTicketClaims(secureStoreServiceApplication.CredentialsManager.SecureStoreCryptoProvider, secureStoreServiceApplication.CredentialsManager.GetMasterSecret(), sqlDataReader, applicationIdClaimsPrefix);
					}
					result = new TargetApplicationClaims(list, groupClaims, ticketRedeemerClaims);
				}
				else
				{
					flag = true;
					ULS.SendTraceTag(1701211445u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unable to read application claims for applicaltion :" + partitionId.ToString() + " : " + applicationId);
				}
			}
			if (flag)
			{
				Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, applicationId);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, applicationId);
		}
		return result;
	}

	private IList<TargetApplicationField> GetApplicationFieldsInternal(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims)
	{
		IList<TargetApplicationField> list = null;
		SPSqlCommand applicationFields = CurrentSqlSessionWrapper.DatabaseProvider.GetApplicationFields(partitionId, applicationId, currentUserClaims, userApplication, verifyAdminClaims);
		try
		{
			using (SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, applicationFields, CommandBehavior.Default))
			{
				if (sqlDataReader != null && sqlDataReader.HasRows)
				{
					list = ReadApplicationFields(sqlDataReader);
				}
			}
			if (list == null || list.Count == 0)
			{
				Helper.ValidateSqlReturnValue(applicationFields, applicationFields.ReturnValueParam, null, applicationId);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, applicationId);
		}
		finally
		{
			applicationFields.Dispose();
		}
		return list;
	}

	private IList<SecureStoreServiceClaim> GetApplicationGroupClaimsInternal(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		TargetApplication targetApplication = TryGetApplication(partitionId, applicationId, userApplication: false, verifyAdminClaims: false);
		if (targetApplication != null)
		{
			applicationId = targetApplication.Name;
		}
		List<SecureStoreServiceClaim> result = null;
		string applicationIdClaimsPrefix = GetApplicationIdClaimsPrefix(applicationId, partitionId);
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetApplicationGroupClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			using SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default);
			if (sqlDataReader != null)
			{
				result = GetGroupClaims(secureStoreServiceApplication.CredentialsManager.SecureStoreCryptoProvider, secureStoreServiceApplication.CredentialsManager.GetMasterSecret(), sqlDataReader, applicationIdClaimsPrefix);
			}
			else
			{
				ULS.SendTraceTag(1701211447u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Unable to read group claims for applicaltion :" + partitionId.ToString() + " : " + applicationId);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, applicationId);
		}
		return result;
	}

	private TargetApplication GetApplicationInternal(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims)
	{
		TargetApplication targetApplication = null;
		SPSqlCommand applicationCommad = CurrentSqlSessionWrapper.DatabaseProvider.GetApplicationCommad(partitionId, applicationId, currentUserClaims, userApplication, verifyAdminClaims);
		try
		{
			using (SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, applicationCommad, CommandBehavior.Default))
			{
				if (sqlDataReader != null && sqlDataReader.Read())
				{
					targetApplication = ReadApplication(sqlDataReader);
				}
			}
			if (targetApplication == null)
			{
				Helper.ValidateSqlReturnValue(applicationCommad, applicationCommad.ReturnValueParam, null, applicationId);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, applicationId);
		}
		finally
		{
			applicationCommad.Dispose();
		}
		return targetApplication;
	}

	private IList<SecureStoreServiceClaim> GetApplicationTicketRedeemerClaimsInternal(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		TargetApplication.ValidateApplicationId(applicationId, "applicationId");
		TargetApplication targetApplication = TryGetApplication(partitionId, applicationId, userApplication: false, verifyAdminClaims: false);
		if (targetApplication != null)
		{
			applicationId = targetApplication.Name;
		}
		List<SecureStoreServiceClaim> result = null;
		string applicationIdClaimsPrefix = GetApplicationIdClaimsPrefix(applicationId, partitionId);
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetApplicationTicketClaimsCommad(partitionId, applicationId, currentUserClaims, verifyAdminClaims);
			using SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default);
			if (sqlDataReader != null)
			{
				result = GetTicketClaims(secureStoreServiceApplication.CredentialsManager.SecureStoreCryptoProvider, secureStoreServiceApplication.CredentialsManager.GetMasterSecret(), sqlDataReader, applicationIdClaimsPrefix);
			}
			else
			{
				ULS.SendTraceTag(1701211697u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unable to read ticket redeemer claims for applicaltion :" + partitionId.ToString() + " : " + applicationId);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, applicationId);
		}
		return result;
	}

	private IList<TargetApplication> GetApplicationsInternal(Guid partitionId, bool member, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		List<TargetApplication> list = new List<TargetApplication>();
		SqlCommand sqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetApplicationsForPartitionCommad(partitionId, currentUserClaims, verifyAdminClaims, member);
		try
		{
			using SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sqlCommand, CommandBehavior.Default);
			if (sqlDataReader != null)
			{
				while (sqlDataReader.Read())
				{
					TargetApplication targetApplication = ReadApplication(sqlDataReader);
					if (targetApplication != null)
					{
						list.Add(targetApplication);
					}
				}
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex);
		}
		finally
		{
			sqlCommand.Dispose();
		}
		return list;
	}

	private SecureStoreConfig GetConfigInternal()
	{
		SecureStoreConfig result = null;
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetReadConfigCommand();
			using (SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(null, sPSqlCommand, CommandBehavior.Default))
			{
				if (sqlDataReader != null && sqlDataReader.Read())
				{
					int fieldValue = DbHelper.GetFieldValue<int>(sqlDataReader, "PurgeAuditDays");
					bool fieldValue2 = DbHelper.GetFieldValue<bool>(sqlDataReader, "EnableAudit");
					result = new SecureStoreConfig(fieldValue, fieldValue2);
				}
			}
			Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, string.Empty);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, Guid.Empty, string.Empty);
		}
		return result;
	}

	private void SetConfigInternal(int purgeAuditDays, bool enableAudit)
	{
		try
		{
			SecureStoreConfig config = new SecureStoreConfig(purgeAuditDays, enableAudit);
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetSetConfigCommand(config);
			CurrentSqlSessionWrapper.ExecuteNonQuery(null, sPSqlCommand);
			Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, string.Empty);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, Guid.Empty, string.Empty);
		}
	}

	private bool UpdateAndStoreApplication(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		byte[] reencryptedData = null;
		byte[] keyChecksum = null;
		if (application.IsGroup)
		{
			secureStoreServiceApplication.CredentialsManager.GetReencryptedGroupCredentials(partitionId, application.Name, applicationClaims.GroupClaims, application.IsRestricted, out reencryptedData, out keyChecksum);
		}
		try
		{
			SecureStoreServiceState state = secureStoreServiceApplication.GetState();
			if (state.Status != StateStatus.Ready)
			{
				string errorMessage = DbErrorCode.GetErrorMessage(-2140991483, application.ApplicationId);
				throw new SecureStoreServiceException(errorMessage).GetFaultException();
			}
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetUpdateApplicationCommad(partitionId, application, applicationFields, applicationClaims, reencryptedData, currentUserClaims, verifyAdminClaims, keyChecksum, secureStoreServiceApplication.CredentialsManager.SecureStoreCryptoProvider, secureStoreServiceApplication.CredentialsManager.GetMasterSecret());
			CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			Helper.ValidateEncryptionStatusReturnValue(sPSqlCommand, "UpdateApplication");
			if (sPSqlCommand.ReturnValueParam != null && sPSqlCommand.ReturnValue == -2140995571)
			{
				return false;
			}
			Helper.ValidateSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, null, application.ApplicationId);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, application.ApplicationId);
		}
		return true;
	}

	private void UpdateApplicationInternal(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		if (!UpdateAndStoreApplication(partitionId, application, applicationFields, applicationClaims, currentUserClaims, verifyAdminClaims))
		{
			ULS.SendTraceTag(1701211441u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "UpdateApplicationInternal - Checksum verification failed before key refresh.");
			secureStoreServiceApplication.CredentialsManager.RefreshMasterKey();
			if (!UpdateAndStoreApplication(partitionId, application, applicationFields, applicationClaims, currentUserClaims, verifyAdminClaims))
			{
				ULS.SendTraceTag(1701211442u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SetCredentialsInternal - Checksum verification failed after key refresh.");
				string message = Resources.ResourceManager.GetString("Cred_KeyNotFound");
				throw new SecureStoreServiceException(message).GetFaultException();
			}
		}
	}

	private TargetApplication TryGetApplication(Guid partitionId, string applicationId, bool userApplication, bool verifyAdminClaims)
	{
		TargetApplication result = null;
		try
		{
			result = GetApplication(partitionId, applicationId, userApplication, verifyAdminClaims);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2408542u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "TryGetApplication failed - " + ex.ToString());
		}
		return result;
	}
}

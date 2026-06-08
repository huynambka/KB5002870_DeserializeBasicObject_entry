using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Management;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class DBReader
{
	private static SPClaimProviderManager claimProviderManager;

	private IList<SecureStoreServiceClaim> adminClaims;

	private string connectionString;

	private string ssoMachineName;

	private IList<SecureStoreServiceClaim> ticketRedeemerClaims;

	private int ticketTimeout;

	private static SPClaimProviderManager ClaimProviderManager
	{
		get
		{
			if ((SPPersistedObject)(object)claimProviderManager == (SPPersistedObject)null)
			{
				claimProviderManager = SPClaimProviderManager.Local;
			}
			return claimProviderManager;
		}
	}

	internal DBReader(string connection)
	{
		connectionString = connection;
	}

	internal static TargetApplicationType GetApplicationType(int appType, out bool isWindowsAppType)
	{
		isWindowsAppType = true;
		switch (appType)
		{
		case 0:
			isWindowsAppType = false;
			return (TargetApplicationType)2;
		case 1:
			isWindowsAppType = false;
			return (TargetApplicationType)3;
		case 2:
			return (TargetApplicationType)2;
		case 3:
			return (TargetApplicationType)3;
		case 4:
			isWindowsAppType = false;
			return (TargetApplicationType)5;
		case 5:
			return (TargetApplicationType)5;
		default:
			throw new ArgumentException("ApplicationType");
		}
	}

	internal SqlConnection GetConnection()
	{
		return new SqlConnection(connectionString);
	}

	internal void Initialize()
	{
		GetSsoConfig();
		adminClaims = PrepareAdministratorClaim();
		ticketRedeemerClaims = PrepareTicketRedeemerClaim();
	}

	internal TargetApplicationClaims PrepareApplicationClaims(TargetApplication application)
	{
		if (application.IsGroup)
		{
			return new TargetApplicationClaims(adminClaims, PrepareGroupClaim(application.ApplicationId), ticketRedeemerClaims);
		}
		return new TargetApplicationClaims(adminClaims, null, ticketRedeemerClaims);
	}

	internal TargetApplication ReadApplication(SqlDataReader reader, out string applicationId, out bool isWindowsAppType)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		TargetApplication targetApplication = null;
		applicationId = GetFieldValue<string>(reader, "Application");
		string fieldValue = GetFieldValue<string>(reader, "FriendlyName");
		int fieldValue2 = GetFieldValue<int>(reader, "Type");
		string fieldValue3 = GetFieldValue<string>(reader, "ContactEmail");
		TargetApplicationType applicationType = GetApplicationType(fieldValue2, out isWindowsAppType);
		Uri credentialManagementUrl = null;
		return new TargetApplication(applicationId, fieldValue, fieldValue3, ticketTimeout, applicationType, credentialManagementUrl);
	}

	internal IList<TargetApplicationField> ReadApplicationFields(string applicationId, bool isWindowsAppType)
	{
		List<TargetApplicationField> list = new List<TargetApplicationField>();
		using (SqlConnection sqlConnection = new SqlConnection(connectionString))
		{
			SqlCommand sprocCommandWithAppIDParameter = CommandBuilder.GetSprocCommandWithAppIDParameter("dbo.sso_RetrieveApplicationFields", applicationId, sqlConnection);
			try
			{
				sqlConnection.Open();
				SqlParameter paramReturn = CommandBuilder.SetReturnParameter(sprocCommandWithAppIDParameter.Parameters);
				using (SqlDataReader sqlDataReader = sprocCommandWithAppIDParameter.ExecuteReader())
				{
					while (sqlDataReader.Read())
					{
						if (!isWindowsAppType)
						{
							GetTargetApplicationField(sqlDataReader, "Field1Label", "MaskField1", list, (SecureStoreCredentialType)0);
							GetTargetApplicationField(sqlDataReader, "Field2Label", "MaskField2", list, (SecureStoreCredentialType)1);
						}
						else
						{
							GetTargetApplicationField(sqlDataReader, "Field1Label", "MaskField1", list, (SecureStoreCredentialType)5);
							GetTargetApplicationField(sqlDataReader, "Field2Label", "MaskField2", list, (SecureStoreCredentialType)6);
						}
						GetTargetApplicationField(sqlDataReader, "Field3Label", "MaskField3", list, (SecureStoreCredentialType)4);
						GetTargetApplicationField(sqlDataReader, "Field4Label", "MaskField4", list, (SecureStoreCredentialType)4);
						GetTargetApplicationField(sqlDataReader, "Field5Label", "MaskField5", list, (SecureStoreCredentialType)4);
					}
				}
				if (list.Count == 0)
				{
					Helper.ValidateSqlReturnValue(sprocCommandWithAppIDParameter, paramReturn, null, string.Empty);
				}
			}
			catch (SqlException ex)
			{
				throw new SecureStoreServiceException(Resources.GetResourceString("DatabaseReadError", connectionString, ex.Message), ex);
			}
			finally
			{
				sprocCommandWithAppIDParameter.Dispose();
			}
		}
		return list;
	}

	private static SecureStoreServiceClaim GetClaimFromSid(string sid)
	{
		SPClaim claim = ClaimProviderManager.ConvertIdentifierToClaim(sid, (SPIdentifierTypes)3);
		return new SecureStoreServiceClaim(claim);
	}

	private static SecureStoreServiceClaim GetClaimFromUsername(string name)
	{
		SPClaim claim = ClaimProviderManager.ConvertIdentifierToClaim(name, (SPIdentifierTypes)1);
		return new SecureStoreServiceClaim(claim);
	}

	private static T GetFieldValue<T>(DbDataReader reader, string fieldName)
	{
		object obj = reader[fieldName];
		if (obj != DBNull.Value)
		{
			return (T)obj;
		}
		return default(T);
	}

	private static void GetTargetApplicationField(SqlDataReader reader, string fieldName, string maskName, IList<TargetApplicationField> fields, SecureStoreCredentialType type)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		string fieldValue = GetFieldValue<string>(reader, fieldName);
		if (fieldValue != null)
		{
			bool fieldValue2 = GetFieldValue<bool>(reader, maskName);
			fields.Add(new TargetApplicationField(fieldValue, fieldValue2, type));
		}
	}

	private static IList<SecureStoreServiceClaim> PrepareAdministratorClaim()
	{
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>(1);
		list.Add(GetClaimFromUsername(current.Name));
		return list;
	}

	private void GetSsoConfig()
	{
		ticketTimeout = 2;
		using SqlConnection sqlConnection = new SqlConnection(connectionString);
		SqlCommand sprocCommandForFetchingTicketTimeout = CommandBuilder.GetSprocCommandForFetchingTicketTimeout(sqlConnection);
		try
		{
			sqlConnection.Open();
			sprocCommandForFetchingTicketTimeout.ExecuteNonQuery();
			ticketTimeout = (int)sprocCommandForFetchingTicketTimeout.Parameters["@TicketTimeOutMin"].Value;
			ssoMachineName = (string)sprocCommandForFetchingTicketTimeout.Parameters["@SecretServer"].Value;
		}
		catch (SqlException ex)
		{
			throw new SecureStoreServiceException(Resources.GetResourceString("DatabaseReadError", connectionString, ex.Message), ex);
		}
		finally
		{
			sprocCommandForFetchingTicketTimeout.Dispose();
		}
	}

	private IList<SecureStoreServiceClaim> PrepareGroupClaim(string applicationId)
	{
		string text = ReadGroupId(applicationId);
		if (text != null)
		{
			List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>(1);
			list.Add(GetClaimFromSid(text));
			return list;
		}
		return null;
	}

	private IList<SecureStoreServiceClaim> PrepareTicketRedeemerClaim()
	{
		string text = null;
		try
		{
			ManagementObject managementObject = Utility.GetManagementObject(ssoMachineName, "root\\cimv2", "Win32_Service.Name='SSOSrv'");
			text = (string)managementObject["StartName"];
			List<SecureStoreServiceClaim> list = new List<SecureStoreServiceClaim>(1);
			list.Add(GetClaimFromUsername(text));
			return list;
		}
		catch (Exception ex)
		{
			throw new SecureStoreServiceException(Resources.GetResourceString("TicketRedeemerAccountError", ssoMachineName, ex.Message));
		}
	}

	private string ReadGroupId(string applicationId)
	{
		string result = null;
		using SqlConnection sqlConnection = new SqlConnection(connectionString);
		SqlCommand sprocCommandWithAppIDParameter = CommandBuilder.GetSprocCommandWithAppIDParameter("dbo.sso_RetrieveGroupApplicationGroup", applicationId, sqlConnection);
		try
		{
			sqlConnection.Open();
			SqlParameter paramReturn = CommandBuilder.SetReturnParameter(sprocCommandWithAppIDParameter.Parameters);
			using (SqlDataReader sqlDataReader = sprocCommandWithAppIDParameter.ExecuteReader())
			{
				while (sqlDataReader.Read())
				{
					result = GetFieldValue<string>(sqlDataReader, "UserID");
				}
			}
			Helper.ValidateSqlReturnValue(sprocCommandWithAppIDParameter, paramReturn, null, string.Empty);
			return result;
		}
		catch (SqlException ex)
		{
			throw new SecureStoreServiceException(Resources.GetResourceString("DatabaseReadError", connectionString, ex.Message), ex);
		}
		finally
		{
			sprocCommandWithAppIDParameter.Dispose();
		}
	}
}

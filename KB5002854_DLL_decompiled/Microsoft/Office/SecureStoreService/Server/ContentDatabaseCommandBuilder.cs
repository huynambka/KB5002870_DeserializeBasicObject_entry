using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.SecureStoreService.Server;

internal class ContentDatabaseCommandBuilder
{
	private const string SprocNameSetChangeKeyStatus = "sss.proc_sss_SetChangeKeyStatus";

	private const string SprocNameGetMasterSecretKey = "sss.proc_sss_GetMasterSecretKey";

	private const string SprocNameSetMasterSecretKey = "sss.proc_sss_SetMasterSecretKey";

	private const string SprocNamePrepareSecondaryTables = "sss.proc_sss_PrepareSecondaryTables";

	private const string SprocNamePublishSecondaryTables = "sss.proc_sss_PublishSecondaryTables";

	private const string SprocNamePublishPublicKey = "sss.proc_sss_PublishPublicKey";

	private const string SprocNameGetServersKeyState = "sss.proc_sss_GetServersKeyState";

	private const string SprocNameUpdateServersKeyState = "sss.proc_sss_UpdateServersKeyState";

	private const string SprocNameReserveKeyChangeToken = "sss.proc_sss_ReserveKeyChangeToken";

	private const string SprocNameValidateKeyChangeToken = "sss.proc_sss_ValidateKeyChangeToken";

	private const string SprocNamePurgeKeyChangeToken = "sss.proc_sss_PurgeKeyChangeToken";

	private const string SprocNameGetTemporaryMasterSecretKey = "sss.proc_sss_GetTemporaryMasterSecretKey";

	private const string SprocNameSetTemporaryMasterSecretKey = "sss.proc_sss_SetTemporaryMasterSecretKey";

	private const string SprocNamePublishTemporaryPublicKey = "sss.proc_sss_PublishTemporaryPublicKey";

	private const string SprocNameGetTemporaryServersKeyState = "sss.proc_sss_GetTemporaryServersKeyState";

	private const string SprocNameUpdateTemporaryServersKeyState = "sss.proc_sss_UpdateTemporaryServersKeyState";

	private static readonly string MachineName = Environment.MachineName;

	public static SPSqlCommand GetCreateApplicationCommad(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, ISecureStoreCryptoProvider cryptoProvider, byte[] checksum, byte[] secureKey, int maxTargetApplicationsPerTenant)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected I4, but got Unknown
		string groupClaims = string.Empty;
		string applicationIdClaimsPrefix = TargetApplicationManager.GetApplicationIdClaimsPrefix(application.ApplicationId, partitionId);
		if (TargetApplicationManager.IsGroupApplication(application.Type))
		{
			groupClaims = GetClaimsXmlForSql(applicationClaims.GroupClaims, ignoreClaimValue: false, addEncryptedHash: true, cryptoProvider, secureKey, applicationIdClaimsPrefix);
		}
		string ticketRedeemClaims = string.Empty;
		if (application.IsTicketingEnabled())
		{
			ticketRedeemClaims = GetClaimsXmlForSql(applicationClaims.TicketRedeemerClaims, ignoreClaimValue: false, addEncryptedHash: true, cryptoProvider, secureKey, applicationIdClaimsPrefix);
		}
		return SPStoredProceduresSSContentDB.proc_sss_CreateApplication(application.ApplicationId, application.FriendlyName, partitionId, maxTargetApplicationsPerTenant, (int)application.Type, application.IsTicketingEnabled() ? new int?(application.TicketTimeout) : ((int?)null), application.ContactEmail, (application.CredentialManagementUrl != null) ? application.CredentialManagementUrl.ToString() : null, GetApplicationFieldsXmlForSql(applicationFields), GetClaimsXmlForSql(applicationClaims.AdministratorClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null), groupClaims, ticketRedeemClaims, checksum);
	}

	public static SPSqlCommand GetUpdateApplicationCommad(Guid partitionId, TargetApplication application, IList<TargetApplicationField> applicationFields, TargetApplicationClaims applicationClaims, byte[] credentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, byte[] checksum, ISecureStoreCryptoProvider cryptoProvider, byte[] secureKey)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected I4, but got Unknown
		string credentialManagementUrl = null;
		if (application.CredentialManagementUrl != null)
		{
			credentialManagementUrl = application.CredentialManagementUrl.ToString();
		}
		string groupClaims = string.Empty;
		string applicationIdClaimsPrefix = TargetApplicationManager.GetApplicationIdClaimsPrefix(application.ApplicationId, partitionId);
		if (TargetApplicationManager.IsGroupApplication(application.Type))
		{
			groupClaims = GetClaimsXmlForSql(applicationClaims.GroupClaims, ignoreClaimValue: false, addEncryptedHash: true, cryptoProvider, secureKey, applicationIdClaimsPrefix);
		}
		string ticketRedeemClaims = string.Empty;
		if (application.IsTicketingEnabled())
		{
			ticketRedeemClaims = GetClaimsXmlForSql(applicationClaims.TicketRedeemerClaims, ignoreClaimValue: false, addEncryptedHash: true, cryptoProvider, secureKey, applicationIdClaimsPrefix);
		}
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_UpdateApplication(application.ApplicationId, application.FriendlyName, partitionId2, (int)application.Type, application.IsTicketingEnabled() ? new int?(application.TicketTimeout) : ((int?)null), application.ContactEmail, credentialManagementUrl, GetApplicationFieldsXmlForSql(applicationFields), GetClaimsXmlForSql(applicationClaims.AdministratorClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null), groupClaims, ticketRedeemClaims, credentials, verifyAdminClaims ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, verifyAdminClaims, checksum);
	}

	public static SPSqlCommand GetDeleteApplicationCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_DeleteApplication(applicationId, partitionId2, verifyAdminClaims ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, verifyAdminClaims);
	}

	public static SPSqlCommand GetApplicationClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_GetApplicationClaims(applicationId, partitionId2, verifyAdminClaims ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, verifyAdminClaims);
	}

	public static SPSqlCommand GetApplicationGroupClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_GetApplicationGroupClaims(applicationId, partitionId2, verifyAdminClaims ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, verifyAdminClaims);
	}

	public static SPSqlCommand GetApplicationAdminClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_GetApplicationAdminClaims(applicationId, partitionId2, verifyAdminClaims ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, verifyAdminClaims);
	}

	public static SPSqlCommand GetApplicationTicketClaimsCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_GetApplicationTicketClaims(applicationId, partitionId2, verifyAdminClaims ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, verifyAdminClaims);
	}

	public static SPSqlCommand GetApplicationCommad(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims)
	{
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_GetApplicationInfo(applicationId, partitionId2, (verifyAdminClaims || userApplication) ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, userApplication, verifyAdminClaims);
	}

	public static SPSqlCommand GetApplicationsForPartitionCommad(Guid partitionId, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, bool member)
	{
		if (member)
		{
			return SPStoredProceduresSSContentDB.proc_sss_GetUserApplications(partitionId, (verifyAdminClaims || member) ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null);
		}
		return SPStoredProceduresSSContentDB.proc_sss_GetApplicationsInfoForPartition(partitionId, (verifyAdminClaims || member) ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, (!member) ? new bool?(verifyAdminClaims) : ((bool?)null));
	}

	public static SPSqlCommand GetApplicationFields(Guid partitionId, string applicationId, IList<SecureStoreServiceClaim> currentUserClaims, bool userApplication, bool verifyAdminClaims)
	{
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_GetApplicationFields(applicationId, partitionId2, (verifyAdminClaims || userApplication) ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, userApplication, verifyAdminClaims);
	}

	public static SPSqlCommand GetCredentialsSetCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, byte[] claimValue, byte[] credentials, bool isGroupCredentials, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims, byte[] checksum)
	{
		if (credentials == null)
		{
			throw new ArgumentNullException("credentials");
		}
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_SetCredentials(applicationId, partitionId2, claim?.ClaimType, claim?.ClaimIssuer, claim?.ClaimValue, (claim != null) ? claimValue : null, credentials, isGroupCredentials, verifyAdminClaims ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, verifyAdminClaims, checksum);
	}

	public static SPSqlCommand GetCredentialsGetCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim identifierClaim, byte[] claimValue, bool restricted, out SqlParameter paramCredentialManagementUrl)
	{
		SPSqlCommand sPSqlCommand = null;
		if (restricted)
		{
			Guid? partitionId2 = partitionId;
			return SPStoredProceduresSSContentDB.proc_sss_GetRestrictedCredentials(applicationId, partitionId2, identifierClaim?.ClaimType, identifierClaim?.ClaimIssuer, identifierClaim?.ClaimValue, (identifierClaim != null) ? claimValue : null, MachineName, out paramCredentialManagementUrl);
		}
		Guid? partitionId3 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_GetCredentials(applicationId, partitionId3, identifierClaim?.ClaimType, identifierClaim?.ClaimIssuer, identifierClaim?.ClaimValue, (identifierClaim != null) ? claimValue : null, MachineName, out paramCredentialManagementUrl);
	}

	public static SPSqlCommand GetDeleteUserCredentialsCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim claim, byte[] claimValue, IList<SecureStoreServiceClaim> currentUserClaims, bool verifyAdminClaims)
	{
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_DeleteUserCredentials(applicationId, partitionId2, claim.ClaimType, claim.ClaimIssuer, claim.ClaimValue, claimValue, verifyAdminClaims ? GetClaimsXmlForSql(currentUserClaims, ignoreClaimValue: false, addEncryptedHash: false, null, null, null) : null, verifyAdminClaims);
	}

	public static SPSqlCommand GetDeleteAllUserCredentialsCommand(Guid partitionId, SecureStoreServiceClaim claim, byte[] claimValue)
	{
		return SPStoredProceduresSSContentDB.proc_sss_DeleteAllUserCredentials(partitionId, claim.ClaimType, claim.ClaimIssuer, claim.ClaimValue, claimValue);
	}

	public static SPSqlCommand GetUserTicketCommand(Guid partitionId, byte[] ticket, SecureStoreServiceClaim identifierClaim, byte[] checksum)
	{
		Guid? guid = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_SetTicket(ticket, guid, Machine: MachineName, IdentityClaimType: identifierClaim.ClaimType, IdentityClaimIssuer: identifierClaim.ClaimIssuer, IdentityClaimValue: identifierClaim.ClaimValue, CheckSum: checksum);
	}

	public static SPSqlCommand GetCredentialsUsingTicketCommand(Guid partitionId, string applicationId, SecureStoreServiceClaim identifierClaim, byte[] claimValue, byte[] ticket)
	{
		Guid? partitionId2 = partitionId;
		return SPStoredProceduresSSContentDB.proc_sss_RedeemTicket(applicationId, partitionId2, identifierClaim?.ClaimType, identifierClaim?.ClaimIssuer, identifierClaim?.ClaimValue, (identifierClaim != null) ? claimValue : null, ticket, MachineName);
	}

	public static SqlParameter SetReturnParameter(SqlParameterCollection parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SqlParameter sqlParameter = new SqlParameter("Return", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		parameters.Add(sqlParameter);
		return sqlParameter;
	}

	public static SPSqlCommand GetInsertAuditItemCommad(SecureStoreServiceClaim claim, AuditAction.AuditActionType actionType, AuditAction.AuditResult actionResult, string applicationId, Guid? partitionId, Guid? subscriptionId, string info1, string info2, string info3, string info4, string info5)
	{
		return SPStoredProceduresSSContentDB.proc_sss_InsertAudit(claim?.ClaimType, claim?.ClaimValue, claim?.ClaimIssuer, (int)actionType, (int)actionResult, applicationId, partitionId, subscriptionId, info1, info2, info3, info4, info5, MachineName);
	}

	public static SPSqlCommand GetPurgeAuditCommand(int purgeAuditDays)
	{
		return SPStoredProceduresSSContentDB.proc_sss_DeleteAuditRecords(purgeAuditDays);
	}

	public static SPSqlCommand GetPurgeTicketCommand()
	{
		return SPStoredProceduresSSContentDB.proc_sss_PurgeTickets();
	}

	public static SPSqlCommand GetSetConfigCommand(SecureStoreConfig config, bool useTemporaryData = false)
	{
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		if (!SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "12/01/2017", "Ecosystem_SecureStoreService") && useTemporaryData)
		{
			return SPStoredProceduresSSContentDB.proc_sss_SetTemporaryConfig(config.PurgeAuditDays, config.EnableAudit);
		}
		return SPStoredProceduresSSContentDB.proc_sss_SetConfig(config.PurgeAuditDays, config.EnableAudit);
	}

	public static SPSqlCommand GetReadConfigCommand(bool useTemporaryData = false)
	{
		if (!SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "12/01/2017", "Ecosystem_SecureStoreService") && useTemporaryData)
		{
			return SPStoredProceduresSSContentDB.proc_sss_GetTemporaryConfig();
		}
		return SPStoredProceduresSSContentDB.proc_sss_GetConfig();
	}

	public static SPSqlCommand GetCreateConnectionSettingsCommand(Guid partitionId, ConnectionSettings connectionSettings)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (connectionSettings == null)
		{
			throw new ArgumentNullException("connectionSettings");
		}
		return SPStoredProceduresSSContentDB.proc_sss_CreateConnectionSettings(partitionId, connectionSettings.Name, connectionSettings.Description, Target: connectionSettings.Target, Type: ((object)connectionSettings.ConnectionSettingsType).ToString(), AuthenticationMode: connectionSettings.AuthenticationMode, SSOApplicationId: connectionSettings.SSOApplicationId, SSOProviderImplId: connectionSettings.SSOProviderImplId, ProxyTarget: connectionSettings.ProxyTarget, ProxySSOApplicationId: connectionSettings.ProxySSOApplicationId, ParentName: connectionSettings.ParentName, Properties: ConnectionSettingsManager.SerializeCustomSettings(connectionSettings.CustomSettings));
	}

	public static SPSqlCommand GetConnectionSettingsCommand(Guid partitionId, string name, bool includeCredentials, SecureStoreServiceClaim identifierClaim, byte[] claimValue, out SqlParameter paramCredentialManagementUrl, out SqlParameter paramTargetCredentialsFound, out SqlParameter paramProxyCredentialsFound)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentNullException("name");
		}
		return SPStoredProceduresSSContentDB.proc_sss_GetConnectionSettings(partitionId, name, includeCredentials, identifierClaim?.ClaimType, identifierClaim?.ClaimIssuer, identifierClaim?.ClaimValue, (identifierClaim != null) ? claimValue : null, MachineName, out paramCredentialManagementUrl, out paramTargetCredentialsFound, out paramProxyCredentialsFound);
	}

	public static SPSqlCommand GetChildConnectionSettingsCommand(Guid partitionId, string parentName)
	{
		if (string.IsNullOrWhiteSpace(parentName))
		{
			throw new ArgumentNullException("parentName");
		}
		return SPStoredProceduresSSContentDB.proc_sss_GetChildConnectionSettings(partitionId, parentName);
	}

	public static SPSqlCommand GetAllConnectionSettingsCommand(Guid partitionId, ConnectionSettingsType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SPStoredProceduresSSContentDB.proc_sss_GetAllConnectionSettings(partitionId, ((object)type).ToString());
	}

	public static SPSqlCommand GetUpdateConnectionSettingsCommand(Guid partitionId, ConnectionSettings connectionSettings)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (connectionSettings == null)
		{
			throw new ArgumentNullException("connectionSettings");
		}
		return SPStoredProceduresSSContentDB.proc_sss_UpdateConnectionSettings(partitionId, connectionSettings.Name, connectionSettings.Description, Target: connectionSettings.Target, Type: ((object)connectionSettings.ConnectionSettingsType).ToString(), AuthenticationMode: connectionSettings.AuthenticationMode, SSOApplicationId: connectionSettings.SSOApplicationId, SSOProviderImplId: connectionSettings.SSOProviderImplId, ProxyTarget: connectionSettings.ProxyTarget, ProxySSOApplicationId: connectionSettings.ProxySSOApplicationId, ParentName: connectionSettings.ParentName, Properties: ConnectionSettingsManager.SerializeCustomSettings(connectionSettings.CustomSettings));
	}

	public static SPSqlCommand GetDeleteConnectionSettingsCommand(Guid partitionId, string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentNullException("name");
		}
		return SPStoredProceduresSSContentDB.proc_sss_DeleteConnectionSettings(partitionId, name);
	}

	private static string GetApplicationFieldsXmlForSql(IList<TargetApplicationField> applicationFields)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlWriter xmlWriter = new XmlTextWriter(stringWriter);
		xmlWriter.WriteStartElement("Fields");
		int num = 0;
		foreach (TargetApplicationField applicationField in applicationFields)
		{
			xmlWriter.WriteStartElement("Field");
			xmlWriter.WriteAttributeString("id", num.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteAttributeString("ismasked", applicationField.IsMasked ? "1" : "0");
			xmlWriter.WriteAttributeString("name", applicationField.Name);
			xmlWriter.WriteAttributeString("credentialtype", SecureStoreCredentialTypeConverter.ToInt(applicationField.CredentialType).ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteEndElement();
			num++;
		}
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		return stringWriter.ToString();
	}

	private static string GetClaimsXmlForSql(IList<SecureStoreServiceClaim> claims, bool ignoreClaimValue, bool addEncryptedHash, ISecureStoreCryptoProvider cryptoProvider, byte[] secureKey, string hashPrefix)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlWriter xmlWriter = new XmlTextWriter(stringWriter);
		xmlWriter.WriteStartElement("Claims");
		if (claims != null)
		{
			foreach (SecureStoreServiceClaim claim in claims)
			{
				xmlWriter.WriteStartElement("Claim");
				if (claim.ClaimType == null || claim.ClaimType.Length > 2084)
				{
					throw new SecureStoreServiceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_ClaimTypeLengthOutofRange"))).GetFaultException();
				}
				xmlWriter.WriteAttributeString("claimType", claim.ClaimType);
				xmlWriter.WriteAttributeString("claimIssuer", claim.ClaimIssuer);
				if (!ignoreClaimValue)
				{
					if (!string.IsNullOrEmpty(claim.ClaimValue))
					{
						if (claim.ClaimValue.Length > 2048)
						{
							throw new SecureStoreServiceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_ClaimsValueTooLong"))).GetFaultException();
						}
						xmlWriter.WriteAttributeString("claimValue", claim.ClaimValue);
					}
					else
					{
						xmlWriter.WriteAttributeString("claimValue", "");
					}
				}
				else
				{
					xmlWriter.WriteAttributeString("claimValue", "");
				}
				if (addEncryptedHash)
				{
					xmlWriter.WriteAttributeString("claimHash", Convert.ToBase64String(claim.GetEncryptedHash(cryptoProvider, secureKey, hashPrefix)));
				}
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		return stringWriter.ToString();
	}

	public static SqlCommand GetSetChangeKeyStatusCommand(string keyId, string state, string message, string details)
	{
		ArgumentValidator.Validate(keyId, "keyId");
		ArgumentValidator.Validate(state, "state");
		ArgumentValidator.Validate(message, "message");
		SqlCommand sqlCommand = new SqlCommand("sss.proc_sss_SetChangeKeyStatus");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SetParameter(sqlCommand.Parameters, "@KeyId", keyId, SqlDbType.NVarChar);
		SetParameter(sqlCommand.Parameters, "@State", state, SqlDbType.NVarChar);
		SetParameter(sqlCommand.Parameters, "@Message", message, SqlDbType.NVarChar);
		SetParameter(sqlCommand.Parameters, "@Details", details, SqlDbType.NVarChar);
		return sqlCommand;
	}

	public static SqlCommand GetMasterSecretKeyCommand(bool useTemporaryData = false)
	{
		SqlCommand sqlCommand = ((SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "12/01/2017", "Ecosystem_SecureStoreService") || !useTemporaryData) ? new SqlCommand("sss.proc_sss_GetMasterSecretKey") : new SqlCommand("sss.proc_sss_GetTemporaryMasterSecretKey"));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SetOutParameter(sqlCommand.Parameters, "@EncryptedKey", SqlDbType.VarBinary, 48);
		SetOutParameter(sqlCommand.Parameters, "@IV", SqlDbType.VarBinary, 32);
		SetOutParameter(sqlCommand.Parameters, "@CheckSum", SqlDbType.VarBinary, 96);
		SetOutParameter(sqlCommand.Parameters, "@Version", SqlDbType.Int);
		return sqlCommand;
	}

	public static SqlCommand GetSetMasterSecretKeyCommand(byte[] encryptedMasterKey, byte[] initializationVector, byte[] checksum, int version, bool useTemporaryData = false)
	{
		ArgumentValidator.Validate(encryptedMasterKey, "encryptedMasterKey");
		ArgumentValidator.Validate(initializationVector, "initializationVector");
		ArgumentValidator.Validate(checksum, "checksum");
		SqlCommand sqlCommand = new SqlCommand("sss.proc_sss_SetMasterSecretKey");
		if (!SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "12/01/2017", "Ecosystem_SecureStoreService") && useTemporaryData)
		{
			sqlCommand = new SqlCommand("sss.proc_sss_SetTemporaryMasterSecretKey");
		}
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SetParameter(sqlCommand.Parameters, "@EncryptedKey", encryptedMasterKey, SqlDbType.VarBinary, 48);
		SetParameter(sqlCommand.Parameters, "@IV", initializationVector, SqlDbType.VarBinary, 32);
		SetParameter(sqlCommand.Parameters, "@CheckSum", checksum, SqlDbType.VarBinary, 96);
		SetParameter(sqlCommand.Parameters, "@Version", version, SqlDbType.Int);
		return sqlCommand;
	}

	public static SqlCommand GetReserveKeyChangeTokenCommand(string token)
	{
		ArgumentValidator.Validate(token, "token");
		SqlCommand sqlCommand = new SqlCommand("sss.proc_sss_ReserveKeyChangeToken");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SetParameter(sqlCommand.Parameters, "@Token", token, SqlDbType.NVarChar);
		return sqlCommand;
	}

	public static SqlCommand GetValidateKeyChangeTokenCommand(string token)
	{
		ArgumentValidator.Validate(token, "token");
		SqlCommand sqlCommand = new SqlCommand("sss.proc_sss_ValidateKeyChangeToken");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SetParameter(sqlCommand.Parameters, "@Token", token, SqlDbType.NVarChar);
		return sqlCommand;
	}

	public static SqlCommand GetPurgeKeyChangeTokenCommand(string token)
	{
		ArgumentValidator.Validate(token, "token");
		SqlCommand sqlCommand = new SqlCommand("sss.proc_sss_PurgeKeyChangeToken");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SetParameter(sqlCommand.Parameters, "@Token", token, SqlDbType.NVarChar);
		return sqlCommand;
	}

	public static SqlCommand GetPublishPublicKeyCommand(Guid serverId, byte[] publicKey, bool useTemporaryData = false)
	{
		ArgumentValidator.Validate(publicKey, "publicKey");
		SqlCommand sqlCommand = ((SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "12/01/2017", "Ecosystem_SecureStoreService") || !useTemporaryData) ? new SqlCommand("sss.proc_sss_PublishPublicKey") : new SqlCommand("sss.proc_sss_PublishTemporaryPublicKey"));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SetParameter(sqlCommand.Parameters, "@ServerId", serverId, SqlDbType.UniqueIdentifier);
		SetParameter(sqlCommand.Parameters, "@PublicKey", publicKey, SqlDbType.VarBinary);
		return sqlCommand;
	}

	public static SqlCommand GetGetApplicationServersKeyStatusCommand(bool useTemporaryData = false)
	{
		SqlCommand sqlCommand = ((SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "12/01/2017", "Ecosystem_SecureStoreService") || !useTemporaryData) ? new SqlCommand("sss.proc_sss_GetServersKeyState") : new SqlCommand("sss.proc_sss_GetTemporaryServersKeyState"));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		return sqlCommand;
	}

	public static SqlCommand GetUpdateApplicationServersKeyStatusCommand(string updatedStatusXml, bool useTemporaryData = false)
	{
		ArgumentValidator.Validate(updatedStatusXml, "updatedStatusXml");
		SqlCommand sqlCommand = ((SPKillSwitch.IsActivated(Killswitches.SecureStoreServiceStopUsingServiceDbKillSwitch, "12/01/2017", "Ecosystem_SecureStoreService") || !useTemporaryData) ? new SqlCommand("sss.proc_sss_UpdateServersKeyState") : new SqlCommand("sss.proc_sss_UpdateTemporaryServersKeyState"));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SetParameter(sqlCommand.Parameters, "@UpdateKeyExchangeStatusXml", updatedStatusXml, SqlDbType.Xml);
		return sqlCommand;
	}

	public static SqlCommand GetPrepareSecondaryTables()
	{
		SqlCommand sqlCommand = new SqlCommand("sss.proc_sss_PrepareSecondaryTables");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		return sqlCommand;
	}

	public static SqlCommand GetPublishSecondaryTables()
	{
		SqlCommand sqlCommand = new SqlCommand("sss.proc_sss_PublishSecondaryTables");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		return sqlCommand;
	}

	private static void SetOutParameter(SqlParameterCollection parameters, string parameterName, SqlDbType type, int size)
	{
		SqlParameter sqlParameter = new SqlParameter(parameterName, type, size);
		sqlParameter.Direction = ParameterDirection.Output;
		parameters.Add(sqlParameter);
	}

	private static void SetOutParameter(SqlParameterCollection parameters, string parameterName, SqlDbType type)
	{
		SqlParameter sqlParameter = new SqlParameter(parameterName, type);
		sqlParameter.Direction = ParameterDirection.Output;
		parameters.Add(sqlParameter);
	}

	private static void SetParameter(SqlParameterCollection parameters, string parameterName, object value, SqlDbType type, int size)
	{
		value = ((value != null) ? value : DBNull.Value);
		SqlParameter sqlParameter = new SqlParameter(parameterName, type, size);
		sqlParameter.Value = value;
		parameters.Add(sqlParameter);
	}

	private static void SetParameter(SqlParameterCollection parameters, string parameterName, object value, SqlDbType type)
	{
		value = ((value != null) ? value : DBNull.Value);
		SqlParameter sqlParameter = new SqlParameter(parameterName, type);
		sqlParameter.Value = value;
		parameters.Add(sqlParameter);
	}
}

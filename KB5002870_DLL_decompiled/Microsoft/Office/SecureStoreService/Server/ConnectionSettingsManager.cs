using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SecureStoreService.Server;

internal class ConnectionSettingsManager : IConnectionSettingsManager
{
	private const string DefaultSsoProviderImplId = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider";

	private SecureStoreServiceApplication secureStoreServiceApplication;

	private SqlSessionWrapper sqlSessionWrapper;

	private CredentialsManager CredentialsManager => secureStoreServiceApplication.CredentialsManager as CredentialsManager;

	private SqlSessionWrapper CurrentSqlSessionWrapper => sqlSessionWrapper;

	public ConnectionSettingsManager(SecureStoreServiceApplication secureStoreServiceApplication)
	{
		if ((SPPersistedObject)(object)secureStoreServiceApplication == (SPPersistedObject)null)
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("secureStoreServiceApplication"));
		}
		this.secureStoreServiceApplication = secureStoreServiceApplication;
		sqlSessionWrapper = new SqlSessionWrapper(secureStoreServiceApplication.DatabaseProvider, 3u);
	}

	public void CreateConnectionSettings(Guid partitionId, ConnectionSettings connectionSettings)
	{
		if (connectionSettings == null)
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("connectionSettings"));
		}
		if (string.IsNullOrWhiteSpace(connectionSettings.Name))
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("connectionSettings.Name"));
		}
		if (connectionSettings.Target == null)
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("connectionSettings.Target"));
		}
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetCreateConnectionSettingsCommand(partitionId, connectionSettings);
			CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			Helper.ValidateConnectionSettingsSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, connectionSettings.Name);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, connectionSettings.Name);
		}
	}

	public void DeleteConnectionSettings(Guid partitionId, string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("name"));
		}
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetDeleteConnectionSettingsCommand(partitionId, name);
			CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			Helper.ValidateConnectionSettingsSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, name);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, name);
		}
	}

	public IEnumerable<ConnectionSettings> GetAllConnectionSettings(Guid partitionId, ConnectionSettingsType type)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		List<ConnectionSettings> list = new List<ConnectionSettings>();
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetAllConnectionSettingsCommand(partitionId, type);
			using SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default);
			while (sqlDataReader.Read())
			{
				ConnectionSettings item = ReadConnectionSettings(sqlDataReader);
				list.Add(item);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex);
		}
		return list;
	}

	public ConnectionSettings GetChildConnectionSettings(Guid partitionId, string parentName)
	{
		ConnectionSettings result = null;
		if (string.IsNullOrWhiteSpace(parentName))
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("parentName"));
		}
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetChildConnectionSettingsCommand(partitionId, parentName);
			using (SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default))
			{
				if (sqlDataReader != null && sqlDataReader.Read())
				{
					result = ReadConnectionSettings(sqlDataReader);
				}
			}
			Helper.ValidateConnectionSettingsSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, parentName);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, parentName);
		}
		SssPerfCounterWrapper.IncrementCounterInstance(POID.BdcSssCredentials_Obj, PCID.CredentialsRetrievedPerSecond, parentName);
		return result;
	}

	public ConnectionSettings GetConnectionSettings(Guid partitionId, string name, bool includeCredentials, out SerializableSecureStoreCredentialCollection targetCredentials, out SerializableSecureStoreCredentialCollection proxyCredentials)
	{
		ConnectionSettings val = null;
		SecureStoreServiceClaim identityClaim = null;
		IList<SecureStoreServiceClaim> currentUserClaims = null;
		List<SerializableSecureStoreCredentialCollection> list = new List<SerializableSecureStoreCredentialCollection>();
		targetCredentials = null;
		proxyCredentials = null;
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("name"));
		}
		try
		{
			if (includeCredentials)
			{
				ClaimsManager.GetClaimsWithValidation(out currentUserClaims, out identityClaim, checkForSystemClaims: true);
				CredentialsManager.ValidateMasterkey();
			}
			SqlParameter paramCredentialManagementUrl;
			SqlParameter paramTargetCredentialsFound;
			SqlParameter paramProxyCredentialsFound;
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetConnectionSettingsCommand(partitionId, name, includeCredentials, identityClaim, (identityClaim != null) ? CredentialsManager.GetClaimValueHash(identityClaim) : null, out paramCredentialManagementUrl, out paramTargetCredentialsFound, out paramProxyCredentialsFound);
			using (SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(partitionId, sPSqlCommand, CommandBehavior.Default))
			{
				if (sqlDataReader != null && sqlDataReader.Read())
				{
					val = ReadConnectionSettings(sqlDataReader);
				}
				if (val != null && includeCredentials && sqlDataReader.NextResult())
				{
					while (sqlDataReader.Read())
					{
						list.Add(ReadCredentials(identityClaim, currentUserClaims, sqlDataReader));
					}
					if (sqlDataReader.NextResult())
					{
						while (sqlDataReader.Read())
						{
							list.Add(ReadCredentials(identityClaim, currentUserClaims, sqlDataReader));
						}
					}
				}
			}
			if (val != null && includeCredentials)
			{
				if (list.Count == 2)
				{
					targetCredentials = list[0];
					proxyCredentials = list[1];
				}
				else if (list.Count == 1)
				{
					if ((bool)paramTargetCredentialsFound.Value)
					{
						targetCredentials = list[0];
					}
					else if ((bool)paramProxyCredentialsFound.Value)
					{
						proxyCredentials = list[0];
					}
				}
				if (!val.SSOProviderImplId.StartsWith("Microsoft.Office.SecureStoreService.Server.SecureStoreProvider", StringComparison.OrdinalIgnoreCase) && targetCredentials != null)
				{
					targetCredentials.Dispose();
					targetCredentials = null;
				}
			}
			string applicationId = ((val != null) ? val.SSOApplicationId : null);
			Helper.ValidateConnectionSettingsSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, name, applicationId, paramCredentialManagementUrl);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, name);
		}
		SssPerfCounterWrapper.IncrementCounterInstance(POID.BdcSssCredentials_Obj, PCID.CredentialsRetrievedPerSecond, name);
		return val;
	}

	public void UpdateConnectionSettings(Guid partitionId, ConnectionSettings connectionSettings)
	{
		if (connectionSettings == null)
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("connectionSettings"));
		}
		if (string.IsNullOrWhiteSpace(connectionSettings.Name))
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("connectionSettings.Name"));
		}
		if (connectionSettings.Target == null)
		{
			throw new FaultException<ArgumentNullException>(new ArgumentNullException("connectionSettings.Target"));
		}
		try
		{
			using SPSqlCommand sPSqlCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetUpdateConnectionSettingsCommand(partitionId, connectionSettings);
			CurrentSqlSessionWrapper.ExecuteNonQuery(partitionId, sPSqlCommand);
			Helper.ValidateConnectionSettingsSqlReturnValue(sPSqlCommand, sPSqlCommand.ReturnValueParam, connectionSettings.Name);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventSECURESTORE_SQLEXCEPTION.Send(((SPPersistedObject)secureStoreServiceApplication).Name, ex.Server, ex.Message);
			Helper.ThrowSecureStoreServiceExceptionFromSqlException(ex, partitionId, connectionSettings.Name);
		}
	}

	internal static string SerializeCustomSettings(Dictionary<string, string> customSettings)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		string empty = string.Empty;
		List<CustomSettingItem> list = new List<CustomSettingItem>(customSettings.Count);
		foreach (string key in customSettings.Keys)
		{
			list.Add(new CustomSettingItem(key, customSettings[key]));
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<CustomSettingItem>));
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
		xmlSerializerNamespaces.Add(string.Empty, string.Empty);
		xmlSerializer.Serialize(stringWriter, list, xmlSerializerNamespaces);
		return stringWriter.ToString();
	}

	private static Dictionary<string, string> DeserializeCustomSettings(string propertiesFromDb)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<CustomSettingItem>));
		using StringReader input = new StringReader(propertiesFromDb);
		List<CustomSettingItem> list = null;
		using (XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
		{
			XmlResolver = null
		}))
		{
			list = (List<CustomSettingItem>)xmlSerializer.Deserialize(xmlReader);
		}
		foreach (CustomSettingItem item in list)
		{
			dictionary.Add(item.Key, item.Value);
		}
		return dictionary;
	}

	private static ConnectionSettings ReadConnectionSettings(SqlDataReader reader)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		ConnectionSettings result = null;
		if (reader != null)
		{
			string fieldValue = DbHelper.GetFieldValue<string>(reader, "ConnectionSettingsName");
			string fieldValue2 = DbHelper.GetFieldValue<string>(reader, "Description");
			string fieldValue3 = DbHelper.GetFieldValue<string>(reader, "Type");
			string fieldValue4 = DbHelper.GetFieldValue<string>(reader, "Target");
			string fieldValue5 = DbHelper.GetFieldValue<string>(reader, "AuthenticationMode");
			string fieldValue6 = DbHelper.GetFieldValue<string>(reader, "SSOApplicationId");
			string fieldValue7 = DbHelper.GetFieldValue<string>(reader, "SSOProviderImplId");
			string fieldValue8 = DbHelper.GetFieldValue<string>(reader, "ProxyTarget");
			string fieldValue9 = DbHelper.GetFieldValue<string>(reader, "ProxySSOApplicationId");
			string fieldValue10 = DbHelper.GetFieldValue<string>(reader, "ParentName");
			string fieldValue11 = DbHelper.GetFieldValue<string>(reader, "Properties");
			try
			{
				result = new ConnectionSettings(fieldValue, fieldValue2, (ConnectionSettingsType)Enum.Parse(typeof(ConnectionSettingsType), fieldValue3), fieldValue4, fieldValue5, fieldValue6, fieldValue7, fieldValue8, fieldValue9, fieldValue10, DeserializeCustomSettings(fieldValue11));
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1345492u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, ex.ToString());
				throw new SecureStoreServiceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_GenericError")), ex).GetFaultException();
			}
		}
		return result;
	}

	private SerializableSecureStoreCredentialCollection ReadCredentials(SecureStoreServiceClaim identityClaim, IList<SecureStoreServiceClaim> groupClaims, SqlDataReader reader)
	{
		int applicationType = 0;
		byte[] array = null;
		SerializableSecureStoreCredentialCollection result = null;
		if (reader != null)
		{
			applicationType = DbHelper.GetFieldValue<int>(reader, "ApplicationType");
			array = DbHelper.GetFieldValue<byte[]>(reader, "Credentials");
		}
		if (array != null)
		{
			IList<SecureStoreServiceClaim> claims = null;
			result = CredentialsManager.DecryptCredentials(identityClaim, groupClaims, applicationType, array, out claims);
		}
		return result;
	}
}

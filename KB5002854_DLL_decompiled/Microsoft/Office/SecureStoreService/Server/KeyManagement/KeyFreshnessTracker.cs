using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Office.SecureStoreService.Server.Common;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.SecureStoreService.Server.KeyManagement;

internal sealed class KeyFreshnessTracker : IDisposable
{
	private Timer keyFreshnessTimer;

	private bool isMasterKeyFresh;

	[ThreadStatic]
	private static SecureStoreServiceApplication currentApplication;

	private object syncRoot = new object();

	private SqlSessionWrapper sqlSessionWrapper;

	private long timeOfLastMKNotFound;

	private long timeOfLastAppDisabledEvent;

	public bool IsMasterKeyFresh => isMasterKeyFresh;

	public bool IsTimerRunning => keyFreshnessTimer != null;

	private SecureStoreServiceApplication CurrentApplication
	{
		get
		{
			if ((SPPersistedObject)(object)currentApplication == (SPPersistedObject)null)
			{
				ValidateCurrentApplication();
			}
			return currentApplication;
		}
	}

	private SqlSessionWrapper CurrentSqlSessionWrapper
	{
		get
		{
			if (sqlSessionWrapper == null || !object.ReferenceEquals(sqlSessionWrapper.DatabaseProvider.GetType(), CurrentApplication.DatabaseProvider.GetType()))
			{
				lock (syncRoot)
				{
					if (sqlSessionWrapper == null || !object.ReferenceEquals(sqlSessionWrapper.DatabaseProvider.GetType(), CurrentApplication.DatabaseProvider.GetType()))
					{
						sqlSessionWrapper = new SqlSessionWrapper(CurrentApplication.DatabaseProvider, 3u);
					}
				}
			}
			return sqlSessionWrapper;
		}
	}

	~KeyFreshnessTracker()
	{
		Dispose(disposing: false);
	}

	public void Tick()
	{
		RefreshExchangeKeyStatus(null);
	}

	public void RefreshExchangeKeyStatus(object stateInfo)
	{
		try
		{
			ULS.SendTraceTag(8009375u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Entering RefreshExchangeKeyStatus.");
			ValidateCurrentApplication();
			if (!CanCheckForFreshness())
			{
				return;
			}
			IList<ExchangeKeyInfo> serversKeyState = null;
			if (!TryGetApplicationServersKeyExchangeStatus(out serversKeyState))
			{
				return;
			}
			ExchangeKeyInfo exchangeKeyInfo = null;
			foreach (ExchangeKeyInfo item in serversKeyState)
			{
				if (item.ServerId == ((SPPersistedObject)SPServer.Local).Id)
				{
					exchangeKeyInfo = item;
					break;
				}
			}
			if (exchangeKeyInfo == null)
			{
				ULS.SendTraceTag(1714910819u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Self key information is not propagated into the db for application '{0}'.", ((SPPersistedObject)CurrentApplication).Name);
				ULS.SendTraceTag(1714910820u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Publishing Self key information for application '{0}'.", ((SPPersistedObject)CurrentApplication).Name);
				PublishPublicKey(((SPPersistedObject)SPServer.Local).Id, CurrentApplication.Registry.PublicKey);
				ULS.SendTraceTag(1714910821u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Published Self key information for application '{0}'.", ((SPPersistedObject)CurrentApplication).Name);
			}
			else if (!DoesPublicKeyMatch(exchangeKeyInfo.PublicKey))
			{
				ULS.SendTraceTag(1714910822u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Self key information does not match with the db stored public key for application '{0}'.", ((SPPersistedObject)CurrentApplication).Name);
				if (CurrentApplication.Registry.PublicKey != null && CurrentApplication.Registry.SecretKey != null && CurrentApplication.Registry.SecretKey.SecureKey != null)
				{
					ULS.SendTraceTag(1714910823u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Publishing Self key information for application '{0}'.", ((SPPersistedObject)CurrentApplication).Name);
					PublishPublicKey(((SPPersistedObject)SPServer.Local).Id, CurrentApplication.Registry.PublicKey);
					ULS.SendTraceTag(1714910824u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Published Self key information for application '{0}'.", ((SPPersistedObject)CurrentApplication).Name);
					Tick();
				}
			}
			else
			{
				isMasterKeyFresh = RefreshMasterKeyIfRequired(exchangeKeyInfo);
				if (isMasterKeyFresh)
				{
					UpdateServersExchangeKeyIfNecessary(serversKeyState);
				}
				else
				{
					LogMasterKeyNotFoundSPO("Failed to refresh Master Key from DB");
				}
				SPKillSwitch.IsActivated(GenevaLogger.UseGenevaLogger, "4/10/2018", "SecureStore_UseGenavaLogger");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714910825u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Timercallback exception for application : '{0}', Exception : {1}.", ((SPPersistedObject)CurrentApplication).Name, ex);
			SPKillSwitch.IsActivated(GenevaLogger.UseGenevaLogger, "4/10/2018", "SecureStore_UseGenavaLogger");
			DisposeTimer();
		}
	}

	public void StartTimer()
	{
		if (keyFreshnessTimer != null)
		{
			return;
		}
		lock (syncRoot)
		{
			if (keyFreshnessTimer == null)
			{
				keyFreshnessTimer = new Timer(RefreshExchangeKeyStatus, null, 1000, 60000);
			}
		}
	}

	private void ValidateCurrentApplication()
	{
		currentApplication = SecureStoreServiceApplication.Current;
	}

	private bool CanCheckForFreshness()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Invalid comparison between Unknown and I4
		bool flag = true;
		if ((SPPersistedObject)(object)CurrentApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1714910826u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Secure store service application has been deleted, no need of key freshness tracker.");
			DisposeTimer();
			flag = false;
		}
		else if (((SPIisWebServiceApplication)CurrentApplication).ApplicationPool.GetSecurityIdentifier() != WindowsIdentity.GetCurrent().User)
		{
			ULS.SendTraceTag(1714910828u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Secure store service application owner has changed. Stopping this tracker.");
			DisposeTimer();
			flag = false;
		}
		if (flag && ((int)((SPPersistedObject)CurrentApplication).Status != 0 || CurrentApplication.Registry == null))
		{
			ULS.SendTraceTag(1714910829u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "No need for key freshness tracker.");
			flag = false;
			ULS.SendTraceTag(4048277u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Key freshness tracker fails in checking env status. App name: '{0}'; App status: '{1}'; Database status: '{2}'; Registry status: '{3}'.", ((SPPersistedObject)CurrentApplication).Name, ((object)((SPPersistedObject)CurrentApplication).Status).ToString(), (CurrentApplication.Registry == null) ? "NoRegistry" : "Ready");
			if ((int)((SPPersistedObject)CurrentApplication).Status == 1)
			{
				LogAppDisabledStatus("The secure store service application is in disabled status abnormally, please take notice of it.");
			}
		}
		return flag;
	}

	private void LogAppDisabledStatus(string message)
	{
		long num = Interlocked.CompareExchange(ref timeOfLastAppDisabledEvent, 0L, 0L);
		DateTime dateTime = DateTime.FromBinary(num);
		DateTime now = DateTime.Now;
		TimeSpan timeSpan = now - dateTime;
		if (!(timeSpan < TimeSpan.FromSeconds(55.0)))
		{
			long num2 = Interlocked.CompareExchange(ref timeOfLastAppDisabledEvent, now.ToBinary(), num);
			if (num2 == num)
			{
				ULSEvent.eventSECURESTORE_APP_IN_DISABLED_STATUS.Send(((SPPersistedObject)CurrentApplication).Name, message);
			}
		}
	}

	private void LogMasterKeyNotFoundSPO(string message)
	{
		long num = Interlocked.CompareExchange(ref timeOfLastMKNotFound, 0L, 0L);
		DateTime dateTime = DateTime.FromBinary(num);
		DateTime now = DateTime.Now;
		TimeSpan timeSpan = now - dateTime;
		if (!(timeSpan < TimeSpan.FromSeconds(55.0)))
		{
			long num2 = Interlocked.CompareExchange(ref timeOfLastMKNotFound, now.ToBinary(), num);
			if (num2 == num)
			{
				ULSEvent.eventSECURESTORE_GET_MASTER_SECRET_FAILED_SPO.Send(((SPPersistedObject)CurrentApplication).Name, message);
				SPKillSwitch.IsActivated(GenevaLogger.UseGenevaLogger, "4/10/2018", "SecureStore_UseGenavaLogger");
			}
		}
	}

	private bool TryGetApplicationServersKeyExchangeStatus(out IList<ExchangeKeyInfo> serversKeyState)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		serversKeyState = null;
		try
		{
			ULS.SendTraceTag(1714910830u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Fetching all servers key state.");
			serversKeyState = GetApplicationServersKeyExchangeStatus();
		}
		catch (SqlException ex)
		{
			if (ex.Number == 10054)
			{
				ULS.SendTraceTag(1714910831u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Secure Store application has been unprovisioned.");
				DisposeTimer();
				result = false;
			}
			else if ((int)((SPPersistedObject)CurrentApplication).Status != 0 || (!CurrentApplication.MinDBEnabled && ((SPPersistedObject)(object)CurrentApplication.Database == (SPPersistedObject)null || (int)((SPPersistedObject)CurrentApplication.Database).Status != 0)))
			{
				ULS.SendTraceTag(1714910832u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Exception thrown reading the exchange key state : {0}.", ex);
				result = false;
			}
			else
			{
				ULS.SendTraceTag(1714910833u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Exception thrown reading the exchange key state : {0}.", ex);
				DisposeTimer();
				result = false;
			}
		}
		return result;
	}

	private bool RefreshMasterKeyIfRequired(ExchangeKeyInfo selfKeyParameter)
	{
		SecureStoreRegistry registry = CurrentApplication.Registry;
		isMasterKeyFresh = registry.SecretKey != null && registry.SecretKey.SecureKey != null && registry.SecretKey.Version == selfKeyParameter.MasterKey.Version && Helper.EqualsByteArray(registry.SecretKey.IV, selfKeyParameter.MasterKey.IV) && Helper.EqualsByteArray(registry.SecretKey.Checksum, selfKeyParameter.MasterKey.Checksum);
		ULS.SendTraceTag(1714910834u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "IsMasterKeyFresh for '{0}' : {1}", ((SPPersistedObject)CurrentApplication).Id, isMasterKeyFresh);
		if (!isMasterKeyFresh && selfKeyParameter.EncryptedMasterKey != null && selfKeyParameter.MasterKey.Version == selfKeyParameter.ExchangeKeyVersion)
		{
			ULS.SendTraceTag(1714910835u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Master key for secure store application '{0}' is not fresh. Updating the master key on this application server. Connection string is '{1}'.", ((SPPersistedObject)CurrentApplication).Name, ((SPPersistedObject)(object)CurrentApplication.Database != (SPPersistedObject)null) ? ((SPDatabase)CurrentApplication.Database).DatabaseConnectionString : "Unknown");
			byte[] array = null;
			try
			{
				bool flag = false;
				try
				{
					array = registry.DecryptWithCspParameters(selfKeyParameter.EncryptedMasterKey);
					flag = true;
				}
				catch (CryptographicException)
				{
					ULS.SendTraceTag(1714910836u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unable to decrypt the encrypted masterkey from Secure Store.");
				}
				if (flag)
				{
					ULS.SendTraceTag(1714910837u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Updating the fresh master key in registry.");
					registry.Set(array, selfKeyParameter.MasterKey.IV, selfKeyParameter.MasterKey.Checksum, selfKeyParameter.ExchangeKeyVersion);
					ULS.SendTraceTag(1714910838u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Application has fresh master key.");
					isMasterKeyFresh = true;
				}
			}
			finally
			{
				SecureStringHelper.ClearBytes(array);
			}
		}
		return isMasterKeyFresh;
	}

	private bool UpdateServersExchangeKeyIfNecessary(IList<ExchangeKeyInfo> serversKeyState)
	{
		ULS.SendTraceTag(1714910839u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Enter UpdateServersExchangeKeyIfNecessary");
		bool result = false;
		IList<ExchangeKeyInfo> list = new List<ExchangeKeyInfo>(serversKeyState.Count);
		foreach (ExchangeKeyInfo item in serversKeyState)
		{
			if (!PassPublishExchangeKeyConditions(item))
			{
				continue;
			}
			byte[] array = null;
			try
			{
				SecureStoreRegistry registry = CurrentApplication.Registry;
				using (RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider())
				{
					array = CryptoHelper.DecryptUsingDpApi(registry.SecretKey.SecureKey);
					string xmlString = Encoding.UTF8.GetString(item.PublicKey);
					rSACryptoServiceProvider.FromXmlString(xmlString);
					item.EncryptedMasterKey = rSACryptoServiceProvider.Encrypt(array, fOAEP: true);
					item.ExchangeKeyVersion = registry.SecretKey.Version;
				}
				ULS.SendTraceTag(1714910840u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Application '{0}' does not have the fresh master key. Will update for the application server.", item.ServerId);
				list.Add(item);
			}
			finally
			{
				SecureStringHelper.ClearBytes(array);
			}
		}
		if (list.Count > 0)
		{
			ULS.SendTraceTag(1714910841u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Calling update for exchange key for the application servers.");
			UpdateApplicationServersExchangeKeyStatus(list);
			result = true;
			ULS.SendTraceTag(1714910842u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Update done.");
		}
		ULS.SendTraceTag(1714911024u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Exit UpdateServersExchangeKeyIfNecessary");
		return result;
	}

	private bool PassPublishExchangeKeyConditions(ExchangeKeyInfo keyParameter)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		SecureStoreRegistry registry = CurrentApplication.Registry;
		if (registry.SecretKey.Version == keyParameter.MasterKey.Version && registry.SecretKey.Version != keyParameter.ExchangeKeyVersion)
		{
			if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null)
			{
				SPPersistedObject obj = SPFarm.Local.GetObject(keyParameter.ServerId);
				SPServer val = (SPServer)(object)((obj is SPServer) ? obj : null);
				if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
				{
					result = false;
				}
				else
				{
					SecureStoreServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)val.ServiceInstances).GetValue<SecureStoreServiceInstance>();
					if ((SPPersistedObject)(object)value == (SPPersistedObject)null || (int)((SPPersistedObject)value).Status != 0)
					{
						result = false;
					}
				}
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	private bool DoesPublicKeyMatch(byte[] publicKey)
	{
		if (publicKey == null)
		{
			throw new ArgumentNullException("publicKey");
		}
		return Helper.EqualsByteArray(publicKey, CurrentApplication.Registry.PublicKey);
	}

	private void PublishPublicKey(Guid serverId, byte[] publicKey)
	{
		if (publicKey == null || publicKey.Length == 0)
		{
			throw new ArgumentNullException("publicKey");
		}
		SqlCommand publishPublicKeyCommand = CurrentSqlSessionWrapper.DatabaseProvider.GetPublishPublicKeyCommand(serverId, publicKey);
		using (publishPublicKeyCommand)
		{
			CurrentSqlSessionWrapper.ExecuteNonQuery(null, publishPublicKeyCommand);
		}
	}

	private IList<ExchangeKeyInfo> GetApplicationServersKeyExchangeStatus()
	{
		IList<ExchangeKeyInfo> list = new List<ExchangeKeyInfo>();
		CurrentSqlSessionWrapper.DatabaseProvider.GetEncryptedMasterKey(out var _, out var initializationVector, out var checksum, out var version);
		using (SqlCommand command = CurrentSqlSessionWrapper.DatabaseProvider.GetGetApplicationServersKeyStatusCommand())
		{
			using SqlDataReader sqlDataReader = CurrentSqlSessionWrapper.ExecuteReader(null, command, CommandBehavior.Default);
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					ExchangeKeyInfo item = new ExchangeKeyInfo(DbHelper.GetFieldValue<Guid>(sqlDataReader, "ServerId"), DbHelper.GetFieldValue<byte[]>(sqlDataReader, "PublicKey"), DbHelper.GetFieldValue<int>(sqlDataReader, "SelfKeyVersion"), version, DbHelper.GetFieldValue<byte[]>(sqlDataReader, "EncryptedKey"), initializationVector, checksum);
					list.Add(item);
				}
			}
		}
		return list;
	}

	private void UpdateApplicationServersExchangeKeyStatus(IList<ExchangeKeyInfo> updatedKeyParameters)
	{
		if (updatedKeyParameters == null)
		{
			throw new ArgumentNullException("updatedKeyParameters");
		}
		if (updatedKeyParameters.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(updatedKeyParameters.Count * 2000);
		stringBuilder.Append("<Parameters>");
		foreach (ExchangeKeyInfo updatedKeyParameter in updatedKeyParameters)
		{
			stringBuilder.Append("<Parameter");
			stringBuilder.Append(" ServerId=\"");
			stringBuilder.Append(updatedKeyParameter.ServerId);
			stringBuilder.Append("\"");
			stringBuilder.Append(" EncryptedKey=\"");
			stringBuilder.Append(Convert.ToBase64String(updatedKeyParameter.EncryptedMasterKey));
			stringBuilder.Append("\"");
			stringBuilder.Append(" KeyVersion=\"");
			stringBuilder.Append(updatedKeyParameter.ExchangeKeyVersion);
			stringBuilder.Append("\"");
			stringBuilder.Append("/>");
		}
		stringBuilder.Append("</Parameters>");
		string updatedStatusXml = stringBuilder.ToString();
		using SqlCommand command = CurrentSqlSessionWrapper.DatabaseProvider.GetUpdateApplicationServersKeyStatusCommand(updatedStatusXml);
		CurrentSqlSessionWrapper.ExecuteNonQuery(null, command);
	}

	private void DisposeTimer()
	{
		if (keyFreshnessTimer == null)
		{
			return;
		}
		lock (syncRoot)
		{
			if (keyFreshnessTimer != null)
			{
				ULS.SendTraceTag(1714911025u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Disposing the keyFreshnessTimer.");
				keyFreshnessTimer.Dispose();
				keyFreshnessTimer = null;
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && keyFreshnessTimer != null)
		{
			keyFreshnessTimer.Dispose();
		}
	}
}

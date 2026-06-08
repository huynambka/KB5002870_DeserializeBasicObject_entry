using System;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("2CF8688B-9998-4E9F-B435-CDBE31951BDA")]
internal class SPFarmEncryptionData : SPPersistedObject
{
	private const string m_name = "SPFarmEncryptionData";

	[Persisted]
	private byte[] m_rgbEncryptedId;

	[Persisted]
	private byte[] m_rgbStoredFarmEncryptionKey;

	[Persisted]
	private byte[] m_rgbOldStoredFarmEncryptionKey;

	internal bool ReadyToValidatePassphrase => null != m_rgbEncryptedId;

	internal byte[] StoredFarmEncryptionKey
	{
		get
		{
			return m_rgbStoredFarmEncryptionKey;
		}
		set
		{
			if (!SPCredentialManager.ArrayEquals(m_rgbStoredFarmEncryptionKey, value))
			{
				m_rgbStoredFarmEncryptionKey = value;
				Update();
			}
		}
	}

	internal byte[] OldStoredFarmEncryptionKey => m_rgbOldStoredFarmEncryptionKey;

	internal void DoBackup()
	{
		byte[] storedFarmEncryptionKey = StoredFarmEncryptionKey;
		if (!SPCredentialManager.ArrayEquals(m_rgbOldStoredFarmEncryptionKey, storedFarmEncryptionKey))
		{
			m_rgbOldStoredFarmEncryptionKey = storedFarmEncryptionKey;
			Update();
		}
	}

	internal void ClearBackup()
	{
		if (m_rgbOldStoredFarmEncryptionKey != null)
		{
			m_rgbOldStoredFarmEncryptionKey = null;
			Update();
		}
	}

	internal void OnMasterPassphraseUpdate()
	{
		StoredFarmEncryptionKey = SPCredentialManager.StoredFarmEncryptionKey;
		SecureString sstrPassphrase = SPSecureString.FromString(base.Farm.Id.ToString());
		byte[] array = SPCredentialManager.EncryptWithKey(sstrPassphrase, SPCredentialManager.MasterKey);
		if (!SPCredentialManager.ArrayEquals(m_rgbEncryptedId, array))
		{
			m_rgbEncryptedId = array;
			Update();
		}
	}

	internal bool MasterPassphraseIsValid(SecureString masterPassphrase)
	{
		try
		{
			byte[] rgbKey = SPCredentialManager.CreateKey(generateKeyIfNeeded: true, masterPassphrase);
			return PassphraseKeyIsValid(rgbKey);
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			ULS.SendTraceTag(1647392818u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception while validating passphrase: {0}", message);
		}
		return false;
	}

	internal bool PassphraseKeyIsValid(byte[] rgbKey)
	{
		try
		{
			SecureString secureString = SPCredentialManager.DecryptWithKey(StoredFarmEncryptionKey, rgbKey);
			ULS.SendTraceTag(1715041141u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully decrypted farm encryption key in SPFarm.PassphraseKeyIsValid");
			secureString.Dispose();
			SecureString secureString2 = SPCredentialManager.DecryptWithKey(m_rgbEncryptedId, rgbKey);
			ULS.SendTraceTag(1715041142u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully decrypted farm ID in SPFarm.PassphraseKeyIsValid");
			string text = SPSecureString.ToString(secureString2);
			secureString2.Dispose();
			return base.Farm.Id.ToString() == text;
		}
		catch (Exception ex)
		{
			string message = ex.Message;
			ULS.SendTraceTag(1680960117u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception while validating passphrase key: {0}", message);
		}
		return false;
	}

	internal static SPFarmEncryptionData GetFromFarm(SPFarm farm)
	{
		SPFarmEncryptionData sPFarmEncryptionData = farm.GetChild<SPFarmEncryptionData>("SPFarmEncryptionData");
		if (null == sPFarmEncryptionData)
		{
			sPFarmEncryptionData = new SPFarmEncryptionData(farm);
		}
		return sPFarmEncryptionData;
	}

	public SPFarmEncryptionData()
	{
	}

	public SPFarmEncryptionData(SPFarm farm)
		: base("SPFarmEncryptionData", farm)
	{
	}
}

using System;
using System.Security;
using System.Security.Cryptography;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal static class SPCredentialManager
{
	private static bool s_fallBackToV3RegKey;

	private static SPFarm s_farm;

	private static byte[] s_rgbStoredFarmEncryptionKey;

	internal static bool FallBackToV3RegKey
	{
		get
		{
			return s_fallBackToV3RegKey;
		}
		set
		{
			s_fallBackToV3RegKey = value;
		}
	}

	internal static SPFarm Farm
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return s_farm;
			}
			return local;
		}
		set
		{
			s_farm = value;
		}
	}

	internal static byte[] StoredFarmEncryptionKey
	{
		get
		{
			return s_rgbStoredFarmEncryptionKey;
		}
		set
		{
			s_rgbStoredFarmEncryptionKey = value;
		}
	}

	private static byte[] V3RegKey
	{
		get
		{
			byte[] result = null;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEV3FarmAdmin))
			{
				if (registryKey != null)
				{
					result = (byte[])registryKey.GetValue("CredentialKey");
				}
			}
			return result;
		}
	}

	internal static byte[] MasterKey
	{
		get
		{
			return GetMasterKey(null);
		}
		private set
		{
			SPFarm farm = Farm;
			byte[] rgbFarmEncryptionKey;
			if (s_rgbStoredFarmEncryptionKey == null && (null == farm || farm.StoredFarmEncryptionKey == null))
			{
				rgbFarmEncryptionKey = GenerateRandomFarmEncryptionKey();
			}
			else
			{
				byte[] array = null;
				array = ((!(null != farm) || farm.StoredFarmEncryptionKey == null) ? s_rgbStoredFarmEncryptionKey : farm.StoredFarmEncryptionKey);
				byte[] array2 = MasterKey;
				if (array2 == null)
				{
					array2 = value;
				}
				SecureString secureString = null;
				try
				{
					secureString = DecryptWithKey(array, array2);
				}
				catch (Exception)
				{
					throw new ArgumentException(SPResource.GetString("CredentialDecryptionErrorCheckPassphrase"));
				}
				string s = SPSecureString.ToString(secureString);
				rgbFarmEncryptionKey = Convert.FromBase64String(s);
			}
			StoreFarmEncryptionKey(rgbFarmEncryptionKey, value, farm);
			UpdatePassphraseInRegistry(value, farm);
		}
	}

	private static byte[] ApplicationCredentialKey
	{
		get
		{
			byte[] rgbMasterKey = null;
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.ApplicationCredentialKeyName);
				if (registryKey != null)
				{
					rgbMasterKey = (byte[])registryKey.GetValue(SPConstants.ApplicationCredentialValueName);
				}
			});
			return rgbMasterKey;
		}
		set
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.ApplicationCredentialKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree);
			if (registryKey != null)
			{
				if (value != null)
				{
					registryKey.SetValue(SPConstants.ApplicationCredentialValueName, value, RegistryValueKind.Binary);
				}
				else
				{
					registryKey.DeleteValue(SPConstants.ApplicationCredentialValueName, throwOnMissingValue: false);
				}
			}
			else if (value != null)
			{
				ULS.SendTraceTag(943208806u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "{0}", "Missing Application credential regkey");
				throw new SPException(SPResource.GetString("MissingAppCredentialKeyInfo"));
			}
		}
	}

	internal static byte[] CreateKey(bool generateKeyIfNeeded, SecureString sstrPassphrase)
	{
		byte[] rgbProtectedKey;
		int sec;
		if (generateKeyIfNeeded && (sstrPassphrase == null || string.IsNullOrEmpty(SPSecureString.ToString(sstrPassphrase))))
		{
			if (!SPAdvApi32.GenerateProtectedKey(out rgbProtectedKey, out sec))
			{
				throw new ArgumentException(SPResource.GetString("CredentialKeyCreate", sec));
			}
		}
		else if (!SPAdvApi32.DeriveProtectedKey(sstrPassphrase, out rgbProtectedKey, out sec))
		{
			throw new ArgumentException(SPResource.GetString("CredentialKeyCreate", sec));
		}
		return rgbProtectedKey;
	}

	internal static byte[] CreateMasterKey(bool generateKeyIfNeeded, SecureString sstrPassphrase)
	{
		return CreateMasterKey(generateKeyIfNeeded, sstrPassphrase, localOnly: false);
	}

	internal static byte[] CreateMasterKey(bool generateKeyIfNeeded, SecureString sstrPassphrase, bool localOnly)
	{
		ULS.SendTraceTag(926037103u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.CreateMasterKey");
		byte[] array;
		if (sstrPassphrase == null && SPManager.PeekIsUpgradeRunning())
		{
			bool fallBackToV3RegKey = FallBackToV3RegKey;
			FallBackToV3RegKey = true;
			array = MasterKey;
			FallBackToV3RegKey = fallBackToV3RegKey;
		}
		else
		{
			array = CreateKey(generateKeyIfNeeded, sstrPassphrase);
		}
		if (localOnly)
		{
			UpdatePassphraseInRegistry(array, Farm);
		}
		else
		{
			MasterKey = array;
		}
		ULS.SendTraceTag(926037104u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.CreateMasterKey");
		return array;
	}

	internal static void SetMasterKey(byte[] rgbMasterKey)
	{
		MasterKey = rgbMasterKey;
	}

	internal static byte[] EncryptWithKey(SecureString sstrPassphrase, byte[] rgbKey)
	{
		byte[] rgbEncryptedPassphrase = null;
		if (!SPAdvApi32.EncryptWithProtectedKey(sstrPassphrase, rgbKey, out rgbEncryptedPassphrase, out var sec))
		{
			ULS.SendTraceTag(1647392633u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Encryption failed with error: {0} at {1}", sec, Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High));
			throw new ArgumentException(SPResource.GetString("CredentialEncryptionError", sec));
		}
		return rgbEncryptedPassphrase;
	}

	internal static byte[] EncryptWithMasterKey(SecureString sstrPassphrase)
	{
		ULS.SendTraceTag(926037105u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.EncryptWithMasterKey");
		if (sstrPassphrase == null)
		{
			return null;
		}
		byte[] farmEncryptionKey = GetFarmEncryptionKey();
		byte[] result = EncryptWithKey(sstrPassphrase, farmEncryptionKey);
		ULS.SendTraceTag(926037107u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.EncryptWithMasterKey");
		return result;
	}

	internal static bool ArrayEquals(byte[] rgb1, byte[] rgb2)
	{
		if (rgb1 == null)
		{
			return null == rgb2;
		}
		if (rgb2 == null)
		{
			return false;
		}
		if (rgb1.Length != rgb2.Length)
		{
			return false;
		}
		for (int i = 0; i < rgb1.Length; i++)
		{
			if (rgb1[i] != rgb2[i])
			{
				return false;
			}
		}
		return true;
	}

	internal static SecureString DecryptWithKey(byte[] rgbEncryptedPassphrase, byte[] rgbKey)
	{
		SecureString sstrPassphrase = null;
		if (rgbEncryptedPassphrase == null)
		{
			ULS.SendTraceTag(1731409202u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Attempting to decrypt null data.");
		}
		if (rgbKey == null)
		{
			ULS.SendTraceTag(1731409203u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Attempting to do decryption using null key.");
		}
		if (!SPAdvApi32.DecryptWithProtectedKey(rgbEncryptedPassphrase, rgbKey, out sstrPassphrase, out var sec))
		{
			ULS.SendTraceTag(1647392634u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Decryption failed with error: {0} at {1}", sec, Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High));
			throw new ArgumentException(SPResource.GetString("CredentialDecryptionError", sec));
		}
		return sstrPassphrase;
	}

	internal static SecureString DecryptWithMasterKey(byte[] rgbEncryptedPassphrase, SPFarm farm)
	{
		ULS.SendTraceTag(926037108u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.DecryptWithMasterKey");
		if (rgbEncryptedPassphrase == null)
		{
			return null;
		}
		bool flag = true;
		SecureString result = null;
		if (FallBackToV3RegKey)
		{
			byte[] v3RegKey = V3RegKey;
			try
			{
				result = DecryptWithKey(rgbEncryptedPassphrase, v3RegKey);
				flag = false;
			}
			catch
			{
				flag = true;
				ULS.SendTraceTag(946694510u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Could not use V3 registry for decryption. Using farm encryption key.");
			}
		}
		if (flag)
		{
			byte[] v3RegKey = GetFarmEncryptionKey(farm);
			result = DecryptWithKey(rgbEncryptedPassphrase, v3RegKey);
		}
		ULS.SendTraceTag(926037110u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.DecryptWithMasterKey");
		return result;
	}

	internal static void CreateApplicationCrendentialKey(SecureString sstrPassphrase)
	{
		ULS.SendTraceTag(943208570u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.CreateApplicationCrendentialKey");
		byte[] rgbProtectedKey;
		int sec;
		if (sstrPassphrase == null)
		{
			rgbProtectedKey = null;
		}
		else if (!SPAdvApi32.DeriveProtectedKey(sstrPassphrase, out rgbProtectedKey, out sec))
		{
			throw new ArgumentException(SPResource.GetString("AppCredentialKeyCreate", sec));
		}
		ApplicationCredentialKey = rgbProtectedKey;
		ULS.SendTraceTag(943208801u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.CreateApplicationCrendentialKey");
	}

	internal static byte[] EncryptWithApplicationCredentialKey(SecureString sstrPassphrase)
	{
		ULS.SendTraceTag(943208802u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.EncryptWithApplicationCredentialKey");
		if (sstrPassphrase == null)
		{
			return null;
		}
		byte[] rgbEncryptedPassphrase = null;
		byte[] applicationCredentialKey = ApplicationCredentialKey;
		if (applicationCredentialKey == null)
		{
			ULS.SendTraceTag(35399821u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Can't retrieve the application credential key.");
			throw new SPException(SPResource.GetString("MissingAppCredentialKeyInfo"));
		}
		if (!SPAdvApi32.EncryptWithProtectedKey(sstrPassphrase, applicationCredentialKey, out rgbEncryptedPassphrase, out var sec))
		{
			ULS.SendTraceTag(1647392816u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Encryption failed with error: {0} at {1}", sec, Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High));
			throw new ArgumentException(SPResource.GetString("CredentialEncryptionError", sec));
		}
		ULS.SendTraceTag(943208803u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.EncryptWithApplicationCredentialKey");
		return rgbEncryptedPassphrase;
	}

	internal static SecureString DecryptWithApplicationCredentialKey(byte[] rgbEncryptedPassphrase)
	{
		ULS.SendTraceTag(943208804u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.DecryptWithApplicationCredentialKey");
		if (rgbEncryptedPassphrase == null)
		{
			return null;
		}
		SecureString sstrPassphrase = null;
		byte[] applicationCredentialKey = ApplicationCredentialKey;
		if (applicationCredentialKey == null)
		{
			ULS.SendTraceTag(35399822u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Can't retrieve the application credential key.");
			throw new SPException(SPResource.GetString("MissingAppCredentialKeyInfo"));
		}
		if (!SPAdvApi32.DecryptWithProtectedKey(rgbEncryptedPassphrase, applicationCredentialKey, out sstrPassphrase, out var sec))
		{
			ULS.SendTraceTag(1647392817u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Decryption failed with error: {0} at {1}", sec, Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High));
			throw new ArgumentException(SPResource.GetString("CredentialDecryptionError", sec));
		}
		ULS.SendTraceTag(943208805u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.DecryptWithApplicationCredentialKey");
		return sstrPassphrase;
	}

	internal static void ClearTemporaryStorage()
	{
		s_rgbStoredFarmEncryptionKey = null;
		s_farm = null;
	}

	internal static byte[] GenerateRandomFarmEncryptionKey()
	{
		if (!SPAdvApi32.GenerateProtectedKey(out var rgbProtectedKey, out var sec))
		{
			throw new ArgumentException(SPResource.GetString("CredentialKeyCreate", sec));
		}
		return rgbProtectedKey;
	}

	internal static void StoreFarmEncryptionKey(byte[] rgbFarmEncryptionKey, byte[] rgbMasterKey, SPFarm farm)
	{
		if (rgbFarmEncryptionKey == null)
		{
			throw new ArgumentNullException("rgbFarmEncryptionKey");
		}
		if (rgbMasterKey == null)
		{
			throw new ArgumentNullException("rgbMasterKey");
		}
		string strIn = Convert.ToBase64String(rgbFarmEncryptionKey);
		SecureString sstrPassphrase = SPSecureString.FromString(strIn);
		s_rgbStoredFarmEncryptionKey = EncryptWithKey(sstrPassphrase, rgbMasterKey);
		if (null != farm)
		{
			farm.StoredFarmEncryptionKey = s_rgbStoredFarmEncryptionKey;
		}
	}

	internal static byte[] DecryptWithRegistryPassphraseKey(byte[] rgbDecryptMe)
	{
		return DecryptWithKeyAndReturnBytes(rgbDecryptMe, MasterKey);
	}

	internal static byte[] DecryptWithRegistryPassphraseKey(byte[] rgbDecryptMe, SPFarm farm)
	{
		return DecryptWithKeyAndReturnBytes(rgbDecryptMe, GetMasterKey(farm));
	}

	internal static byte[] DecryptWithKeyAndReturnBytes(byte[] rgbDecryptMe, byte[] rgbKey)
	{
		SecureString secureString = DecryptWithKey(rgbDecryptMe, rgbKey);
		string s = SPSecureString.ToString(secureString);
		return Convert.FromBase64String(s);
	}

	private static byte[] GetFarmEncryptionKey()
	{
		SPFarm farm = Farm;
		return GetFarmEncryptionKey(farm);
	}

	private static byte[] GetFarmEncryptionKey(SPFarm farm)
	{
		byte[] rgbDecryptMe = null;
		byte[] array = null;
		if (null != farm && farm.StoredFarmEncryptionKey != null)
		{
			rgbDecryptMe = farm.StoredFarmEncryptionKey;
		}
		else if (s_rgbStoredFarmEncryptionKey != null)
		{
			rgbDecryptMe = s_rgbStoredFarmEncryptionKey;
		}
		else
		{
			array = GenerateRandomFarmEncryptionKey();
			byte[] array2 = MasterKey;
			if (array2 == null && SPManager.PeekIsUpgradeRunning())
			{
				array2 = V3RegKey;
			}
			StoreFarmEncryptionKey(array, array2, farm);
		}
		if (array == null)
		{
			array = DecryptWithRegistryPassphraseKey(rgbDecryptMe, farm);
		}
		return array;
	}

	private static byte[] GetMasterKey(SPFarm farm)
	{
		byte[] array = null;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName))
		{
			if (registryKey != null)
			{
				array = (byte[])registryKey.GetValue("CredentialKeyDPEnt");
				if (array != null)
				{
					if (null == farm)
					{
						farm = Farm;
					}
					byte[] optionalEntropy = farm.Id.ToByteArray();
					array = ProtectedData.Unprotect(array, optionalEntropy, DataProtectionScope.LocalMachine);
					return array;
				}
				array = (byte[])registryKey.GetValue("CredentialKeyDP");
				if (array != null)
				{
					array = ProtectedData.Unprotect(array, null, DataProtectionScope.LocalMachine);
					TryToAddDPEntropy(array);
					return array;
				}
				array = (byte[])registryKey.GetValue("CredentialKey");
				if (array != null)
				{
					TryToAddDPEntropy(array);
				}
			}
		}
		if (array == null)
		{
			if (FallBackToV3RegKey)
			{
				ULS.SendTraceTag(1731409204u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Current version's decryption key not found. Falling back to previous version's decryption key.");
				array = V3RegKey;
			}
			else
			{
				ULS.SendTraceTag(1731409205u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Decryption key not found not found in registry.");
			}
		}
		return array;
	}

	private static void TryToAddDPEntropy(byte[] rgbMasterKey)
	{
		SPFarm farm = Farm;
		if (!(null == farm))
		{
			UpdatePassphraseInRegistry(rgbMasterKey, farm);
			CleanUpUnprotectedData();
		}
	}

	private static void CleanUpUnprotectedData()
	{
		CleanUpKeys(keepEntropy: true);
	}

	private static void CleanUpKeys(bool keepEntropy)
	{
		string text;
		string name;
		if (keepEntropy)
		{
			text = "CredentialKeyDPEnt";
			name = "CredentialKeyDP";
		}
		else
		{
			text = "CredentialKeyDP";
			name = "CredentialKeyDPEnt";
		}
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree);
		if (registryKey == null)
		{
			ULS.SendTraceTag(1664299379u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open registry at {0}", SPConstants.FarmAdminKeyName);
			return;
		}
		byte[] array = (byte[])registryKey.GetValue(text);
		if (array == null)
		{
			ULS.SendTraceTag(1664299380u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to find registry value {0}", text);
		}
		else
		{
			registryKey.DeleteValue(name, throwOnMissingValue: false);
			registryKey.DeleteValue("CredentialKey", throwOnMissingValue: false);
		}
	}

	internal static void CleanupMasterKey()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.ApplicationCredentialKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree);
		if (registryKey == null)
		{
			ULS.SendTraceTag(1714972272u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open registry at {0}", SPConstants.ApplicationCredentialKeyName);
			return;
		}
		try
		{
			registryKey.DeleteSubKeyTree(SPUtilityInternal.VKEY_Secure);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1714972273u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Ignoring failure to delete {1} registry at {0}: {2}", SPConstants.ApplicationCredentialKeyName, SPUtilityInternal.VKEY_Secure, ex.Message);
		}
	}

	internal static void WriteInFarmAdminRegistry(string entryName, object entryValue)
	{
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree))
		{
			if (registryKey != null)
			{
				registryKey.SetValue(entryName, entryValue);
				return;
			}
		}
		using RegistryKey registryKey2 = SPServer.CreateFarmAdminRegistryKey(Registry.LocalMachine, SPConstants.FarmAdminKeyName);
		registryKey2.SetValue(entryName, entryValue);
	}

	internal static object ReadFromFarmAdminRegistry(string entryName)
	{
		object result = null;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName, RegistryKeyPermissionCheck.ReadSubTree))
		{
			if (registryKey != null)
			{
				result = registryKey.GetValue(entryName);
			}
		}
		return result;
	}

	internal static void DeleteFromFarmAdminRegistry(string entryName, bool throwOnMissingValue)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree);
		registryKey?.DeleteValue(entryName, throwOnMissingValue);
	}

	internal static void UpdatePassphraseInRegistry(byte[] value, SPFarm farm)
	{
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree))
		{
			if (registryKey != null)
			{
				UpdateRegistryHelper(registryKey, value, farm);
				return;
			}
		}
		using RegistryKey rkCredentialKey = SPServer.CreateFarmAdminRegistryKey(Registry.LocalMachine, SPConstants.FarmAdminKeyName);
		UpdateRegistryHelper(rkCredentialKey, value, farm);
	}

	private static void UpdateRegistryHelper(RegistryKey rkCredentialKey, byte[] value, SPFarm farm)
	{
		string name = "CredentialKeyDP";
		byte[] array = null;
		if (null != farm)
		{
			name = "CredentialKeyDPEnt";
			array = farm.Id.ToByteArray();
		}
		byte[] value2 = ProtectedData.Protect(value, array, DataProtectionScope.LocalMachine);
		rkCredentialKey.SetValue(name, value2, RegistryValueKind.Binary);
		if (array == null)
		{
			CleanUpKeys(keepEntropy: false);
		}
		else
		{
			CleanUpUnprotectedData();
		}
	}
}

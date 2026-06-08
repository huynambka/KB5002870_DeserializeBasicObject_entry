using System;
using System.Security;
using System.Security.Cryptography;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000823 RID: 2083
	internal static class SPCredentialManager
	{
		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x060055A5 RID: 21925 RVA: 0x0029854E File Offset: 0x0029674E
		// (set) Token: 0x060055A6 RID: 21926 RVA: 0x00298555 File Offset: 0x00296755
		internal static bool FallBackToV3RegKey
		{
			get
			{
				return SPCredentialManager.s_fallBackToV3RegKey;
			}
			set
			{
				SPCredentialManager.s_fallBackToV3RegKey = value;
			}
		}

		// Token: 0x060055A7 RID: 21927 RVA: 0x00298560 File Offset: 0x00296760
		internal static byte[] CreateKey(bool generateKeyIfNeeded, SecureString sstrPassphrase)
		{
			byte[] array;
			int num;
			if (generateKeyIfNeeded && (sstrPassphrase == null || string.IsNullOrEmpty(SPSecureString.ToString(sstrPassphrase))))
			{
				if (!SPAdvApi32.GenerateProtectedKey(out array, out num))
				{
					throw new ArgumentException(SPResource.GetString("CredentialKeyCreate", new object[] { num }));
				}
			}
			else if (!SPAdvApi32.DeriveProtectedKey(sstrPassphrase, out array, out num))
			{
				throw new ArgumentException(SPResource.GetString("CredentialKeyCreate", new object[] { num }));
			}
			return array;
		}

		// Token: 0x060055A8 RID: 21928 RVA: 0x002985DA File Offset: 0x002967DA
		internal static byte[] CreateMasterKey(bool generateKeyIfNeeded, SecureString sstrPassphrase)
		{
			return SPCredentialManager.CreateMasterKey(generateKeyIfNeeded, sstrPassphrase, false);
		}

		// Token: 0x060055A9 RID: 21929 RVA: 0x002985E4 File Offset: 0x002967E4
		internal static byte[] CreateMasterKey(bool generateKeyIfNeeded, SecureString sstrPassphrase, bool localOnly)
		{
			ULS.SendTraceTag(926037103U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.CreateMasterKey");
			byte[] array;
			if (sstrPassphrase == null && SPManager.PeekIsUpgradeRunning())
			{
				bool fallBackToV3RegKey = SPCredentialManager.FallBackToV3RegKey;
				SPCredentialManager.FallBackToV3RegKey = true;
				array = SPCredentialManager.MasterKey;
				SPCredentialManager.FallBackToV3RegKey = fallBackToV3RegKey;
			}
			else
			{
				array = SPCredentialManager.CreateKey(generateKeyIfNeeded, sstrPassphrase);
			}
			if (localOnly)
			{
				SPCredentialManager.UpdatePassphraseInRegistry(array, SPCredentialManager.Farm);
			}
			else
			{
				SPCredentialManager.MasterKey = array;
			}
			ULS.SendTraceTag(926037104U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.CreateMasterKey");
			return array;
		}

		// Token: 0x060055AA RID: 21930 RVA: 0x00298660 File Offset: 0x00296860
		internal static void SetMasterKey(byte[] rgbMasterKey)
		{
			SPCredentialManager.MasterKey = rgbMasterKey;
		}

		// Token: 0x060055AB RID: 21931 RVA: 0x00298668 File Offset: 0x00296868
		internal static byte[] EncryptWithKey(SecureString sstrPassphrase, byte[] rgbKey)
		{
			byte[] array = null;
			int num;
			if (!SPAdvApi32.EncryptWithProtectedKey(sstrPassphrase, rgbKey, out array, out num))
			{
				ULS.SendTraceTag(1647392633U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Encryption failed with error: {0} at {1}", new object[]
				{
					num,
					Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High)
				});
				throw new ArgumentException(SPResource.GetString("CredentialEncryptionError", new object[] { num }));
			}
			return array;
		}

		// Token: 0x060055AC RID: 21932 RVA: 0x002986DC File Offset: 0x002968DC
		internal static byte[] EncryptWithMasterKey(SecureString sstrPassphrase)
		{
			ULS.SendTraceTag(926037105U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.EncryptWithMasterKey");
			if (sstrPassphrase == null)
			{
				return null;
			}
			byte[] farmEncryptionKey = SPCredentialManager.GetFarmEncryptionKey();
			byte[] array = SPCredentialManager.EncryptWithKey(sstrPassphrase, farmEncryptionKey);
			ULS.SendTraceTag(926037107U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.EncryptWithMasterKey");
			return array;
		}

		// Token: 0x060055AD RID: 21933 RVA: 0x0029872C File Offset: 0x0029692C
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

		// Token: 0x060055AE RID: 21934 RVA: 0x0029876C File Offset: 0x0029696C
		internal static SecureString DecryptWithKey(byte[] rgbEncryptedPassphrase, byte[] rgbKey)
		{
			SecureString secureString = null;
			if (rgbEncryptedPassphrase == null)
			{
				ULS.SendTraceTag(1731409202U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Attempting to decrypt null data.");
			}
			if (rgbKey == null)
			{
				ULS.SendTraceTag(1731409203U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Attempting to do decryption using null key.");
			}
			int num;
			if (!SPAdvApi32.DecryptWithProtectedKey(rgbEncryptedPassphrase, rgbKey, out secureString, out num))
			{
				ULS.SendTraceTag(1647392634U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Decryption failed with error: {0} at {1}", new object[]
				{
					num,
					Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High)
				});
				throw new ArgumentException(SPResource.GetString("CredentialDecryptionError", new object[] { num }));
			}
			return secureString;
		}

		// Token: 0x060055AF RID: 21935 RVA: 0x00298814 File Offset: 0x00296A14
		internal static SecureString DecryptWithMasterKey(byte[] rgbEncryptedPassphrase, SPFarm farm)
		{
			ULS.SendTraceTag(926037108U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.DecryptWithMasterKey");
			if (rgbEncryptedPassphrase == null)
			{
				return null;
			}
			bool flag = true;
			SecureString secureString = null;
			if (SPCredentialManager.FallBackToV3RegKey)
			{
				byte[] array = SPCredentialManager.V3RegKey;
				try
				{
					secureString = SPCredentialManager.DecryptWithKey(rgbEncryptedPassphrase, array);
					flag = false;
				}
				catch
				{
					flag = true;
					ULS.SendTraceTag(946694510U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Could not use V3 registry for decryption. Using farm encryption key.");
				}
			}
			if (flag)
			{
				byte[] array = SPCredentialManager.GetFarmEncryptionKey(farm);
				secureString = SPCredentialManager.DecryptWithKey(rgbEncryptedPassphrase, array);
			}
			ULS.SendTraceTag(926037110U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.DecryptWithMasterKey");
			return secureString;
		}

		// Token: 0x060055B0 RID: 21936 RVA: 0x002988B0 File Offset: 0x00296AB0
		internal static void CreateApplicationCrendentialKey(SecureString sstrPassphrase)
		{
			ULS.SendTraceTag(943208570U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.CreateApplicationCrendentialKey");
			byte[] array;
			int num;
			if (sstrPassphrase == null)
			{
				array = null;
			}
			else if (!SPAdvApi32.DeriveProtectedKey(sstrPassphrase, out array, out num))
			{
				throw new ArgumentException(SPResource.GetString("AppCredentialKeyCreate", new object[] { num }));
			}
			SPCredentialManager.ApplicationCredentialKey = array;
			ULS.SendTraceTag(943208801U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.CreateApplicationCrendentialKey");
		}

		// Token: 0x060055B1 RID: 21937 RVA: 0x00298924 File Offset: 0x00296B24
		internal static byte[] EncryptWithApplicationCredentialKey(SecureString sstrPassphrase)
		{
			ULS.SendTraceTag(943208802U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.EncryptWithApplicationCredentialKey");
			if (sstrPassphrase == null)
			{
				return null;
			}
			byte[] array = null;
			byte[] applicationCredentialKey = SPCredentialManager.ApplicationCredentialKey;
			if (applicationCredentialKey == null)
			{
				ULS.SendTraceTag(35399821U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Can't retrieve the application credential key.");
				throw new SPException(SPResource.GetString("MissingAppCredentialKeyInfo", new object[0]));
			}
			int num;
			if (!SPAdvApi32.EncryptWithProtectedKey(sstrPassphrase, applicationCredentialKey, out array, out num))
			{
				ULS.SendTraceTag(1647392816U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Encryption failed with error: {0} at {1}", new object[]
				{
					num,
					Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High)
				});
				throw new ArgumentException(SPResource.GetString("CredentialEncryptionError", new object[] { num }));
			}
			ULS.SendTraceTag(943208803U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.EncryptWithApplicationCredentialKey");
			return array;
		}

		// Token: 0x060055B2 RID: 21938 RVA: 0x00298A04 File Offset: 0x00296C04
		internal static SecureString DecryptWithApplicationCredentialKey(byte[] rgbEncryptedPassphrase)
		{
			ULS.SendTraceTag(943208804U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entering SPCredentialManager.DecryptWithApplicationCredentialKey");
			if (rgbEncryptedPassphrase == null)
			{
				return null;
			}
			SecureString secureString = null;
			byte[] applicationCredentialKey = SPCredentialManager.ApplicationCredentialKey;
			if (applicationCredentialKey == null)
			{
				ULS.SendTraceTag(35399822U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Can't retrieve the application credential key.");
				throw new SPException(SPResource.GetString("MissingAppCredentialKeyInfo", new object[0]));
			}
			int num;
			if (!SPAdvApi32.DecryptWithProtectedKey(rgbEncryptedPassphrase, applicationCredentialKey, out secureString, out num))
			{
				ULS.SendTraceTag(1647392817U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Decryption failed with error: {0} at {1}", new object[]
				{
					num,
					Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High)
				});
				throw new ArgumentException(SPResource.GetString("CredentialDecryptionError", new object[] { num }));
			}
			ULS.SendTraceTag(943208805U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPCredentialManager.DecryptWithApplicationCredentialKey");
			return secureString;
		}

		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x060055B3 RID: 21939 RVA: 0x00298AE4 File Offset: 0x00296CE4
		// (set) Token: 0x060055B4 RID: 21940 RVA: 0x00298B07 File Offset: 0x00296D07
		internal static SPFarm Farm
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					return SPCredentialManager.s_farm;
				}
				return local;
			}
			set
			{
				SPCredentialManager.s_farm = value;
			}
		}

		// Token: 0x170017F0 RID: 6128
		// (get) Token: 0x060055B5 RID: 21941 RVA: 0x00298B0F File Offset: 0x00296D0F
		// (set) Token: 0x060055B6 RID: 21942 RVA: 0x00298B16 File Offset: 0x00296D16
		internal static byte[] StoredFarmEncryptionKey
		{
			get
			{
				return SPCredentialManager.s_rgbStoredFarmEncryptionKey;
			}
			set
			{
				SPCredentialManager.s_rgbStoredFarmEncryptionKey = value;
			}
		}

		// Token: 0x060055B7 RID: 21943 RVA: 0x00298B1E File Offset: 0x00296D1E
		internal static void ClearTemporaryStorage()
		{
			SPCredentialManager.s_rgbStoredFarmEncryptionKey = null;
			SPCredentialManager.s_farm = null;
		}

		// Token: 0x060055B8 RID: 21944 RVA: 0x00298B2C File Offset: 0x00296D2C
		internal static byte[] GenerateRandomFarmEncryptionKey()
		{
			byte[] array;
			int num;
			if (!SPAdvApi32.GenerateProtectedKey(out array, out num))
			{
				throw new ArgumentException(SPResource.GetString("CredentialKeyCreate", new object[] { num }));
			}
			return array;
		}

		// Token: 0x060055B9 RID: 21945 RVA: 0x00298B68 File Offset: 0x00296D68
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
			string text = Convert.ToBase64String(rgbFarmEncryptionKey);
			SecureString secureString = SPSecureString.FromString(text);
			SPCredentialManager.s_rgbStoredFarmEncryptionKey = SPCredentialManager.EncryptWithKey(secureString, rgbMasterKey);
			if (null != farm)
			{
				farm.StoredFarmEncryptionKey = SPCredentialManager.s_rgbStoredFarmEncryptionKey;
			}
		}

		// Token: 0x060055BA RID: 21946 RVA: 0x00298BBF File Offset: 0x00296DBF
		internal static byte[] DecryptWithRegistryPassphraseKey(byte[] rgbDecryptMe)
		{
			return SPCredentialManager.DecryptWithKeyAndReturnBytes(rgbDecryptMe, SPCredentialManager.MasterKey);
		}

		// Token: 0x060055BB RID: 21947 RVA: 0x00298BCC File Offset: 0x00296DCC
		internal static byte[] DecryptWithRegistryPassphraseKey(byte[] rgbDecryptMe, SPFarm farm)
		{
			return SPCredentialManager.DecryptWithKeyAndReturnBytes(rgbDecryptMe, SPCredentialManager.GetMasterKey(farm));
		}

		// Token: 0x060055BC RID: 21948 RVA: 0x00298BDC File Offset: 0x00296DDC
		internal static byte[] DecryptWithKeyAndReturnBytes(byte[] rgbDecryptMe, byte[] rgbKey)
		{
			SecureString secureString = SPCredentialManager.DecryptWithKey(rgbDecryptMe, rgbKey);
			string text = SPSecureString.ToString(secureString);
			return Convert.FromBase64String(text);
		}

		// Token: 0x060055BD RID: 21949 RVA: 0x00298C00 File Offset: 0x00296E00
		private static byte[] GetFarmEncryptionKey()
		{
			SPFarm farm = SPCredentialManager.Farm;
			return SPCredentialManager.GetFarmEncryptionKey(farm);
		}

		// Token: 0x060055BE RID: 21950 RVA: 0x00298C1C File Offset: 0x00296E1C
		private static byte[] GetFarmEncryptionKey(SPFarm farm)
		{
			byte[] array = null;
			byte[] array2 = null;
			if (null != farm && farm.StoredFarmEncryptionKey != null)
			{
				array = farm.StoredFarmEncryptionKey;
			}
			else if (SPCredentialManager.s_rgbStoredFarmEncryptionKey != null)
			{
				array = SPCredentialManager.s_rgbStoredFarmEncryptionKey;
			}
			else
			{
				array2 = SPCredentialManager.GenerateRandomFarmEncryptionKey();
				byte[] array3 = SPCredentialManager.MasterKey;
				if (array3 == null && SPManager.PeekIsUpgradeRunning())
				{
					array3 = SPCredentialManager.V3RegKey;
				}
				SPCredentialManager.StoreFarmEncryptionKey(array2, array3, farm);
			}
			if (array2 == null)
			{
				array2 = SPCredentialManager.DecryptWithRegistryPassphraseKey(array, farm);
			}
			return array2;
		}

		// Token: 0x170017F1 RID: 6129
		// (get) Token: 0x060055BF RID: 21951 RVA: 0x00298C88 File Offset: 0x00296E88
		private static byte[] V3RegKey
		{
			get
			{
				byte[] array = null;
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEV3FarmAdmin))
				{
					if (registryKey != null)
					{
						array = (byte[])registryKey.GetValue("CredentialKey");
					}
				}
				return array;
			}
		}

		// Token: 0x060055C0 RID: 21952 RVA: 0x00298CD8 File Offset: 0x00296ED8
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
							farm = SPCredentialManager.Farm;
						}
						byte[] array2 = farm.Id.ToByteArray();
						array = ProtectedData.Unprotect(array, array2, DataProtectionScope.LocalMachine);
						return array;
					}
					array = (byte[])registryKey.GetValue("CredentialKeyDP");
					if (array != null)
					{
						array = ProtectedData.Unprotect(array, null, DataProtectionScope.LocalMachine);
						SPCredentialManager.TryToAddDPEntropy(array);
						return array;
					}
					array = (byte[])registryKey.GetValue("CredentialKey");
					if (array != null)
					{
						SPCredentialManager.TryToAddDPEntropy(array);
					}
				}
			}
			if (array == null)
			{
				if (SPCredentialManager.FallBackToV3RegKey)
				{
					ULS.SendTraceTag(1731409204U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Current version's decryption key not found. Falling back to previous version's decryption key.");
					array = SPCredentialManager.V3RegKey;
				}
				else
				{
					ULS.SendTraceTag(1731409205U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Decryption key not found not found in registry.");
				}
			}
			return array;
		}

		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x060055C1 RID: 21953 RVA: 0x00298DE0 File Offset: 0x00296FE0
		// (set) Token: 0x060055C2 RID: 21954 RVA: 0x00298DE8 File Offset: 0x00296FE8
		internal static byte[] MasterKey
		{
			get
			{
				return SPCredentialManager.GetMasterKey(null);
			}
			private set
			{
				SPFarm farm = SPCredentialManager.Farm;
				byte[] array;
				if (SPCredentialManager.s_rgbStoredFarmEncryptionKey == null && (null == farm || farm.StoredFarmEncryptionKey == null))
				{
					array = SPCredentialManager.GenerateRandomFarmEncryptionKey();
				}
				else
				{
					byte[] storedFarmEncryptionKey;
					if (null != farm && farm.StoredFarmEncryptionKey != null)
					{
						storedFarmEncryptionKey = farm.StoredFarmEncryptionKey;
					}
					else
					{
						storedFarmEncryptionKey = SPCredentialManager.s_rgbStoredFarmEncryptionKey;
					}
					byte[] array2 = SPCredentialManager.MasterKey;
					if (array2 == null)
					{
						array2 = value;
					}
					SecureString secureString = null;
					try
					{
						secureString = SPCredentialManager.DecryptWithKey(storedFarmEncryptionKey, array2);
					}
					catch (Exception)
					{
						throw new ArgumentException(SPResource.GetString("CredentialDecryptionErrorCheckPassphrase", new object[0]));
					}
					string text = SPSecureString.ToString(secureString);
					array = Convert.FromBase64String(text);
				}
				SPCredentialManager.StoreFarmEncryptionKey(array, value, farm);
				SPCredentialManager.UpdatePassphraseInRegistry(value, farm);
			}
		}

		// Token: 0x060055C3 RID: 21955 RVA: 0x00298EA0 File Offset: 0x002970A0
		private static void TryToAddDPEntropy(byte[] rgbMasterKey)
		{
			SPFarm farm = SPCredentialManager.Farm;
			if (null == farm)
			{
				return;
			}
			SPCredentialManager.UpdatePassphraseInRegistry(rgbMasterKey, farm);
			SPCredentialManager.CleanUpUnprotectedData();
		}

		// Token: 0x060055C4 RID: 21956 RVA: 0x00298EC9 File Offset: 0x002970C9
		private static void CleanUpUnprotectedData()
		{
			SPCredentialManager.CleanUpKeys(true);
		}

		// Token: 0x060055C5 RID: 21957 RVA: 0x00298ED4 File Offset: 0x002970D4
		private static void CleanUpKeys(bool keepEntropy)
		{
			string text;
			string text2;
			if (keepEntropy)
			{
				text = "CredentialKeyDPEnt";
				text2 = "CredentialKeyDP";
			}
			else
			{
				text = "CredentialKeyDP";
				text2 = "CredentialKeyDPEnt";
			}
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree))
			{
				if (registryKey == null)
				{
					ULS.SendTraceTag(1664299379U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open registry at {0}", new object[] { SPConstants.FarmAdminKeyName });
				}
				else if ((byte[])registryKey.GetValue(text) == null)
				{
					ULS.SendTraceTag(1664299380U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to find registry value {0}", new object[] { text });
				}
				else
				{
					registryKey.DeleteValue(text2, false);
					registryKey.DeleteValue("CredentialKey", false);
				}
			}
		}

		// Token: 0x060055C6 RID: 21958 RVA: 0x00298FA4 File Offset: 0x002971A4
		internal static void CleanupMasterKey()
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.ApplicationCredentialKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree))
			{
				if (registryKey == null)
				{
					ULS.SendTraceTag(1714972272U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to open registry at {0}", new object[] { SPConstants.ApplicationCredentialKeyName });
				}
				else
				{
					try
					{
						registryKey.DeleteSubKeyTree(SPUtilityInternal.VKEY_Secure);
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(1714972273U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Ignoring failure to delete {1} registry at {0}: {2}", new object[]
						{
							SPConstants.ApplicationCredentialKeyName,
							SPUtilityInternal.VKEY_Secure,
							ex.Message
						});
					}
				}
			}
		}

		// Token: 0x060055C7 RID: 21959 RVA: 0x0029905C File Offset: 0x0029725C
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
			using (RegistryKey registryKey2 = SPServer.CreateFarmAdminRegistryKey(Registry.LocalMachine, SPConstants.FarmAdminKeyName))
			{
				registryKey2.SetValue(entryName, entryValue);
			}
		}

		// Token: 0x060055C8 RID: 21960 RVA: 0x002990D4 File Offset: 0x002972D4
		internal static object ReadFromFarmAdminRegistry(string entryName)
		{
			object obj = null;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName, RegistryKeyPermissionCheck.ReadSubTree))
			{
				if (registryKey != null)
				{
					obj = registryKey.GetValue(entryName);
				}
			}
			return obj;
		}

		// Token: 0x060055C9 RID: 21961 RVA: 0x0029911C File Offset: 0x0029731C
		internal static void DeleteFromFarmAdminRegistry(string entryName, bool throwOnMissingValue)
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree))
			{
				if (registryKey != null)
				{
					registryKey.DeleteValue(entryName, throwOnMissingValue);
				}
			}
		}

		// Token: 0x060055CA RID: 21962 RVA: 0x00299164 File Offset: 0x00297364
		internal static void UpdatePassphraseInRegistry(byte[] value, SPFarm farm)
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.FarmAdminKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree))
			{
				if (registryKey != null)
				{
					SPCredentialManager.UpdateRegistryHelper(registryKey, value, farm);
					return;
				}
			}
			using (RegistryKey registryKey2 = SPServer.CreateFarmAdminRegistryKey(Registry.LocalMachine, SPConstants.FarmAdminKeyName))
			{
				SPCredentialManager.UpdateRegistryHelper(registryKey2, value, farm);
			}
		}

		// Token: 0x060055CB RID: 21963 RVA: 0x002991DC File Offset: 0x002973DC
		private static void UpdateRegistryHelper(RegistryKey rkCredentialKey, byte[] value, SPFarm farm)
		{
			string text = "CredentialKeyDP";
			byte[] array = null;
			if (null != farm)
			{
				text = "CredentialKeyDPEnt";
				array = farm.Id.ToByteArray();
			}
			byte[] array2 = ProtectedData.Protect(value, array, DataProtectionScope.LocalMachine);
			rkCredentialKey.SetValue(text, array2, RegistryValueKind.Binary);
			if (array == null)
			{
				SPCredentialManager.CleanUpKeys(false);
				return;
			}
			SPCredentialManager.CleanUpUnprotectedData();
		}

		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x060055CC RID: 21964 RVA: 0x0029928C File Offset: 0x0029748C
		// (set) Token: 0x060055CD RID: 21965 RVA: 0x002992C0 File Offset: 0x002974C0
		private static byte[] ApplicationCredentialKey
		{
			get
			{
				byte[] rgbMasterKey = null;
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.ApplicationCredentialKeyName))
					{
						if (registryKey != null)
						{
							rgbMasterKey = (byte[])registryKey.GetValue(SPConstants.ApplicationCredentialValueName);
						}
					}
				});
				return rgbMasterKey;
			}
			set
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPConstants.ApplicationCredentialKeyName, RegistryKeyPermissionCheck.ReadWriteSubTree))
				{
					if (registryKey != null)
					{
						if (value != null)
						{
							registryKey.SetValue(SPConstants.ApplicationCredentialValueName, value, RegistryValueKind.Binary);
						}
						else
						{
							registryKey.DeleteValue(SPConstants.ApplicationCredentialValueName, false);
						}
					}
					else if (value != null)
					{
						ULS.SendTraceTag(943208806U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "{0}", new object[] { "Missing Application credential regkey" });
						throw new SPException(SPResource.GetString("MissingAppCredentialKeyInfo", new object[0]));
					}
				}
			}
		}

		// Token: 0x0400347D RID: 13437
		private static bool s_fallBackToV3RegKey;

		// Token: 0x0400347E RID: 13438
		private static SPFarm s_farm;

		// Token: 0x0400347F RID: 13439
		private static byte[] s_rgbStoredFarmEncryptionKey;
	}
}

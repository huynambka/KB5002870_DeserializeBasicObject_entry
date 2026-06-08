using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SecureStoreService.Server;

internal sealed class SecureStoreRegistry : IDisposable
{
	internal delegate void DefaultDelegate();

	private const int RsaKeyLength = 2048;

	private const string RsaKeyVersion = "1";

	private Guid appId;

	private byte[] publicKey;

	private MasterSecretKey secretKey;

	private CspParameters cspParameters;

	private RSACryptoServiceProvider rsaProvider;

	private object syncRoot = new object();

	private object rsaSyncRoot = new object();

	private object publicKeySyncRoot = new object();

	private object cspSyncRoot = new object();

	private byte[] passPhraseHash;

	private SecureStoreServiceApplication CurrentApplication => SPFarm.Local.GetObject(appId) as SecureStoreServiceApplication;

	private string Name => ((SPPersistedObject)CurrentApplication).Name;

	private RSACryptoServiceProvider RSAProvider
	{
		get
		{
			if (rsaProvider == null)
			{
				lock (rsaSyncRoot)
				{
					if (rsaProvider == null)
					{
						lock (cspSyncRoot)
						{
							try
							{
								rsaProvider = new RSACryptoServiceProvider(2048, cspParameters);
							}
							catch (UnauthorizedAccessException)
							{
								ULS.SendTraceTag(1714911029u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Secure Store Service Application '{0} (Id: {1})' encountered Authorization failure. The app pool '{2}' identity does not have permission for Secure Store Application.", ((SPPersistedObject)CurrentApplication).Name, ((SPPersistedObject)CurrentApplication).Id, ((SPIisWebServiceApplication)CurrentApplication).ApplicationPool.Name);
								throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SecureStore_KM_AccessDeniedToReadCspParameters"));
							}
						}
					}
				}
			}
			return rsaProvider;
		}
	}

	public MasterSecretKey SecretKey
	{
		get
		{
			if (secretKey == null)
			{
				ULS.SendTraceTag(1701214003u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "SecretKey is not initialized.");
			}
			return secretKey;
		}
	}

	public byte[] PublicKey
	{
		get
		{
			if (publicKey == null)
			{
				lock (publicKeySyncRoot)
				{
					if (publicKey == null)
					{
						publicKey = Encoding.UTF8.GetBytes(RSAProvider.ToXmlString(includePrivateParameters: false));
					}
				}
			}
			return publicKey;
		}
	}

	public bool IsSecretKeyPopulated => secretKey != null;

	public byte[] ChangeKeyPassphrase => passPhraseHash;

	private SecureStoreRegistry(SecureStoreServiceApplication app)
	{
		appId = ((SPPersistedObject)app).Id;
		ULS.SendTraceTag(1714911027u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Loading CspParameters with the container : {0}", ((SPPersistedObject)CurrentApplication).Id.ToString());
		cspParameters = new CspParameters();
		cspParameters.KeyContainerName = GetKeyContainerName();
		cspParameters.Flags = CspProviderFlags.UseMachineKeyStore;
		ULS.SendTraceTag(1714911028u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "CspParameters with the container : {0} loaded.", ((SPPersistedObject)CurrentApplication).Id.ToString());
	}

	~SecureStoreRegistry()
	{
		Dispose(disposing: false);
	}

	public static SecureStoreRegistry Open(SecureStoreServiceApplication app)
	{
		ArgumentValidator.Validate(app, "app");
		return new SecureStoreRegistry(app);
	}

	public void Delete()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(1701214004u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Deleting SecureStoreRegistry for application : {0}", Name);
		lock (cspSyncRoot)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					DeleteKeyContainer(cspParameters);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		ULS.SendTraceTag(1701214005u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Deleted.");
	}

	public void Set(byte[] pKey, byte[] pIV, byte[] pChecksum, int pVersion)
	{
		ArgumentValidator.Validate(pKey, "pKey");
		ArgumentValidator.Validate(pIV, "pIV");
		ArgumentValidator.Validate(pChecksum, "pChecksum");
		ULS.SendTraceTag(1701214006u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Setting SecureStoreRegistry with key, iv and checksum for application '{0}'", Name);
		byte[] pSecureKey = CryptoHelper.EncryptUsingDpApi(pKey);
		lock (syncRoot)
		{
			if (secretKey == null)
			{
				secretKey = new MasterSecretKey(pSecureKey, pChecksum, pIV, pVersion);
			}
			else
			{
				secretKey.Update(pSecureKey, pChecksum, pIV, pVersion);
			}
		}
		ULS.SendTraceTag(1701214007u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Setting of SecureStoreRegistry values done.");
	}

	public void SetChangeKeyPassphrase(byte[] pPassPhraseHash)
	{
		ArgumentValidator.Validate(pPassPhraseHash, "pPassPhraseHash");
		ULS.SendTraceTag(1701214008u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SetChangeKeyPassphrase called with new passphrase hash for application '{0}'.", Name);
		passPhraseHash = pPassPhraseHash;
	}

	public void DeletePassphrase()
	{
		passPhraseHash = null;
	}

	public void GrantAccess(IList<string> users)
	{
		AclKeyContainer(users);
	}

	public bool IsContextServiceAccount()
	{
		if ((SPPersistedObject)(object)CurrentApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException();
		}
		return ((SPIisWebServiceApplication)CurrentApplication).ApplicationPool.GetSecurityIdentifier() == WindowsIdentity.GetCurrent().User;
	}

	public void ClearCachedKeys()
	{
		if (secretKey != null)
		{
			SecureStringHelper.ClearBytes(secretKey.SecureKey);
			secretKey = null;
		}
	}

	public byte[] DecryptWithCspParameters(byte[] blob)
	{
		ArgumentValidator.Validate(blob, "blob");
		return RSAProvider.Decrypt(blob, fOAEP: true);
	}

	public byte[] EncryptWithCspParameters(byte[] blob)
	{
		ArgumentValidator.Validate(blob, "blob");
		return RSAProvider.Encrypt(blob, fOAEP: true);
	}

	private string GetKeyContainerName()
	{
		SecurityIdentifier securityIdentifier = ((SPIisWebServiceApplication)CurrentApplication).ApplicationPool.GetSecurityIdentifier();
		return ((SPPersistedObject)CurrentApplication).Id.ToString() + securityIdentifier.ToString() + "_1";
	}

	private void AclKeyContainer(IList<string> users)
	{
		ArgumentValidator.Validate(users, "users");
		lock (cspSyncRoot)
		{
			if (cspParameters.CryptoKeySecurity == null)
			{
				cspParameters.CryptoKeySecurity = new CryptoKeySecurity();
				foreach (string user in users)
				{
					if (user != null)
					{
						ULS.SendTraceTag(1714911030u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Resolving '{0}' as NTAccount", user);
						NTAccount nTAccount = new NTAccount(user);
						ULS.SendTraceTag(1714911031u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "'{0}' resolved as NTAccount '{1}'", user, nTAccount.Value);
						SecurityIdentifier identity = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
						CryptoKeyAccessRule rule = new CryptoKeyAccessRule(identity, CryptoKeyRights.FullControl, AccessControlType.Allow);
						cspParameters.CryptoKeySecurity.AddAccessRule(rule);
					}
				}
				try
				{
					using (new RSACryptoServiceProvider(2048, cspParameters))
					{
					}
				}
				catch (CryptographicException ex)
				{
					ULS.SendTraceTag(1714911032u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Key container '{0}' is already ACLed. ACL code running as '{1}', Exception : {2}", cspParameters.KeyContainerName, WindowsIdentity.GetCurrent().Name, ex);
				}
			}
			lock (rsaSyncRoot)
			{
				rsaProvider = null;
			}
		}
		foreach (string user2 in users)
		{
			ULS.SendTraceTag(1714911033u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "ACLed key container for user '{0}'", user2);
		}
	}

	private void DeleteKeyContainer(CspParameters cspParametersForDelete)
	{
		ULS.SendTraceTag(1714911073u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "DeleteKeyContainer called for secure store '{0}'", Name);
		CspKeyContainerInfo cspKeyContainerInfo = new CspKeyContainerInfo(cspParametersForDelete);
		try
		{
			cspParametersForDelete.CryptoKeySecurity = cspKeyContainerInfo.CryptoKeySecurity;
		}
		catch (PrivilegeNotHeldException)
		{
			ULS.SendTraceTag(1714911074u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Account '{0}' does not have access to key container.", WindowsIdentity.GetCurrent().Name);
		}
		catch (CryptographicException)
		{
			ULS.SendTraceTag(1714911075u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "DeleteKeyContainer does not exist for secure store '{1}'", Name);
			return;
		}
		ULS.SendTraceTag(1714911076u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Deleting key container for application : {0}", Name);
		bool flag = false;
		if (cspParametersForDelete.CryptoKeySecurity != null)
		{
			foreach (CryptoKeyAccessRule accessRule in cspParametersForDelete.CryptoKeySecurity.GetAccessRules(includeExplicit: true, includeInherited: false, typeof(NTAccount)))
			{
				if (accessRule.IdentityReference.Equals(WindowsIdentity.GetCurrent()))
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(1714911077u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "User '{0}' does not have the permission to delete key container '{1}' for secure store application '{2}'", WindowsIdentity.GetCurrent().Name, GetKeyContainerName(), Name);
			return;
		}
		try
		{
			using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048, cspParametersForDelete);
			rSACryptoServiceProvider.PersistKeyInCsp = false;
			rSACryptoServiceProvider.Clear();
		}
		catch (CryptographicException ex3)
		{
			ULS.SendTraceTag(1714911078u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unable to delete key container '{0}' for application '{1}', code running as '{2}', Exception : {3}", GetKeyContainerName(), Name, WindowsIdentity.GetCurrent().Name, ex3);
		}
		ULS.SendTraceTag(1714911079u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Key container deleted for application : {0}", Name);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (rsaProvider != null)
			{
				rsaProvider.Clear();
				((IDisposable)rsaProvider).Dispose();
			}
			cspParameters = null;
		}
	}
}

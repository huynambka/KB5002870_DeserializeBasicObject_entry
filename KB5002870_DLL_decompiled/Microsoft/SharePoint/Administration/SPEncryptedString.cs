using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("5F5CB964-874A-41af-8319-09FBF606BAC3")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPEncryptedString : SPPersistedObject
{
	[Persisted]
	private byte[] m_EncryptedString;

	[Persisted]
	private Guid m_OwnerId = Guid.Empty;

	private SecureString m_SecureStringValue;

	private bool m_IsSecureStringSet;

	private bool m_ThrowOnUpdate = true;

	public Guid OwnerId => m_OwnerId;

	public SecureString SecureStringValue
	{
		get
		{
			CheckCredentialLock();
			SecureString secureStringValue = GetSecureStringValue();
			CheckCredentialLock();
			return secureStringValue;
		}
	}

	public override string TypeName => SPResource.GetString("EncryptedStringTypeName");

	public SPEncryptedString()
	{
	}

	public SPEncryptedString(string name, SPPersistedObject owner)
		: this(name, owner, farmIsParent: true)
	{
	}

	public SPEncryptedString(string name, SPPersistedObject owner, bool farmIsParent)
		: base((name != null) ? name : Guid.NewGuid().ToString("D"), farmIsParent ? owner.Farm : owner)
	{
		m_OwnerId = owner.Id;
	}

	public void UpdateSecureStringValue(SecureString value)
	{
		CheckCredentialLock();
		SetSecureStringValue(value);
		base.Update();
		CheckCredentialLock();
	}

	public override void Update()
	{
		if (m_ThrowOnUpdate)
		{
			throw new InvalidOperationException(SPResource.GetString("CredentialUpdateEncryptedString"));
		}
		CheckCredentialLock();
		base.Update();
		m_ThrowOnUpdate = true;
		CheckCredentialLock();
	}

	internal void UpgradeToV4Encryption()
	{
		SecureString secureString = null;
		bool fallBackToV3RegKey = SPCredentialManager.FallBackToV3RegKey;
		try
		{
			if (null != base.Farm && null == SPCredentialManager.Farm)
			{
				SPCredentialManager.Farm = base.Farm;
			}
			SPCredentialManager.FallBackToV3RegKey = true;
			secureString = SecureStringValue;
			SetSecureStringValue(secureString);
			UpdateInternal();
		}
		finally
		{
			SPCredentialManager.FallBackToV3RegKey = fallBackToV3RegKey;
		}
	}

	internal void GetAndCacheSecureStringValue(byte[] rgbAlternateKey)
	{
		if (!m_IsSecureStringSet)
		{
			m_SecureStringValue = GetSecureStringValue(rgbAlternateKey);
			m_IsSecureStringSet = true;
		}
	}

	internal SecureString GetSecureStringValue()
	{
		return GetSecureStringValue(null);
	}

	internal SecureString GetSecureStringValue(byte[] rgbAlternateKey)
	{
		ULS.SendTraceTag(926037357u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entering SPEncryptedString.GetSecureStringValue({0},{1})", new object[2] { base.Id, m_OwnerId }));
		SecureString secureString = null;
		try
		{
			secureString = SPCredentialManager.DecryptWithMasterKey(m_EncryptedString, base.Farm);
		}
		catch
		{
			if (rgbAlternateKey == null)
			{
				throw;
			}
			secureString = DecryptWithCustomKey(rgbAlternateKey);
		}
		ULS.SendTraceTag(926037358u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPEncryptedString.GetSecureStringValue");
		return secureString;
	}

	internal SecureString DecryptWithCustomKey(byte[] rgbAlternateKey)
	{
		return SPCredentialManager.DecryptWithKey(m_EncryptedString, rgbAlternateKey);
	}

	internal void UpdateCachedSecureStringValue()
	{
		if (!m_IsSecureStringSet)
		{
			throw new InvalidOperationException();
		}
		SetSecureStringValue(m_SecureStringValue);
		base.Update();
		m_SecureStringValue.Dispose();
		m_SecureStringValue = null;
		m_IsSecureStringSet = false;
	}

	internal void SetSecureStringValue(SecureString sstrValue)
	{
		ULS.SendTraceTag(926037359u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entering SPEncryptedString.SetSecureStringValue({0},{1})", new object[2] { base.Id, m_OwnerId }));
		byte[] encryptedString = SPCredentialManager.EncryptWithMasterKey(sstrValue);
		m_EncryptedString = encryptedString;
		ULS.SendTraceTag(926037360u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPEncryptedString.SetSecureStringValue");
	}

	internal void UpdateInternal()
	{
		base.Update();
	}

	private void CheckCredentialLock()
	{
		if (SPFarm.Joined && CredentialLockExists(base.Farm))
		{
			throw new InvalidOperationException(SPResource.GetString("CredentialLockActive"));
		}
	}

	internal static bool CredentialLockExists(SPFarm farm)
	{
		SPTimerService timerService = farm.TimerService;
		if (timerService == null)
		{
			return false;
		}
		SPMasterPassphraseDeploymentJobDefinition value = timerService.JobDefinitions.GetValue<SPMasterPassphraseDeploymentJobDefinition>("job-admin-passphrase-change");
		if (value == null)
		{
			return false;
		}
		return true;
	}
}

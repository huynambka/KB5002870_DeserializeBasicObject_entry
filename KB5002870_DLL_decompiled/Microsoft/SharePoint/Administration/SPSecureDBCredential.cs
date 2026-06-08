using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("09778627-01A0-4F5D-AAC2-AF4DB10F7EC0")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSecureDBCredential : SPPersistedObject, IAbsCredentialObject
{
	[Persisted]
	private string m_Username;

	[Persisted]
	private string m_Password;

	[Persisted]
	private SPEncryptedString m_EncryptedPassword;

	private string m_CachedEncryptedPassword;

	[Persisted]
	private bool m_NeedEncryptPassword;

	private SecureString m_PasswordToUpdate;

	private bool m_bNeedUpdate;

	[Persisted]
	private string m_regkeylocation;

	private long m_oldversion;

	private bool m_readonly;

	protected bool NoEntropy;

	internal bool EncryptPassword
	{
		get
		{
			return m_NeedEncryptPassword;
		}
		set
		{
			m_NeedEncryptPassword = value;
		}
	}

	public string Username
	{
		get
		{
			return m_Username;
		}
		set
		{
			if (null != base.Farm && !base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bNeedUpdate = true;
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(3699275u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Set the username as NULL from old username:{0}", m_Username);
				if (m_NeedEncryptPassword)
				{
					throw new SecurityException(SPResource.GetString("AccessDenied"));
				}
				value = null;
			}
			m_Username = value;
		}
	}

	internal string RegKeyName => Name;

	internal string RegKeyLocation => m_regkeylocation;

	public string Password
	{
		get
		{
			if (m_readonly)
			{
				return m_CachedEncryptedPassword;
			}
			if (m_PasswordToUpdate != null)
			{
				return SPSecureString.ToString(m_PasswordToUpdate);
			}
			if (EncryptPassword)
			{
				return GetSecuredPassword();
			}
			return m_Password;
		}
		set
		{
			if (m_readonly)
			{
				throw new InvalidOperationException("Unable to update Password because the object is read only.");
			}
			SPFarm farm = base.Farm;
			if (null != farm && !farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_bNeedUpdate = true;
			if (string.IsNullOrEmpty(value))
			{
				m_Password = null;
				if (EncryptPassword)
				{
					m_EncryptedPassword = null;
					m_CachedEncryptedPassword = null;
				}
			}
			else
			{
				m_PasswordToUpdate = SPSecureString.FromString(value);
			}
		}
	}

	internal bool PasswordChanged => null != m_PasswordToUpdate;

	internal bool NeedUpdate => m_bNeedUpdate;

	internal static SPSecureDBCredential EnsureDefaultSettings(string name, bool bNeedEncrypt, string regkeyLocation, SPPersistedObject parent)
	{
		if (parent != null)
		{
			return new SPSecureDBCredential(name, bNeedEncrypt, regkeyLocation, parent);
		}
		return null;
	}

	public SPSecureDBCredential()
	{
	}

	internal SPSecureDBCredential(string name, bool bNeedEncrypt, string regkeyLocation, SPPersistedObject parent)
		: base(name, parent)
	{
		m_NeedEncryptPassword = bNeedEncrypt;
		m_regkeylocation = regkeyLocation;
	}

	internal virtual SPSecureDBCredential Create(string name, string userName, string regkeyLocation, SPPersistedObject parent)
	{
		SPSecureDBCredential sPSecureDBCredential = EnsureDefaultSettings(name, bNeedEncrypt: true, regkeyLocation, parent);
		sPSecureDBCredential.Username = userName;
		return sPSecureDBCredential;
	}

	public void InitFromCacheForAbs(string name, Guid parentId, string cacheLocation)
	{
		Name = name;
		base.ParentId = parentId;
		m_NeedEncryptPassword = true;
		m_regkeylocation = cacheLocation;
		m_readonly = true;
		Reload();
	}

	public bool IsFullyPopulated()
	{
		return !string.IsNullOrEmpty(Password);
	}

	private string GetSecuredPassword()
	{
		if (m_EncryptedPassword == null)
		{
			return m_Password;
		}
		if (m_CachedEncryptedPassword != null)
		{
			return m_CachedEncryptedPassword;
		}
		if (Reload())
		{
			return m_CachedEncryptedPassword;
		}
		return null;
	}

	private bool Reload()
	{
		ULS.SendTraceTag(3465635u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabase.GetSecuredPassword(): trying to fetch password from dead drop location for {0}", RegKeyLocation + RegKeyName);
		try
		{
			byte[] localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<byte[]>(RegKeyLocation, RegKeyName, null);
			if (localMachineRegistryValue == null)
			{
				return false;
			}
			m_CachedEncryptedPassword = Encoding.UTF8.GetString(SPProtectData.Decrypt(localMachineRegistryValue, GetEntropy()));
			ULS.SendTraceTag(3446282u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabase.GetSecuredPassword(): password successfully fetched from dead drop location for {0}", RegKeyName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35430859u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabase.GetSecuredPassword(): trying to fetch password failed {0}", ex);
			return false;
		}
		return true;
	}

	private long GetSecuredPasswordVersion()
	{
		if (m_oldversion == 0)
		{
			string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(RegKeyLocation, RegKeyName + ":passwordversion", "0");
			try
			{
				m_oldversion = Convert.ToInt64(localMachineRegistryValue, CultureInfo.InvariantCulture);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4466701u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetSecuredPasswordVersion: could not convert string {0} to long ,Exception {1}", localMachineRegistryValue, ex.ToString());
			}
		}
		return m_oldversion;
	}

	private void SetSecuredPassword(string password, long passwordversion)
	{
		SPAdministrationMutex sPAdministrationMutex = new SPAdministrationMutex(base.Id.ToString("B"));
		using (sPAdministrationMutex.Acquire())
		{
			SPUtilityInternal.SetLocalMachineRegistryValue(RegKeyLocation, RegKeyName, SPProtectData.Encrypt(Encoding.UTF8.GetBytes(password), GetEntropy()));
			SPUtilityInternal.SetLocalMachineRegistryValue(RegKeyLocation, RegKeyName + ":passwordversion", passwordversion.ToString(CultureInfo.InvariantCulture));
		}
		ULS.SendTraceTag(3446283u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.SetSecuredPassword(): password successfully stored in dead drop location for {0} with version {1}", RegKeyName, passwordversion.ToString(CultureInfo.InvariantCulture));
	}

	private byte[] GetEntropy()
	{
		if (!NoEntropy)
		{
			return base.Id.ToByteArray();
		}
		return new byte[0];
	}

	internal void EnsureCredentialDeployment(bool force)
	{
		if (!EncryptPassword)
		{
			return;
		}
		string text = "InSPDatabaseInstanceOnDeserialization" + RegKeyName;
		if (SPThreadContext.Get(text) != null)
		{
			return;
		}
		SPThreadContext.Set(text, true);
		try
		{
			long num = 0L;
			if (m_EncryptedPassword == null && m_Password != null && base.Farm != null)
			{
				try
				{
					SPEncryptedString sPEncryptedString = new SPEncryptedString(null, this);
					sPEncryptedString.UpdateSecureStringValue(SPSecureString.FromString(m_Password));
					m_EncryptedPassword = sPEncryptedString;
					m_CachedEncryptedPassword = m_Password;
					m_oldversion = num;
					m_PasswordToUpdate = SPSecureString.FromString(m_Password);
					m_Password = null;
					ULS.SendTraceTag(3446284u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.OnDeserialization(): password successfully encrypted for {0}", Name);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3446285u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabaseServiceInstance.OnDeserialization(): could not encrypt password. {0}", ex.ToString());
				}
			}
			if (!(m_EncryptedPassword != null))
			{
				return;
			}
			try
			{
				if (m_CachedEncryptedPassword != null)
				{
					SetSecuredPassword(m_CachedEncryptedPassword, num);
					ULS.SendTraceTag(5261209u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.OnDeserialization(): cached password successfuly put in dead drop location for {0}", Name);
					return;
				}
				num = m_EncryptedPassword.Version;
				long securedPasswordVersion = GetSecuredPasswordVersion();
				if (num > securedPasswordVersion || force)
				{
					SetSecuredPassword(SPSecureString.ToString(m_EncryptedPassword.SecureStringValue), num);
					ULS.SendTraceTag(3446286u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.OnDeserialization(): password successfully decrypted and put in dead drop location for {0}", Name);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(3446287u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabaseServiceInstance.OnDeserialization(): could not set encrypted password in the secured password location. {0}", ex2.ToString());
			}
		}
		finally
		{
			SPThreadContext.Set(text, null);
		}
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		if (SPContentDatabase.ContentDBShouldUseDboAccount)
		{
			EnsureCredentialDeployment(force: false);
		}
	}

	public override void Update()
	{
		if (m_readonly)
		{
			throw new InvalidOperationException("Unable to update object because it is read only.");
		}
		if (PasswordChanged)
		{
			m_Password = SPSecureString.ToString(m_PasswordToUpdate);
			if (EncryptPassword)
			{
				try
				{
					SPEncryptedString sPEncryptedString = m_EncryptedPassword;
					if (sPEncryptedString == null)
					{
						sPEncryptedString = new SPEncryptedString(Name + ":" + Username, base.Parent, farmIsParent: false);
					}
					sPEncryptedString.UpdateSecureStringValue(m_PasswordToUpdate);
					m_EncryptedPassword = sPEncryptedString;
					m_CachedEncryptedPassword = m_Password;
					m_Password = null;
					ULS.SendTraceTag(3446288u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.Update: password successfully encrypted for {0}", Name);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3446289u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "SPDatabaseServiceInstance.Update: could not encrypt password. {0}", ex.ToString());
				}
			}
			m_PasswordToUpdate = null;
		}
		if (NeedUpdate)
		{
			if (string.IsNullOrEmpty(Username))
			{
				throw new InvalidOperationException();
			}
			base.Update();
			m_bNeedUpdate = false;
		}
		if (EncryptPassword && !SPKillSwitch.IsActivated(new Guid("1cbfb45e-c5f0-4530-80a9-7b281ee468f0"), "1/23/2018", "SecureDbCredentialAutoHeal"))
		{
			EnsureCredentialDeployment(force: true);
		}
	}

	public override void Delete()
	{
		base.Delete();
		if (m_EncryptedPassword != null)
		{
			m_EncryptedPassword.Delete();
		}
	}
}

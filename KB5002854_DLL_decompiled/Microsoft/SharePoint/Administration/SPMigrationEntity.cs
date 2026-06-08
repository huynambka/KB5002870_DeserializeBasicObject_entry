using System;
using System.Globalization;
using System.Security.Principal;
using System.Text;
using System.Web.Security;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

public sealed class SPMigrationEntity : SPMigrationMappingData
{
	private static readonly Guid AuthZenMigrationMappingForEmailFixLoggingKillSwitch = new Guid("0DAA91BA-07BA-451F-BD35-FE5D74DC86FE");

	private string m_OldName;

	private SPClaim m_OldNameClaim;

	private string m_OldKey;

	private SPClaim m_OldKeyClaim;

	private SPWebApplication.AuthenticationMethod m_OldAuthType;

	private string m_OldAuthTypeName;

	private bool m_OldIsGroup;

	private byte[] m_OldKeyBytes;

	private byte[] m_MigratedKeyBytes;

	private SPWebApplication.AuthenticationMethod? m_MigratedAuthType;

	private bool? m_MigratedIsGroup;

	public string Name => m_OldName;

	public SPClaim NameClaim
	{
		get
		{
			SPClaim result = null;
			if (SPWebApplication.AuthenticationMethod.Claims == m_OldAuthType)
			{
				if (m_OldNameClaim != null)
				{
					result = m_OldNameClaim;
				}
				else
				{
					try
					{
						m_OldNameClaim = SPClaimProviderManager.Local.DecodeClaim(m_OldName);
						result = m_OldNameClaim;
					}
					catch (Exception)
					{
					}
				}
			}
			return result;
		}
	}

	public string Key => m_OldKey;

	public SPClaim KeyClaim
	{
		get
		{
			SPClaim result = null;
			if (IncludesKey && SPWebApplication.AuthenticationMethod.Claims == m_OldAuthType)
			{
				if (m_OldKeyClaim != null)
				{
					result = m_OldKeyClaim;
				}
				else
				{
					try
					{
						m_OldKeyClaim = SPClaimProviderManager.Local.DecodeClaim(m_OldKey);
						result = m_OldKeyClaim;
					}
					catch (Exception)
					{
					}
				}
			}
			return result;
		}
	}

	public SPWebApplication.AuthenticationMethod AuthenticationType => m_OldAuthType;

	public string AuthenticationTypeName => m_OldAuthTypeName;

	internal bool IsGroup
	{
		get
		{
			return m_OldIsGroup;
		}
		set
		{
			m_OldIsGroup = value;
		}
	}

	public override string MigratedKey
	{
		get
		{
			string result = null;
			if (IncludesKey)
			{
				if (base.MigratedKey != null)
				{
					result = base.MigratedKey;
				}
				else if (base.MigratedKey == null && GetMigratedKey())
				{
					result = base.MigratedKey;
				}
			}
			return result;
		}
		set
		{
			base.MigratedKey = value;
			m_MigratedKeyBytes = null;
		}
	}

	public byte[] OldKeyBytes => m_OldKeyBytes;

	public byte[] MigratedKeyBytes
	{
		get
		{
			byte[] result = null;
			if (IncludesKey)
			{
				if (m_MigratedKeyBytes != null)
				{
					result = m_MigratedKeyBytes;
				}
				else if (m_MigratedKeyBytes == null && GetMigratedKey())
				{
					result = m_MigratedKeyBytes;
				}
			}
			return result;
		}
	}

	internal bool IsAlreadyMigrated
	{
		get
		{
			bool flag = m_OldName != null && MigratedName != null && string.Equals(m_OldName, MigratedName, StringComparison.OrdinalIgnoreCase);
			if (flag && IncludesKey)
			{
				flag = flag && m_OldKey != null && base.MigratedKey != null && string.Equals(m_OldKey, base.MigratedKey, StringComparison.OrdinalIgnoreCase);
			}
			return flag;
		}
		set
		{
			if (value)
			{
				MigratedName = m_OldName;
				if (IncludesKey)
				{
					base.MigratedKey = m_OldKey;
				}
				return;
			}
			throw new InvalidOperationException();
		}
	}

	internal bool IsReadyToMigrate
	{
		get
		{
			bool flag = !string.IsNullOrEmpty(m_OldName) && !string.IsNullOrEmpty(MigratedName);
			if (flag && IncludesKey)
			{
				flag = flag && !string.IsNullOrEmpty(m_OldKey) && !string.IsNullOrEmpty(MigratedKey) && null != MigratedKeyBytes;
			}
			return flag;
		}
	}

	public bool IsValidForMigration
	{
		get
		{
			bool flag = IsReadyToMigrate;
			if (flag && MigratedAuthType != SPWebApplication.AuthenticationMethod.Windows && IsMigratedToGroup && !string.Equals(MigratedName, MigratedKey, StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			return flag;
		}
	}

	public SPWebApplication.AuthenticationMethod MigratedAuthType
	{
		get
		{
			if (!IsReadyToMigrate)
			{
				ULS.SendTraceTag(20283742u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is not ready for migration.");
				throw new InvalidOperationException();
			}
			SPWebApplication.AuthenticationMethod authenticationMethod = SPWebApplication.AuthenticationMethod.Claims;
			if (!m_MigratedAuthType.HasValue)
			{
				if (SPClaimEncodingManager.IsEncodedClaim(MigratedName))
				{
					m_MigratedAuthType = SPWebApplication.AuthenticationMethod.Claims;
				}
				else
				{
					if (!SPUtility.IsWindowsAuthenticationModeLoginName(MigratedName))
					{
						throw new InvalidOperationException();
					}
					m_MigratedAuthType = SPWebApplication.AuthenticationMethod.Windows;
				}
				return m_MigratedAuthType.Value;
			}
			return m_MigratedAuthType.Value;
		}
	}

	internal bool IsMigratedToGroup
	{
		get
		{
			if (!IsReadyToMigrate)
			{
				ULS.SendTraceTag(20283743u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is not ready for migration.");
				throw new InvalidOperationException();
			}
			bool flag = false;
			if (m_MigratedIsGroup.HasValue)
			{
				return m_MigratedIsGroup.Value;
			}
			if (IncludesKey)
			{
				m_MigratedIsGroup = CheckIsGroup(MigratedName, MigratedKey);
				return m_MigratedIsGroup.Value;
			}
			m_MigratedIsGroup = CheckIsGroup(MigratedName, null);
			return m_MigratedIsGroup.Value;
		}
	}

	public SPMigrationEntity(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(20283728u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		m_OldKeyBytes = null;
		m_OldName = name;
		m_OldIsGroup = CheckIsGroup(name, null);
		IncludesKey = false;
		IntializeAuthenticationMethod();
	}

	public SPMigrationEntity(string name, string key)
		: this(name)
	{
		if (string.IsNullOrEmpty(key))
		{
			ULS.SendTraceTag(20283729u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The key is null or empty.");
			throw new ArgumentNullException("key");
		}
		m_OldKeyBytes = null;
		m_OldKey = key;
		m_OldIsGroup = CheckIsGroup(name, key);
		IncludesKey = true;
		IntializeAuthenticationMethod();
		if (m_OldIsGroup && SPWebApplication.AuthenticationMethod.Claims == m_OldAuthType && SPClaimsMigration.EnforceMigrationConsistency && !string.Equals(m_OldName, m_OldKey, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(20283730u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Inputs are for a non-user claim but name and key don't match. Name: '{0}', Key: '{1}'.", name, key);
			throw new ArgumentException(null, "key");
		}
	}

	internal SPMigrationEntity(string name, string key, bool isGroup)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(20283731u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(key))
		{
			ULS.SendTraceTag(20283732u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The key is null or empty.");
			throw new ArgumentNullException("key");
		}
		m_OldKeyBytes = null;
		m_OldName = name;
		m_OldIsGroup = isGroup;
		m_OldKey = key;
		IncludesKey = true;
		IntializeAuthenticationMethod();
		if (m_OldIsGroup && SPWebApplication.AuthenticationMethod.Claims == m_OldAuthType && SPClaimsMigration.EnforceMigrationConsistency && !string.Equals(m_OldName, m_OldKey, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(20283733u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Inputs are for a non-user claim but name and key don't match. Name: '{0}', Key: '{1}'.", name, key);
			throw new ArgumentException(null, "key");
		}
	}

	internal SPMigrationEntity(SPPolicy policy)
	{
		if (policy == null)
		{
			ULS.SendTraceTag(20283734u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is null.");
			throw new ArgumentNullException("policy");
		}
		if (string.IsNullOrEmpty(policy.UserName))
		{
			ULS.SendTraceTag(20283735u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy's UserName property is null or emtpy.");
			throw new ArgumentException(null, "policy");
		}
		if (string.IsNullOrEmpty(policy.BinaryIdString))
		{
			ULS.SendTraceTag(20283736u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy's BinaryIdString property is null or emtpy.");
			throw new ArgumentException(null, "policy");
		}
		m_OldKeyBytes = null;
		m_OldName = policy.UserName;
		m_OldKey = policy.BinaryIdString;
		m_OldIsGroup = CheckIsGroup(policy);
		IncludesKey = true;
		IntializeAuthenticationMethod();
		if (m_OldIsGroup && SPWebApplication.AuthenticationMethod.Claims == m_OldAuthType && SPClaimsMigration.EnforceMigrationConsistency && !string.Equals(m_OldName, m_OldKey, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(20283737u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is for a non-user claim but UserName and BinaryIdString don't match. Name: '{0}', Key: '{1}'.", m_OldName, m_OldKey);
			throw new ArgumentException(null, "policy");
		}
	}

	internal SPMigrationEntity(SPUser user)
	{
		if (user == null)
		{
			ULS.SendTraceTag(20283738u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is null.");
			throw new ArgumentNullException("user");
		}
		if (string.IsNullOrEmpty(user.LoginName))
		{
			ULS.SendTraceTag(20283739u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy's LoginName property is null or emtpy.");
			throw new ArgumentException(null, "user");
		}
		if (string.IsNullOrEmpty(user.SystemUserKey))
		{
			ULS.SendTraceTag(20283740u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy's SystemUserKey property is null or emtpy.");
			throw new ArgumentException(null, "user");
		}
		m_OldKeyBytes = null;
		m_OldName = user.LoginName;
		m_OldKey = user.SystemUserKey;
		m_OldIsGroup = CheckIsGroup(user);
		IncludesKey = true;
		IntializeAuthenticationMethod();
		if (m_OldIsGroup && SPWebApplication.AuthenticationMethod.Claims == m_OldAuthType && SPClaimsMigration.EnforceMigrationConsistency && !string.Equals(m_OldName, m_OldKey, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(20283741u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is for a non-user claim but LoginName and SystemUserKey don't match. Name: '{0}', Key: '{1}'.", m_OldName, m_OldKey);
			throw new ArgumentException(null, "user");
		}
	}

	private bool CheckIsGroup(string name, string key)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(20283744u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		bool result = false;
		if (SPUtility.IsWindowsAuthenticationModeLoginName(name))
		{
			if (!string.IsNullOrEmpty(key))
			{
				try
				{
					SecurityIdentifier securityIdentifier = new SecurityIdentifier(key);
					result = !securityIdentifier.IsAccountSid();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20283745u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Exception getting sid type. Exception: '{0}'.", ex);
					result = false;
				}
			}
			else
			{
				try
				{
					NTAccount nTAccount = new NTAccount(name);
					SecurityIdentifier securityIdentifier2 = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
					result = !securityIdentifier2.IsAccountSid();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20283746u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Exception getting sid or side type. Exception: '{0}'.", ex2);
					result = false;
				}
			}
		}
		else if (SPClaimEncodingManager.IsEncodedClaim(name))
		{
			string providerName = SPUtility.GetProviderName(name);
			result = string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase);
		}
		else if (Roles.Enabled)
		{
			ULS.SendTraceTag(20283747u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "We cannot migrate forms auth values without a context.");
			throw new InvalidOperationException();
		}
		return result;
	}

	private bool CheckIsGroup(SPPolicy policy)
	{
		if (policy == null)
		{
			ULS.SendTraceTag(20283776u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is null.");
			throw new ArgumentNullException("policy");
		}
		bool result = false;
		if (SPUtility.IsWindowsAuthenticationModeLoginName(policy.UserName))
		{
			if (policy.BinaryIdType == SPIdentifierType.SecurityIdentifier && policy.BinaryId != null)
			{
				result = PeopleEditor.SidIsGroup(policy.BinaryId);
			}
		}
		else if (SPClaimEncodingManager.IsEncodedClaim(policy.UserName))
		{
			string providerName = SPUtility.GetProviderName(policy.UserName);
			result = string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase);
		}
		else if (Roles.Enabled)
		{
			result = SPSecurity.IsRole(policy.UserName, policy.Parent.Parent);
		}
		return result;
	}

	private bool CheckIsGroup(SPUser user)
	{
		if (user == null)
		{
			ULS.SendTraceTag(20283777u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The user is null.");
			throw new ArgumentNullException("user");
		}
		bool result = false;
		if (SPUtility.IsWindowsAuthenticationModeLoginName(user.LoginName))
		{
			result = user.IsDomainGroup;
		}
		else if (SPClaimEncodingManager.IsEncodedClaim(user.LoginName))
		{
			string providerName = SPUtility.GetProviderName(user.LoginName);
			result = string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase);
		}
		else if (Roles.Enabled)
		{
			result = SPSecurity.IsRole(user.LoginName, user.ParentWeb.Site.WebApplication);
		}
		return result;
	}

	private bool GetMigratedKey()
	{
		bool flag = false;
		bool flag2 = string.IsNullOrEmpty(base.MigratedKey);
		if (string.IsNullOrEmpty(MigratedName))
		{
			ULS.SendTraceTag(20283778u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Could not calculate migrated key because there is no value for the migrated name. Name: '{0}'.", m_OldName ?? string.Empty);
			return false;
		}
		if (SPUtility.IsWindowsAuthenticationModeLoginName(MigratedName))
		{
			try
			{
				SecurityIdentifier securityIdentifier = null;
				if (flag2)
				{
					NTAccount nTAccount = new NTAccount(MigratedName);
					securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
					base.MigratedKey = securityIdentifier.Value;
					m_OldIsGroup = !securityIdentifier.IsAccountSid();
				}
				else
				{
					securityIdentifier = new SecurityIdentifier(base.MigratedKey);
					m_OldIsGroup = !securityIdentifier.IsAccountSid();
				}
				m_MigratedKeyBytes = new byte[securityIdentifier.BinaryLength];
				securityIdentifier.GetBinaryForm(m_MigratedKeyBytes, 0);
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20283779u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Could not validate new name and new key. Name: '{0}', Exception: '{1}'.", m_OldName ?? string.Empty, ex);
				return false;
			}
		}
		try
		{
			if (flag2)
			{
				base.MigratedKey = SPUtility.GetFullUserKeyFromFullName(MigratedName);
			}
			m_MigratedKeyBytes = SPUtility.GetBinaryUserIDFromFullUserKey(new UTF8Encoding(), base.MigratedKey);
			return true;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20283780u, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Could not validate new name and new key. Name: '{0}', Exception: '{1}'.", m_OldName ?? string.Empty, ex2);
			return false;
		}
	}

	private void IntializeAuthenticationMethod()
	{
		if (SPUtility.IsWindowsAuthenticationModeLoginName(m_OldName))
		{
			m_OldAuthType = SPWebApplication.AuthenticationMethod.Windows;
			m_OldAuthTypeName = "Windows";
		}
		else if (SPClaimEncodingManager.IsEncodedClaim(m_OldName))
		{
			m_OldAuthType = SPWebApplication.AuthenticationMethod.Claims;
			m_OldAuthTypeName = "Claims";
		}
		else
		{
			m_OldAuthType = SPWebApplication.AuthenticationMethod.Forms;
			m_OldAuthTypeName = "Forms";
		}
	}

	internal override string LogString()
	{
		if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled() && !SPKillSwitch.IsActivated(AuthZenMigrationMappingForEmailFixLoggingKillSwitch, "5/5/2018", "Fix logging for email."))
		{
			return string.Format(CultureInfo.InvariantCulture, "Old Name: '{0}', Old Key '{1}', Mapped Name: '{2}', Mapped Key: '{3}', Mapped Title '{4}', Mapped Email '{5}'.", m_OldName ?? string.Empty, m_OldKey ?? string.Empty, base.MigratedName ?? string.Empty, base.MigratedKey ?? string.Empty, base.MigratedTitle ?? string.Empty, base.MigratedEmail ?? string.Empty);
		}
		if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
		{
			return string.Format(CultureInfo.InvariantCulture, "Mapped Name: '{0}', Mapped Key '{1}', Mapped Title: '{2}', Migrated Email: '{3}'.", m_OldName ?? string.Empty, m_OldKey ?? string.Empty, base.MigratedName ?? string.Empty, base.MigratedKey ?? string.Empty, base.MigratedTitle ?? string.Empty, base.MigratedEmail ?? string.Empty);
		}
		return string.Format(CultureInfo.InvariantCulture, "Entity Old Name: '{0}', Old Key '{1}', New Name: '{2}', New Key '{3}', New Title '{4}'", m_OldName ?? string.Empty, m_OldKey ?? string.Empty, base.MigratedName ?? string.Empty, base.MigratedKey ?? string.Empty, base.MigratedTitle ?? string.Empty);
	}
}

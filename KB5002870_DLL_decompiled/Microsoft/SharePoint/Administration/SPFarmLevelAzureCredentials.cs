using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("8DF5E9AB-88AF-4577-A06A-4BC8F1A4A7C8")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPFarmLevelAzureCredentials : SPPersistedObject
{
	[Persisted]
	private SPSecureDBCredential m_AzureServerAdminCredentialSettings;

	[Persisted]
	private SPSecureDBCredential m_ContentDBOwnerCredentialSettings;

	[Persisted]
	private SPSecureDBCredential m_ContentDBAccessCredentialSettings;

	[Persisted]
	private SPSecureDBCredential m_AzureServerAdminCredentialSettingsForPasswordRoll;

	internal SPSecureDBCredential AzureServerAdminCredentialSettings
	{
		get
		{
			return m_AzureServerAdminCredentialSettings;
		}
		set
		{
			m_AzureServerAdminCredentialSettings = value;
		}
	}

	internal SPSecureDBCredential AzureServerAdminCredentialSettingsForConnection
	{
		get
		{
			if (m_AzureServerAdminCredentialSettingsForPasswordRoll != null)
			{
				return m_AzureServerAdminCredentialSettingsForPasswordRoll;
			}
			return m_AzureServerAdminCredentialSettings;
		}
	}

	internal SPSecureDBCredential AzureServerAdminCredentialSettingsForPasswordRoll
	{
		get
		{
			return m_AzureServerAdminCredentialSettingsForPasswordRoll;
		}
		set
		{
			m_AzureServerAdminCredentialSettingsForPasswordRoll = value;
		}
	}

	internal SPSecureDBCredential AzureContentDBOwnerCredentialSettings
	{
		get
		{
			return m_ContentDBOwnerCredentialSettings;
		}
		set
		{
			m_ContentDBOwnerCredentialSettings = value;
		}
	}

	internal SPSecureDBCredential AzureContentDBAccessCredentialSettings
	{
		get
		{
			return m_ContentDBAccessCredentialSettings;
		}
		set
		{
			m_ContentDBAccessCredentialSettings = value;
		}
	}

	internal bool HasFarmLevelAzureCredentials
	{
		get
		{
			if (m_AzureServerAdminCredentialSettings != null && m_AzureServerAdminCredentialSettings.Username != null && m_ContentDBOwnerCredentialSettings != null && m_ContentDBOwnerCredentialSettings.Username != null && m_ContentDBAccessCredentialSettings != null)
			{
				return m_ContentDBAccessCredentialSettings.Username != null;
			}
			return false;
		}
	}

	public SPFarmLevelAzureCredentials()
	{
	}

	internal SPFarmLevelAzureCredentials(SPPersistedObject parent)
		: base(string.Empty, parent)
	{
	}

	internal static SPFarmLevelAzureCredentials EnsureDefaultSettings(SPPersistedObject parent)
	{
		if (parent != null)
		{
			SPFarmLevelAzureCredentials sPFarmLevelAzureCredentials = new SPFarmLevelAzureCredentials(parent);
			sPFarmLevelAzureCredentials.Update(ensure: true);
			return sPFarmLevelAzureCredentials;
		}
		return null;
	}

	internal void ValidateForDropUser(string username)
	{
		if (!HasFarmLevelAzureCredentials || (string.Compare(username, m_AzureServerAdminCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(username, AzureContentDBOwnerCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(username, AzureContentDBAccessCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) != 0 && (!(AzureServerAdminCredentialSettingsForPasswordRoll != null) || string.Compare(username, AzureServerAdminCredentialSettingsForPasswordRoll.Username, StringComparison.OrdinalIgnoreCase) != 0)))
		{
			return;
		}
		throw new SPException("this user is still in use.");
	}

	internal void ValidateCredentialChange(string username, string password, string role)
	{
		if (!HasFarmLevelAzureCredentials)
		{
			return;
		}
		if (role == "SPServerAdmin")
		{
			if (string.Compare(username, m_AzureServerAdminCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return;
			}
			throw new SPException("The ServerAdmin credential's username cannot change. Current ServerAdmin user is :" + m_AzureServerAdminCredentialSettings.Username);
		}
		if (string.Compare(username, m_AzureServerAdminCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(password, m_AzureServerAdminCredentialSettings.Password, StringComparison.Ordinal) != 0)
		{
			throw new SPException("for non ServerAdmin role, you can not set the user to be same as the ServerAdmin user, but has a different password." + m_AzureServerAdminCredentialSettings.Username);
		}
		if (role == "db_owner")
		{
			if (string.Compare(username, AzureContentDBOwnerCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(password, AzureContentDBOwnerCredentialSettings.Password, StringComparison.Ordinal) != 0)
			{
				throw new SPException("Please create a new username when you change the db owner credentials. Current DB Owner user is :" + AzureContentDBOwnerCredentialSettings.Username);
			}
			if (AzureServerAdminCredentialSettingsForPasswordRoll != null)
			{
				throw new SPException("In the middle of ServerAdmin password roll, cannot change the dbowner at this time.");
			}
		}
		else if (role == "SPDataAccess" && string.Compare(username, AzureContentDBAccessCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(password, AzureContentDBAccessCredentialSettings.Password, StringComparison.Ordinal) != 0)
		{
			throw new SPException("Please create a new username when you change the db access credentials. Current DB Access user is :" + AzureContentDBAccessCredentialSettings.Username);
		}
	}
}

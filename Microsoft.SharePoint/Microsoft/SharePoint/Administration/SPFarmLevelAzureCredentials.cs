using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A6 RID: 2214
	[Guid("8DF5E9AB-88AF-4577-A06A-4BC8F1A4A7C8")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPFarmLevelAzureCredentials : SPPersistedObject
	{
		// Token: 0x17001987 RID: 6535
		// (get) Token: 0x06005B3A RID: 23354 RVA: 0x002B9C88 File Offset: 0x002B7E88
		// (set) Token: 0x06005B3B RID: 23355 RVA: 0x002B9C90 File Offset: 0x002B7E90
		internal SPSecureDBCredential AzureServerAdminCredentialSettings
		{
			get
			{
				return this.m_AzureServerAdminCredentialSettings;
			}
			set
			{
				this.m_AzureServerAdminCredentialSettings = value;
			}
		}

		// Token: 0x17001988 RID: 6536
		// (get) Token: 0x06005B3C RID: 23356 RVA: 0x002B9C99 File Offset: 0x002B7E99
		internal SPSecureDBCredential AzureServerAdminCredentialSettingsForConnection
		{
			get
			{
				if (this.m_AzureServerAdminCredentialSettingsForPasswordRoll != null)
				{
					return this.m_AzureServerAdminCredentialSettingsForPasswordRoll;
				}
				return this.m_AzureServerAdminCredentialSettings;
			}
		}

		// Token: 0x17001989 RID: 6537
		// (get) Token: 0x06005B3D RID: 23357 RVA: 0x002B9CB6 File Offset: 0x002B7EB6
		// (set) Token: 0x06005B3E RID: 23358 RVA: 0x002B9CBE File Offset: 0x002B7EBE
		internal SPSecureDBCredential AzureServerAdminCredentialSettingsForPasswordRoll
		{
			get
			{
				return this.m_AzureServerAdminCredentialSettingsForPasswordRoll;
			}
			set
			{
				this.m_AzureServerAdminCredentialSettingsForPasswordRoll = value;
			}
		}

		// Token: 0x1700198A RID: 6538
		// (get) Token: 0x06005B3F RID: 23359 RVA: 0x002B9CC7 File Offset: 0x002B7EC7
		// (set) Token: 0x06005B40 RID: 23360 RVA: 0x002B9CCF File Offset: 0x002B7ECF
		internal SPSecureDBCredential AzureContentDBOwnerCredentialSettings
		{
			get
			{
				return this.m_ContentDBOwnerCredentialSettings;
			}
			set
			{
				this.m_ContentDBOwnerCredentialSettings = value;
			}
		}

		// Token: 0x1700198B RID: 6539
		// (get) Token: 0x06005B41 RID: 23361 RVA: 0x002B9CD8 File Offset: 0x002B7ED8
		// (set) Token: 0x06005B42 RID: 23362 RVA: 0x002B9CE0 File Offset: 0x002B7EE0
		internal SPSecureDBCredential AzureContentDBAccessCredentialSettings
		{
			get
			{
				return this.m_ContentDBAccessCredentialSettings;
			}
			set
			{
				this.m_ContentDBAccessCredentialSettings = value;
			}
		}

		// Token: 0x1700198C RID: 6540
		// (get) Token: 0x06005B43 RID: 23363 RVA: 0x002B9CEC File Offset: 0x002B7EEC
		internal bool HasFarmLevelAzureCredentials
		{
			get
			{
				return this.m_AzureServerAdminCredentialSettings != null && this.m_AzureServerAdminCredentialSettings.Username != null && this.m_ContentDBOwnerCredentialSettings != null && this.m_ContentDBOwnerCredentialSettings.Username != null && this.m_ContentDBAccessCredentialSettings != null && this.m_ContentDBAccessCredentialSettings.Username != null;
			}
		}

		// Token: 0x06005B44 RID: 23364 RVA: 0x002B9D50 File Offset: 0x002B7F50
		public SPFarmLevelAzureCredentials()
		{
		}

		// Token: 0x06005B45 RID: 23365 RVA: 0x002B9D58 File Offset: 0x002B7F58
		internal SPFarmLevelAzureCredentials(SPPersistedObject parent)
			: base(string.Empty, parent)
		{
		}

		// Token: 0x06005B46 RID: 23366 RVA: 0x002B9D68 File Offset: 0x002B7F68
		internal static SPFarmLevelAzureCredentials EnsureDefaultSettings(SPPersistedObject parent)
		{
			if (parent != null)
			{
				SPFarmLevelAzureCredentials spfarmLevelAzureCredentials = new SPFarmLevelAzureCredentials(parent);
				spfarmLevelAzureCredentials.Update(true);
				return spfarmLevelAzureCredentials;
			}
			return null;
		}

		// Token: 0x06005B47 RID: 23367 RVA: 0x002B9D90 File Offset: 0x002B7F90
		internal void ValidateForDropUser(string username)
		{
			if (!this.HasFarmLevelAzureCredentials)
			{
				return;
			}
			if (string.Compare(username, this.m_AzureServerAdminCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(username, this.AzureContentDBOwnerCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(username, this.AzureContentDBAccessCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0 || (this.AzureServerAdminCredentialSettingsForPasswordRoll != null && string.Compare(username, this.AzureServerAdminCredentialSettingsForPasswordRoll.Username, StringComparison.OrdinalIgnoreCase) == 0))
			{
				throw new SPException("this user is still in use.");
			}
		}

		// Token: 0x06005B48 RID: 23368 RVA: 0x002B9E10 File Offset: 0x002B8010
		internal void ValidateCredentialChange(string username, string password, string role)
		{
			if (!this.HasFarmLevelAzureCredentials)
			{
				return;
			}
			if (role == "SPServerAdmin")
			{
				if (string.Compare(username, this.m_AzureServerAdminCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new SPException("The ServerAdmin credential's username cannot change. Current ServerAdmin user is :" + this.m_AzureServerAdminCredentialSettings.Username);
				}
			}
			else
			{
				if (string.Compare(username, this.m_AzureServerAdminCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(password, this.m_AzureServerAdminCredentialSettings.Password, StringComparison.Ordinal) != 0)
				{
					throw new SPException("for non ServerAdmin role, you can not set the user to be same as the ServerAdmin user, but has a different password." + this.m_AzureServerAdminCredentialSettings.Username);
				}
				if (role == "db_owner")
				{
					if (string.Compare(username, this.AzureContentDBOwnerCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(password, this.AzureContentDBOwnerCredentialSettings.Password, StringComparison.Ordinal) != 0)
					{
						throw new SPException("Please create a new username when you change the db owner credentials. Current DB Owner user is :" + this.AzureContentDBOwnerCredentialSettings.Username);
					}
					if (this.AzureServerAdminCredentialSettingsForPasswordRoll != null)
					{
						throw new SPException("In the middle of ServerAdmin password roll, cannot change the dbowner at this time.");
					}
				}
				else if (role == "SPDataAccess" && string.Compare(username, this.AzureContentDBAccessCredentialSettings.Username, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(password, this.AzureContentDBAccessCredentialSettings.Password, StringComparison.Ordinal) != 0)
				{
					throw new SPException("Please create a new username when you change the db access credentials. Current DB Access user is :" + this.AzureContentDBAccessCredentialSettings.Username);
				}
			}
		}

		// Token: 0x040036F9 RID: 14073
		[Persisted]
		private SPSecureDBCredential m_AzureServerAdminCredentialSettings;

		// Token: 0x040036FA RID: 14074
		[Persisted]
		private SPSecureDBCredential m_ContentDBOwnerCredentialSettings;

		// Token: 0x040036FB RID: 14075
		[Persisted]
		private SPSecureDBCredential m_ContentDBAccessCredentialSettings;

		// Token: 0x040036FC RID: 14076
		[Persisted]
		private SPSecureDBCredential m_AzureServerAdminCredentialSettingsForPasswordRoll;
	}
}

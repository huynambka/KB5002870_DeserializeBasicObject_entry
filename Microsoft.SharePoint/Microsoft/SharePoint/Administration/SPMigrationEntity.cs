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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DD2 RID: 7634
	public sealed class SPMigrationEntity : SPMigrationMappingData
	{
		// Token: 0x06012DDE RID: 77278 RVA: 0x00740AF8 File Offset: 0x0073ECF8
		public SPMigrationEntity(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(20283728U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			this.m_OldKeyBytes = null;
			this.m_OldName = name;
			this.m_OldIsGroup = this.CheckIsGroup(name, null);
			this.IncludesKey = false;
			this.IntializeAuthenticationMethod();
		}

		// Token: 0x06012DDF RID: 77279 RVA: 0x00740B60 File Offset: 0x0073ED60
		public SPMigrationEntity(string name, string key)
			: this(name)
		{
			if (string.IsNullOrEmpty(key))
			{
				ULS.SendTraceTag(20283729U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The key is null or empty.");
				throw new ArgumentNullException("key");
			}
			this.m_OldKeyBytes = null;
			this.m_OldKey = key;
			this.m_OldIsGroup = this.CheckIsGroup(name, key);
			this.IncludesKey = true;
			this.IntializeAuthenticationMethod();
			if (this.m_OldIsGroup && SPWebApplication.AuthenticationMethod.Claims == this.m_OldAuthType && SPClaimsMigration.EnforceMigrationConsistency && !string.Equals(this.m_OldName, this.m_OldKey, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20283730U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Inputs are for a non-user claim but name and key don't match. Name: '{0}', Key: '{1}'.", new object[] { name, key });
				throw new ArgumentException(null, "key");
			}
		}

		// Token: 0x06012DE0 RID: 77280 RVA: 0x00740C24 File Offset: 0x0073EE24
		internal SPMigrationEntity(string name, string key, bool isGroup)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(20283731U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (string.IsNullOrEmpty(key))
			{
				ULS.SendTraceTag(20283732U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The key is null or empty.");
				throw new ArgumentNullException("key");
			}
			this.m_OldKeyBytes = null;
			this.m_OldName = name;
			this.m_OldIsGroup = isGroup;
			this.m_OldKey = key;
			this.IncludesKey = true;
			this.IntializeAuthenticationMethod();
			if (this.m_OldIsGroup && SPWebApplication.AuthenticationMethod.Claims == this.m_OldAuthType && SPClaimsMigration.EnforceMigrationConsistency && !string.Equals(this.m_OldName, this.m_OldKey, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20283733U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Inputs are for a non-user claim but name and key don't match. Name: '{0}', Key: '{1}'.", new object[] { name, key });
				throw new ArgumentException(null, "key");
			}
		}

		// Token: 0x06012DE1 RID: 77281 RVA: 0x00740D10 File Offset: 0x0073EF10
		internal SPMigrationEntity(SPPolicy policy)
		{
			if (policy == null)
			{
				ULS.SendTraceTag(20283734U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is null.");
				throw new ArgumentNullException("policy");
			}
			if (string.IsNullOrEmpty(policy.UserName))
			{
				ULS.SendTraceTag(20283735U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy's UserName property is null or emtpy.");
				throw new ArgumentException(null, "policy");
			}
			if (string.IsNullOrEmpty(policy.BinaryIdString))
			{
				ULS.SendTraceTag(20283736U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy's BinaryIdString property is null or emtpy.");
				throw new ArgumentException(null, "policy");
			}
			this.m_OldKeyBytes = null;
			this.m_OldName = policy.UserName;
			this.m_OldKey = policy.BinaryIdString;
			this.m_OldIsGroup = this.CheckIsGroup(policy);
			this.IncludesKey = true;
			this.IntializeAuthenticationMethod();
			if (this.m_OldIsGroup && SPWebApplication.AuthenticationMethod.Claims == this.m_OldAuthType && SPClaimsMigration.EnforceMigrationConsistency && !string.Equals(this.m_OldName, this.m_OldKey, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20283737U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is for a non-user claim but UserName and BinaryIdString don't match. Name: '{0}', Key: '{1}'.", new object[] { this.m_OldName, this.m_OldKey });
				throw new ArgumentException(null, "policy");
			}
		}

		// Token: 0x06012DE2 RID: 77282 RVA: 0x00740E48 File Offset: 0x0073F048
		internal SPMigrationEntity(SPUser user)
		{
			if (user == null)
			{
				ULS.SendTraceTag(20283738U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is null.");
				throw new ArgumentNullException("user");
			}
			if (string.IsNullOrEmpty(user.LoginName))
			{
				ULS.SendTraceTag(20283739U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy's LoginName property is null or emtpy.");
				throw new ArgumentException(null, "user");
			}
			if (string.IsNullOrEmpty(user.SystemUserKey))
			{
				ULS.SendTraceTag(20283740U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy's SystemUserKey property is null or emtpy.");
				throw new ArgumentException(null, "user");
			}
			this.m_OldKeyBytes = null;
			this.m_OldName = user.LoginName;
			this.m_OldKey = user.SystemUserKey;
			this.m_OldIsGroup = this.CheckIsGroup(user);
			this.IncludesKey = true;
			this.IntializeAuthenticationMethod();
			if (this.m_OldIsGroup && SPWebApplication.AuthenticationMethod.Claims == this.m_OldAuthType && SPClaimsMigration.EnforceMigrationConsistency && !string.Equals(this.m_OldName, this.m_OldKey, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20283741U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is for a non-user claim but LoginName and SystemUserKey don't match. Name: '{0}', Key: '{1}'.", new object[] { this.m_OldName, this.m_OldKey });
				throw new ArgumentException(null, "user");
			}
		}

		// Token: 0x17005B16 RID: 23318
		// (get) Token: 0x06012DE3 RID: 77283 RVA: 0x00740F7E File Offset: 0x0073F17E
		public string Name
		{
			get
			{
				return this.m_OldName;
			}
		}

		// Token: 0x17005B17 RID: 23319
		// (get) Token: 0x06012DE4 RID: 77284 RVA: 0x00740F88 File Offset: 0x0073F188
		public SPClaim NameClaim
		{
			get
			{
				SPClaim spclaim = null;
				if (SPWebApplication.AuthenticationMethod.Claims == this.m_OldAuthType)
				{
					if (this.m_OldNameClaim != null)
					{
						spclaim = this.m_OldNameClaim;
					}
					else
					{
						try
						{
							this.m_OldNameClaim = SPClaimProviderManager.Local.DecodeClaim(this.m_OldName);
							spclaim = this.m_OldNameClaim;
						}
						catch (Exception)
						{
						}
					}
				}
				return spclaim;
			}
		}

		// Token: 0x17005B18 RID: 23320
		// (get) Token: 0x06012DE5 RID: 77285 RVA: 0x00740FE4 File Offset: 0x0073F1E4
		public string Key
		{
			get
			{
				return this.m_OldKey;
			}
		}

		// Token: 0x17005B19 RID: 23321
		// (get) Token: 0x06012DE6 RID: 77286 RVA: 0x00740FEC File Offset: 0x0073F1EC
		public SPClaim KeyClaim
		{
			get
			{
				SPClaim spclaim = null;
				if (this.IncludesKey && SPWebApplication.AuthenticationMethod.Claims == this.m_OldAuthType)
				{
					if (this.m_OldKeyClaim != null)
					{
						spclaim = this.m_OldKeyClaim;
					}
					else
					{
						try
						{
							this.m_OldKeyClaim = SPClaimProviderManager.Local.DecodeClaim(this.m_OldKey);
							spclaim = this.m_OldKeyClaim;
						}
						catch (Exception)
						{
						}
					}
				}
				return spclaim;
			}
		}

		// Token: 0x17005B1A RID: 23322
		// (get) Token: 0x06012DE7 RID: 77287 RVA: 0x00741050 File Offset: 0x0073F250
		public SPWebApplication.AuthenticationMethod AuthenticationType
		{
			get
			{
				return this.m_OldAuthType;
			}
		}

		// Token: 0x17005B1B RID: 23323
		// (get) Token: 0x06012DE8 RID: 77288 RVA: 0x00741058 File Offset: 0x0073F258
		public string AuthenticationTypeName
		{
			get
			{
				return this.m_OldAuthTypeName;
			}
		}

		// Token: 0x17005B1C RID: 23324
		// (get) Token: 0x06012DE9 RID: 77289 RVA: 0x00741060 File Offset: 0x0073F260
		// (set) Token: 0x06012DEA RID: 77290 RVA: 0x00741068 File Offset: 0x0073F268
		internal bool IsGroup
		{
			get
			{
				return this.m_OldIsGroup;
			}
			set
			{
				this.m_OldIsGroup = value;
			}
		}

		// Token: 0x17005B1D RID: 23325
		// (get) Token: 0x06012DEB RID: 77291 RVA: 0x00741074 File Offset: 0x0073F274
		// (set) Token: 0x06012DEC RID: 77292 RVA: 0x007410B4 File Offset: 0x0073F2B4
		public override string MigratedKey
		{
			get
			{
				string text = null;
				if (this.IncludesKey)
				{
					if (base.MigratedKey != null)
					{
						text = base.MigratedKey;
					}
					else if (base.MigratedKey == null && this.GetMigratedKey())
					{
						text = base.MigratedKey;
					}
				}
				return text;
			}
			set
			{
				base.MigratedKey = value;
				this.m_MigratedKeyBytes = null;
			}
		}

		// Token: 0x17005B1E RID: 23326
		// (get) Token: 0x06012DED RID: 77293 RVA: 0x007410C4 File Offset: 0x0073F2C4
		public byte[] OldKeyBytes
		{
			get
			{
				return this.m_OldKeyBytes;
			}
		}

		// Token: 0x17005B1F RID: 23327
		// (get) Token: 0x06012DEE RID: 77294 RVA: 0x007410CC File Offset: 0x0073F2CC
		public byte[] MigratedKeyBytes
		{
			get
			{
				byte[] array = null;
				if (this.IncludesKey)
				{
					if (this.m_MigratedKeyBytes != null)
					{
						array = this.m_MigratedKeyBytes;
					}
					else if (this.m_MigratedKeyBytes == null && this.GetMigratedKey())
					{
						array = this.m_MigratedKeyBytes;
					}
				}
				return array;
			}
		}

		// Token: 0x17005B20 RID: 23328
		// (get) Token: 0x06012DEF RID: 77295 RVA: 0x0074110C File Offset: 0x0073F30C
		// (set) Token: 0x06012DF0 RID: 77296 RVA: 0x00741174 File Offset: 0x0073F374
		internal bool IsAlreadyMigrated
		{
			get
			{
				bool flag = this.m_OldName != null && this.MigratedName != null && string.Equals(this.m_OldName, this.MigratedName, StringComparison.OrdinalIgnoreCase);
				if (flag && this.IncludesKey)
				{
					flag = flag && this.m_OldKey != null && base.MigratedKey != null && string.Equals(this.m_OldKey, base.MigratedKey, StringComparison.OrdinalIgnoreCase);
				}
				return flag;
			}
			set
			{
				if (!value)
				{
					throw new InvalidOperationException();
				}
				this.MigratedName = this.m_OldName;
				if (this.IncludesKey)
				{
					base.MigratedKey = this.m_OldKey;
					return;
				}
			}
		}

		// Token: 0x17005B21 RID: 23329
		// (get) Token: 0x06012DF1 RID: 77297 RVA: 0x007411A0 File Offset: 0x0073F3A0
		internal bool IsReadyToMigrate
		{
			get
			{
				bool flag = !string.IsNullOrEmpty(this.m_OldName) && !string.IsNullOrEmpty(this.MigratedName);
				if (flag && this.IncludesKey)
				{
					flag = flag && !string.IsNullOrEmpty(this.m_OldKey) && !string.IsNullOrEmpty(this.MigratedKey) && null != this.MigratedKeyBytes;
				}
				return flag;
			}
		}

		// Token: 0x17005B22 RID: 23330
		// (get) Token: 0x06012DF2 RID: 77298 RVA: 0x00741208 File Offset: 0x0073F408
		public bool IsValidForMigration
		{
			get
			{
				bool flag = this.IsReadyToMigrate;
				if (flag && this.MigratedAuthType != SPWebApplication.AuthenticationMethod.Windows && this.IsMigratedToGroup && !string.Equals(this.MigratedName, this.MigratedKey, StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x17005B23 RID: 23331
		// (get) Token: 0x06012DF3 RID: 77299 RVA: 0x00741248 File Offset: 0x0073F448
		public SPWebApplication.AuthenticationMethod MigratedAuthType
		{
			get
			{
				if (!this.IsReadyToMigrate)
				{
					ULS.SendTraceTag(20283742U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is not ready for migration.");
					throw new InvalidOperationException();
				}
				SPWebApplication.AuthenticationMethod authenticationMethod;
				if (this.m_MigratedAuthType == null)
				{
					if (SPClaimEncodingManager.IsEncodedClaim(this.MigratedName))
					{
						this.m_MigratedAuthType = new SPWebApplication.AuthenticationMethod?(SPWebApplication.AuthenticationMethod.Claims);
					}
					else
					{
						if (!SPUtility.IsWindowsAuthenticationModeLoginName(this.MigratedName))
						{
							throw new InvalidOperationException();
						}
						this.m_MigratedAuthType = new SPWebApplication.AuthenticationMethod?(SPWebApplication.AuthenticationMethod.Windows);
					}
					authenticationMethod = this.m_MigratedAuthType.Value;
				}
				else
				{
					authenticationMethod = this.m_MigratedAuthType.Value;
				}
				return authenticationMethod;
			}
		}

		// Token: 0x17005B24 RID: 23332
		// (get) Token: 0x06012DF4 RID: 77300 RVA: 0x007412E0 File Offset: 0x0073F4E0
		internal bool IsMigratedToGroup
		{
			get
			{
				if (!this.IsReadyToMigrate)
				{
					ULS.SendTraceTag(20283743U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The entity is not ready for migration.");
					throw new InvalidOperationException();
				}
				bool flag;
				if (this.m_MigratedIsGroup != null)
				{
					flag = this.m_MigratedIsGroup.Value;
				}
				else if (this.IncludesKey)
				{
					this.m_MigratedIsGroup = new bool?(this.CheckIsGroup(this.MigratedName, this.MigratedKey));
					flag = this.m_MigratedIsGroup.Value;
				}
				else
				{
					this.m_MigratedIsGroup = new bool?(this.CheckIsGroup(this.MigratedName, null));
					flag = this.m_MigratedIsGroup.Value;
				}
				return flag;
			}
		}

		// Token: 0x06012DF5 RID: 77301 RVA: 0x00741388 File Offset: 0x0073F588
		private bool CheckIsGroup(string name, string key)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(20283744U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			bool flag = false;
			if (SPUtility.IsWindowsAuthenticationModeLoginName(name))
			{
				if (!string.IsNullOrEmpty(key))
				{
					try
					{
						SecurityIdentifier securityIdentifier = new SecurityIdentifier(key);
						return !securityIdentifier.IsAccountSid();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20283745U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Exception getting sid type. Exception: '{0}'.", new object[] { ex });
						return false;
					}
				}
				try
				{
					NTAccount ntaccount = new NTAccount(name);
					SecurityIdentifier securityIdentifier2 = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
					return !securityIdentifier2.IsAccountSid();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20283746U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Exception getting sid or side type. Exception: '{0}'.", new object[] { ex2 });
					return false;
				}
			}
			if (SPClaimEncodingManager.IsEncodedClaim(name))
			{
				string providerName = SPUtility.GetProviderName(name);
				flag = string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase);
			}
			else if (Roles.Enabled)
			{
				ULS.SendTraceTag(20283747U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "We cannot migrate forms auth values without a context.");
				throw new InvalidOperationException();
			}
			return flag;
		}

		// Token: 0x06012DF6 RID: 77302 RVA: 0x007414D0 File Offset: 0x0073F6D0
		private bool CheckIsGroup(SPPolicy policy)
		{
			if (policy == null)
			{
				ULS.SendTraceTag(20283776U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The policy is null.");
				throw new ArgumentNullException("policy");
			}
			bool flag = false;
			if (SPUtility.IsWindowsAuthenticationModeLoginName(policy.UserName))
			{
				if (policy.BinaryIdType == SPIdentifierType.SecurityIdentifier && policy.BinaryId != null)
				{
					flag = PeopleEditor.SidIsGroup(policy.BinaryId);
				}
			}
			else if (SPClaimEncodingManager.IsEncodedClaim(policy.UserName))
			{
				string providerName = SPUtility.GetProviderName(policy.UserName);
				flag = string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase);
			}
			else if (Roles.Enabled)
			{
				flag = SPSecurity.IsRole(policy.UserName, policy.Parent.Parent);
			}
			return flag;
		}

		// Token: 0x06012DF7 RID: 77303 RVA: 0x00741578 File Offset: 0x0073F778
		private bool CheckIsGroup(SPUser user)
		{
			if (user == null)
			{
				ULS.SendTraceTag(20283777U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "The user is null.");
				throw new ArgumentNullException("user");
			}
			bool flag = false;
			if (SPUtility.IsWindowsAuthenticationModeLoginName(user.LoginName))
			{
				flag = user.IsDomainGroup;
			}
			else if (SPClaimEncodingManager.IsEncodedClaim(user.LoginName))
			{
				string providerName = SPUtility.GetProviderName(user.LoginName);
				flag = string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase);
			}
			else if (Roles.Enabled)
			{
				flag = SPSecurity.IsRole(user.LoginName, user.ParentWeb.Site.WebApplication);
			}
			return flag;
		}

		// Token: 0x06012DF8 RID: 77304 RVA: 0x00741610 File Offset: 0x0073F810
		private bool GetMigratedKey()
		{
			bool flag = false;
			bool flag2 = string.IsNullOrEmpty(base.MigratedKey);
			if (string.IsNullOrEmpty(this.MigratedName))
			{
				ULS.SendTraceTag(20283778U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Could not calculate migrated key because there is no value for the migrated name. Name: '{0}'.", new object[] { this.m_OldName ?? string.Empty });
				flag = false;
			}
			else
			{
				if (SPUtility.IsWindowsAuthenticationModeLoginName(this.MigratedName))
				{
					try
					{
						SecurityIdentifier securityIdentifier;
						if (flag2)
						{
							NTAccount ntaccount = new NTAccount(this.MigratedName);
							securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
							base.MigratedKey = securityIdentifier.Value;
							this.m_OldIsGroup = !securityIdentifier.IsAccountSid();
						}
						else
						{
							securityIdentifier = new SecurityIdentifier(base.MigratedKey);
							this.m_OldIsGroup = !securityIdentifier.IsAccountSid();
						}
						this.m_MigratedKeyBytes = new byte[securityIdentifier.BinaryLength];
						securityIdentifier.GetBinaryForm(this.m_MigratedKeyBytes, 0);
						return true;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20283779U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Could not validate new name and new key. Name: '{0}', Exception: '{1}'.", new object[]
						{
							this.m_OldName ?? string.Empty,
							ex
						});
						return false;
					}
				}
				try
				{
					if (flag2)
					{
						base.MigratedKey = SPUtility.GetFullUserKeyFromFullName(this.MigratedName);
					}
					this.m_MigratedKeyBytes = SPUtility.GetBinaryUserIDFromFullUserKey(new UTF8Encoding(), base.MigratedKey);
					flag = true;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20283780U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "Could not validate new name and new key. Name: '{0}', Exception: '{1}'.", new object[]
					{
						this.m_OldName ?? string.Empty,
						ex2
					});
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06012DF9 RID: 77305 RVA: 0x007417D0 File Offset: 0x0073F9D0
		private void IntializeAuthenticationMethod()
		{
			if (SPUtility.IsWindowsAuthenticationModeLoginName(this.m_OldName))
			{
				this.m_OldAuthType = SPWebApplication.AuthenticationMethod.Windows;
				this.m_OldAuthTypeName = "Windows";
				return;
			}
			if (SPClaimEncodingManager.IsEncodedClaim(this.m_OldName))
			{
				this.m_OldAuthType = SPWebApplication.AuthenticationMethod.Claims;
				this.m_OldAuthTypeName = "Claims";
				return;
			}
			this.m_OldAuthType = SPWebApplication.AuthenticationMethod.Forms;
			this.m_OldAuthTypeName = "Forms";
		}

		// Token: 0x06012DFA RID: 77306 RVA: 0x00741830 File Offset: 0x0073FA30
		internal override string LogString()
		{
			if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled() && !SPKillSwitch.IsActivated(SPMigrationEntity.AuthZenMigrationMappingForEmailFixLoggingKillSwitch, "5/5/2018", "Fix logging for email."))
			{
				return string.Format(CultureInfo.InvariantCulture, "Old Name: '{0}', Old Key '{1}', Mapped Name: '{2}', Mapped Key: '{3}', Mapped Title '{4}', Mapped Email '{5}'.", new object[]
				{
					this.m_OldName ?? string.Empty,
					this.m_OldKey ?? string.Empty,
					base.MigratedName ?? string.Empty,
					base.MigratedKey ?? string.Empty,
					base.MigratedTitle ?? string.Empty,
					base.MigratedEmail ?? string.Empty
				});
			}
			if (!SPPrincipalMigrator.AuthZenMigrationMappingForEmailKillSwitchEnabled())
			{
				return string.Format(CultureInfo.InvariantCulture, "Mapped Name: '{0}', Mapped Key '{1}', Mapped Title: '{2}', Migrated Email: '{3}'.", new object[]
				{
					this.m_OldName ?? string.Empty,
					this.m_OldKey ?? string.Empty,
					base.MigratedName ?? string.Empty,
					base.MigratedKey ?? string.Empty,
					base.MigratedTitle ?? string.Empty,
					base.MigratedEmail ?? string.Empty
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "Entity Old Name: '{0}', Old Key '{1}', New Name: '{2}', New Key '{3}', New Title '{4}'", new object[]
			{
				this.m_OldName ?? string.Empty,
				this.m_OldKey ?? string.Empty,
				base.MigratedName ?? string.Empty,
				base.MigratedKey ?? string.Empty,
				base.MigratedTitle ?? string.Empty
			});
		}

		// Token: 0x0400C61A RID: 50714
		private static readonly Guid AuthZenMigrationMappingForEmailFixLoggingKillSwitch = new Guid("0DAA91BA-07BA-451F-BD35-FE5D74DC86FE");

		// Token: 0x0400C61B RID: 50715
		private string m_OldName;

		// Token: 0x0400C61C RID: 50716
		private SPClaim m_OldNameClaim;

		// Token: 0x0400C61D RID: 50717
		private string m_OldKey;

		// Token: 0x0400C61E RID: 50718
		private SPClaim m_OldKeyClaim;

		// Token: 0x0400C61F RID: 50719
		private SPWebApplication.AuthenticationMethod m_OldAuthType;

		// Token: 0x0400C620 RID: 50720
		private string m_OldAuthTypeName;

		// Token: 0x0400C621 RID: 50721
		private bool m_OldIsGroup;

		// Token: 0x0400C622 RID: 50722
		private byte[] m_OldKeyBytes;

		// Token: 0x0400C623 RID: 50723
		private byte[] m_MigratedKeyBytes;

		// Token: 0x0400C624 RID: 50724
		private SPWebApplication.AuthenticationMethod? m_MigratedAuthType;

		// Token: 0x0400C625 RID: 50725
		private bool? m_MigratedIsGroup;
	}
}

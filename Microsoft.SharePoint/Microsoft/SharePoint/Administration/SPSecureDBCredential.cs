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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009B0 RID: 2480
	[Guid("09778627-01A0-4F5D-AAC2-AF4DB10F7EC0")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSecureDBCredential : SPPersistedObject, IAbsCredentialObject
	{
		// Token: 0x0600665D RID: 26205 RVA: 0x00303D04 File Offset: 0x00301F04
		internal static SPSecureDBCredential EnsureDefaultSettings(string name, bool bNeedEncrypt, string regkeyLocation, SPPersistedObject parent)
		{
			if (parent != null)
			{
				return new SPSecureDBCredential(name, bNeedEncrypt, regkeyLocation, parent);
			}
			return null;
		}

		// Token: 0x0600665E RID: 26206 RVA: 0x00303D27 File Offset: 0x00301F27
		public SPSecureDBCredential()
		{
		}

		// Token: 0x0600665F RID: 26207 RVA: 0x00303D2F File Offset: 0x00301F2F
		internal SPSecureDBCredential(string name, bool bNeedEncrypt, string regkeyLocation, SPPersistedObject parent)
			: base(name, parent)
		{
			this.m_NeedEncryptPassword = bNeedEncrypt;
			this.m_regkeylocation = regkeyLocation;
		}

		// Token: 0x06006660 RID: 26208 RVA: 0x00303D48 File Offset: 0x00301F48
		internal virtual SPSecureDBCredential Create(string name, string userName, string regkeyLocation, SPPersistedObject parent)
		{
			SPSecureDBCredential spsecureDBCredential = SPSecureDBCredential.EnsureDefaultSettings(name, true, regkeyLocation, parent);
			spsecureDBCredential.Username = userName;
			return spsecureDBCredential;
		}

		// Token: 0x06006661 RID: 26209 RVA: 0x00303D68 File Offset: 0x00301F68
		public void InitFromCacheForAbs(string name, Guid parentId, string cacheLocation)
		{
			this.Name = name;
			base.ParentId = parentId;
			this.m_NeedEncryptPassword = true;
			this.m_regkeylocation = cacheLocation;
			this.m_readonly = true;
			this.Reload();
		}

		// Token: 0x06006662 RID: 26210 RVA: 0x00303D94 File Offset: 0x00301F94
		public bool IsFullyPopulated()
		{
			return !string.IsNullOrEmpty(this.Password);
		}

		// Token: 0x17001D15 RID: 7445
		// (get) Token: 0x06006663 RID: 26211 RVA: 0x00303DA4 File Offset: 0x00301FA4
		// (set) Token: 0x06006664 RID: 26212 RVA: 0x00303DAC File Offset: 0x00301FAC
		internal bool EncryptPassword
		{
			get
			{
				return this.m_NeedEncryptPassword;
			}
			set
			{
				this.m_NeedEncryptPassword = value;
			}
		}

		// Token: 0x17001D16 RID: 7446
		// (get) Token: 0x06006665 RID: 26213 RVA: 0x00303DB5 File Offset: 0x00301FB5
		// (set) Token: 0x06006666 RID: 26214 RVA: 0x00303DC0 File Offset: 0x00301FC0
		public string Username
		{
			get
			{
				return this.m_Username;
			}
			set
			{
				if (null != base.Farm && !base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bNeedUpdate = true;
				if (string.IsNullOrEmpty(value))
				{
					ULS.SendTraceTag(3699275U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Set the username as NULL from old username:{0}", new object[] { this.m_Username });
					if (this.m_NeedEncryptPassword)
					{
						throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
					}
					value = null;
				}
				this.m_Username = value;
			}
		}

		// Token: 0x17001D17 RID: 7447
		// (get) Token: 0x06006667 RID: 26215 RVA: 0x00303E5C File Offset: 0x0030205C
		internal string RegKeyName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17001D18 RID: 7448
		// (get) Token: 0x06006668 RID: 26216 RVA: 0x00303E64 File Offset: 0x00302064
		internal string RegKeyLocation
		{
			get
			{
				return this.m_regkeylocation;
			}
		}

		// Token: 0x17001D19 RID: 7449
		// (get) Token: 0x06006669 RID: 26217 RVA: 0x00303E6C File Offset: 0x0030206C
		// (set) Token: 0x0600666A RID: 26218 RVA: 0x00303EA8 File Offset: 0x003020A8
		public string Password
		{
			get
			{
				if (this.m_readonly)
				{
					return this.m_CachedEncryptedPassword;
				}
				if (this.m_PasswordToUpdate != null)
				{
					return SPSecureString.ToString(this.m_PasswordToUpdate);
				}
				if (this.EncryptPassword)
				{
					return this.GetSecuredPassword();
				}
				return this.m_Password;
			}
			set
			{
				if (this.m_readonly)
				{
					throw new InvalidOperationException("Unable to update Password because the object is read only.");
				}
				SPFarm farm = base.Farm;
				if (null != farm && !farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_bNeedUpdate = true;
				if (string.IsNullOrEmpty(value))
				{
					this.m_Password = null;
					if (this.EncryptPassword)
					{
						this.m_EncryptedPassword = null;
						this.m_CachedEncryptedPassword = null;
						return;
					}
				}
				else
				{
					this.m_PasswordToUpdate = SPSecureString.FromString(value);
				}
			}
		}

		// Token: 0x17001D1A RID: 7450
		// (get) Token: 0x0600666B RID: 26219 RVA: 0x00303F2F File Offset: 0x0030212F
		internal bool PasswordChanged
		{
			get
			{
				return null != this.m_PasswordToUpdate;
			}
		}

		// Token: 0x17001D1B RID: 7451
		// (get) Token: 0x0600666C RID: 26220 RVA: 0x00303F3D File Offset: 0x0030213D
		internal bool NeedUpdate
		{
			get
			{
				return this.m_bNeedUpdate;
			}
		}

		// Token: 0x0600666D RID: 26221 RVA: 0x00303F45 File Offset: 0x00302145
		private string GetSecuredPassword()
		{
			if (this.m_EncryptedPassword == null)
			{
				return this.m_Password;
			}
			if (this.m_CachedEncryptedPassword != null)
			{
				return this.m_CachedEncryptedPassword;
			}
			if (this.Reload())
			{
				return this.m_CachedEncryptedPassword;
			}
			return null;
		}

		// Token: 0x0600666E RID: 26222 RVA: 0x00303F7C File Offset: 0x0030217C
		private bool Reload()
		{
			ULS.SendTraceTag(3465635U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabase.GetSecuredPassword(): trying to fetch password from dead drop location for {0}", new object[] { this.RegKeyLocation + this.RegKeyName });
			try
			{
				byte[] localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<byte[]>(this.RegKeyLocation, this.RegKeyName, null);
				if (localMachineRegistryValue == null)
				{
					return false;
				}
				this.m_CachedEncryptedPassword = Encoding.UTF8.GetString(SPProtectData.Decrypt(localMachineRegistryValue, this.GetEntropy()));
				ULS.SendTraceTag(3446282U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabase.GetSecuredPassword(): password successfully fetched from dead drop location for {0}", new object[] { this.RegKeyName });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35430859U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabase.GetSecuredPassword(): trying to fetch password failed {0}", new object[] { ex });
				return false;
			}
			return true;
		}

		// Token: 0x0600666F RID: 26223 RVA: 0x0030405C File Offset: 0x0030225C
		private long GetSecuredPasswordVersion()
		{
			if (this.m_oldversion == 0L)
			{
				string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<string>(this.RegKeyLocation, this.RegKeyName + ":passwordversion", "0");
				try
				{
					this.m_oldversion = Convert.ToInt64(localMachineRegistryValue, CultureInfo.InvariantCulture);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4466701U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "GetSecuredPasswordVersion: could not convert string {0} to long ,Exception {1}", new object[]
					{
						localMachineRegistryValue,
						ex.ToString()
					});
				}
			}
			return this.m_oldversion;
		}

		// Token: 0x06006670 RID: 26224 RVA: 0x003040EC File Offset: 0x003022EC
		private void SetSecuredPassword(string password, long passwordversion)
		{
			SPAdministrationMutex spadministrationMutex = new SPAdministrationMutex(base.Id.ToString("B"));
			using (spadministrationMutex.Acquire())
			{
				SPUtilityInternal.SetLocalMachineRegistryValue(this.RegKeyLocation, this.RegKeyName, SPProtectData.Encrypt(Encoding.UTF8.GetBytes(password), this.GetEntropy()));
				SPUtilityInternal.SetLocalMachineRegistryValue(this.RegKeyLocation, this.RegKeyName + ":passwordversion", passwordversion.ToString(CultureInfo.InvariantCulture));
			}
			ULS.SendTraceTag(3446283U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.SetSecuredPassword(): password successfully stored in dead drop location for {0} with version {1}", new object[]
			{
				this.RegKeyName,
				passwordversion.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x06006671 RID: 26225 RVA: 0x003041BC File Offset: 0x003023BC
		private byte[] GetEntropy()
		{
			if (!this.NoEntropy)
			{
				return base.Id.ToByteArray();
			}
			return new byte[0];
		}

		// Token: 0x06006672 RID: 26226 RVA: 0x003041E8 File Offset: 0x003023E8
		internal void EnsureCredentialDeployment(bool force)
		{
			if (this.EncryptPassword)
			{
				string text = "InSPDatabaseInstanceOnDeserialization" + this.RegKeyName;
				if (SPThreadContext.Get(text) == null)
				{
					SPThreadContext.Set(text, true);
					try
					{
						long num = 0L;
						if (this.m_EncryptedPassword == null && this.m_Password != null && base.Farm != null)
						{
							try
							{
								SPEncryptedString spencryptedString = new SPEncryptedString(null, this);
								spencryptedString.UpdateSecureStringValue(SPSecureString.FromString(this.m_Password));
								this.m_EncryptedPassword = spencryptedString;
								this.m_CachedEncryptedPassword = this.m_Password;
								this.m_oldversion = num;
								this.m_PasswordToUpdate = SPSecureString.FromString(this.m_Password);
								this.m_Password = null;
								ULS.SendTraceTag(3446284U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.OnDeserialization(): password successfully encrypted for {0}", new object[] { this.Name });
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(3446285U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabaseServiceInstance.OnDeserialization(): could not encrypt password. {0}", new object[] { ex.ToString() });
							}
						}
						if (this.m_EncryptedPassword != null)
						{
							try
							{
								if (this.m_CachedEncryptedPassword != null)
								{
									this.SetSecuredPassword(this.m_CachedEncryptedPassword, num);
									ULS.SendTraceTag(5261209U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.OnDeserialization(): cached password successfuly put in dead drop location for {0}", new object[] { this.Name });
								}
								else
								{
									num = this.m_EncryptedPassword.Version;
									long securedPasswordVersion = this.GetSecuredPasswordVersion();
									if (num > securedPasswordVersion || force)
									{
										this.SetSecuredPassword(SPSecureString.ToString(this.m_EncryptedPassword.SecureStringValue), num);
										ULS.SendTraceTag(3446286U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.OnDeserialization(): password successfully decrypted and put in dead drop location for {0}", new object[] { this.Name });
									}
								}
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(3446287U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabaseServiceInstance.OnDeserialization(): could not set encrypted password in the secured password location. {0}", new object[] { ex2.ToString() });
							}
						}
					}
					finally
					{
						SPThreadContext.Set(text, null);
					}
				}
			}
		}

		// Token: 0x06006673 RID: 26227 RVA: 0x00304434 File Offset: 0x00302634
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			if (!SPContentDatabase.ContentDBShouldUseDboAccount)
			{
				return;
			}
			this.EnsureCredentialDeployment(false);
		}

		// Token: 0x06006674 RID: 26228 RVA: 0x0030444C File Offset: 0x0030264C
		public override void Update()
		{
			if (this.m_readonly)
			{
				throw new InvalidOperationException("Unable to update object because it is read only.");
			}
			if (this.PasswordChanged)
			{
				this.m_Password = SPSecureString.ToString(this.m_PasswordToUpdate);
				if (this.EncryptPassword)
				{
					try
					{
						SPEncryptedString spencryptedString = this.m_EncryptedPassword;
						if (spencryptedString == null)
						{
							spencryptedString = new SPEncryptedString(this.Name + ":" + this.Username, base.Parent, false);
						}
						spencryptedString.UpdateSecureStringValue(this.m_PasswordToUpdate);
						this.m_EncryptedPassword = spencryptedString;
						this.m_CachedEncryptedPassword = this.m_Password;
						this.m_Password = null;
						ULS.SendTraceTag(3446288U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabaseServiceInstance.Update: password successfully encrypted for {0}", new object[] { this.Name });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(3446289U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "SPDatabaseServiceInstance.Update: could not encrypt password. {0}", new object[] { ex.ToString() });
					}
				}
				this.m_PasswordToUpdate = null;
			}
			if (this.NeedUpdate)
			{
				if (string.IsNullOrEmpty(this.Username))
				{
					throw new InvalidOperationException();
				}
				base.Update();
				this.m_bNeedUpdate = false;
			}
			if (this.EncryptPassword && !SPKillSwitch.IsActivated(new Guid("1cbfb45e-c5f0-4530-80a9-7b281ee468f0"), "1/23/2018", "SecureDbCredentialAutoHeal"))
			{
				this.EnsureCredentialDeployment(true);
			}
		}

		// Token: 0x06006675 RID: 26229 RVA: 0x003045A8 File Offset: 0x003027A8
		public override void Delete()
		{
			base.Delete();
			if (this.m_EncryptedPassword != null)
			{
				this.m_EncryptedPassword.Delete();
			}
		}

		// Token: 0x04003D23 RID: 15651
		[Persisted]
		private string m_Username;

		// Token: 0x04003D24 RID: 15652
		[Persisted]
		private string m_Password;

		// Token: 0x04003D25 RID: 15653
		[Persisted]
		private SPEncryptedString m_EncryptedPassword;

		// Token: 0x04003D26 RID: 15654
		private string m_CachedEncryptedPassword;

		// Token: 0x04003D27 RID: 15655
		[Persisted]
		private bool m_NeedEncryptPassword;

		// Token: 0x04003D28 RID: 15656
		private SecureString m_PasswordToUpdate;

		// Token: 0x04003D29 RID: 15657
		private bool m_bNeedUpdate;

		// Token: 0x04003D2A RID: 15658
		[Persisted]
		private string m_regkeylocation;

		// Token: 0x04003D2B RID: 15659
		private long m_oldversion;

		// Token: 0x04003D2C RID: 15660
		private bool m_readonly;

		// Token: 0x04003D2D RID: 15661
		protected bool NoEntropy;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.EmailIntegration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000936 RID: 2358
	[Guid("E34487AF-2A20-4B89-BEF6-DEA0B0B2522C")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPManagedAccount : SPPersistedObject
	{
		// Token: 0x060061E9 RID: 25065 RVA: 0x002E2D24 File Offset: 0x002E0F24
		public SPManagedAccount()
		{
		}

		// Token: 0x060061EA RID: 25066 RVA: 0x002E2D88 File Offset: 0x002E0F88
		public SPManagedAccount(string name, SPPersistedObject parent)
			: base(name, parent)
		{
			this.m_IsUpdate = false;
		}

		// Token: 0x17001BA3 RID: 7075
		// (get) Token: 0x060061EB RID: 25067 RVA: 0x002E2DEC File Offset: 0x002E0FEC
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("ManagedAccountTypeName", new object[0]);
			}
		}

		// Token: 0x17001BA4 RID: 7076
		// (get) Token: 0x060061EC RID: 25068 RVA: 0x002E2E00 File Offset: 0x002E1000
		// (set) Token: 0x060061ED RID: 25069 RVA: 0x002E2E90 File Offset: 0x002E1090
		public string Username
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_CachedUsername))
				{
					try
					{
						this.m_LastKnownUsername = SPUserUtility.SidToAccountName(this.Sid);
					}
					catch (IdentityNotMappedException ex)
					{
						ULS.SendTraceTag(1651336754U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SID |0 cannot be resolved. Using old name: |1. |2", new object[]
						{
							this.Sid.ToString(),
							this.m_LastKnownUsername,
							ex.Message
						});
					}
					this.m_CachedUsername = this.m_LastKnownUsername;
				}
				return this.m_CachedUsername;
			}
			set
			{
				if (this.m_SID != null)
				{
					throw new InvalidOperationException();
				}
				SecurityIdentifier securityIdentifier = null;
				try
				{
					securityIdentifier = SPUserUtility.AccountNameToSid(value);
				}
				catch (IdentityNotMappedException ex)
				{
					throw new SPException(SPResource.GetString("UserCouldNotBeFound", new object[] { value }), ex);
				}
				this.m_SID = securityIdentifier.ToString();
				this.m_LastKnownUsername = value;
				this.m_CachedUsername = this.m_LastKnownUsername;
			}
		}

		// Token: 0x17001BA5 RID: 7077
		// (get) Token: 0x060061EE RID: 25070 RVA: 0x002E2F04 File Offset: 0x002E1104
		public override string DisplayName
		{
			get
			{
				return this.Username;
			}
		}

		// Token: 0x17001BA6 RID: 7078
		// (get) Token: 0x060061EF RID: 25071 RVA: 0x002E2F0C File Offset: 0x002E110C
		// (set) Token: 0x060061F0 RID: 25072 RVA: 0x002E2F1C File Offset: 0x002E111C
		public SecurityIdentifier Sid
		{
			get
			{
				return new SecurityIdentifier(this.m_SID);
			}
			set
			{
				if (this.m_SID != null)
				{
					throw new InvalidOperationException();
				}
				this.m_SID = value.ToString();
				try
				{
					this.m_LastKnownUsername = SPUserUtility.SidToAccountName(value);
				}
				catch (IdentityNotMappedException ex)
				{
					ULS.SendTraceTag(1680960118U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "SID |0 cannot be resolved. |1", new object[] { this.m_SID, ex.Message });
					throw;
				}
			}
		}

		// Token: 0x060061F1 RID: 25073 RVA: 0x002E2F94 File Offset: 0x002E1194
		public bool SetPassword(SecureString value)
		{
			string username = this.Username;
			bool flag;
			if (null != this.m_Password && SPSecureString.Equals(this.m_Password.SecureStringValue, value))
			{
				ULS.SendTraceTag(1664628601U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Verbose, "Not setting password for account {0} because it hasn't changed", new object[] { username });
				flag = false;
			}
			else
			{
				SPFarm.ValidateLogonAccount(ref username, value);
				this.SetSecurePasswordWithoutValidation(value);
				flag = true;
			}
			this.m_ProposedPasswords.Clear();
			return flag;
		}

		// Token: 0x060061F2 RID: 25074 RVA: 0x002E300C File Offset: 0x002E120C
		internal void SetSecurePasswordWithoutValidation(SecureString pwd)
		{
			if (this.m_Password == null)
			{
				this.m_Password = new SPEncryptedString(null, this);
			}
			ULS.SendTraceTag(1647736419U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium, "Setting password for account {0} at {1}", new object[]
			{
				this.Username,
				SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium)
			});
			this.m_PasswordToUpdate = pwd;
		}

		// Token: 0x060061F3 RID: 25075 RVA: 0x002E3074 File Offset: 0x002E1274
		public void Verify()
		{
			string username = this.Username;
			SPFarm.ValidateLogonAccount(ref username, this.m_Password.SecureStringValue);
		}

		// Token: 0x17001BA7 RID: 7079
		// (get) Token: 0x060061F4 RID: 25076 RVA: 0x002E309A File Offset: 0x002E129A
		// (set) Token: 0x060061F5 RID: 25077 RVA: 0x002E30A4 File Offset: 0x002E12A4
		public bool AutomaticChange
		{
			get
			{
				return this.m_fAutomaticChange;
			}
			set
			{
				if (value)
				{
					this.ThrowIfCannotChangePassword();
					this.ThrowIfTimerRestartWillFail();
				}
				if (this.m_fAutomaticChange != value)
				{
					this.Details["AutomaticChange"] = Convert.ToString(value);
					this.m_fAutomaticChange = value;
				}
				if (!this.m_fAutomaticChange)
				{
					SPGeneratePasswordJobDefinition passwordChangeJob = this.PasswordChangeJob;
					if (null != passwordChangeJob)
					{
						passwordChangeJob.Delete();
					}
				}
			}
		}

		// Token: 0x060061F6 RID: 25078 RVA: 0x002E3104 File Offset: 0x002E1304
		private void ThrowIfCannotChangePassword()
		{
			if (!this.CanChangePassword)
			{
				throw new InvalidOperationException(SPResource.GetString("PasswordCantChange", new object[] { this.Username }));
			}
		}

		// Token: 0x060061F7 RID: 25079 RVA: 0x002E313A File Offset: 0x002E133A
		internal void ThrowIfTimerRestartWillFail()
		{
			this.ThrowIfTimerRestartWillFail(true);
		}

		// Token: 0x060061F8 RID: 25080 RVA: 0x002E3144 File Offset: 0x002E1344
		private void ThrowIfTimerRestartWillFail(bool checkCurrentFarmAccount)
		{
			SPFarm farm = base.Farm;
			if (null == farm)
			{
				return;
			}
			if (checkCurrentFarmAccount)
			{
				SPTimerService timerService = farm.TimerService;
				if (null == timerService)
				{
					return;
				}
				SPProcessIdentity processIdentity = timerService.ProcessIdentity;
				if (null == processIdentity)
				{
					return;
				}
				SPManagedAccount managedAccount = processIdentity.ManagedAccount;
				if (null == managedAccount)
				{
					return;
				}
				if (managedAccount.Sid.CompareTo(this.Sid) != 0)
				{
					return;
				}
			}
			SPAdministrationService administrationService = farm.AdministrationService;
			if (null == administrationService)
			{
				return;
			}
			SPServiceInstanceDependencyCollection instances = administrationService.Instances;
			if (instances == null)
			{
				return;
			}
			foreach (SPServiceInstance spserviceInstance in instances)
			{
				SPAdministrationServiceInstance spadministrationServiceInstance = spserviceInstance as SPAdministrationServiceInstance;
				if (!(null == spadministrationServiceInstance))
				{
					if (!spadministrationServiceInstance.IsRunning())
					{
						throw new InvalidOperationException(SPResource.GetString("AutomaticChangeForFarmAccountRequiresAdminService", new object[] { this.Username }));
					}
					break;
				}
			}
		}

		// Token: 0x17001BA8 RID: 7080
		// (get) Token: 0x060061F9 RID: 25081 RVA: 0x002E324C File Offset: 0x002E144C
		// (set) Token: 0x060061FA RID: 25082 RVA: 0x002E3254 File Offset: 0x002E1454
		public bool EnableEmailBeforePasswordChange
		{
			get
			{
				return this.m_fEnableEmailBeforePasswordChange;
			}
			set
			{
				if (this.m_fEnableEmailBeforePasswordChange != value)
				{
					this.Details["EnableEmailBeforePasswordChange"] = Convert.ToString(value);
					this.m_fEnableEmailBeforePasswordChange = value;
				}
			}
		}

		// Token: 0x17001BA9 RID: 7081
		// (get) Token: 0x060061FB RID: 25083 RVA: 0x002E327C File Offset: 0x002E147C
		// (set) Token: 0x060061FC RID: 25084 RVA: 0x002E3284 File Offset: 0x002E1484
		public int DaysBeforeChangeToEmail
		{
			get
			{
				return this.m_cDaysBeforeChangeToEmail;
			}
			set
			{
				if (value <= 0)
				{
					this.m_fEnableEmailBeforePasswordChange = false;
					value = 0;
				}
				else
				{
					this.m_fEnableEmailBeforePasswordChange = true;
				}
				if (this.m_cDaysBeforeChangeToEmail != value)
				{
					this.Details["DaysBeforeChangeToEmail"] = Convert.ToString(value);
					this.m_cDaysBeforeChangeToEmail = value;
				}
			}
		}

		// Token: 0x17001BAA RID: 7082
		// (get) Token: 0x060061FD RID: 25085 RVA: 0x002E32C3 File Offset: 0x002E14C3
		// (set) Token: 0x060061FE RID: 25086 RVA: 0x002E32CC File Offset: 0x002E14CC
		public int DaysBeforeExpiryToChange
		{
			get
			{
				return this.m_cDaysBeforeExpiryToChange;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(SPResource.GetString("NeedZeroOrGreater", new object[] { value }));
				}
				if (this.m_cDaysBeforeExpiryToChange != value)
				{
					this.Details["DaysBeforeExpiryToChange"] = Convert.ToString(value);
					this.m_cDaysBeforeExpiryToChange = value;
				}
			}
		}

		// Token: 0x060061FF RID: 25087 RVA: 0x002E3324 File Offset: 0x002E1524
		internal static int GetUserAccountControl(string username)
		{
			object userPropertyFromAD = SPUtility.GetUserPropertyFromAD(null, username, "userAccountControl");
			if (userPropertyFromAD != null && userPropertyFromAD is int)
			{
				return (int)userPropertyFromAD;
			}
			string text;
			string text2;
			SPManagedAccount.SplitIntoServerAndUser(username, out text, out text2);
			return (int)SPNetApi32.NetUserGetInfo1(text, text2).usri1_flags;
		}

		// Token: 0x17001BAB RID: 7083
		// (get) Token: 0x06006200 RID: 25088 RVA: 0x002E3369 File Offset: 0x002E1569
		private int UserAccountControl
		{
			get
			{
				return SPManagedAccount.GetUserAccountControl(this.Username);
			}
		}

		// Token: 0x17001BAC RID: 7084
		// (get) Token: 0x06006201 RID: 25089 RVA: 0x002E3376 File Offset: 0x002E1576
		public bool CanChangePassword
		{
			get
			{
				return 0L == ((long)this.UserAccountControl & 64L);
			}
		}

		// Token: 0x17001BAD RID: 7085
		// (get) Token: 0x06006202 RID: 25090 RVA: 0x002E3388 File Offset: 0x002E1588
		public DateTime PasswordLastChanged
		{
			get
			{
				object userPropertyFromAD = SPUtility.GetUserPropertyFromAD(null, this.Username, "pwdLastSet");
				if (userPropertyFromAD != null && userPropertyFromAD is long)
				{
					long num = (long)userPropertyFromAD;
					return DateTime.FromFileTime(num);
				}
				SPNetApi32.USER_INFO_1 user_INFO_ = SPNetApi32.NetUserGetInfo1(this.SplitServer, this.SplitName);
				return DateTime.Now.AddSeconds((double)(uint.MaxValue * user_INFO_.usri1_password_age));
			}
		}

		// Token: 0x17001BAE RID: 7086
		// (get) Token: 0x06006203 RID: 25091 RVA: 0x002E33EC File Offset: 0x002E15EC
		private string Domain
		{
			get
			{
				int num = this.Username.IndexOf('\\');
				if (num < 0)
				{
					return null;
				}
				return this.Username.Substring(0, num);
			}
		}

		// Token: 0x17001BAF RID: 7087
		// (get) Token: 0x06006204 RID: 25092 RVA: 0x002E341C File Offset: 0x002E161C
		public DateTime PasswordExpiration
		{
			get
			{
				int userAccountControl = this.UserAccountControl;
				DateTime passwordLastChanged = this.PasswordLastChanged;
				bool flag = (8388608L & (long)userAccountControl) != 0L;
				object domainPropertyFromAD = SPUtility.GetDomainPropertyFromAD(null, this.Domain, "maxPwdAge");
				uint num2;
				if (domainPropertyFromAD != null && domainPropertyFromAD is long)
				{
					long num = (long)domainPropertyFromAD / 10000000L;
					if (num < 0L)
					{
						num *= -1L;
					}
					num2 = (uint)num;
				}
				else
				{
					num2 = SPNetApi32.NetUserModalsGet0(this.SplitServer).usrmod0_max_passwd_age;
				}
				if (!flag && 4294967295U == num2)
				{
					return DateTime.MaxValue;
				}
				DateTime dateTime = passwordLastChanged.AddSeconds((double)num2);
				if (DateTime.Now < dateTime && flag)
				{
					dateTime = DateTime.Now.AddSeconds(-1.0);
				}
				return dateTime;
			}
		}

		// Token: 0x17001BB0 RID: 7088
		// (get) Token: 0x06006205 RID: 25093 RVA: 0x002E34E8 File Offset: 0x002E16E8
		public int MinPasswordLen
		{
			get
			{
				object domainPropertyFromAD = SPUtility.GetDomainPropertyFromAD(null, this.Domain, "minPwdLength");
				if (domainPropertyFromAD != null && domainPropertyFromAD is int)
				{
					return (int)domainPropertyFromAD;
				}
				return (int)SPNetApi32.NetUserModalsGet0(this.SplitServer).usrmod0_min_passwd_len;
			}
		}

		// Token: 0x17001BB1 RID: 7089
		// (get) Token: 0x06006206 RID: 25094 RVA: 0x002E352C File Offset: 0x002E172C
		// (set) Token: 0x06006207 RID: 25095 RVA: 0x002E353C File Offset: 0x002E173C
		public SPSchedule ChangeSchedule
		{
			get
			{
				return SPSchedule.FromString(this.m_strChangeSchedule);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("ChangeSchedule");
				}
				if (this.m_strChangeSchedule != value.ToString())
				{
					this.Details["ChangeSchedule"] = Convert.ToString(value);
					this.m_strChangeSchedule = value.ToString();
				}
				SPGeneratePasswordJobDefinition spgeneratePasswordJobDefinition = this.PasswordChangeJob;
				if (null == spgeneratePasswordJobDefinition)
				{
					spgeneratePasswordJobDefinition = new SPGeneratePasswordJobDefinition(this);
				}
				spgeneratePasswordJobDefinition.Schedule = new SPOneTimeSchedule(this.NextChangeTime);
				spgeneratePasswordJobDefinition.Update();
			}
		}

		// Token: 0x17001BB2 RID: 7090
		// (get) Token: 0x06006208 RID: 25096 RVA: 0x002E35BA File Offset: 0x002E17BA
		private Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x06006209 RID: 25097 RVA: 0x002E35C8 File Offset: 0x002E17C8
		public override void Update()
		{
			string username = this.Username;
			int userAccountControl = this.UserAccountControl;
			string text = null;
			if ((2L & (long)userAccountControl) != 0L)
			{
				text = SPResource.GetString("AccountDisabled", new object[] { username });
			}
			if (text != null)
			{
				throw new InvalidOperationException(text);
			}
			if (this.m_PasswordToUpdate != null)
			{
				this.m_Password.UpdateSecureStringValue(this.m_PasswordToUpdate);
				this.m_PasswordToUpdate = null;
			}
			base.Update();
			if (!this.m_IsUpdate)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManagedAccount.New", this.Username, this.Details);
				this.m_IsUpdate = true;
				return;
			}
			if (this.Details.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManagedAccount.Update", this.Username, this.Details);
			}
		}

		// Token: 0x0600620A RID: 25098 RVA: 0x002E367E File Offset: 0x002E187E
		public override void Delete()
		{
			this.ThrowIfAccountInUse();
			this.AutomaticChange = false;
			base.Delete();
			if (null != this.m_Password)
			{
				this.m_Password.Delete();
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManagedAccount.Remove", this.Username, null);
		}

		// Token: 0x0600620B RID: 25099 RVA: 0x002E36C0 File Offset: 0x002E18C0
		internal void ThrowIfAccountInUse()
		{
			StringCollection componentsUsingThisAccount = this.ComponentsUsingThisAccount;
			if (componentsUsingThisAccount.Count != 0)
			{
				string text = null;
				foreach (string text2 in componentsUsingThisAccount)
				{
					text = text + "\n" + text2;
				}
				throw new InvalidOperationException(SPResource.GetString("AccountStillInUse", new object[] { this.Username, text }));
			}
		}

		// Token: 0x0600620C RID: 25100 RVA: 0x002E3754 File Offset: 0x002E1954
		public void GeneratePassword(SPManagedAccount.EventProcessingOptions eventFlags)
		{
			Exception ex = null;
			for (int i = 0; i < base.Farm.PasswordChangeMaximumTries; i++)
			{
				int num = (this.MinPasswordLen + 63) / 2;
				string text = Membership.GeneratePassword(num, num / 3 + 1);
				SecureString secureString = SPSecureString.FromString(text);
				try
				{
					SPManagedAccount.EventProcessingOptions eventProcessingOptions = eventFlags;
					if (ex != null)
					{
						eventProcessingOptions |= SPManagedAccount.EventProcessingOptions.SkipAboutToChange;
					}
					this.ChangePassword(secureString, eventProcessingOptions | SPManagedAccount.EventProcessingOptions.SkipChangeCanceled | SPManagedAccount.EventProcessingOptions.SkipChangeCanceledEmail);
					ex = null;
					break;
				}
				catch (Win32Exception ex2)
				{
					ex = ex2;
				}
			}
			if (ex != null)
			{
				if ((eventFlags & SPManagedAccount.EventProcessingOptions.SkipChangeCanceled) == SPManagedAccount.EventProcessingOptions.None)
				{
					this.RunEventOnAllMachines(SPManagedAccount.EventType.ChangeCanceled);
				}
				if ((eventFlags & SPManagedAccount.EventProcessingOptions.SkipChangeCanceledEmail) == SPManagedAccount.EventProcessingOptions.None)
				{
					this.SendEmailNotification(false);
				}
				throw ex;
			}
			this.Details["GeneratePassword"] = "true";
		}

		// Token: 0x0600620D RID: 25101 RVA: 0x002E3800 File Offset: 0x002E1A00
		public void ChangePassword(SecureString newPassword, SPManagedAccount.EventProcessingOptions eventFlags)
		{
			if ((eventFlags & SPManagedAccount.EventProcessingOptions.SkipAboutToChange) == SPManagedAccount.EventProcessingOptions.None)
			{
				this.RunEventOnAllMachines(SPManagedAccount.EventType.AboutToChange);
				Thread.Sleep(1000 * base.Farm.PasswordChangeGuardTime);
			}
			bool flag = false;
			try
			{
				this.ThrowIfCannotChangePassword();
				SPEncryptedString spencryptedString = new SPEncryptedString(null, this);
				spencryptedString.UpdateSecureStringValue(newPassword);
				this.m_ProposedPasswords.Add(spencryptedString);
				this.Update();
				flag = this.AttemptPasswordChange(this.m_Password.SecureStringValue, newPassword);
				if (!flag)
				{
					SecureString secureString = null;
					string username = this.Username;
					foreach (SPEncryptedString spencryptedString2 in this.m_ProposedPasswords)
					{
						secureString = spencryptedString2.SecureStringValue;
						try
						{
							SPFarm.ValidateLogonAccount(ref username, secureString);
							flag = true;
						}
						catch (Win32Exception ex)
						{
							if (5 != ex.NativeErrorCode)
							{
								throw;
							}
						}
						if (flag)
						{
							break;
						}
					}
					if (flag)
					{
						this.SetPassword(secureString);
						this.Update();
						try
						{
							flag = this.AttemptPasswordChange(this.m_Password.SecureStringValue, newPassword);
						}
						catch (Win32Exception ex2)
						{
							if ((eventFlags & SPManagedAccount.EventProcessingOptions.AllowResumeChange) == SPManagedAccount.EventProcessingOptions.None || 2245 != ex2.NativeErrorCode)
							{
								throw;
							}
							newPassword = this.m_Password.SecureStringValue;
							flag = true;
						}
					}
					if (!flag)
					{
						throw new InvalidOperationException(SPResource.GetString("ADPasswordDiffersFromDB", new object[] { this.Username }));
					}
				}
			}
			finally
			{
				if (!flag)
				{
					if ((eventFlags & SPManagedAccount.EventProcessingOptions.SkipChangeCanceled) == SPManagedAccount.EventProcessingOptions.None)
					{
						this.RunEventOnAllMachines(SPManagedAccount.EventType.ChangeCanceled);
					}
					if ((eventFlags & SPManagedAccount.EventProcessingOptions.SkipChangeCanceledEmail) == SPManagedAccount.EventProcessingOptions.None)
					{
						this.SendEmailNotification(false);
					}
				}
			}
			this.Details["ChangePassword"] = "true";
			this.SendEmailNotification(true);
			this.PropagatePassword(newPassword, eventFlags);
		}

		// Token: 0x0600620E RID: 25102 RVA: 0x002E39F0 File Offset: 0x002E1BF0
		private bool AttemptPasswordChange(SecureString possibleCurrentPassword, SecureString newPassword)
		{
			try
			{
				SPNetApi32.NetUserChangePassword(this.Username, possibleCurrentPassword, newPassword);
			}
			catch (Win32Exception ex)
			{
				if (86 == ex.NativeErrorCode)
				{
					return false;
				}
				throw;
			}
			return true;
		}

		// Token: 0x0600620F RID: 25103 RVA: 0x002E3A30 File Offset: 0x002E1C30
		public void PropagatePassword(SecureString newPassword, SPManagedAccount.EventProcessingOptions eventFlags)
		{
			bool flag = false;
			this.PropagateNonFarmCredentials(newPassword, eventFlags, out flag);
			if (!flag)
			{
				return;
			}
			bool flag2 = SPManagedAccount.EventProcessingOptions.None == (eventFlags & SPManagedAccount.EventProcessingOptions.SkipHasChanged);
			if (flag2)
			{
				Thread.Sleep(1000 * base.Farm.PasswordChangeGuardTime);
			}
			SPCredentialDeployment.UpdateFarmCredentials(IdentityType.SpecificUser, this.Username, newPassword, false, false);
			this.Details["PropagatePassword"] = "true";
		}

		// Token: 0x06006210 RID: 25104 RVA: 0x002E3A94 File Offset: 0x002E1C94
		internal void PropagateNonFarmCredentials(SecureString newPassword, SPManagedAccount.EventProcessingOptions eventFlags, out bool updateFarmCreds)
		{
			SPPersistedDependencyCollection<SPProcessIdentity> sppersistedDependencyCollection = new SPPersistedDependencyCollection<SPProcessIdentity>(this);
			updateFarmCreds = false;
			bool flag = false;
			foreach (SPProcessIdentity spprocessIdentity in sppersistedDependencyCollection)
			{
				try
				{
					SPTimerService sptimerService = spprocessIdentity.Parent as SPTimerService;
					if (null != sptimerService)
					{
						updateFarmCreds = true;
					}
					else
					{
						SPWebService spwebService = spprocessIdentity.Parent as SPWebService;
						if (null != spwebService && spwebService.Name == SPConstants.AdminObjectName)
						{
							updateFarmCreds = true;
						}
						else if (SPCredentialDeployment.UpdateIdentityPassword(spprocessIdentity, newPassword))
						{
							flag = true;
						}
					}
				}
				catch (Exception ex)
				{
					ULSEvent.eventULS5767.Send(ex.Message);
				}
			}
			if (!flag)
			{
				try
				{
					if (this.SetPassword(newPassword))
					{
						this.Update();
					}
				}
				catch (Exception ex2)
				{
					ULSEvent.eventULS5767.Send(ex2.Message);
				}
			}
			try
			{
				bool flag2 = SPManagedAccount.EventProcessingOptions.None == (eventFlags & SPManagedAccount.EventProcessingOptions.SkipHasChanged);
				if (flag2)
				{
					this.RunEventOnAllMachines(SPManagedAccount.EventType.HasChanged);
				}
			}
			catch (Exception ex3)
			{
				ULSEvent.eventULS5767.Send(ex3.Message);
			}
		}

		// Token: 0x06006211 RID: 25105 RVA: 0x002E3BC8 File Offset: 0x002E1DC8
		public void Deploy(SPProcessIdentity processIdentity, bool isRunningInTimer)
		{
			if (null == processIdentity)
			{
				throw new ArgumentNullException("processIdentity");
			}
			if (processIdentity.ManagedAccount != this)
			{
				throw new ArgumentException(SPResource.GetString("InvalidArgumentText", new object[] { "processIdentity" }));
			}
			processIdentity.ProvisionInternal(this.m_Password.SecureStringValue, isRunningInTimer);
		}

		// Token: 0x06006212 RID: 25106 RVA: 0x002E3C2C File Offset: 0x002E1E2C
		public void Deploy(SPApplicationPool applicationPool)
		{
			if (null == applicationPool)
			{
				throw new ArgumentNullException("applicationPool");
			}
			if (applicationPool.ManagedAccount != this)
			{
				throw new ArgumentException(SPResource.GetString("InvalidArgumentText", new object[] { "applicationPool" }));
			}
			applicationPool.ProvisionInternal(this.m_Password.SecureStringValue);
			if (SPUsageApplication.DefaultApplication != null && SPUsageApplication.DefaultApplication.Status == SPObjectStatus.Online && SPUsageApplication.DefaultApplication.UsageDatabase != null)
			{
				SPUsageApplication.DefaultApplication.UsageDatabase.GrantAccess(applicationPool.ManagedAccount.Sid, "SPReadOnly");
			}
		}

		// Token: 0x06006213 RID: 25107 RVA: 0x002E3CD8 File Offset: 0x002E1ED8
		internal void ResetPasswordFromOldKeys(SecureString sstrPassphrase, byte[] storedFarmEncryptionKey)
		{
			byte[] array = SPCredentialManager.CreateKey(false, sstrPassphrase);
			byte[] array2 = SPCredentialManager.DecryptWithKeyAndReturnBytes(storedFarmEncryptionKey, array);
			SecureString secureString = this.m_Password.DecryptWithCustomKey(array2);
			this.SetSecurePasswordWithoutValidation(secureString);
		}

		// Token: 0x06006214 RID: 25108 RVA: 0x002E3D09 File Offset: 0x002E1F09
		internal void ProvisionIisApplicationPool(string name, SPIisApplicationPoolSettings settings)
		{
			SPIisManager.ProvisionApplicationPool(name, this.Sid, this.m_Password.SecureStringValue, settings);
		}

		// Token: 0x06006215 RID: 25109 RVA: 0x002E3D24 File Offset: 0x002E1F24
		public bool DeployFarmAdminCredentials(bool throwIfNoAdminPool, bool isRunningInTimer)
		{
			if (this.AutomaticChange)
			{
				try
				{
					this.ThrowIfTimerRestartWillFail(false);
				}
				catch (InvalidOperationException)
				{
					ULSEvent.eventWSS_PasswordManagement_AdminServiceDown.Send(this.Username);
				}
			}
			return SPCredentialDeployment.ProvisionFarmAdminCredentials(this.m_Password.SecureStringValue, throwIfNoAdminPool, true, isRunningInTimer);
		}

		// Token: 0x06006216 RID: 25110 RVA: 0x002E3D78 File Offset: 0x002E1F78
		internal void OnPasswordChange(SPManagedAccount.EventType eventType)
		{
			SPPersistedDependencyCollection<SPProcessIdentity> sppersistedDependencyCollection = new SPPersistedDependencyCollection<SPProcessIdentity>(this);
			foreach (SPProcessIdentity spprocessIdentity in sppersistedDependencyCollection)
			{
				SPWindowsService spwindowsService = spprocessIdentity.Parent as SPWindowsService;
				if (spwindowsService != null)
				{
					spwindowsService.OnPasswordChange(eventType);
				}
				else
				{
					SPApplicationPool spapplicationPool = spprocessIdentity as SPApplicationPool;
					if (!(spapplicationPool == null))
					{
						spapplicationPool.OnPasswordChange(eventType);
					}
				}
			}
			if (eventType != SPManagedAccount.EventType.HasChanged)
			{
				return;
			}
			SPPersistedDependencyCollection<SPIisWebServiceApplicationPool> sppersistedDependencyCollection2 = new SPPersistedDependencyCollection<SPIisWebServiceApplicationPool>(this);
			foreach (SPIisWebServiceApplicationPool spiisWebServiceApplicationPool in sppersistedDependencyCollection2)
			{
				spiisWebServiceApplicationPool.ProvisionLocal(SPIisWebServiceApplicationPoolProvisioningOptions.UpdateOnly);
			}
		}

		// Token: 0x17001BB3 RID: 7091
		// (get) Token: 0x06006217 RID: 25111 RVA: 0x002E3E48 File Offset: 0x002E2048
		internal string UPNName
		{
			get
			{
				if (this.m_UPNName == null && this.SplitServer != null && !this.SplitServer.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase))
				{
					this.m_UPNName = SPEWSUtil.TranslateUserName(this.Username, DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME, DS_NAME_FORMAT.DS_USER_PRINCIPAL_NAME);
				}
				return this.m_UPNName;
			}
		}

		// Token: 0x17001BB4 RID: 7092
		// (get) Token: 0x06006218 RID: 25112 RVA: 0x002E3E86 File Offset: 0x002E2086
		internal string SplitServer
		{
			get
			{
				SPManagedAccount.SplitIntoServerAndUser(this.Username, out this.m_SplitServer, out this.m_SplitName);
				return this.m_SplitServer;
			}
		}

		// Token: 0x17001BB5 RID: 7093
		// (get) Token: 0x06006219 RID: 25113 RVA: 0x002E3EA5 File Offset: 0x002E20A5
		internal string SplitName
		{
			get
			{
				SPManagedAccount.SplitIntoServerAndUser(this.Username, out this.m_SplitServer, out this.m_SplitName);
				return this.m_SplitName;
			}
		}

		// Token: 0x0600621A RID: 25114 RVA: 0x002E3EC4 File Offset: 0x002E20C4
		internal static void SplitIntoServerAndUser(string loginName, out string server, out string name)
		{
			int num = loginName.IndexOf('\\');
			server = null;
			name = loginName;
			if (num <= 0)
			{
				return;
			}
			name = loginName.Substring(num + 1);
			string text = loginName.Substring(0, num);
			if (SPUtility.StsCompareStrings(text, Environment.MachineName))
			{
				return;
			}
			SPNetApi32.DomainControllerInfo domainControllerInfo = default(SPNetApi32.DomainControllerInfo);
			int num2 = SPNetApi32.DsGetDcName(text, SPNetApi32.GET_DC_NAME_FLAGS.DS_IS_FLAT_NAME | SPNetApi32.GET_DC_NAME_FLAGS.DS_RETURN_DNS_NAME, out domainControllerInfo);
			if (num2 != 0)
			{
				throw new Win32Exception(num2);
			}
			server = domainControllerInfo.DomainName;
		}

		// Token: 0x0600621B RID: 25115 RVA: 0x002E3F30 File Offset: 0x002E2130
		internal void RunEventOnAllMachines(SPManagedAccount.EventType et)
		{
			this.OnPasswordChange(et);
			new SPPasswordChangeEventJobDefinition(this, et)
			{
				Schedule = new SPOneTimeSchedule(DateTime.Now)
			}.Update();
		}

		// Token: 0x17001BB6 RID: 7094
		// (get) Token: 0x0600621C RID: 25116 RVA: 0x002E3F62 File Offset: 0x002E2162
		internal string PasswordChangeJobName
		{
			get
			{
				return this.Username + " Password Generation";
			}
		}

		// Token: 0x17001BB7 RID: 7095
		// (get) Token: 0x0600621D RID: 25117 RVA: 0x002E3F74 File Offset: 0x002E2174
		internal SPGeneratePasswordJobDefinition PasswordChangeJob
		{
			get
			{
				SPTimerService timerService = base.Farm.TimerService;
				SPJobDefinitionCollection jobDefinitions = timerService.JobDefinitions;
				SPJobDefinition spjobDefinition = (SPJobDefinition)jobDefinitions.GetValue(typeof(SPGeneratePasswordJobDefinition), this.PasswordChangeJobName);
				return spjobDefinition as SPGeneratePasswordJobDefinition;
			}
		}

		// Token: 0x0600621E RID: 25118 RVA: 0x002E3FB8 File Offset: 0x002E21B8
		internal DateTime NextChangeTimeHelper(DateTime changeAfterThis)
		{
			DateTime passwordExpiration = this.PasswordExpiration;
			DateTime dateTime = passwordExpiration.AddDays(-1.0 * (double)this.DaysBeforeExpiryToChange);
			DateTime dateTime2 = this.ChangeSchedule.NextOccurrence(changeAfterThis);
			if (dateTime2 < dateTime)
			{
				return dateTime2;
			}
			if (dateTime < changeAfterThis)
			{
				dateTime = changeAfterThis;
			}
			DateTime dateTime3 = new SPDailySchedule
			{
				BeginHour = dateTime2.Hour,
				EndHour = dateTime2.Hour,
				BeginMinute = dateTime2.Minute,
				EndMinute = dateTime2.Minute,
				BeginSecond = dateTime2.Second,
				EndSecond = dateTime2.Second
			}.NextOccurrence(dateTime);
			if (dateTime3 < passwordExpiration)
			{
				return dateTime3;
			}
			return changeAfterThis;
		}

		// Token: 0x17001BB8 RID: 7096
		// (get) Token: 0x0600621F RID: 25119 RVA: 0x002E4073 File Offset: 0x002E2273
		internal DateTime NextChangeTime
		{
			get
			{
				return this.NextChangeTimeHelper(DateTime.Now);
			}
		}

		// Token: 0x17001BB9 RID: 7097
		// (get) Token: 0x06006220 RID: 25120 RVA: 0x002E4080 File Offset: 0x002E2280
		internal bool TimeToNotifyAboutChange
		{
			get
			{
				SPJobDefinition passwordChangeJob = this.PasswordChangeJob;
				if (null == passwordChangeJob)
				{
					return false;
				}
				SPOneTimeSchedule sponeTimeSchedule = passwordChangeJob.Schedule as SPOneTimeSchedule;
				DateTime time = sponeTimeSchedule.Time;
				TimeSpan timeSpan = time - DateTime.Now;
				return this.DaysBeforeChangeToEmail == timeSpan.Days;
			}
		}

		// Token: 0x17001BBA RID: 7098
		// (get) Token: 0x06006221 RID: 25121 RVA: 0x002E40D0 File Offset: 0x002E22D0
		internal bool TimeToNotifyAboutExpiry
		{
			get
			{
				if (this.AutomaticChange)
				{
					return false;
				}
				TimeSpan timeSpan = this.PasswordExpiration - DateTime.Now;
				return base.Farm.DaysBeforePasswordExpirationToSendEmail >= timeSpan.Days;
			}
		}

		// Token: 0x17001BBB RID: 7099
		// (get) Token: 0x06006222 RID: 25122 RVA: 0x002E4110 File Offset: 0x002E2310
		internal StringCollection ComponentsUsingThisAccount
		{
			get
			{
				StringCollection stringCollection = new StringCollection();
				bool flag = false;
				SPPersistedDependencyCollection<SPProcessIdentity> sppersistedDependencyCollection = new SPPersistedDependencyCollection<SPProcessIdentity>(this);
				foreach (SPProcessIdentity spprocessIdentity in sppersistedDependencyCollection)
				{
					SPWindowsService spwindowsService = spprocessIdentity.Parent as SPWindowsService;
					SPTimerService sptimerService = spwindowsService as SPTimerService;
					bool flag2 = false;
					if (null != sptimerService)
					{
						if (flag)
						{
							continue;
						}
						flag = true;
						flag2 = true;
					}
					SPWebService spwebService = spprocessIdentity.Parent as SPWebService;
					if (null != spwebService && spwebService.Name == SPConstants.AdminObjectName)
					{
						if (flag)
						{
							continue;
						}
						flag = true;
						flag2 = true;
					}
					if (flag2)
					{
						stringCollection.Add(SPResource.GetString("FarmAccount", new object[0]));
					}
					else if (spwindowsService != null)
					{
						stringCollection.Add(SPHttpUtility.HtmlEncode(spwindowsService.TypeName));
					}
					else
					{
						SPApplicationPool spapplicationPool = spprocessIdentity as SPApplicationPool;
						if (spapplicationPool != null)
						{
							stringCollection.Add(SPResource.GetString("WSSAppPool", new object[0]) + spapplicationPool.Name);
						}
					}
				}
				SPPersistedDependencyCollection<SPIisWebServiceApplicationPool> sppersistedDependencyCollection2 = new SPPersistedDependencyCollection<SPIisWebServiceApplicationPool>(this);
				foreach (SPIisWebServiceApplicationPool spiisWebServiceApplicationPool in sppersistedDependencyCollection2)
				{
					SPPersistedDependencyCollection<SPIisWebServiceApplication> sppersistedDependencyCollection3 = new SPPersistedDependencyCollection<SPIisWebServiceApplication>(spiisWebServiceApplicationPool);
					foreach (SPIisWebServiceApplication spiisWebServiceApplication in sppersistedDependencyCollection3)
					{
						stringCollection.Add(spiisWebServiceApplication.DisplayName);
					}
				}
				return stringCollection;
			}
		}

		// Token: 0x06006223 RID: 25123 RVA: 0x002E42CC File Offset: 0x002E24CC
		private void SendEmailNotification(bool fChangeSuccessful)
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			string passwordChangeEmailAddress = base.Farm.PasswordChangeEmailAddress;
			if (string.IsNullOrEmpty(passwordChangeEmailAddress))
			{
				ULS.SendTraceTag(2002936940U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Verbose, "Not sending password change email because no address was configured.");
				return;
			}
			SPOutboundMailServiceInstance outboundMailServiceInstance = local.OutboundMailServiceInstance;
			if (null == outboundMailServiceInstance || string.IsNullOrEmpty(outboundMailServiceInstance.Server.Address))
			{
				ULSEvent.eventWSS_PasswordManagement_MissingSmtpServer.Send(passwordChangeEmailAddress);
				return;
			}
			string text;
			if (fChangeSuccessful)
			{
				text = SPResource.GetString("PasswordChangeSuccessfulEmailBody", new object[] { SPHttpUtility.HtmlEncode(this.Username) });
			}
			else
			{
				text = SPResource.GetString("PasswordChangeFailedEmailBody", new object[] { SPHttpUtility.HtmlEncode(this.Username) });
			}
			SPSiteCollection sites = local.Sites;
			SPSite spsite = sites[""];
			SPWeb rootWeb = spsite.RootWeb;
			string url = spsite.Url;
			if (!SPUtility.SendEmail(rootWeb, true, false, passwordChangeEmailAddress, SPResource.GetString("PasswordManagementEmailTitle", new object[] { url }), text, true))
			{
				ULS.SendTraceTag(1651207989U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Could not send e-mail to {0} using the SMTP server {1}. Check your e-mail settings and the SMTP server status.", new object[]
				{
					passwordChangeEmailAddress,
					outboundMailServiceInstance.Server.Address
				});
			}
		}

		// Token: 0x04003A73 RID: 14963
		[Persisted]
		private string m_SID;

		// Token: 0x04003A74 RID: 14964
		[Persisted]
		private string m_LastKnownUsername;

		// Token: 0x04003A75 RID: 14965
		private string m_CachedUsername;

		// Token: 0x04003A76 RID: 14966
		[Persisted]
		private SPEncryptedString m_Password;

		// Token: 0x04003A77 RID: 14967
		private SecureString m_PasswordToUpdate;

		// Token: 0x04003A78 RID: 14968
		[Persisted]
		private List<SPEncryptedString> m_ProposedPasswords = new List<SPEncryptedString>();

		// Token: 0x04003A79 RID: 14969
		[Persisted]
		private bool m_fAutomaticChange;

		// Token: 0x04003A7A RID: 14970
		[Persisted]
		private bool m_fEnableEmailBeforePasswordChange;

		// Token: 0x04003A7B RID: 14971
		[Persisted]
		private int m_cDaysBeforeChangeToEmail = 5;

		// Token: 0x04003A7C RID: 14972
		[Persisted]
		private int m_cDaysBeforeExpiryToChange = 2;

		// Token: 0x04003A7D RID: 14973
		[Persisted]
		private string m_strChangeSchedule;

		// Token: 0x04003A7E RID: 14974
		private string m_SplitServer;

		// Token: 0x04003A7F RID: 14975
		private string m_SplitName;

		// Token: 0x04003A80 RID: 14976
		private string m_UPNName;

		// Token: 0x04003A81 RID: 14977
		private bool m_IsUpdate = true;

		// Token: 0x04003A82 RID: 14978
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

		// Token: 0x02000937 RID: 2359
		public enum EventType
		{
			// Token: 0x04003A86 RID: 14982
			AboutToChange,
			// Token: 0x04003A87 RID: 14983
			HasChanged,
			// Token: 0x04003A88 RID: 14984
			ChangeCanceled
		}

		// Token: 0x02000938 RID: 2360
		[Flags]
		public enum EventProcessingOptions
		{
			// Token: 0x04003A8A RID: 14986
			None = 0,
			// Token: 0x04003A8B RID: 14987
			SkipAboutToChange = 1,
			// Token: 0x04003A8C RID: 14988
			SkipHasChanged = 2,
			// Token: 0x04003A8D RID: 14989
			SkipChangeCanceled = 4,
			// Token: 0x04003A8E RID: 14990
			SkipChangeCanceledEmail = 8,
			// Token: 0x04003A8F RID: 14991
			AllowResumeChange = 16
		}
	}
}

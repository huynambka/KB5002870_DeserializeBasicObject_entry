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

namespace Microsoft.SharePoint.Administration;

[Guid("E34487AF-2A20-4B89-BEF6-DEA0B0B2522C")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPManagedAccount : SPPersistedObject
{
	public enum EventType
	{
		AboutToChange,
		HasChanged,
		ChangeCanceled
	}

	[Flags]
	public enum EventProcessingOptions
	{
		None = 0,
		SkipAboutToChange = 1,
		SkipHasChanged = 2,
		SkipChangeCanceled = 4,
		SkipChangeCanceledEmail = 8,
		AllowResumeChange = 0x10
	}

	[Persisted]
	private string m_SID;

	[Persisted]
	private string m_LastKnownUsername;

	private string m_CachedUsername;

	[Persisted]
	private SPEncryptedString m_Password;

	private SecureString m_PasswordToUpdate;

	[Persisted]
	private List<SPEncryptedString> m_ProposedPasswords = new List<SPEncryptedString>();

	[Persisted]
	private bool m_fAutomaticChange;

	[Persisted]
	private bool m_fEnableEmailBeforePasswordChange;

	[Persisted]
	private int m_cDaysBeforeChangeToEmail = 5;

	[Persisted]
	private int m_cDaysBeforeExpiryToChange = 2;

	[Persisted]
	private string m_strChangeSchedule;

	private string m_SplitServer;

	private string m_SplitName;

	private string m_UPNName;

	private bool m_IsUpdate = true;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	public override string TypeName => SPResource.GetString("ManagedAccountTypeName");

	public string Username
	{
		get
		{
			if (string.IsNullOrEmpty(m_CachedUsername))
			{
				try
				{
					m_LastKnownUsername = SPUserUtility.SidToAccountName(Sid);
				}
				catch (IdentityNotMappedException ex)
				{
					ULS.SendTraceTag(1651336754u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SID |0 cannot be resolved. Using old name: |1. |2", Sid.ToString(), m_LastKnownUsername, ex.Message);
				}
				m_CachedUsername = m_LastKnownUsername;
			}
			return m_CachedUsername;
		}
		set
		{
			if (m_SID != null)
			{
				throw new InvalidOperationException();
			}
			SecurityIdentifier securityIdentifier = null;
			try
			{
				securityIdentifier = SPUserUtility.AccountNameToSid(value);
			}
			catch (IdentityNotMappedException innerEx)
			{
				throw new SPException(SPResource.GetString("UserCouldNotBeFound", value), innerEx);
			}
			m_SID = securityIdentifier.ToString();
			m_LastKnownUsername = value;
			m_CachedUsername = m_LastKnownUsername;
		}
	}

	public override string DisplayName => Username;

	public SecurityIdentifier Sid
	{
		get
		{
			return new SecurityIdentifier(m_SID);
		}
		set
		{
			if (m_SID != null)
			{
				throw new InvalidOperationException();
			}
			m_SID = value.ToString();
			try
			{
				m_LastKnownUsername = SPUserUtility.SidToAccountName(value);
			}
			catch (IdentityNotMappedException ex)
			{
				ULS.SendTraceTag(1680960118u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Unexpected, "SID |0 cannot be resolved. |1", m_SID, ex.Message);
				throw;
			}
		}
	}

	public bool AutomaticChange
	{
		get
		{
			return m_fAutomaticChange;
		}
		set
		{
			if (value)
			{
				ThrowIfCannotChangePassword();
				ThrowIfTimerRestartWillFail();
			}
			if (m_fAutomaticChange != value)
			{
				Details["AutomaticChange"] = Convert.ToString(value);
				m_fAutomaticChange = value;
			}
			if (!m_fAutomaticChange)
			{
				SPGeneratePasswordJobDefinition passwordChangeJob = PasswordChangeJob;
				if (null != passwordChangeJob)
				{
					passwordChangeJob.Delete();
				}
			}
		}
	}

	public bool EnableEmailBeforePasswordChange
	{
		get
		{
			return m_fEnableEmailBeforePasswordChange;
		}
		set
		{
			if (m_fEnableEmailBeforePasswordChange != value)
			{
				Details["EnableEmailBeforePasswordChange"] = Convert.ToString(value);
				m_fEnableEmailBeforePasswordChange = value;
			}
		}
	}

	public int DaysBeforeChangeToEmail
	{
		get
		{
			return m_cDaysBeforeChangeToEmail;
		}
		set
		{
			if (value <= 0)
			{
				m_fEnableEmailBeforePasswordChange = false;
				value = 0;
			}
			else
			{
				m_fEnableEmailBeforePasswordChange = true;
			}
			if (m_cDaysBeforeChangeToEmail != value)
			{
				Details["DaysBeforeChangeToEmail"] = Convert.ToString(value);
				m_cDaysBeforeChangeToEmail = value;
			}
		}
	}

	public int DaysBeforeExpiryToChange
	{
		get
		{
			return m_cDaysBeforeExpiryToChange;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException(SPResource.GetString("NeedZeroOrGreater", value));
			}
			if (m_cDaysBeforeExpiryToChange != value)
			{
				Details["DaysBeforeExpiryToChange"] = Convert.ToString(value);
				m_cDaysBeforeExpiryToChange = value;
			}
		}
	}

	private int UserAccountControl => GetUserAccountControl(Username);

	public bool CanChangePassword => 0 == ((ulong)UserAccountControl & 0x40uL);

	public DateTime PasswordLastChanged
	{
		get
		{
			object userPropertyFromAD = SPUtility.GetUserPropertyFromAD(null, Username, "pwdLastSet");
			if (userPropertyFromAD != null && userPropertyFromAD is long fileTime)
			{
				return DateTime.FromFileTime(fileTime);
			}
			SPNetApi32.USER_INFO_1 uSER_INFO_ = SPNetApi32.NetUserGetInfo1(SplitServer, SplitName);
			return DateTime.Now.AddSeconds(-1 * (int)uSER_INFO_.usri1_password_age);
		}
	}

	private string Domain
	{
		get
		{
			int num = Username.IndexOf('\\');
			if (num < 0)
			{
				return null;
			}
			return Username.Substring(0, num);
		}
	}

	public DateTime PasswordExpiration
	{
		get
		{
			int userAccountControl = UserAccountControl;
			DateTime passwordLastChanged = PasswordLastChanged;
			bool flag = (0x800000uL & (ulong)userAccountControl) != 0;
			uint num = 0u;
			object domainPropertyFromAD = SPUtility.GetDomainPropertyFromAD(null, Domain, "maxPwdAge");
			if (domainPropertyFromAD != null && domainPropertyFromAD is long)
			{
				long num2 = (long)domainPropertyFromAD / 10000000;
				if (num2 < 0)
				{
					num2 *= -1;
				}
				num = (uint)num2;
			}
			else
			{
				num = SPNetApi32.NetUserModalsGet0(SplitServer).usrmod0_max_passwd_age;
			}
			if (!flag && -1 == (int)num)
			{
				return DateTime.MaxValue;
			}
			DateTime dateTime = passwordLastChanged.AddSeconds((int)num);
			if (DateTime.Now < dateTime && flag)
			{
				dateTime = DateTime.Now.AddSeconds(-1.0);
			}
			return dateTime;
		}
	}

	public int MinPasswordLen
	{
		get
		{
			object domainPropertyFromAD = SPUtility.GetDomainPropertyFromAD(null, Domain, "minPwdLength");
			if (domainPropertyFromAD != null && domainPropertyFromAD is int)
			{
				return (int)domainPropertyFromAD;
			}
			return (int)SPNetApi32.NetUserModalsGet0(SplitServer).usrmod0_min_passwd_len;
		}
	}

	public SPSchedule ChangeSchedule
	{
		get
		{
			return SPSchedule.FromString(m_strChangeSchedule);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("ChangeSchedule");
			}
			if (m_strChangeSchedule != value.ToString())
			{
				Details["ChangeSchedule"] = Convert.ToString(value);
				m_strChangeSchedule = value.ToString();
			}
			SPGeneratePasswordJobDefinition sPGeneratePasswordJobDefinition = PasswordChangeJob;
			if (null == sPGeneratePasswordJobDefinition)
			{
				sPGeneratePasswordJobDefinition = new SPGeneratePasswordJobDefinition(this);
			}
			sPGeneratePasswordJobDefinition.Schedule = new SPOneTimeSchedule(NextChangeTime);
			sPGeneratePasswordJobDefinition.Update();
		}
	}

	private Dictionary<string, string> Details => m_Details.Value;

	internal string UPNName
	{
		get
		{
			if (m_UPNName == null && SplitServer != null && !SplitServer.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase))
			{
				m_UPNName = SPEWSUtil.TranslateUserName(Username, DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME, DS_NAME_FORMAT.DS_USER_PRINCIPAL_NAME);
			}
			return m_UPNName;
		}
	}

	internal string SplitServer
	{
		get
		{
			SplitIntoServerAndUser(Username, out m_SplitServer, out m_SplitName);
			return m_SplitServer;
		}
	}

	internal string SplitName
	{
		get
		{
			SplitIntoServerAndUser(Username, out m_SplitServer, out m_SplitName);
			return m_SplitName;
		}
	}

	internal string PasswordChangeJobName => Username + " Password Generation";

	internal SPGeneratePasswordJobDefinition PasswordChangeJob
	{
		get
		{
			SPTimerService timerService = base.Farm.TimerService;
			SPJobDefinitionCollection jobDefinitions = timerService.JobDefinitions;
			SPJobDefinition sPJobDefinition = (SPJobDefinition)jobDefinitions.GetValue(typeof(SPGeneratePasswordJobDefinition), PasswordChangeJobName);
			return sPJobDefinition as SPGeneratePasswordJobDefinition;
		}
	}

	internal DateTime NextChangeTime => NextChangeTimeHelper(DateTime.Now);

	internal bool TimeToNotifyAboutChange
	{
		get
		{
			SPJobDefinition passwordChangeJob = PasswordChangeJob;
			if (null == passwordChangeJob)
			{
				return false;
			}
			SPOneTimeSchedule sPOneTimeSchedule = passwordChangeJob.Schedule as SPOneTimeSchedule;
			DateTime time = sPOneTimeSchedule.Time;
			TimeSpan timeSpan = time - DateTime.Now;
			return DaysBeforeChangeToEmail == timeSpan.Days;
		}
	}

	internal bool TimeToNotifyAboutExpiry
	{
		get
		{
			if (AutomaticChange)
			{
				return false;
			}
			TimeSpan timeSpan = PasswordExpiration - DateTime.Now;
			return base.Farm.DaysBeforePasswordExpirationToSendEmail >= timeSpan.Days;
		}
	}

	internal StringCollection ComponentsUsingThisAccount
	{
		get
		{
			StringCollection stringCollection = new StringCollection();
			bool flag = false;
			SPPersistedDependencyCollection<SPProcessIdentity> sPPersistedDependencyCollection = new SPPersistedDependencyCollection<SPProcessIdentity>(this);
			foreach (SPProcessIdentity item in sPPersistedDependencyCollection)
			{
				SPWindowsService sPWindowsService = item.Parent as SPWindowsService;
				SPTimerService sPTimerService = sPWindowsService as SPTimerService;
				bool flag2 = false;
				if (null != sPTimerService)
				{
					if (flag)
					{
						continue;
					}
					flag = true;
					flag2 = true;
				}
				SPWebService sPWebService = item.Parent as SPWebService;
				if (null != sPWebService && sPWebService.Name == SPConstants.AdminObjectName)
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
					stringCollection.Add(SPResource.GetString("FarmAccount"));
					continue;
				}
				if (sPWindowsService != null)
				{
					stringCollection.Add(SPHttpUtility.HtmlEncode(sPWindowsService.TypeName));
					continue;
				}
				SPApplicationPool sPApplicationPool = item as SPApplicationPool;
				if (sPApplicationPool != null)
				{
					stringCollection.Add(SPResource.GetString("WSSAppPool") + sPApplicationPool.Name);
				}
			}
			SPPersistedDependencyCollection<SPIisWebServiceApplicationPool> sPPersistedDependencyCollection2 = new SPPersistedDependencyCollection<SPIisWebServiceApplicationPool>(this);
			foreach (SPIisWebServiceApplicationPool item2 in sPPersistedDependencyCollection2)
			{
				SPPersistedDependencyCollection<SPIisWebServiceApplication> sPPersistedDependencyCollection3 = new SPPersistedDependencyCollection<SPIisWebServiceApplication>(item2);
				foreach (SPIisWebServiceApplication item3 in sPPersistedDependencyCollection3)
				{
					stringCollection.Add(item3.DisplayName);
				}
			}
			return stringCollection;
		}
	}

	public SPManagedAccount()
	{
	}

	public SPManagedAccount(string name, SPPersistedObject parent)
		: base(name, parent)
	{
		m_IsUpdate = false;
	}

	public bool SetPassword(SecureString value)
	{
		string username = Username;
		bool result;
		if (null != m_Password && SPSecureString.Equals(m_Password.SecureStringValue, value))
		{
			ULS.SendTraceTag(1664628601u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Verbose, "Not setting password for account {0} because it hasn't changed", username);
			result = false;
		}
		else
		{
			SPFarm.ValidateLogonAccount(ref username, value);
			SetSecurePasswordWithoutValidation(value);
			result = true;
		}
		m_ProposedPasswords.Clear();
		return result;
	}

	internal void SetSecurePasswordWithoutValidation(SecureString pwd)
	{
		if (m_Password == null)
		{
			m_Password = new SPEncryptedString(null, this);
		}
		ULS.SendTraceTag(1647736419u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium, "Setting password for account {0} at {1}", Username, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium));
		m_PasswordToUpdate = pwd;
	}

	public void Verify()
	{
		string username = Username;
		SPFarm.ValidateLogonAccount(ref username, m_Password.SecureStringValue);
	}

	private void ThrowIfCannotChangePassword()
	{
		if (!CanChangePassword)
		{
			throw new InvalidOperationException(SPResource.GetString("PasswordCantChange", Username));
		}
	}

	internal void ThrowIfTimerRestartWillFail()
	{
		ThrowIfTimerRestartWillFail(checkCurrentFarmAccount: true);
	}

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
			if (null == managedAccount || managedAccount.Sid.CompareTo(Sid) != 0)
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
		foreach (SPServiceInstance item in instances)
		{
			SPAdministrationServiceInstance sPAdministrationServiceInstance = item as SPAdministrationServiceInstance;
			if (!(null == sPAdministrationServiceInstance))
			{
				if (!sPAdministrationServiceInstance.IsRunning())
				{
					throw new InvalidOperationException(SPResource.GetString("AutomaticChangeForFarmAccountRequiresAdminService", Username));
				}
				break;
			}
		}
	}

	internal static int GetUserAccountControl(string username)
	{
		object userPropertyFromAD = SPUtility.GetUserPropertyFromAD(null, username, "userAccountControl");
		if (userPropertyFromAD != null && userPropertyFromAD is int)
		{
			return (int)userPropertyFromAD;
		}
		SplitIntoServerAndUser(username, out var server, out var name);
		return (int)SPNetApi32.NetUserGetInfo1(server, name).usri1_flags;
	}

	public override void Update()
	{
		string username = Username;
		int userAccountControl = UserAccountControl;
		string text = null;
		if ((2uL & (ulong)userAccountControl) != 0)
		{
			text = SPResource.GetString("AccountDisabled", username);
		}
		if (text != null)
		{
			throw new InvalidOperationException(text);
		}
		if (m_PasswordToUpdate != null)
		{
			m_Password.UpdateSecureStringValue(m_PasswordToUpdate);
			m_PasswordToUpdate = null;
		}
		base.Update();
		if (!m_IsUpdate)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManagedAccount.New", Username, Details);
			m_IsUpdate = true;
		}
		else if (Details.Count != 0)
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManagedAccount.Update", Username, Details);
		}
	}

	public override void Delete()
	{
		ThrowIfAccountInUse();
		AutomaticChange = false;
		base.Delete();
		if (null != m_Password)
		{
			m_Password.Delete();
		}
		SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.ManagedAccount.Remove", Username, null);
	}

	internal void ThrowIfAccountInUse()
	{
		StringCollection componentsUsingThisAccount = ComponentsUsingThisAccount;
		if (componentsUsingThisAccount.Count == 0)
		{
			return;
		}
		string text = null;
		StringEnumerator enumerator = componentsUsingThisAccount.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				text = text + "\n" + current;
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		throw new InvalidOperationException(SPResource.GetString("AccountStillInUse", Username, text));
	}

	public void GeneratePassword(EventProcessingOptions eventFlags)
	{
		Exception ex = null;
		for (int i = 0; i < base.Farm.PasswordChangeMaximumTries; i++)
		{
			int num = (MinPasswordLen + 63) / 2;
			string strIn = Membership.GeneratePassword(num, num / 3 + 1);
			SecureString newPassword = SPSecureString.FromString(strIn);
			try
			{
				EventProcessingOptions eventProcessingOptions = eventFlags;
				if (ex != null)
				{
					eventProcessingOptions |= EventProcessingOptions.SkipAboutToChange;
				}
				ChangePassword(newPassword, eventProcessingOptions | EventProcessingOptions.SkipChangeCanceled | EventProcessingOptions.SkipChangeCanceledEmail);
				ex = null;
			}
			catch (Win32Exception ex2)
			{
				ex = ex2;
				continue;
			}
			break;
		}
		if (ex != null)
		{
			if ((eventFlags & EventProcessingOptions.SkipChangeCanceled) == 0)
			{
				RunEventOnAllMachines(EventType.ChangeCanceled);
			}
			if ((eventFlags & EventProcessingOptions.SkipChangeCanceledEmail) == 0)
			{
				SendEmailNotification(fChangeSuccessful: false);
			}
			throw ex;
		}
		Details["GeneratePassword"] = "true";
	}

	public void ChangePassword(SecureString newPassword, EventProcessingOptions eventFlags)
	{
		if ((eventFlags & EventProcessingOptions.SkipAboutToChange) == 0)
		{
			RunEventOnAllMachines(EventType.AboutToChange);
			Thread.Sleep(1000 * base.Farm.PasswordChangeGuardTime);
		}
		bool flag = false;
		try
		{
			ThrowIfCannotChangePassword();
			SPEncryptedString sPEncryptedString = new SPEncryptedString(null, this);
			sPEncryptedString.UpdateSecureStringValue(newPassword);
			m_ProposedPasswords.Add(sPEncryptedString);
			Update();
			flag = AttemptPasswordChange(m_Password.SecureStringValue, newPassword);
			if (!flag)
			{
				SecureString password = null;
				string username = Username;
				foreach (SPEncryptedString proposedPassword in m_ProposedPasswords)
				{
					password = proposedPassword.SecureStringValue;
					try
					{
						SPFarm.ValidateLogonAccount(ref username, password);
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
					SetPassword(password);
					Update();
					try
					{
						flag = AttemptPasswordChange(m_Password.SecureStringValue, newPassword);
					}
					catch (Win32Exception ex2)
					{
						if ((eventFlags & EventProcessingOptions.AllowResumeChange) == 0 || 2245 != ex2.NativeErrorCode)
						{
							throw;
						}
						newPassword = m_Password.SecureStringValue;
						flag = true;
					}
				}
				if (!flag)
				{
					throw new InvalidOperationException(SPResource.GetString("ADPasswordDiffersFromDB", Username));
				}
			}
		}
		finally
		{
			if (!flag)
			{
				if ((eventFlags & EventProcessingOptions.SkipChangeCanceled) == 0)
				{
					RunEventOnAllMachines(EventType.ChangeCanceled);
				}
				if ((eventFlags & EventProcessingOptions.SkipChangeCanceledEmail) == 0)
				{
					SendEmailNotification(fChangeSuccessful: false);
				}
			}
		}
		Details["ChangePassword"] = "true";
		SendEmailNotification(fChangeSuccessful: true);
		PropagatePassword(newPassword, eventFlags);
	}

	private bool AttemptPasswordChange(SecureString possibleCurrentPassword, SecureString newPassword)
	{
		try
		{
			SPNetApi32.NetUserChangePassword(Username, possibleCurrentPassword, newPassword);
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

	public void PropagatePassword(SecureString newPassword, EventProcessingOptions eventFlags)
	{
		bool updateFarmCreds = false;
		PropagateNonFarmCredentials(newPassword, eventFlags, out updateFarmCreds);
		if (updateFarmCreds)
		{
			if (0 == (eventFlags & EventProcessingOptions.SkipHasChanged))
			{
				Thread.Sleep(1000 * base.Farm.PasswordChangeGuardTime);
			}
			SPCredentialDeployment.UpdateFarmCredentials(IdentityType.SpecificUser, Username, newPassword, setLocalOnly: false, setKeyOnly: false);
			Details["PropagatePassword"] = "true";
		}
	}

	internal void PropagateNonFarmCredentials(SecureString newPassword, EventProcessingOptions eventFlags, out bool updateFarmCreds)
	{
		SPPersistedDependencyCollection<SPProcessIdentity> sPPersistedDependencyCollection = new SPPersistedDependencyCollection<SPProcessIdentity>(this);
		updateFarmCreds = false;
		bool flag = false;
		foreach (SPProcessIdentity item in sPPersistedDependencyCollection)
		{
			try
			{
				SPTimerService sPTimerService = item.Parent as SPTimerService;
				if (null != sPTimerService)
				{
					updateFarmCreds = true;
					continue;
				}
				SPWebService sPWebService = item.Parent as SPWebService;
				if (null != sPWebService && sPWebService.Name == SPConstants.AdminObjectName)
				{
					updateFarmCreds = true;
				}
				else if (SPCredentialDeployment.UpdateIdentityPassword(item, newPassword))
				{
					flag = true;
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
				if (SetPassword(newPassword))
				{
					Update();
				}
			}
			catch (Exception ex2)
			{
				ULSEvent.eventULS5767.Send(ex2.Message);
			}
		}
		try
		{
			if (0 == (eventFlags & EventProcessingOptions.SkipHasChanged))
			{
				RunEventOnAllMachines(EventType.HasChanged);
			}
		}
		catch (Exception ex3)
		{
			ULSEvent.eventULS5767.Send(ex3.Message);
		}
	}

	public void Deploy(SPProcessIdentity processIdentity, bool isRunningInTimer)
	{
		if (null == processIdentity)
		{
			throw new ArgumentNullException("processIdentity");
		}
		if (processIdentity.ManagedAccount != this)
		{
			throw new ArgumentException(SPResource.GetString("InvalidArgumentText", "processIdentity"));
		}
		processIdentity.ProvisionInternal(m_Password.SecureStringValue, isRunningInTimer);
	}

	public void Deploy(SPApplicationPool applicationPool)
	{
		if (null == applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		if (applicationPool.ManagedAccount != this)
		{
			throw new ArgumentException(SPResource.GetString("InvalidArgumentText", "applicationPool"));
		}
		applicationPool.ProvisionInternal(m_Password.SecureStringValue);
		if (SPUsageApplication.DefaultApplication != null && SPUsageApplication.DefaultApplication.Status == SPObjectStatus.Online && SPUsageApplication.DefaultApplication.UsageDatabase != null)
		{
			SPUsageApplication.DefaultApplication.UsageDatabase.GrantAccess(applicationPool.ManagedAccount.Sid, "SPReadOnly");
		}
	}

	internal void ResetPasswordFromOldKeys(SecureString sstrPassphrase, byte[] storedFarmEncryptionKey)
	{
		byte[] rgbKey = SPCredentialManager.CreateKey(generateKeyIfNeeded: false, sstrPassphrase);
		byte[] rgbAlternateKey = SPCredentialManager.DecryptWithKeyAndReturnBytes(storedFarmEncryptionKey, rgbKey);
		SecureString securePasswordWithoutValidation = m_Password.DecryptWithCustomKey(rgbAlternateKey);
		SetSecurePasswordWithoutValidation(securePasswordWithoutValidation);
	}

	internal void ProvisionIisApplicationPool(string name, SPIisApplicationPoolSettings settings)
	{
		SPIisManager.ProvisionApplicationPool(name, Sid, m_Password.SecureStringValue, settings);
	}

	public bool DeployFarmAdminCredentials(bool throwIfNoAdminPool, bool isRunningInTimer)
	{
		if (AutomaticChange)
		{
			try
			{
				ThrowIfTimerRestartWillFail(checkCurrentFarmAccount: false);
			}
			catch (InvalidOperationException)
			{
				ULSEvent.eventWSS_PasswordManagement_AdminServiceDown.Send(Username);
			}
		}
		return SPCredentialDeployment.ProvisionFarmAdminCredentials(m_Password.SecureStringValue, throwIfNoAdminPool, isSpecificUser: true, isRunningInTimer);
	}

	internal void OnPasswordChange(EventType eventType)
	{
		SPPersistedDependencyCollection<SPProcessIdentity> sPPersistedDependencyCollection = new SPPersistedDependencyCollection<SPProcessIdentity>(this);
		foreach (SPProcessIdentity item in sPPersistedDependencyCollection)
		{
			SPWindowsService sPWindowsService = item.Parent as SPWindowsService;
			if (sPWindowsService != null)
			{
				sPWindowsService.OnPasswordChange(eventType);
				continue;
			}
			SPApplicationPool sPApplicationPool = item as SPApplicationPool;
			if (!(sPApplicationPool == null))
			{
				sPApplicationPool.OnPasswordChange(eventType);
			}
		}
		if (eventType != EventType.HasChanged)
		{
			return;
		}
		SPPersistedDependencyCollection<SPIisWebServiceApplicationPool> sPPersistedDependencyCollection2 = new SPPersistedDependencyCollection<SPIisWebServiceApplicationPool>(this);
		foreach (SPIisWebServiceApplicationPool item2 in sPPersistedDependencyCollection2)
		{
			item2.ProvisionLocal(SPIisWebServiceApplicationPoolProvisioningOptions.UpdateOnly);
		}
	}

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
		if (!SPUtility.StsCompareStrings(text, Environment.MachineName))
		{
			SPNetApi32.DomainControllerInfo dcInfo = default(SPNetApi32.DomainControllerInfo);
			int num2 = SPNetApi32.DsGetDcName(text, SPNetApi32.GET_DC_NAME_FLAGS.DS_IS_FLAT_NAME | SPNetApi32.GET_DC_NAME_FLAGS.DS_RETURN_DNS_NAME, out dcInfo);
			if (num2 != 0)
			{
				throw new Win32Exception(num2);
			}
			server = dcInfo.DomainName;
		}
	}

	internal void RunEventOnAllMachines(EventType et)
	{
		OnPasswordChange(et);
		SPPasswordChangeEventJobDefinition sPPasswordChangeEventJobDefinition = new SPPasswordChangeEventJobDefinition(this, et);
		sPPasswordChangeEventJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
		sPPasswordChangeEventJobDefinition.Update();
	}

	internal DateTime NextChangeTimeHelper(DateTime changeAfterThis)
	{
		DateTime passwordExpiration = PasswordExpiration;
		DateTime dateTime = passwordExpiration.AddDays(-1.0 * (double)DaysBeforeExpiryToChange);
		DateTime dateTime2 = ChangeSchedule.NextOccurrence(changeAfterThis);
		if (dateTime2 < dateTime)
		{
			return dateTime2;
		}
		if (dateTime < changeAfterThis)
		{
			dateTime = changeAfterThis;
		}
		SPDailySchedule sPDailySchedule = new SPDailySchedule();
		sPDailySchedule.BeginHour = dateTime2.Hour;
		sPDailySchedule.EndHour = dateTime2.Hour;
		sPDailySchedule.BeginMinute = dateTime2.Minute;
		sPDailySchedule.EndMinute = dateTime2.Minute;
		sPDailySchedule.BeginSecond = dateTime2.Second;
		sPDailySchedule.EndSecond = dateTime2.Second;
		DateTime dateTime3 = sPDailySchedule.NextOccurrence(dateTime);
		if (dateTime3 < passwordExpiration)
		{
			return dateTime3;
		}
		return changeAfterThis;
	}

	private void SendEmailNotification(bool fChangeSuccessful)
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		string passwordChangeEmailAddress = base.Farm.PasswordChangeEmailAddress;
		if (string.IsNullOrEmpty(passwordChangeEmailAddress))
		{
			ULS.SendTraceTag(2002936940u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Verbose, "Not sending password change email because no address was configured.");
			return;
		}
		SPOutboundMailServiceInstance outboundMailServiceInstance = local.OutboundMailServiceInstance;
		if (null == outboundMailServiceInstance || string.IsNullOrEmpty(outboundMailServiceInstance.Server.Address))
		{
			ULSEvent.eventWSS_PasswordManagement_MissingSmtpServer.Send(passwordChangeEmailAddress);
			return;
		}
		string text = null;
		text = ((!fChangeSuccessful) ? SPResource.GetString("PasswordChangeFailedEmailBody", SPHttpUtility.HtmlEncode(Username)) : SPResource.GetString("PasswordChangeSuccessfulEmailBody", SPHttpUtility.HtmlEncode(Username)));
		SPSiteCollection sites = local.Sites;
		SPSite sPSite = sites[""];
		SPWeb rootWeb = sPSite.RootWeb;
		string url = sPSite.Url;
		if (!SPUtility.SendEmail(rootWeb, fAppendHtmlTag: true, fHtmlEncode: false, passwordChangeEmailAddress, SPResource.GetString("PasswordManagementEmailTitle", url), text, appendFooter: true))
		{
			ULS.SendTraceTag(1651207989u, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "Could not send e-mail to {0} using the SMTP server {1}. Check your e-mail settings and the SMTP server status.", passwordChangeEmailAddress, outboundMailServiceInstance.Server.Address);
		}
	}
}

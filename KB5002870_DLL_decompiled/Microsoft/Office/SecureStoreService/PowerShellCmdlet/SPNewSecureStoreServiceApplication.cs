using System;
using System.Management.Automation;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("New", "SPSecureStoreServiceApplication", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPNewSecureStoreServiceApplication : SPNewCmdletBase<SPServiceApplication>
{
	private SPIisWebServiceApplicationPoolPipeBind applicationPoolProperty;

	private int? auditMaxSizeProperty;

	private bool auditingEnabledIsPresent;

	private SwitchParameter auditingEnabledProperty;

	private PSCredential databaseCredentialsProperty;

	private string databaseNameProperty;

	private bool databaseNameProvided;

	private string databaseServerProperty;

	private bool databaseServerProvided;

	private string failoverDatabaseServerProperty;

	private bool maxSizeProvided;

	private string nameProperty;

	private bool partitionModeIsPresent;

	private SwitchParameter partitionModeProperty;

	private SecureString passwordProperty;

	private bool sharingIsPresent;

	private SwitchParameter sharingProperty;

	private string usernameProperty;

	[Parameter(Mandatory = true, HelpMessageResourceId = "ServiceApplicationApplicationPoolHelpMessage")]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool
	{
		get
		{
			return applicationPoolProperty;
		}
		set
		{
			applicationPoolProperty = value;
		}
	}

	[Parameter(Mandatory = true, HelpMessageResourceId = "AuditingEnabledHelpMessage")]
	public SwitchParameter AuditingEnabled
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return auditingEnabledProperty;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			auditingEnabledProperty = value;
			auditingEnabledIsPresent = true;
		}
	}

	[Parameter(Mandatory = false, HelpMessageResourceId = "AuditlogMaxSizeHelpMessage")]
	public int? AuditlogMaxSize
	{
		get
		{
			return auditMaxSizeProperty;
		}
		set
		{
			auditMaxSizeProperty = value;
			maxSizeProvided = true;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "NoMinDBSet", HelpMessageResourceId = "ServiceApplicationDatabaseCredentialsHelpMessage")]
	public PSCredential DatabaseCredentials
	{
		get
		{
			return databaseCredentialsProperty;
		}
		set
		{
			databaseCredentialsProperty = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "NoMinDBSet", HelpMessageResourceId = "ServiceApplicationDatabaseNameHelpMessage")]
	public string DatabaseName
	{
		get
		{
			return databaseNameProperty;
		}
		set
		{
			databaseNameProperty = value;
			databaseNameProvided = true;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "NoMinDBSet", HelpMessageResourceId = "ServiceApplicationDatabasePasswordHelpMessage")]
	public SecureString DatabasePassword
	{
		get
		{
			return passwordProperty;
		}
		set
		{
			passwordProperty = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "NoMinDBSet", HelpMessageResourceId = "ServiceApplicationDatabaseServerHelpMessage")]
	[ValidateNotNullOrEmpty]
	public string DatabaseServer
	{
		get
		{
			return databaseServerProperty;
		}
		set
		{
			databaseServerProperty = value;
			databaseServerProvided = true;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "NoMinDBSet", HelpMessageResourceId = "ServiceApplicationDatabaseUsernameHelpMessage")]
	public string DatabaseUsername
	{
		get
		{
			return usernameProperty;
		}
		set
		{
			usernameProperty = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "NoMinDBSet", HelpMessageResourceId = "ServiceApplicationFailoverDatabaseServerHelpMessage")]
	public string FailoverDatabaseServer
	{
		get
		{
			return failoverDatabaseServerProperty;
		}
		set
		{
			failoverDatabaseServerProperty = value;
		}
	}

	[Parameter(Mandatory = false, HelpMessageResourceId = "ServiceApplicationNameHelpMessage")]
	public string Name
	{
		get
		{
			return nameProperty;
		}
		set
		{
			nameProperty = value;
		}
	}

	[Parameter(Mandatory = false, HelpMessageResourceId = "ServiceApplicationPartitionModeHelpMessage")]
	public SwitchParameter PartitionMode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return partitionModeProperty;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			partitionModeProperty = value;
			partitionModeIsPresent = true;
		}
	}

	[Parameter(Mandatory = false, HelpMessageResourceId = "ServiceApplicationSharingHelpMessage")]
	public SwitchParameter Sharing
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return sharingProperty;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			sharingProperty = value;
			sharingIsPresent = true;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DeferUpgradeActions { get; set; }

	public SwitchParameter EnableMinDB { get; set; }

	public static string SecureStringToString(SecureString ss)
	{
		if (ss == null)
		{
			return null;
		}
		string text = null;
		IntPtr intPtr = Marshal.SecureStringToBSTR(ss);
		try
		{
			return Marshal.PtrToStringBSTR(intPtr);
		}
		finally
		{
			Marshal.ZeroFreeBSTR(intPtr);
		}
	}

	protected override SPServiceApplication CreateDataObject()
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		if (BcsPowershellHelper.ShouldProcess((Cmdlet)(object)this, Resources.ResourceManager.GetString("CreateSecureStoreApplicationConfirmationMessage")))
		{
			if (string.IsNullOrEmpty(Name))
			{
				Name = "SecureStoreServiceApplication_" + Guid.NewGuid().ToString();
			}
			SPIisWebServiceApplicationPool applicationPool = ApplicationPool.Read();
			string text = null;
			SecureString secureString = null;
			if (DatabaseCredentials != null)
			{
				if (DatabaseUsername != null && DatabasePassword != null)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("UserNameAndPasswordNotSpecifiableWithCredentials"));
				}
				text = (DatabaseCredentials.UserName.Contains("@") ? DatabaseCredentials.UserName : DatabaseCredentials.GetNetworkCredential().UserName);
				secureString = DatabaseCredentials.Password;
			}
			else if (DatabaseUsername != null)
			{
				if (DatabasePassword == null)
				{
					throw new ArgumentNullException("DatabasePassword");
				}
				if (DatabaseUsername == null)
				{
					throw new ArgumentNullException("Username");
				}
				if (DatabasePassword == null)
				{
					throw new ArgumentNullException("Password");
				}
				text = DatabaseUsername;
				secureString = DatabasePassword;
			}
			else if (DatabasePassword != null)
			{
				throw new ArgumentNullException("DatabaseUsername");
			}
			int num;
			if (!partitionModeIsPresent)
			{
				num = 0;
			}
			else
			{
				SwitchParameter partitionMode = PartitionMode;
				num = (((SwitchParameter)(ref partitionMode)).ToBool() ? 1 : 0);
			}
			bool partitionMode2 = (byte)num != 0;
			int num2;
			if (!sharingIsPresent)
			{
				num2 = 1;
			}
			else
			{
				SwitchParameter sharing = Sharing;
				num2 = (((SwitchParameter)(ref sharing)).ToBool() ? 1 : 0);
			}
			bool sharing2 = (byte)num2 != 0;
			int num3;
			if (!auditingEnabledIsPresent)
			{
				num3 = 0;
			}
			else
			{
				SwitchParameter auditingEnabled = AuditingEnabled;
				num3 = (((SwitchParameter)(ref auditingEnabled)).ToBool() ? 1 : 0);
			}
			bool enableAudit = (byte)num3 != 0;
			string databaseServer = (databaseServerProvided ? DatabaseServer : SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource);
			string databaseName = (databaseNameProvided ? DatabaseName : ("Secure_Store_Service_DB_" + Guid.NewGuid()));
			int? auditPurgeDays = (maxSizeProvided ? AuditlogMaxSize : new int?(0));
			string name = Name;
			string failoverDatabaseServer = FailoverDatabaseServer;
			string username = text;
			SecureString password = secureString;
			SwitchParameter deferUpgradeActions = DeferUpgradeActions;
			bool fDeferUpgradeActions = ((SwitchParameter)(ref deferUpgradeActions)).ToBool();
			SwitchParameter enableMinDB = EnableMinDB;
			return (SPServiceApplication)(object)CreateSecureStoreServiceApplication(name, partitionMode2, sharing2, databaseServer, databaseName, failoverDatabaseServer, applicationPool, username, password, enableAudit, auditPurgeDays, fDeferUpgradeActions, ((SwitchParameter)(ref enableMinDB)).ToBool());
		}
		return null;
	}

	private static SecureStoreServiceApplication CreateSecureStoreServiceApplication(string serviceAppName, bool partitionMode, bool sharing, string databaseServer, string databaseName, string failoverDatabaseServer, SPIisWebServiceApplicationPool applicationPool, string username, SecureString password, bool enableAudit, int? auditPurgeDays, bool fDeferUpgradeActions, bool enableMinDB)
	{
		Microsoft.Office.SecureStoreService.Server.SecureStoreService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<Microsoft.Office.SecureStoreService.Server.SecureStoreService>();
		SPPartitionOptions partitionOptions = (partitionMode ? SPPartitionOptions.UniquePartitionPerSubscription : SPPartitionOptions.UnPartitioned);
		SecureStoreServiceApplication secureStoreServiceApplication = SecureStoreServiceApplication.Create(serviceAppName, value, databaseServer, databaseName, username, SecureStringToString(password), failoverDatabaseServer, applicationPool, enableAudit, auditPurgeDays, createProxy: false, partitionOptions, enableMinDB);
		((SPIisWebServiceApplication)secureStoreServiceApplication).Shared = sharing;
		((SPPersistedObject)secureStoreServiceApplication).Update();
		if (fDeferUpgradeActions)
		{
			try
			{
				SecureStoreServiceDatabase database = secureStoreServiceApplication.Database;
				if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
				{
					((SPPersistedUpgradableObject)database).ShouldDeferUpgradeActions = fDeferUpgradeActions;
				}
				((SPPersistedObject)secureStoreServiceApplication).Provision();
			}
			catch
			{
				((SPPersistedObject)secureStoreServiceApplication).Delete();
				throw;
			}
		}
		else
		{
			IAsyncResult asyncResult = ((SPServiceApplication)secureStoreServiceApplication).BeginProvision((AsyncCallback)null, (object)null);
			((SPServiceApplication)secureStoreServiceApplication).EndProvision(asyncResult);
		}
		ULS.SendTraceTag(1701602101u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Secure store service application created and provisioned.");
		return secureStoreServiceApplication;
	}
}

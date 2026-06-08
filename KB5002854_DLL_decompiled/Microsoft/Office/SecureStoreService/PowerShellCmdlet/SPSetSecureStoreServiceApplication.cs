using System;
using System.Data.SqlClient;
using System.Management.Automation;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Set", "SPSecureStoreServiceApplication", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPSetSecureStoreServiceApplication : SPSetCmdletBase<SPServiceApplication>
{
	private SPIisWebServiceApplicationPool applicationPoolProperty;

	private bool applicationPoolSpecified;

	private int? auditMaxSizeProperty;

	private bool auditPurgeDaysSpecified;

	private bool auditingEnabledIsPresent;

	private SwitchParameter auditingEnabledProperty;

	private PSCredential databaseCredentialsProperty;

	private string databaseNameProperty;

	private bool databaseNameSpecified;

	private string databaseServerProperty;

	private bool databaseServerSpecified;

	private string failoverDatabaseServerProperty;

	private bool failoverDatabaseServerSpecified;

	private SPServiceApplicationPipeBind identityProperty;

	private SecureString passwordProperty;

	private bool sharingIsPresent;

	private SwitchParameter sharingProperty;

	private string usernameProperty;

	private bool enableMinDBIsPresent;

	private SwitchParameter enableMinDBProperty;

	[Parameter(Mandatory = false, HelpMessageResourceId = "ServiceApplicationApplicationPoolHelpMessage")]
	public SPIisWebServiceApplicationPool ApplicationPool
	{
		get
		{
			return applicationPoolProperty;
		}
		set
		{
			applicationPoolProperty = value;
			applicationPoolSpecified = true;
		}
	}

	[Parameter(Mandatory = false, HelpMessageResourceId = "AuditingEnabledHelpMessage")]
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
			auditPurgeDaysSpecified = true;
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
			databaseNameSpecified = true;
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
			databaseServerSpecified = true;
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
			failoverDatabaseServerSpecified = true;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SPServiceApplicationPipeBind Identity
	{
		get
		{
			return identityProperty;
		}
		set
		{
			identityProperty = value;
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

	public SwitchParameter EnableMinDB
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return enableMinDBProperty;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			enableMinDBProperty = value;
			enableMinDBIsPresent = true;
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		if (Identity != null)
		{
			base.DataObject = Identity.Read();
		}
	}

	protected override void UpdateDataObject()
	{
		if (BcsPowershellHelper.ShouldProcess((Cmdlet)(object)this, Resources.ResourceManager.GetString("SettingSSServiceApplicationConfirmationMessage")))
		{
			UpdateDataObject(base.DataObject);
		}
	}

	private void ChangeSecureStoreServiceApplication(SecureStoreServiceApplication identity, bool sharing, string databaseServer, string databaseName, string failoverDatabaseServer, SPIisWebServiceApplicationPool applicationPool, string username, SecureString password, bool enableAudit, int? auditPurgeDays, bool enableMinDB)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = (((SPPersistedObject)(object)identity.Database != (SPPersistedObject)null) ? new SqlConnectionStringBuilder(((SPDatabase)identity.Database).DatabaseConnectionString) : new SqlConnectionStringBuilder());
		string dbServer = (databaseServerSpecified ? databaseServer : sqlConnectionStringBuilder.DataSource);
		string dbName = (databaseNameSpecified ? databaseName : sqlConnectionStringBuilder.InitialCatalog);
		SPIisWebServiceApplicationPool applicationPool2 = (applicationPoolSpecified ? applicationPool : ((SPIisWebServiceApplication)identity).ApplicationPool);
		bool enableAudit2 = (auditingEnabledIsPresent ? enableAudit : identity.AuditEnabled);
		int? auditPurgeDays2 = (auditPurgeDaysSpecified ? auditPurgeDays : new int?(identity.AuditPurgeDays));
		if (!enableMinDBIsPresent)
		{
			_ = identity.MinDBEnabled;
		}
		string failOverServerInstance = (failoverDatabaseServerSpecified ? failoverDatabaseServer : ((!((SPPersistedObject)(object)identity.Database == (SPPersistedObject)null) && !((SPPersistedObject)(object)((SPDatabase)identity.Database).FailoverServer == (SPPersistedObject)null)) ? ((SPDatabase)identity.Database).FailoverServer.Address : null));
		if (sharingIsPresent)
		{
			((SPIisWebServiceApplication)identity).Shared = sharing;
		}
		identity.Update(dbServer, dbName, username, SPNewSecureStoreServiceApplication.SecureStringToString(password), failOverServerInstance, applicationPool2, enableAudit2, auditPurgeDays2, enableMinDB);
		ULS.SendTraceTag(1714842214u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Secure Store service application updated.");
	}

	private void UpdateDataObject(SPServiceApplication serviceApp)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		SecureStoreServiceApplication secureStoreServiceApplication = serviceApp as SecureStoreServiceApplication;
		if ((SPPersistedObject)(object)secureStoreServiceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("SsServiceApplicationRequired"));
		}
		string text = null;
		SecureString secureString = null;
		if (DatabaseCredentials != null)
		{
			if (DatabaseUsername != null && DatabasePassword != null)
			{
				throw new ArgumentException("If DatabaseCredentials are specified, DatabaseUsername and DatabasePassword may not be specified");
			}
			text = DatabaseCredentials.UserName;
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
		SwitchParameter sharing = Sharing;
		bool sharing2 = ((SwitchParameter)(ref sharing)).ToBool();
		string databaseServer = DatabaseServer;
		string databaseName = DatabaseName;
		string failoverDatabaseServer = FailoverDatabaseServer;
		SPIisWebServiceApplicationPool applicationPool = ApplicationPool;
		string username = text;
		SecureString password = secureString;
		SwitchParameter auditingEnabled = AuditingEnabled;
		bool enableAudit = ((SwitchParameter)(ref auditingEnabled)).ToBool();
		int? auditlogMaxSize = AuditlogMaxSize;
		SwitchParameter enableMinDB = EnableMinDB;
		ChangeSecureStoreServiceApplication(secureStoreServiceApplication, sharing2, databaseServer, databaseName, failoverDatabaseServer, applicationPool, username, password, enableAudit, auditlogMaxSize, ((SwitchParameter)(ref enableMinDB)).ToBool());
	}
}

using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("9e0f6aa2-2d6f-4ae4-a691-4e42b1085eea")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageApplication : SPServiceApplication
{
	internal const string UsageApplicationNamePrefix = "WSS_UsageApplication";

	[Persisted]
	private Guid m_UsageDatabaseId;

	[Persisted]
	private SPUsageDatabase m_UsageDatabase;

	[Persisted]
	private bool m_LoggingEnabled = true;

	[Persisted]
	private int m_UsageInsertionTimeOut = 900;

	public SPUsageDatabase UsageDatabase
	{
		get
		{
			return m_UsageDatabase;
		}
		set
		{
			m_UsageDatabase = value;
		}
	}

	public bool LoggingEnabled
	{
		get
		{
			return m_LoggingEnabled;
		}
		set
		{
			m_LoggingEnabled = value;
		}
	}

	public override SPAdministrationLink ManageLink => new SPAdministrationLink("/_admin/LogUsage.aspx");

	public int UsageInsertionTimeOut
	{
		get
		{
			return m_UsageInsertionTimeOut;
		}
		set
		{
			m_UsageInsertionTimeOut = value;
		}
	}

	public override string TypeName => SPResource.GetString("SPUsageApplicationType");

	public static SPUsageApplication DefaultApplication
	{
		get
		{
			SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
			if (sPUsageApplicationProxy == null)
			{
				return null;
			}
			return sPUsageApplicationProxy.UsageApplication;
		}
	}

	public SPUsageApplication()
	{
	}

	internal SPUsageApplication(string name, SPUsageService parent, SPUsageDatabase database)
		: base(name, parent)
	{
		if (null == database)
		{
			throw new ArgumentNullException("database");
		}
		UsageDatabase = database;
		Status = SPObjectStatus.Disabled;
		base.Details["Database"] = database.DisplayName;
	}

	public override void Provision()
	{
		ULS.SendTraceTag(942963297u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage application provisioning.");
		try
		{
			SPUsageService local = SPUsageService.Local;
			if (local != null)
			{
				local.ProvisionUsageServiceInstances();
			}
			else
			{
				ULS.SendTraceTag(17045267u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed finding Local Usage Service to Provision Usage Service Instances");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17045268u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed provisioning Usage Service Instances. {0}", ex.Message);
		}
		UsageDatabase.Provision();
		Update();
		ProvisionProviders(enableAll: true);
		UsageDatabase.PostProvision();
		Status = SPObjectStatus.Online;
		Update();
		ULS.SendTraceTag(942963298u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage application provisioning.");
	}

	public override void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(942963299u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage application unprovisioning.");
		UnprovisionProviders();
		if (deleteData)
		{
			ULS.SendTraceTag(1630614649u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Unprovisioning usage database '{0}'.", m_UsageDatabase.Name);
			m_UsageDatabase.Unprovision();
		}
		base.Unprovision(deleteData);
		ULS.SendTraceTag(942963303u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Disabling usage application.");
		Status = SPObjectStatus.Disabled;
		Update();
		if (SPServerRoleManager.IsMinRoleFeatureEnabled())
		{
			try
			{
				SPUsageService local = SPUsageService.Local;
				if (local != null)
				{
					local.UnprovisionServiceInstances();
				}
				else
				{
					ULS.SendTraceTag(17045269u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed finding Local Usage Service found to Unprovision Usage Service Instances.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17045270u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Failed UnProvisioning Usage Service Instances. {0}", ex.Message);
			}
		}
		ULS.SendTraceTag(942963304u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage application unprovisioning.");
	}

	public override bool IsConnected(SPServiceApplicationProxy proxy)
	{
		SPUsageApplicationProxy sPUsageApplicationProxy = proxy as SPUsageApplicationProxy;
		if (null == sPUsageApplicationProxy)
		{
			return false;
		}
		bool result = false;
		if (sPUsageApplicationProxy.UsageApplication != null && sPUsageApplicationProxy.UsageApplication.Id == base.Id)
		{
			result = true;
		}
		return result;
	}

	public override void Delete()
	{
		ULS.SendTraceTag(943023468u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage application named: {0}.", Name);
		if (null != m_UsageDatabase)
		{
			ULS.SendTraceTag(942963300u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Dereferencing usage database for application '{0}'.", Name);
			m_UsageDatabaseId = m_UsageDatabase.Id;
			m_UsageDatabase = null;
			Update();
		}
		if (Guid.Empty != m_UsageDatabaseId)
		{
			SPUsageDatabase sPUsageDatabase = (SPUsageDatabase)base.Farm.GetObject(m_UsageDatabaseId);
			if (null != sPUsageDatabase)
			{
				ULS.SendTraceTag(942963301u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting usage database '{0}'.", sPUsageDatabase.Name);
				sPUsageDatabase.Delete();
			}
			ULS.SendTraceTag(942963302u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Removing temporary references to usage database.");
			m_UsageDatabaseId = Guid.Empty;
			Update();
		}
		base.Delete();
		ULS.SendTraceTag(943023469u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleted usage application named: {0}.", Name);
	}

	internal static SPUsageApplication Create(string usageApplicationName, SPUsageService usageService, SPDatabaseParameters usageDatabaseParameters)
	{
		if (string.IsNullOrEmpty(usageApplicationName))
		{
			throw new ArgumentNullException("usageApplicationName");
		}
		if (null == usageService)
		{
			throw new ArgumentNullException("usageService");
		}
		if (usageDatabaseParameters == null)
		{
			throw new ArgumentNullException("usageDatabaseParameters");
		}
		ULS.SendTraceTag(942963309u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Validating usage application parameters.");
		if (usageService.Applications != null && usageService.Applications.Count > 0)
		{
			throw new InvalidOperationException(SPResource.GetString("UsageApplicationAlreadyCreatedException"));
		}
		if (null != usageService.Applications.GetValue<SPUsageApplication>(usageApplicationName))
		{
			throw new ArgumentException(SPResource.GetString("UsageApplicationNameNotUniqueException"), "usageApplicationName");
		}
		usageDatabaseParameters.Validate(SPDatabaseValidation.CreateNew);
		SPUsageDatabase sPUsageDatabase = null;
		try
		{
			ULS.SendTraceTag(942963310u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage database.");
			sPUsageDatabase = SPUsageDatabase.Create(usageDatabaseParameters);
			sPUsageDatabase.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(943023470u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creation of usage database failed with error: '{0}'.", ex.Message);
			if (null != sPUsageDatabase && sPUsageDatabase.WasCreated)
			{
				sPUsageDatabase.Delete();
			}
			throw;
		}
		SPUsageApplication sPUsageApplication = null;
		try
		{
			ULS.SendTraceTag(942963312u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage application.");
			sPUsageApplication = new SPUsageApplication(usageApplicationName, usageService, sPUsageDatabase);
			usageService.Applications.Add(sPUsageApplication);
			ULS.SendTraceTag(942963313u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Usage application has been created.");
			return sPUsageApplication;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(943023471u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creation of usage application failed with error: '{0}'.", ex2.Message);
			if (null != sPUsageDatabase && sPUsageDatabase.WasCreated)
			{
				sPUsageDatabase.Delete();
			}
			if (null != sPUsageApplication && sPUsageApplication.WasCreated)
			{
				sPUsageApplication.Delete();
			}
			throw;
		}
	}

	internal static string GenerateUniqueName()
	{
		SPUsageService local = SPUsageService.Local;
		if (local == null)
		{
			return null;
		}
		ULS.SendTraceTag(942963315u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Generating unique name for usage application.");
		string text = "WSS_UsageApplication";
		int num = local.Applications.Count;
		while (local.Applications.GetValue<SPUsageApplication>(text) != null)
		{
			num++;
			text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { "WSS_UsageApplication", num });
		}
		ULS.SendTraceTag(943023472u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Generated unique name for usage application: '{0}'.", text);
		return text;
	}

	internal void AttachDatabase(SPDatabaseParameters usageDatabaseParameters)
	{
		if (usageDatabaseParameters == null)
		{
			throw new ArgumentNullException("usageDatabaseParameters");
		}
		ULS.SendTraceTag(1630890353u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Attaching new usage database.");
		SPUsageDatabase sPUsageDatabase = null;
		try
		{
			ULS.SendTraceTag(1630890354u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creating usage database.");
			sPUsageDatabase = SPUsageDatabase.Create(usageDatabaseParameters);
			sPUsageDatabase.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1630890355u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creation of usage database failed with exception: '{0}'.", ex.ToString());
			if (null != sPUsageDatabase && sPUsageDatabase.WasCreated)
			{
				sPUsageDatabase.Delete();
			}
			throw;
		}
		if (null != UsageDatabase)
		{
			ULS.SendTraceTag(1630890356u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Dereferencing old usage database for application '{0}'.", Name);
			m_UsageDatabaseId = UsageDatabase.Id;
		}
		UsageDatabase = sPUsageDatabase;
		Update();
		if (Guid.Empty != m_UsageDatabaseId)
		{
			SPUsageDatabase sPUsageDatabase2 = (SPUsageDatabase)base.Farm.GetObject(m_UsageDatabaseId);
			if (null != sPUsageDatabase2)
			{
				ULS.SendTraceTag(1630890357u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Deleting old usage database '{0}'.", sPUsageDatabase2.Name);
				sPUsageDatabase2.Delete();
			}
			ULS.SendTraceTag(1630890358u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Removing temporary references to old usage database.");
			m_UsageDatabaseId = Guid.Empty;
			Update();
		}
		ULS.SendTraceTag(1630890359u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Attached new usage database.");
	}

	internal void ProvisionProviders(bool enableAll)
	{
		if (enableAll)
		{
			ULS.SendTraceTag(1630890360u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin provisioning health data collectors.");
			SPDiagnosticsProvider.ProvisionAll(base.Farm);
			ULS.SendTraceTag(1630890361u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended provisioning health data collectors.");
		}
		SPUsageManager local = SPUsageManager.Local;
		if (local == null)
		{
			return;
		}
		ULS.SendTraceTag(943023473u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin provisioning usage definitions for Usage Application named '{0}'.", Name);
		SPUsageDataProcessor sPUsageDataProcessor = new SPUsageDataProcessor(this);
		foreach (SPUsageDefinition registeredUsageDefinition in local.RegisteredUsageDefinitions)
		{
			SPUsageProvider sPUsageProvider = registeredUsageDefinition as SPUsageProvider;
			if (!(sPUsageProvider == null) && sPUsageProvider.ProvisionSchema)
			{
				try
				{
					sPUsageDataProcessor.InstallProvider(sPUsageProvider);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943023474u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Creation of schema for usage definition '{0}' failed with error: '{1}'.", sPUsageProvider.TypeName, ex.Message);
				}
			}
		}
		ULS.SendTraceTag(943023475u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Calling OnProvisioning method of usage definitions for Usage Application named '{0}'.", Name);
		foreach (SPUsageDefinition registeredUsageDefinition2 in local.RegisteredUsageDefinitions)
		{
			SPUsageProvider sPUsageProvider2 = registeredUsageDefinition2 as SPUsageProvider;
			if (!(sPUsageProvider2 == null))
			{
				try
				{
					ULS.SendTraceTag(943023476u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin OnProvisioning for usage definition '{0}'.", sPUsageProvider2.TypeName);
					sPUsageProvider2.UsageApplication = this;
					sPUsageProvider2.OnProvisioning();
					ULS.SendTraceTag(943023477u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended OnProvisioning for usage definition '{0}'.", sPUsageProvider2.TypeName);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(943023478u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "OnProvisioning method of usage definition '{0}' failed with error: '{1}'.", sPUsageProvider2.TypeName, ex2.ToString());
					throw;
				}
			}
		}
		ULS.SendTraceTag(943023479u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended provisioning usage definitions for Usage Application named {0}.", Name);
	}

	private void UnprovisionProviders()
	{
		ULS.SendTraceTag(1630890362u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin unprovisioning health data collectors.");
		SPDiagnosticsProvider.DisableAll(base.Farm);
		ULS.SendTraceTag(1630890544u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended unprovisioning health data collectors.");
		SPUsageManager local = SPUsageManager.Local;
		if (local == null)
		{
			return;
		}
		ULS.SendTraceTag(943023480u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin unprovisioning usage definitions for Usage Application named '{0}'.", Name);
		foreach (SPUsageDefinition registeredUsageDefinition in local.RegisteredUsageDefinitions)
		{
			SPUsageProvider sPUsageProvider = registeredUsageDefinition as SPUsageProvider;
			if (!(sPUsageProvider == null))
			{
				try
				{
					ULS.SendTraceTag(943023481u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin OnUnprovisioning for usage definition '{0}'.", sPUsageProvider.TypeName);
					sPUsageProvider.OnUnprovisioning();
					ULS.SendTraceTag(943023482u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended OnUnprovisioning for usage definition '{0}'.", sPUsageProvider.TypeName);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943023664u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "OnUnprovisioning method of usage definition '{0}' failed with error: '{1}'.", sPUsageProvider.TypeName, ex.ToString());
				}
			}
		}
		ULS.SendTraceTag(943023665u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended unprovisioning usage definitions for Usage Application named '{0}'.", Name);
	}
}

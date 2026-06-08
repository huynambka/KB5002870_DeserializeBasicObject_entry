using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppManagement;

[Guid("53f725bc-3819-4021-9bb2-650a2ea3e78b")]
internal sealed class AppManagementService : SPIisWebService, IServiceAdministration
{
	[Persisted]
	private string m_appDomain;

	[Persisted]
	private List<string> m_appDeniedEndpoints;

	private AppDeniedEndpointsHelper m_appDeniedEndpointsHelper;

	public override string TypeName => SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceTypeName");

	public override string Description => SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceDescription");

	internal string AppDomain
	{
		get
		{
			return m_appDomain;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_appDomain = value;
				ULS.SendTraceTag(1976153u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app domain has been removed.");
			}
			else
			{
				m_appDomain = SPUtility.ValidateDomainName(value, 64);
				ULS.SendTraceTag(1976154u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "The app app domain has been set to {0}", m_appDomain);
			}
		}
	}

	internal AppDeniedEndpointsHelper AppDeniedEndpoints
	{
		get
		{
			if (m_appDeniedEndpoints == null)
			{
				m_appDeniedEndpoints = new List<string>();
			}
			if (m_appDeniedEndpointsHelper == null)
			{
				m_appDeniedEndpointsHelper = new AppDeniedEndpointsHelper(m_appDeniedEndpoints);
			}
			return m_appDeniedEndpointsHelper;
		}
	}

	internal static AppManagementService Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return null;
			}
			return local.Services.GetValue<AppManagementService>();
		}
	}

	internal static AppManagementService LocalOrThrow
	{
		get
		{
			AppManagementService local = Local;
			if (null == local)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1976155u, ULSCat.msoulscat_WSS_AppManagement, "AppManagementServiceNotAvailable");
			}
			return local;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppManagementService()
	{
	}

	internal AppManagementService(string name, SPFarm farm)
		: base(farm)
	{
		Name = name;
	}

	internal AppManagementService(SPFarm farm)
		: base(farm)
	{
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (provisioningContext == null)
		{
			throw new ArgumentNullException("provisioningContext");
		}
		if (serviceApplicationType != typeof(AppManagementServiceApplication))
		{
			throw new NotSupportedException();
		}
		return CreateApplication(name, serviceApplicationType, provisioningContext.IisWebServiceApplicationPool);
	}

	private SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPIisWebServiceApplicationPool applicationPool)
	{
		if (applicationPool == null)
		{
			throw new ArgumentNullException("applicationPool");
		}
		if (serviceApplicationType != typeof(AppManagementServiceApplication))
		{
			throw new NotSupportedException();
		}
		AppManagementServiceApplication appManagementServiceApplication = base.Farm.GetObject(name, base.Id, serviceApplicationType) as AppManagementServiceApplication;
		if (appManagementServiceApplication == null)
		{
			SPDatabaseParameters databaseParameters = SPDatabaseParameters.CreateParameters("AppMng_Service_DB", SPDatabaseParameterOptions.GenerateUniqueName);
			appManagementServiceApplication = AppManagementServiceApplication.Create(name, this, applicationPool, databaseParameters, createServiceApplicationProxy: false, addToDefaultProxyGroup: false, SPPartitionOptions.UniquePartitionPerSubscription);
		}
		return appManagementServiceApplication;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if (null == serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (serviceApplication.GetType() != typeof(AppManagementServiceApplication))
		{
			throw new NotSupportedException();
		}
		AppManagementServiceProxy appManagementServiceProxy = (AppManagementServiceProxy)base.Farm.GetObject(string.Empty, base.Farm.Id, typeof(AppManagementServiceProxy));
		if (null == appManagementServiceProxy)
		{
			appManagementServiceProxy = new AppManagementServiceProxy(base.Farm);
			appManagementServiceProxy.Update(ensure: true);
		}
		AppManagementServiceApplicationProxy appManagementServiceApplicationProxy = appManagementServiceProxy.ApplicationProxies.GetValue<AppManagementServiceApplicationProxy>(name);
		if (appManagementServiceApplicationProxy == null)
		{
			appManagementServiceApplicationProxy = new AppManagementServiceApplicationProxy(name, appManagementServiceProxy, ((AppManagementServiceApplication)serviceApplication).Uri, SPPartitionOptions.UniquePartitionPerSubscription);
		}
		return appManagementServiceApplicationProxy;
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		if (serviceApplicationType != typeof(AppManagementServiceApplication))
		{
			throw new ArgumentOutOfRangeException("serviceApplicationType");
		}
		return new SPPersistedTypeDescription(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceTypeName"), SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceTypeDescription"));
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(AppManagementServiceApplication) };
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		if (serviceApplicationType == null)
		{
			throw new ArgumentNullException("serviceApplicationType");
		}
		if (serviceApplicationType != typeof(AppManagementServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPAdministrationLink("/_admin/newappmngserviceapp.aspx");
	}

	public override void Update()
	{
		base.Update();
		if (null == base.JobDefinitions.GetValue<SPLicenseRenewalJobDefinition>("job-spapp-licenserenewal"))
		{
			try
			{
				CreateLicenseRenewalTimerJob();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1414106u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "License renewal job creation failed: {0}", ex.Message);
				throw;
			}
		}
	}

	public override void Delete()
	{
		ULS.SendTraceTag(1414107u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Entering AppManagementService::Delete()");
		DeleteLicenseRenewalTimerJob();
		base.Delete();
		ULS.SendTraceTag(1414108u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Exiting AppManagementService::Delete()");
	}

	private void CreateLicenseRenewalTimerJob()
	{
		ULS.SendTraceTag(1414109u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "License renewal job is being created.");
		SPLicenseRenewalJobDefinition sPLicenseRenewalJobDefinition = new SPLicenseRenewalJobDefinition("job-spapp-licenserenewal", this);
		sPLicenseRenewalJobDefinition.Schedule = SPSchedule.FromString("hourly between 0 and 59");
		sPLicenseRenewalJobDefinition.Update(ensure: true);
		ULS.SendTraceTag(1414110u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Created and scheduled license renewal timer job.");
		ULS.SendTraceTag(1414111u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Warning: Although the license renewal timer job is created, it will not function until some service application is created.");
	}

	private void DeleteLicenseRenewalTimerJob()
	{
		ULS.SendTraceTag(1414112u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Begin usage deleting license renewal timer job.");
		SPLicenseRenewalJobDefinition value = base.JobDefinitions.GetValue<SPLicenseRenewalJobDefinition>("job-spapp-licenserenewal");
		if (null != value)
		{
			ULS.SendTraceTag(1414113u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleting license renewal timer job.");
			value.Delete();
			ULS.SendTraceTag(1414114u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Deleted license renewal timer job.");
		}
	}

	internal static bool DoesAppDeniedEndPointExist(string endpoint)
	{
		AppManagementService localOrThrow = LocalOrThrow;
		AppDeniedEndpointsHelper appDeniedEndpoints = localOrThrow.AppDeniedEndpoints;
		return appDeniedEndpoints.Contains(endpoint);
	}
}

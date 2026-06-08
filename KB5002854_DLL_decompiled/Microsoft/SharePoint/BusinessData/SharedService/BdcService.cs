using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[Guid("443AA960-2F46-46b9-836F-BED134269E3E")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BdcService : SPIisWebService, IServiceAdministration
{
	public override string TypeName => Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_TypeName");

	public override string Description => Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_Description");

	public BdcService()
	{
	}

	internal BdcService(SPFarm farm)
		: base(farm)
	{
	}

	internal BdcService(string name, SPFarm farm)
		: base(farm)
	{
		Name = name;
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		PersistedLoadControllerThrottleData.EnsureDefaultThrottleData(base.Farm);
	}

	public AdministrationMetadataCatalog GetAdministrationMetadataCatalog(SPServiceContext serviceContext)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		BdcServiceApplicationProxy bdcServiceApplicationProxy = (BdcServiceApplicationProxy)serviceContext.GetDefaultProxy(typeof(BdcServiceApplicationProxy));
		if (bdcServiceApplicationProxy != null)
		{
			return bdcServiceApplicationProxy.GetCatalogPairForSubscriber(serviceContext.SiteSubscriptionId).Second;
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_NoDefaultProxy"));
	}

	public DatabaseBackedMetadataCatalog GetDatabaseBackedMetadataCatalog(SPServiceContext serviceContext)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (serviceContext == null)
		{
			throw new ArgumentNullException("serviceContext");
		}
		BdcServiceApplicationProxy bdcServiceApplicationProxy = (BdcServiceApplicationProxy)serviceContext.GetDefaultProxy(typeof(BdcServiceApplicationProxy));
		if (bdcServiceApplicationProxy != null)
		{
			return bdcServiceApplicationProxy.GetCatalogPairForSubscriber(serviceContext.SiteSubscriptionId).First;
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_NoDefaultProxy"));
	}

	public DatabaseBackedMetadataCatalog GetDatabaseBackedMetadataCatalog(Guid partitionId, BdcServiceApplicationProxy serviceApplicationProxy)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (SPServiceContext.Current == null)
		{
			return serviceApplicationProxy.GetCatalogPairForPartition(partitionId).First;
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_CannotOverrideServiceContext"));
	}

	private static SPServiceApplicationCollection GetServiceApplications()
	{
		BdcService value = SPFarm.Local.Services.GetValue<BdcService>();
		if (!(value == null))
		{
			return value.Applications;
		}
		return null;
	}

	internal static void GrantApplicationPoolAccess(SPDatabase database)
	{
		if (database == null)
		{
			return;
		}
		try
		{
			SPDatabase.GetSqlVersion(database.SqlSession, out var _, out var _, out var _, out var isAzure, out var _);
			if (isAzure)
			{
				ULS.SendTraceTag(6911115u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Skip Azure DB: " + database.Name);
				return;
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(6911116u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot check DB version: " + database.Name);
			return;
		}
		SPServiceApplicationCollection serviceApplications = GetServiceApplications();
		if (serviceApplications == null)
		{
			ULS.SendTraceTag(6358233u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "No BdcServiceApplications ...");
			return;
		}
		foreach (SPServiceApplication item in serviceApplications)
		{
			BdcServiceApplication bdcServiceApplication = item as BdcServiceApplication;
			if (bdcServiceApplication == null)
			{
				ULS.SendTraceTag(6358234u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Service application with name '{0}' and type '{1}' is not a BdcServiceApplication.", item.Name, item.GetType().FullName);
				continue;
			}
			SPIisWebServiceApplicationPool applicationPool = bdcServiceApplication.ApplicationPool;
			SecurityIdentifier securityIdentifier = applicationPool.GetSecurityIdentifier();
			database.GrantAccess(securityIdentifier, "SPDataAccess");
			string output = string.Format(CultureInfo.InvariantCulture, "Granted data access permission to DB {0} for identifier {1}.", new object[2]
			{
				database.Name,
				securityIdentifier.Translate(typeof(NTAccount)).ToString()
			});
			ULS.SendTraceTag(6358235u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, output);
		}
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(BdcServiceApplication) };
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		if (serviceApplicationType != typeof(BdcServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPPersistedTypeDescription(Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_TypeName"), Resources.ResourceManager.GetString("ApplicationRegistry_BdcService_TypeDescription"));
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (provisioningContext == null)
		{
			throw new ArgumentNullException("provisioningContext");
		}
		if (serviceApplicationType != typeof(BdcServiceApplication))
		{
			throw new NotSupportedException();
		}
		return CreateApplication(name, serviceApplicationType, provisioningContext.IisWebServiceApplicationPool);
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPIisWebServiceApplicationPool applicationPool)
	{
		if (applicationPool == null)
		{
			throw new ArgumentNullException("applicationPool");
		}
		if (serviceApplicationType != typeof(BdcServiceApplication))
		{
			throw new NotSupportedException();
		}
		BdcServiceApplication bdcServiceApplication = base.Farm.GetObject(name, base.Id, serviceApplicationType) as BdcServiceApplication;
		if (bdcServiceApplication == null)
		{
			SPDatabaseParameters databaseParameters = SPDatabaseParameters.CreateParameters("Bdc_Service_DB", SPDatabaseParameterOptions.GenerateUniqueName);
			bdcServiceApplication = BdcServiceApplication.Create(name, this, databaseParameters, createServiceApplicationProxy: false, applicationPool);
		}
		return bdcServiceApplication;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if (null == serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (serviceApplication.GetType() != typeof(BdcServiceApplication))
		{
			throw new NotSupportedException();
		}
		BdcServiceProxy bdcServiceProxy = (BdcServiceProxy)base.Farm.GetObject(string.Empty, base.Farm.Id, typeof(BdcServiceProxy));
		if (null == bdcServiceProxy)
		{
			bdcServiceProxy = new BdcServiceProxy(base.Farm);
			bdcServiceProxy.Update(ensure: true);
		}
		BdcServiceApplicationProxy bdcServiceApplicationProxy = bdcServiceProxy.ApplicationProxies.GetValue<BdcServiceApplicationProxy>(name);
		if (bdcServiceApplicationProxy == null)
		{
			bdcServiceApplicationProxy = new BdcServiceApplicationProxy(name, bdcServiceProxy, ((BdcServiceApplication)serviceApplication).Uri, SPPartitionOptions.UnPartitioned);
		}
		return bdcServiceApplicationProxy;
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		if (serviceApplicationType == null)
		{
			throw new ArgumentNullException("serviceApplicationType");
		}
		if (serviceApplicationType != typeof(BdcServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPAdministrationLink("/_admin/bdc/managebdcserviceapp.aspx?scenarioid=bdcservice");
	}
}

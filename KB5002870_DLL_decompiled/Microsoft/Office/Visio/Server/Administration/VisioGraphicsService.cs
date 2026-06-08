using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Visio.Server.Administration;

[Guid("9955494E-2A7C-4856-A961-24EEDB263057")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class VisioGraphicsService : SPIisWebService, IServiceStaticDeployment, IServiceAdministration
{
	private static string s_CreateServiceApplicationVisioKey = "CreateServiceApplicationVisio";

	private static string s_VisioServiceApplicationPoolNameKey = "SharedServiceApplicationPoolName";

	private static string s_DataUnattendedAccountAppId = "DataUnattendedAccountAppId";

	public override string TypeName => StringResourceManager.GetString("VisioGraphicsServiceWebApplicationName");

	public override string Description => StringResourceManager.GetString("VisioGraphicsServiceDescription");

	public VisioGraphicsService()
	{
	}

	internal VisioGraphicsService(string name, SPFarm farm)
		: base(farm)
	{
	}

	internal VisioGraphicsService(SPFarm farm)
		: base(farm)
	{
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(VisioGraphicsServiceApplication) };
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (serviceApplicationType != typeof(VisioGraphicsServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPPersistedTypeDescription(StringResourceManager.GetString("VisioGraphicsServiceWebApplicationName"), StringResourceManager.GetString("VisioGraphicsServiceDescription"));
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationType != typeof(VisioGraphicsServiceApplication))
		{
			throw new ArgumentException(StringResourceManager.GetString("InvalidServiceApplicationType"));
		}
		if (provisioningContext == null)
		{
			throw new ArgumentNullException(StringResourceManager.GetString("InvalidProvisioningContext"));
		}
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = ((SPPersistedObject)this).Farm.GetObject(name, ((SPPersistedObject)this).Id, serviceApplicationType) as VisioGraphicsServiceApplication;
		SPIisWebServiceApplicationPool iisWebServiceApplicationPool = provisioningContext.IisWebServiceApplicationPool;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)iisWebServiceApplicationPool)
		{
			throw new ArgumentException(StringResourceManager.GetString("ApplicationPoolNotFound"));
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)visioGraphicsServiceApplication)
		{
			visioGraphicsServiceApplication = VisioGraphicsServiceApplication.Create(name, this, iisWebServiceApplicationPool);
		}
		return (SPServiceApplication)(object)visioGraphicsServiceApplication;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serviceApplication)
		{
			throw new ArgumentException(StringResourceManager.GetString("InvalidServiceApplicationIdSpecified"));
		}
		if (((object)serviceApplication).GetType() != typeof(VisioGraphicsServiceApplication))
		{
			throw new ArgumentException(StringResourceManager.GetString("InvalidServiceApplicationType"));
		}
		VisioGraphicsServiceProxy visioGraphicsServiceProxy = (VisioGraphicsServiceProxy)(object)((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(VisioGraphicsServiceProxy));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)visioGraphicsServiceProxy)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("VisioServiceProxyNotFound"));
		}
		VisioGraphicsServiceApplicationProxy visioGraphicsServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)visioGraphicsServiceProxy).ApplicationProxies).GetValue<VisioGraphicsServiceApplicationProxy>(name);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)visioGraphicsServiceApplicationProxy)
		{
			visioGraphicsServiceApplicationProxy = new VisioGraphicsServiceApplicationProxy(name, visioGraphicsServiceProxy, ((SPIisWebServiceApplication)(VisioGraphicsServiceApplication)(object)serviceApplication).Uri);
		}
		return (SPServiceApplicationProxy)(object)visioGraphicsServiceApplicationProxy;
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		if (serviceApplicationType != typeof(VisioGraphicsServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPAdministrationLink("/_admin/VisioServiceApplications.aspx");
	}

	SPServiceApplication IServiceStaticDeployment.CreateStaticApplication()
	{
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = null;
		string text = "Visio";
		if (((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>(s_CreateServiceApplicationVisioKey))
		{
			visioGraphicsServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<VisioGraphicsServiceApplication>(text);
			if ((SPPersistedObject)(object)visioGraphicsServiceApplication == (SPPersistedObject)null)
			{
				string value = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<string>(s_VisioServiceApplicationPoolNameKey);
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException(s_VisioServiceApplicationPoolNameKey);
				}
				ULS.SendTraceTag(5002456u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Creating visio application.");
				SPIisWebServiceApplicationPool val = ((SPIisWebService)this).EnsureApplicationPool(value);
				if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
				{
					ULS.SendTraceTag(5002457u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Unexpected, "Application pool {0} not found.", value);
					throw new ArgumentException(StringResourceManager.GetString("ApplicationPoolNotFound"));
				}
				ULS.SendTraceTag(5002458u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Creating visio application {0} using app pool {1}.", text, val);
				visioGraphicsServiceApplication = VisioGraphicsServiceApplication.Create(text, this, val);
				((SPPersistedObject)visioGraphicsServiceApplication).Provision();
				string value2 = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<string>(s_DataUnattendedAccountAppId);
				if (!string.IsNullOrEmpty(value2))
				{
					ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)visioGraphicsServiceApplication).Name).ConfigurationManager;
					configurationManager.ServiceSettings.DefaultSecureStoreTargetApplicationId = value2;
					configurationManager.SaveConfiguration();
				}
			}
		}
		else
		{
			ULS.SendTraceTag(5002459u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Skipping creation of visio application with since static instance creation not configured.");
		}
		return (SPServiceApplication)(object)visioGraphicsServiceApplication;
	}
}

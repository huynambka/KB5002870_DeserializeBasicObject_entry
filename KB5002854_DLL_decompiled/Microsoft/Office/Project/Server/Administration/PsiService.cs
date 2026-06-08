using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("BB9F51C6-9DF9-475b-B2EE-1E8CB35B6758")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal sealed class PsiService : SPIisWebService, IServiceStaticDeployment, IServiceAdministration, IUpgradable
{
	internal const string HttpEndpointName = "http";

	internal const string HttpsEndpointName = "https";

	internal const string HttpEndpointConfigurationName = "fast";

	internal const string HttpsEndpointConfigurationName = "secure";

	private const string ProjectApplicationServiceTypeName = "ProjectApplicationService";

	private const string AdminHelpCollection = "PSCentralAdmin";

	private const string CreateServiceApplicationProjectKey = "CreateServiceApplicationProject";

	private const string ProjectServiceApplicationPoolNameKey = "SharedServiceApplicationPoolName";

	private const string RegisterProjectQueueStatsUsageProviderKey = "RegisterProjectQueueStatsUsageProvider";

	private const int MAXBUFFERSIZE = 4194304;

	private const int MAXRECEIVEDMESSAGESIZE = 1073741824;

	private const int MAXBYTESPERREAD = 8192;

	[Persisted]
	private OdataConfiguration odataService;

	[Persisted]
	private ProductLicense productLicense;

	public static PsiService Local => Get(SPFarm.Local);

	public override string DisplayName => PrjAdminResourceManager.GetLocalizedString("projectapplicationservice_description");

	public override string TypeName => PrjAdminResourceManager.GetLocalizedString("projectapplicationservice_description");

	internal ProjectQueueService QueueService
	{
		get
		{
			SPFarm farm = ((SPPersistedObject)this).Farm;
			return ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<ProjectQueueService>("ProjectQueueService" + 16);
		}
	}

	internal ProjectEventService EventService
	{
		get
		{
			SPFarm farm = ((SPPersistedObject)this).Farm;
			return ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<ProjectEventService>("ProjectEventService" + 16);
		}
	}

	internal ProjectCalcService CalcService
	{
		get
		{
			SPFarm farm = ((SPPersistedObject)this).Farm;
			return ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<ProjectCalcService>("ProjectCalcService" + 16);
		}
	}

	public OdataConfiguration OdataServiceConfiguration
	{
		get
		{
			if ((SPPersistedObject)(object)odataService == (SPPersistedObject)null)
			{
				odataService = new OdataConfiguration((SPPersistedObject)(object)this);
			}
			return odataService;
		}
	}

	internal ProductLicense ProductLicense
	{
		get
		{
			if ((SPPersistedObject)(object)productLicense == (SPPersistedObject)null)
			{
				productLicense = ((SPPersistedObject)this).GetChild<ProductLicense>("ProjectServer_ProductLicense");
				if ((SPPersistedObject)(object)productLicense == (SPPersistedObject)null)
				{
					productLicense = new ProductLicense((SPPersistedObject)(object)this);
				}
			}
			return productLicense;
		}
	}

	public PsiService()
	{
	}

	public PsiService(SPFarm farm)
		: base(farm)
	{
	}

	public PsiService(string name, SPFarm farm)
		: base(farm)
	{
	}

	public static PsiService Get(SPFarm farm)
	{
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(PrjAdminResourceManager.GetLocalizedString("error_missing_SPFarm"));
		}
		return ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<PsiService>(string.Empty);
	}

	public override void Update()
	{
		ULS.SendTraceTag(946565233u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Beginning PsiService.Update.");
		if (!V12ServiceExistsAndUpdated())
		{
			((SPIisWebService)this).Update();
			if (((SPPersistedObject)this).WasCreated)
			{
				SetupServiceSettings();
			}
			ULS.SendTraceTag(946565234u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Ending PsiService.Update.");
		}
	}

	private bool V12ServiceExistsAndUpdated()
	{
		PsiService value = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)this).Farm.Services).GetValue<PsiService>("ProjectApplicationService");
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			ULS.SendTraceTag(963262823u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Correcting V12 PSI Service Name to V14+ standard ...");
			value.CorrectV12ServiceName();
			return true;
		}
		return false;
	}

	private void CorrectV12ServiceName()
	{
		((SPPersistedObject)this).Name = string.Empty;
		((SPIisWebService)this).Update();
	}

	public override void Delete()
	{
		ULS.SendTraceTag(946565235u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Beginning PsiService.Delete.");
		((SPService)this).Delete();
		ULS.SendTraceTag(946565236u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Ending PsiService.Delete.");
	}

	public override void Provision()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		ULS.SendTraceTag(946565237u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Beginning PsiService.Provision.");
		((SPPersistedObject)this).Provision();
		if ((SPPersistedObject)(object)QueueService != (SPPersistedObject)null)
		{
			((SPPersistedObject)QueueService).Provision();
		}
		if ((SPPersistedObject)(object)EventService != (SPPersistedObject)null)
		{
			((SPPersistedObject)EventService).Provision();
		}
		if ((SPPersistedObject)(object)CalcService != (SPPersistedObject)null)
		{
			((SPPersistedObject)CalcService).Provision();
		}
		if ((int)((SPPersistedObject)this).Status != 0)
		{
			((SPPersistedObject)this).Status = (SPObjectStatus)0;
			((SPPersistedObject)this).Update();
		}
		RegisterHealthRules();
		SPSite val = new SPSite(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0).ToString());
		try
		{
			SPSiteExtension.ActivateHelpCollection(val, "PSCentralAdmin");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(946565238u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Ending PsiService.Provision.");
	}

	public override void Unprovision()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(946565239u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Beginning PsiService.Unprovision.");
		SPSite val = new SPSite(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0).ToString());
		try
		{
			SPSiteExtension.DeactivateHelpCollection(val, "PSCentralAdmin");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		((SPPersistedObject)this).Unprovision();
		if ((SPPersistedObject)(object)QueueService != (SPPersistedObject)null)
		{
			((SPPersistedObject)QueueService).Unprovision();
		}
		if ((SPPersistedObject)(object)EventService != (SPPersistedObject)null)
		{
			((SPPersistedObject)EventService).Unprovision();
		}
		if ((SPPersistedObject)(object)CalcService != (SPPersistedObject)null)
		{
			((SPPersistedObject)CalcService).Unprovision();
		}
		if ((int)((SPPersistedObject)this).Status != 1)
		{
			((SPPersistedObject)this).Status = (SPObjectStatus)1;
			((SPPersistedObject)this).Update();
		}
		ULS.SendTraceTag(946565240u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Ending PsiService.Unprovision.");
	}

	internal void SetupServiceSettings()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPWcfServiceSettings val = new SPWcfServiceSettings();
		val.CloseTimeout = TimeSpan.FromMinutes(1.0);
		val.OpenTimeout = TimeSpan.FromMinutes(1.0);
		val.MaxBufferSize = 4194304;
		val.MaxReceivedMessageSize = 1073741824;
		val.TransferMode = TransferMode.StreamedResponse;
		val.MessageEncoding = WSMessageEncoding.Text;
		val.ReaderQuotasMaxBytesPerRead = 8192;
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)this).Farm.Services).GetValue<SPWebService>();
		value.WcfServiceSettings["projectserver.svc"] = val;
		((SPPersistedObject)value).Update();
	}

	private static void RegisterHealthRules()
	{
		IDictionary<Type, Exception> dictionary = SPHealthAnalyzer.RegisterRules(Assembly.GetExecutingAssembly());
		foreach (KeyValuePair<Type, Exception> item in dictionary)
		{
			ULS.SendTraceTag(1647600697u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Unexpected, "PsiService Health Analysis Rule of type {0} could not be registered with this error {1}.", item.Key, item.Value);
		}
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(PsiServiceApplication) };
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		if (serviceApplicationType != typeof(PsiServiceApplication))
		{
			throw new NotSupportedException();
		}
		return PsiServiceApplication.GetTypeDescription();
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationType != typeof(PsiServiceApplication))
		{
			throw new NotSupportedException();
		}
		if (provisioningContext == null)
		{
			throw new ArgumentNullException("provisioningContext");
		}
		return (SPServiceApplication)(object)GetOrCreatePsiServiceApp(name, provisioningContext.IisWebServiceApplicationPool);
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (((object)serviceApplication).GetType() != typeof(PsiServiceApplication))
		{
			throw new NotSupportedException();
		}
		PsiServiceProxy psiServiceProxy = (PsiServiceProxy)(object)((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(PsiServiceProxy));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)psiServiceProxy)
		{
			psiServiceProxy = new PsiServiceProxy(((SPPersistedObject)this).Farm);
			((SPPersistedObject)psiServiceProxy).Update(true);
		}
		PsiServiceApplicationProxy psiServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)psiServiceProxy).ApplicationProxies).GetValue<PsiServiceApplicationProxy>(name);
		if ((SPPersistedObject)(object)psiServiceApplicationProxy == (SPPersistedObject)null)
		{
			psiServiceApplicationProxy = new PsiServiceApplicationProxy(name, psiServiceProxy, ((SPIisWebServiceApplication)(PsiServiceApplication)(object)serviceApplication).Uri);
		}
		else
		{
			ULS.SendTraceTag(1634153581u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "{0} service application proxy already exists. Not creating new one.", name);
		}
		return (SPServiceApplicationProxy)(object)psiServiceApplicationProxy;
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return new SPAdministrationLink("/_admin/pwa/createpsiserviceapp.aspx");
	}

	SPServiceApplication IServiceStaticDeployment.CreateStaticApplication()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PsiService.CreateStaticApplication");
		try
		{
			PsiServiceApplication psiServiceApplication = null;
			string text = "Project";
			if (!((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("CreateServiceApplicationProject"))
			{
				ULS.SendTraceTag(5329954u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Skipping creation of {0} application with since static instance creation not configured.", text);
			}
			else
			{
				psiServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<PsiServiceApplication>(text);
				if ((SPPersistedObject)(object)psiServiceApplication == (SPPersistedObject)null)
				{
					string value = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<string>("SharedServiceApplicationPoolName");
					if (string.IsNullOrEmpty(value))
					{
						throw new ArgumentException("Application pool name is not specified in SPFarm.InitializationSettings.SharedServiceApplicationPoolName");
					}
					ULS.SendTraceTag(5329955u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Creating {0} application.", text);
					SPIisWebServiceApplicationPool val2 = ((SPIisWebService)this).EnsureApplicationPool(value);
					if ((SPPersistedObject)null == (SPPersistedObject)(object)val2)
					{
						ULS.SendTraceTag(5329984u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Unexpected, "Application pool {0} not found.", value);
						throw new ArgumentException("Application pool not found.");
					}
					ULS.SendTraceTag(5329985u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Creating application {0} using app pool {1}.", text, val2);
					SPMonitoredScope val3 = new SPMonitoredScope($"PsiService.CreateStaticApplication: Creating PsiServiceApplication. Name:{text}");
					try
					{
						psiServiceApplication = ProvisionPsiApplication(text, val2);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					if (((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("RegisterProjectQueueStatsUsageProvider"))
					{
						ULS.SendTraceTag(5329986u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Registering QueueStatsUsageDefinition usage provider");
						QueueStatsUsageDefinition.Register();
					}
					else
					{
						ULS.SendTraceTag(5329987u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Skip registering QueueStatsUsageDefinition usage provider because {0} is set to false.", "RegisterProjectQueueStatsUsageProvider");
					}
				}
			}
			return (SPServiceApplication)(object)psiServiceApplication;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal PsiServiceApplication GetOrCreatePsiServiceApp(string name, SPIisWebServiceApplicationPool appPool)
	{
		if ((SPPersistedObject)(object)appPool == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("appPool");
		}
		PsiServiceApplication psiServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<PsiServiceApplication>(name);
		if ((SPPersistedObject)(object)psiServiceApplication == (SPPersistedObject)null)
		{
			psiServiceApplication = new PsiServiceApplication(name, this, appPool);
			((SPPersistedObject)psiServiceApplication).Update(true);
			((SPIisWebServiceApplication)psiServiceApplication).AddServiceEndpoint("http", (SPIisWebServiceBindingType)1);
			((SPIisWebServiceApplication)psiServiceApplication).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2);
		}
		else
		{
			ULS.SendTraceTag(1634153580u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "{0} service application already exists. Not creating new one.", name);
		}
		return psiServiceApplication;
	}

	internal static PsiServiceApplication ProvisionPsiApplication(string name, SPIisWebServiceApplicationPool appPool)
	{
		PsiServiceApplication psiServiceApplication = null;
		psiServiceApplication = Local.GetOrCreatePsiServiceApp(name, appPool);
		((SPPersistedObject)psiServiceApplication).Update(true);
		try
		{
			((SPPersistedObject)psiServiceApplication).Provision();
			return psiServiceApplication;
		}
		catch (Exception)
		{
			((SPPersistedObject)psiServiceApplication).Delete();
			throw;
		}
	}

	internal static PsiServiceApplication GetApplicationById(Guid appId)
	{
		PsiService local = Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException("Project Server service not installed.");
		}
		return ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)local).Applications).GetValue<PsiServiceApplication>(appId);
	}

	internal static PsiServiceApplication GetApplicationByName(string name)
	{
		PsiService local = Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException("Project Server service not installed.");
		}
		return ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)local).Applications).GetValue<PsiServiceApplication>(name);
	}
}

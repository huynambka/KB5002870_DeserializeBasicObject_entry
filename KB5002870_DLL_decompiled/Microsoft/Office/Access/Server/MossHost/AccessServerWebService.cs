using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server.MossHost;

[Guid("A7E4CDA3-EA5C-48f7-858D-034A76F6DB5B")]
internal sealed class AccessServerWebService : SPIisWebService, IServiceStaticDeployment, IServiceAdministration
{
	internal const string DefaultApplicationName = "AccessServiceApplication";

	private static string s_CreateServiceApplicationAccessLegacyKey = "CreateServiceApplicationAccessLegacy";

	private static string s_AccessLegacyServiceApplicationPoolNameKey = "SharedServiceApplicationPoolName";

	public static AccessServerWebService Local
	{
		get
		{
			SPServiceCollection services = LocalFarm.Services;
			if (services == null)
			{
				throw new InvalidOperationException("The SharePoint farm has not been provisioned properly.");
			}
			AccessServerWebService value = ((SPPersistedObjectCollection<SPService>)(object)services).GetValue<AccessServerWebService>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new InvalidOperationException("The AccessServerWebService has not been properly registered with the config DB.");
			}
			return value;
		}
	}

	public override string TypeName => BrandStrings.AccessServices;

	public override string DisplayName => BrandStrings.AccessDataServer;

	public override string Description => StringManager.GetString(StringManager.StringId.Administration_Services_Description, false, StringManager.EncodingType.NoEncoding);

	private static SPFarm LocalFarm
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				throw new InvalidOperationException("The SharePoint farm has not been provisioned properly.");
			}
			return local;
		}
	}

	public AccessServerWebService()
	{
	}

	internal AccessServerWebService(SPFarm farm)
		: base(farm)
	{
	}

	internal AccessServerWebService(string name, SPFarm farm)
		: base(farm)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(AccessServerWebServiceApplication) };
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (!ValidateType(serviceApplicationType))
		{
			return null;
		}
		return new SPPersistedTypeDescription(BrandStrings.AccessServices, StringManager.GetString(StringManager.StringId.Administration_Services_Description, false, StringManager.EncodingType.NoEncoding));
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		if (!ValidateType(serviceApplicationType))
		{
			return null;
		}
		return new SPAdministrationLink("/_admin/AccessServerCreateApplication.aspx");
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		return CreateProxy(name, checkIfExist: true, serviceApplication, provisioningContext);
	}

	public SPServiceApplicationProxy CreateProxy(string name, bool checkIfExist, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serviceApplication)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		if (!ValidateType(((object)serviceApplication).GetType()))
		{
			throw new NotSupportedException();
		}
		AccessServerWebServiceProxy accessServerWebServiceProxy = (AccessServerWebServiceProxy)(object)((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(AccessServerWebServiceProxy));
		if ((SPPersistedObject)(object)accessServerWebServiceProxy == (SPPersistedObject)null)
		{
			accessServerWebServiceProxy = new AccessServerWebServiceProxy(((SPPersistedObject)this).Farm);
			((SPPersistedObject)accessServerWebServiceProxy).Update(true);
		}
		if (checkIfExist)
		{
			AccessServerWebServiceApplicationProxy value = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)accessServerWebServiceProxy).ApplicationProxies).GetValue<AccessServerWebServiceApplicationProxy>(name);
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				return (SPServiceApplicationProxy)(object)value;
			}
		}
		return (SPServiceApplicationProxy)(object)new AccessServerWebServiceApplicationProxy(name, (SPIisWebServiceProxy)(object)accessServerWebServiceProxy, (AccessServerWebServiceApplication)(object)serviceApplication);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		return CreateApplication(name, checkIfExist: true, serviceApplicationType, provisioningContext);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPServiceApplication CreateApplication(string name, bool checkIfExist, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (!ValidateType(serviceApplicationType))
		{
			return null;
		}
		SPIisWebServiceApplicationPool applicationPool = null;
		if (provisioningContext != null)
		{
			applicationPool = provisioningContext.IisWebServiceApplicationPool;
		}
		return (SPServiceApplication)(object)CreateApplication(name, checkIfExist, applicationPool);
	}

	public override SPCreateApplicationOptions GetCreateApplicationOptions(Type serviceApplicationType)
	{
		return (SPCreateApplicationOptions)2;
	}

	SPServiceApplication IServiceStaticDeployment.CreateStaticApplication()
	{
		AccessServerWebServiceApplication accessServerWebServiceApplication = null;
		string text = "AccessLegacy";
		if (!((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>(s_CreateServiceApplicationAccessLegacyKey))
		{
			ULS.SendTraceTag(5269153u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "Skipping creation of AccessLegacy application with since static instance creation not configured.");
		}
		else if (((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("TenantXP_IsCNHosted"))
		{
			ULS.SendTraceTag(5269154u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "Skipping creation of AccessLegacy application since Access Services 2010 is disabled in Galatin.");
		}
		else
		{
			accessServerWebServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<AccessServerWebServiceApplication>(text);
			if ((SPPersistedObject)(object)accessServerWebServiceApplication == (SPPersistedObject)null)
			{
				string value = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<string>(s_AccessLegacyServiceApplicationPoolNameKey);
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException(s_AccessLegacyServiceApplicationPoolNameKey);
				}
				ULS.SendTraceTag(5269155u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "Creating AccessLegacy application.");
				SPIisWebServiceApplicationPool val = ((SPIisWebService)this).EnsureApplicationPool(value);
				if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
				{
					ULS.SendTraceTag(5269184u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Unexpected, "Application pool {0} not found.", value);
					throw new ArgumentException("Application pool not found.");
				}
				ULS.SendTraceTag(5269185u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "Creating AccessLegacy application {0} using app pool {1}.", text, val);
				accessServerWebServiceApplication = CreateApplication(text, checkIfExist: false, val);
				accessServerWebServiceApplication.CloneValues(new HybridDictionary());
				accessServerWebServiceApplication.CommitChanges();
				((SPPersistedObject)accessServerWebServiceApplication).Provision();
			}
		}
		return (SPServiceApplication)(object)accessServerWebServiceApplication;
	}

	internal AccessServerWebServiceApplication CreateApplication(string name, bool checkIfExist, SPIisWebServiceApplicationPool applicationPool)
	{
		AccessServerWebServiceApplication webApplicationByName;
		if (checkIfExist)
		{
			webApplicationByName = GetWebApplicationByName(name);
			if ((SPPersistedObject)(object)webApplicationByName != (SPPersistedObject)null)
			{
				return webApplicationByName;
			}
		}
		if (string.IsNullOrEmpty(name))
		{
			name = "AccessServiceApplication_" + Guid.NewGuid().ToString("N");
		}
		webApplicationByName = new AccessServerWebServiceApplication(name, this, applicationPool);
		ULS.SendTraceTag(1700946742u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.VerboseEx, "AccessServerWebService.CreateApplication: Web service application created.");
		((SPPersistedObject)webApplicationByName).Update();
		ULS.SendTraceTag(1700946743u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.VerboseEx, "AccessServerWebService.CreateApplication: Web service application committed to database.");
		((SPIisWebServiceApplication)webApplicationByName).AddServiceEndpoint("http", (SPIisWebServiceBindingType)1);
		((SPIisWebServiceApplication)webApplicationByName).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2);
		ULS.SendTraceTag(1700946744u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.VerboseEx, "AccessServerWebService.CreateApplication: Service end-points added.");
		return webApplicationByName;
	}

	internal AccessServerWebServiceApplication GetWebApplicationById(Guid applicationId)
	{
		return ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<AccessServerWebServiceApplication>(applicationId);
	}

	internal AccessServerWebServiceApplication GetWebApplicationByName(string applicationName)
	{
		ExceptionHelper.VerifyStringArgumentValid(applicationName, "applicationName", trim: true);
		return ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<AccessServerWebServiceApplication>(applicationName);
	}

	private static bool ValidateType(Type type)
	{
		if (type == null || type != typeof(AccessServerWebServiceApplication))
		{
			ULS.SendTraceTag(1651126323u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AccessServerWebService.ValidateType: Only applications of type AccessServerWebServiceApplication are supported by the Access Service.");
			return false;
		}
		return true;
	}
}

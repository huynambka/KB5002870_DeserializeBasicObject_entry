using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Services.MossHost;

[Guid("BE7CBD71-14D6-40ed-999C-D5BBE19A81A9")]
internal sealed class AccessServicesWebService : SPIisWebService, IServiceStaticDeployment, IServiceAdministration
{
	internal const string DefaultApplicationName = "AccessServiceApplication";

	private static string s_CreateServiceApplicationAccessKey = "CreateServiceApplicationAccess";

	private static string s_AccessServicesApplicationPoolNameKey = "AccessServicesApplicationPoolName";

	public static AccessServicesWebService Local
	{
		get
		{
			SPServiceCollection services = LocalFarm.Services;
			if (services == null)
			{
				throw new InvalidOperationException("The SharePoint farm has not been provisioned properly.");
			}
			AccessServicesWebService value = ((SPPersistedObjectCollection<SPService>)(object)services).GetValue<AccessServicesWebService>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new InvalidOperationException("The AccessServicesWebService has not been properly registered with the config DB.");
			}
			return value;
		}
	}

	public override string TypeName => BrandStrings.AccessServices;

	public override string DisplayName => BrandStrings.AccessServices;

	public override string Description => StringManager.GetString(StringManager.StringId.Administration_Services_Description);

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

	public AccessServicesWebService()
	{
	}

	internal AccessServicesWebService(SPFarm farm)
		: base(farm)
	{
	}

	internal AccessServicesWebService(string name, SPFarm farm)
		: base(farm)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(AccessServicesWebServiceApplication) };
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		if (!ValidateType(serviceApplicationType))
		{
			return null;
		}
		return new SPPersistedTypeDescription(BrandStrings.AccessServices, StringManager.GetString(StringManager.StringId.Administration_Services_Description));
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
		return new SPAdministrationLink("/_admin/AccessServicesCreateApplication.aspx");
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
		AccessServicesWebServiceProxy accessServicesWebServiceProxy = (AccessServicesWebServiceProxy)(object)((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(AccessServicesWebServiceProxy));
		if ((SPPersistedObject)(object)accessServicesWebServiceProxy == (SPPersistedObject)null)
		{
			accessServicesWebServiceProxy = new AccessServicesWebServiceProxy(((SPPersistedObject)this).Farm);
			((SPPersistedObject)accessServicesWebServiceProxy).Update(true);
		}
		if (checkIfExist)
		{
			AccessServicesWebServiceApplicationProxy value = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)accessServicesWebServiceProxy).ApplicationProxies).GetValue<AccessServicesWebServiceApplicationProxy>(name);
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				return (SPServiceApplicationProxy)(object)value;
			}
		}
		return (SPServiceApplicationProxy)(object)new AccessServicesWebServiceApplicationProxy(name, (SPIisWebServiceProxy)(object)accessServicesWebServiceProxy, (AccessServicesWebServiceApplication)(object)serviceApplication);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		if (!ValidateType(serviceApplicationType))
		{
			return null;
		}
		SPIisWebServiceApplicationPool applicationPool = null;
		if (provisioningContext != null)
		{
			applicationPool = provisioningContext.IisWebServiceApplicationPool;
		}
		string normalizedDataSource = SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource;
		AccessServicesWebServiceApplication accessServicesWebServiceApplication = CreateApplication(name, checkIfExist: true, applicationPool, hosted: false);
		AccessServicesWebServiceApplicationProxy accessServicesWebServiceApplicationProxy = (AccessServicesWebServiceApplicationProxy)(object)Local.CreateProxy(name, checkIfExist: true, (SPServiceApplication)(object)accessServicesWebServiceApplication, provisioningContext);
		((SPPersistedObject)accessServicesWebServiceApplicationProxy).Update();
		((SPPersistedObject)accessServicesWebServiceApplicationProxy).Provision();
		accessServicesWebServiceApplication.RegisterAsDefaultApplication(accessServicesWebServiceApplicationProxy);
		SPServiceContextScope val = new SPServiceContextScope(SPServiceContext.GetContext(((SPServiceApplication)accessServicesWebServiceApplication).ServiceApplicationProxyGroup, SPSiteSubscriptionIdentifier.Default));
		try
		{
			using (new RequestCache())
			{
				DatabaseServerConfiguration serverConfiguration = new DatabaseServerConfiguration(Guid.NewGuid(), normalizedDataSource, null, encrypt: false, trustServerCertificate: false, null, readOnly: false);
				DatabaseValidationCheckError databaseValidationCheckError = ServiceDatabase.ValidateDatabaseServer(serverConfiguration);
				AccessServicesDatabaseServerGroup byGroupName = accessServicesWebServiceApplication.DatabaseServerGroups.GetByGroupName("DEFAULT", autoCreate: true);
				if (databaseValidationCheckError == DatabaseValidationCheckError.NoError)
				{
					byGroupName.DatabaseServers.Ensure(Guid.NewGuid(), normalizedDataSource, null, availableForCreate: true, encrypt: false, trustServerCertificate: false, null, null);
				}
				else
				{
					ULS.SendTraceTag(1663714u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Failed to validate database server, creating Access Service without registered database server. Reason for failure: {0:G}.", databaseValidationCheckError);
				}
				foreach (PackageSource value in Enum.GetValues(typeof(PackageSource)))
				{
					if (value != PackageSource.InvalidSource)
					{
						accessServicesWebServiceApplication.SetSourceDatabaseGroupMapping(value, byGroupName);
					}
				}
				((SPPersistedObject)accessServicesWebServiceApplication).Update();
				return (SPServiceApplication)(object)accessServicesWebServiceApplication;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override SPCreateApplicationOptions GetCreateApplicationOptions(Type serviceApplicationType)
	{
		return (SPCreateApplicationOptions)2;
	}

	SPServiceApplication IServiceStaticDeployment.CreateStaticApplication()
	{
		AccessServicesWebServiceApplication accessServicesWebServiceApplication = null;
		string text = "Access";
		if (!((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>(s_CreateServiceApplicationAccessKey))
		{
			ULS.SendTraceTag(5284417u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Skipping creation of Access application because static instance creation not configured.");
		}
		else
		{
			accessServicesWebServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<AccessServicesWebServiceApplication>(text);
			if ((SPPersistedObject)(object)accessServicesWebServiceApplication == (SPPersistedObject)null)
			{
				string value = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<string>(s_AccessServicesApplicationPoolNameKey);
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException(s_AccessServicesApplicationPoolNameKey);
				}
				ULS.SendTraceTag(5284418u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Creating Access application.");
				SPIisWebServiceApplicationPool val = ((SPIisWebService)this).EnsureApplicationPool(value);
				if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
				{
					ULS.SendTraceTag(5284419u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "Application pool {0} not found.", value);
					throw new ArgumentException("Application pool not found.");
				}
				ULS.SendTraceTag(5284420u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Creating Access application {0} using app pool {1}.", text, val);
				accessServicesWebServiceApplication = CreateApplication(text, checkIfExist: false, val, hosted: false);
				accessServicesWebServiceApplication.CloneValues(new HybridDictionary());
				accessServicesWebServiceApplication.CommitChanges();
				((SPPersistedObject)accessServicesWebServiceApplication).Provision();
			}
		}
		return (SPServiceApplication)(object)accessServicesWebServiceApplication;
	}

	internal AccessServicesWebServiceApplication CreateApplication(string name, bool checkIfExist, SPIisWebServiceApplicationPool applicationPool, bool hosted)
	{
		AccessServicesWebServiceApplication webApplicationByName;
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
		webApplicationByName = AccessServicesWebServiceApplication.Create(name, this, applicationPool, hosted);
		ULS.SendTraceTag(566102u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.VerboseEx, "AccessServicesWebService.CreateApplication: Web service application created.");
		((SPPersistedObject)webApplicationByName).Update();
		ULS.SendTraceTag(566103u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.VerboseEx, "AccessServicesWebService.CreateApplication: Web service application committed to database.");
		((SPIisWebServiceApplication)webApplicationByName).AddServiceEndpoint("http", (SPIisWebServiceBindingType)1);
		((SPIisWebServiceApplication)webApplicationByName).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2);
		ULS.SendTraceTag(566104u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.VerboseEx, "AccessServicesWebService.CreateApplication: Service end-points added.");
		return webApplicationByName;
	}

	internal AccessServicesWebServiceApplication GetWebApplicationById(Guid applicationId)
	{
		return ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<AccessServicesWebServiceApplication>(applicationId);
	}

	internal AccessServicesWebServiceApplication GetWebApplicationByName(string applicationName)
	{
		ExceptionHelper.VerifyStringArgumentValid(applicationName, "applicationName", trim: true);
		return ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<AccessServicesWebServiceApplication>(applicationName);
	}

	private static bool ValidateType(Type type)
	{
		if (type == null || type != typeof(AccessServicesWebServiceApplication))
		{
			ULS.SendTraceTag(566105u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "AccessServicesWebService.ValidateType: Only applications of type AccessServicesWebServiceApplication are supported by the Access Service.");
			return false;
		}
		return true;
	}
}

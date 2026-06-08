using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Guid("5787BB2F-87EF-4764-99F5-0DD20F87FEB5")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreService : SPIisWebService, IServiceStaticDeploymentMultiple, IServiceAdministration
{
	public override string TypeName => Resources.ResourceManager.GetString("SharedService_TypeName");

	public override string Description => Resources.ResourceManager.GetString("SharedService_TypeDescription");

	public SecureStoreService()
	{
	}

	public SecureStoreService(string name, SPFarm farm)
		: base(farm)
	{
	}

	internal SecureStoreService(SPFarm farm)
		: base(farm)
	{
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(SecureStoreServiceApplication) };
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		ArgumentValidator.Validate(serviceApplicationType, "serviceApplicationType");
		if (serviceApplicationType != typeof(SecureStoreServiceApplication))
		{
			throw new NotSupportedException();
		}
		return new SPPersistedTypeDescription(Resources.ResourceManager.GetString("SharedService_TypeName"), Resources.ResourceManager.GetString("SharedService_TypeDescription"));
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		ArgumentValidator.Validate(name, "name");
		ArgumentValidator.Validate(serviceApplicationType, "serviceApplicationType");
		ArgumentValidator.Validate<SPServiceProvisioningContext>(provisioningContext, "provisioningContext");
		if (serviceApplicationType != typeof(SecureStoreServiceApplication))
		{
			throw new NotSupportedException();
		}
		SecureStoreServiceApplication secureStoreServiceApplication = ((SPPersistedObject)this).Farm.GetObject(name, ((SPPersistedObject)this).Id, serviceApplicationType) as SecureStoreServiceApplication;
		if ((SPPersistedObject)(object)secureStoreServiceApplication == (SPPersistedObject)null)
		{
			SPDatabaseParameters databaseParameters = SPDatabaseParameters.CreateParameters("Secure_Store_Service_DB", (SPDatabaseParameterOptions)1);
			secureStoreServiceApplication = SecureStoreServiceApplication.Create(name, this, databaseParameters, provisioningContext.IisWebServiceApplicationPool);
		}
		return (SPServiceApplication)(object)secureStoreServiceApplication;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		ArgumentValidator.Validate(name, "name");
		ArgumentValidator.Validate<SPServiceApplication>(serviceApplication, "serviceApplication");
		if (((object)serviceApplication).GetType() != typeof(SecureStoreServiceApplication))
		{
			throw new NotSupportedException();
		}
		SecureStoreServiceProxy secureStoreServiceProxy = ((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(SecureStoreServiceProxy)) as SecureStoreServiceProxy;
		if ((SPPersistedObject)(object)secureStoreServiceProxy == (SPPersistedObject)null)
		{
			throw new SecureStoreServiceException(Resources.ResourceManager.GetString("SharedService_Error_SecureStoreServiceProxyNotExists"));
		}
		SecureStoreServiceApplicationProxy secureStoreServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)secureStoreServiceProxy).ApplicationProxies).GetValue<SecureStoreServiceApplicationProxy>(name);
		if ((SPPersistedObject)(object)secureStoreServiceApplicationProxy == (SPPersistedObject)null)
		{
			secureStoreServiceApplicationProxy = new SecureStoreServiceApplicationProxy(name, secureStoreServiceProxy, ((SPIisWebServiceApplication)(SecureStoreServiceApplication)(object)serviceApplication).Uri, SPPartitionOptions.UnPartitioned);
		}
		return (SPServiceApplicationProxy)(object)secureStoreServiceApplicationProxy;
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (serviceApplicationType == null)
		{
			throw new ArgumentNullException("serviceApplicationType");
		}
		if (serviceApplicationType != typeof(SecureStoreServiceApplication))
		{
			throw new NotSupportedException();
		}
		if (SecureStoreServiceApplication.IsMinDBEnabledForSecureStore)
		{
			return null;
		}
		return new SPAdministrationLink("/_admin/sssvc/createsssvcapplication.aspx?scenarioid=createsssvcapp");
	}

	IList<SPServiceApplication> IServiceStaticDeploymentMultiple.CreateStaticApplications()
	{
		IList<SPServiceApplication> list = new List<SPServiceApplication>();
		SecureStoreServiceApplication secureStoreServiceApplication = null;
		SecureStoreServiceApplication secureStoreServiceApplication2 = null;
		string text = "SecureStore";
		string name = "SecureStore-Partitioned";
		if (((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("CreateServiceApplicationSecureStore") || ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("CreateServiceApplicationSecureStorePartitioned"))
		{
			string value = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<string>("SharedServiceApplicationPoolName");
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("SharedServiceApplicationPoolName");
			}
			ULS.SendTraceTag(6390593u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Creating default secure store : {0}", text);
			SPIisWebServiceApplicationPool val = ((SPIisWebService)this).EnsureApplicationPool(value);
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(6390594u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SecureStoreService.CreateStaticApplication: AppPool [Name={0}] not found.", value);
				throw new ArgumentException("AppPool not found.");
			}
			ULS.SendTraceTag(6390595u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Creating secure store service application {0} using app pool {1}.", text, val);
			SecureStoreService value2 = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SecureStoreService>();
			int value3 = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<int>("GridFarmId");
			int value4 = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<int>("GridServiceFarmId");
			bool value5 = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("SecureStoreServiceEnableAudit");
			int valueOrDefault = ((SPPersistedObject)this).Farm.InitializationSettings.GetValueOrDefault<int>("SecureStoreServiceAuditPurgeDays", SecureStoreServiceApplication.DefaultAuditPurgeDays);
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("CreateServiceApplicationSecureStore"))
			{
				if (!SecureStoreServiceApplication.StopUsingServiceDatabase && !((SPService)this).GetFirstPreconfiguredDatabase("SecureStore", value3, ref empty2, ref empty))
				{
					ULS.SendTraceTag(6390596u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Content : cannot get pre-configured database for secure store service.");
					throw new InvalidOperationException("Content : cannot get pre-configured database for secure store service.");
				}
				secureStoreServiceApplication = SecureStoreServiceApplication.Create(text, value2, empty, empty2, null, null, null, val, value5, valueOrDefault, createProxy: false, SPPartitionOptions.UnPartitioned, SecureStoreServiceApplication.StopUsingServiceDatabase);
				list.Add((SPServiceApplication)(object)secureStoreServiceApplication);
			}
			if (((SPPersistedObject)this).Farm.InitializationSettings.GetValue<bool>("CreateServiceApplicationSecureStorePartitioned"))
			{
				if (!SecureStoreServiceApplication.StopUsingServiceDatabase && !((SPService)this).GetFirstPreconfiguredDatabase("SecureStore", value4, ref empty2, ref empty))
				{
					ULS.SendTraceTag(6697925u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "federated : Cannot get pre-configured database for secure store service.");
					throw new InvalidOperationException("federated : cannot get pre-configured database for secure store service.");
				}
				secureStoreServiceApplication2 = SecureStoreServiceApplication.Create(name, value2, empty, empty2, null, null, null, val, value5, valueOrDefault, createProxy: false, SPPartitionOptions.UniquePartitionPerSubscription, SecureStoreServiceApplication.StopUsingServiceDatabase);
				list.Add((SPServiceApplication)(object)secureStoreServiceApplication2);
			}
			foreach (SecureStoreServiceApplication item in list)
			{
				if ((SPPersistedObject)(object)item != (SPPersistedObject)null)
				{
					((SPIisWebServiceApplication)item).Shared = true;
					((SPIisWebServiceApplication)item).Comments = ((SPPersistedObject)item).Name;
					((SPPersistedObject)item).Update();
					((SPPersistedObject)item).Provision();
				}
				if (((SPPersistedObject)item).Name == "SecureStore")
				{
					item.ConfigureStaticData();
				}
				if (((SPPersistedObject)item).Name == "SecureStore-Partitioned")
				{
					item.ConfigureStaticDataFederated();
				}
			}
			ULS.SendTraceTag(6390597u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Secure store service application created and provisioned.");
		}
		else
		{
			ULS.SendTraceTag(6390598u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Skipping creation of secure store service application with since static instance creation not configured.");
		}
		return list;
	}

	internal bool GetRootContentDatabaseName(out string dbName)
	{
		string text = null;
		int value = ((SPPersistedObject)this).Farm.InitializationSettings.GetValue<int>("GridFarmId");
		return ((SPService)this).GetFirstPreconfiguredDatabase("RootContent", value, ref dbName, ref text);
	}
}

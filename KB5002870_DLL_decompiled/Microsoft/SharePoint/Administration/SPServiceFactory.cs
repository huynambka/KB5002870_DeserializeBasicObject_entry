using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal class SPServiceFactory
{
	public void InstallServices(bool installServiceInstances, bool provisionServices)
	{
		InstallServices(installServiceInstances, provisionServices, null, null);
	}

	public void InstallServices(bool installServiceInstances, bool provisionServices, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
	{
		ULS.SendTraceTag(4487116u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServices");
		string[] array = null;
		_ = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "Services";
		array = GetServiceNamesFromRegistry();
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "Services" + "\\" + text;
			ULS.SendTraceTag(4487122u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update SPService in registry at {0} in configdb", text2);
			object obj = null;
			try
			{
				obj = InstallServiceInConfigDB(provisionServices, text2, onInstallSuccess, onProvisionSuccess);
			}
			catch (ReflectionTypeLoadException ex)
			{
				ULS.SendTraceTag(4487123u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to install service {0}, skipping this service.  Exception: {1}", text, ex.ToString());
				continue;
			}
			if (obj != null)
			{
				InstallServiceApplicationsInConfigDB(text2, (SPService)obj, onProvisionSuccess);
				ULS.SendTraceTag(4487124u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update the SPService's instances for {0} in registry", text2);
				if (installServiceInstances)
				{
					InstallServiceInstances(provisionServices, text2, obj, onInstallSuccess, onProvisionSuccess);
				}
			}
		}
		ULS.SendTraceTag(4487125u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ServicesTask.InstallServices");
	}

	public void InstallServiceInstances(bool provisionServiceInstances)
	{
		InstallServiceInstances(provisionServiceInstances, null, null);
	}

	public void InstallServiceInstances(bool provisionServiceInstances, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
	{
		ULS.SendTraceTag(4543063u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceInstances");
		string[] array = null;
		_ = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "Services";
		array = GetServiceNamesFromRegistry();
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "Services" + "\\" + text;
			ULS.SendTraceTag(4543064u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to fetch SPService in registry at {0} from configdb", text2);
			object obj = null;
			obj = GetServiceFromConfigDB(text2);
			if (obj == null)
			{
				ULS.SendTraceTag(4543065u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to get service {0}, skipping this service.", text);
			}
			else
			{
				ULS.SendTraceTag(4543066u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update the SPService's instances for {0} in registry", text2);
				InstallServiceInstances(provisionServiceInstances, text2, obj, onInstallSuccess, onProvisionSuccess);
			}
		}
		ULS.SendTraceTag(4543067u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting ServicesTask.InstallServiceInstances");
	}

	private void InstallServiceInstances(bool provisionServiceInstances, string serviceRegistryKeyName, object sharepointServiceObject, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
	{
		ULS.SendTraceTag(4487126u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceInstances");
		string[] array = null;
		if (serviceRegistryKeyName == null || serviceRegistryKeyName.Length == 0)
		{
			throw new ArgumentNullException("serviceRegistryKeyName");
		}
		if (sharepointServiceObject == null)
		{
			throw new ArgumentNullException("sharepointService");
		}
		ULS.SendTraceTag(4487127u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to find registry key path {0} and its sub keys", serviceRegistryKeyName);
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(serviceRegistryKeyName))
		{
			if (registryKey == null)
			{
				string text = SPResource.GetString("RegistryKeyFailedToAccess", "HKLM\\" + serviceRegistryKeyName);
				ULS.SendTraceTag(4487128u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text);
				throw new DirectoryNotFoundException(text);
			}
			array = registryKey.GetSubKeyNames();
			ULS.SendTraceTag(4487129u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found {0} SPServiceInstance(s) under {1} in the registry", array.Length, serviceRegistryKeyName);
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				string text3 = serviceRegistryKeyName + "\\" + text2;
				ULS.SendTraceTag(4487130u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update service instance in registry at {0} in configdb", text3);
				InstallServiceInstanceInConfigDB(provisionServiceInstances, text3, sharepointServiceObject, onInstallSuccess, onProvisionSuccess);
			}
		}
		ULS.SendTraceTag(4487131u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ServicesTask.InstallServiceInstances");
	}

	public void InstallServiceProxies(bool provisionProxies)
	{
		InstallServiceProxies(provisionProxies, null, null);
	}

	public void InstallServiceProxies(bool provisionProxies, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
	{
		ULS.SendTraceTag(4487132u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceProxies");
		SPFarm local = SPFarm.Local;
		foreach (SPService service in local.Services)
		{
			foreach (SPServiceApplication application in service.Applications)
			{
				if (application is IServiceApplicationStaticDeployment serviceApplicationStaticDeployment)
				{
					using (new SPMonitoredScope("Creating static app proxy.", TraceSeverity.High))
					{
						serviceApplicationStaticDeployment.CreateStaticLocalProxy();
					}
				}
			}
		}
		string[] array = null;
		string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "ServiceProxies";
		ULS.SendTraceTag(4487133u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Service Proxies registry key is {0}", text);
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text))
		{
			if (registryKey == null)
			{
				string text2 = SPResource.GetString("RegistryKeyFailedToAccess", "HKLM\\" + text);
				ULS.SendTraceTag(4487134u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text2);
				throw new DirectoryNotFoundException(text2);
			}
			ULS.SendTraceTag(4487135u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to find registry key path {0} and its sub keys", text);
			array = registryKey.GetSubKeyNames();
			ULS.SendTraceTag(4487136u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found {0} SPServiceProxy(s) under {1}", array.Length, text);
			string[] array2 = array;
			foreach (string text3 in array2)
			{
				string text4 = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "ServiceProxies" + "\\" + text3;
				ULS.SendTraceTag(4487137u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update SPServiceProxy in registry at {0} in configdb", text4);
				object obj = InstallServiceProxyInConfigDB(provisionProxies, text4, onInstallSuccess, onProvisionSuccess);
			}
		}
		ULS.SendTraceTag(4487138u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceProxies");
	}

	private object InstallServiceInConfigDB(bool provisionService, string serviceRegistryKeyName, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
	{
		ULS.SendTraceTag(4487139u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceInConfigDB");
		string serviceInternalName = null;
		string serviceFriendlyName = null;
		if (serviceRegistryKeyName == null || serviceRegistryKeyName.Length == 0)
		{
			throw new ArgumentNullException("serviceRegistryKeyName");
		}
		ULS.SendTraceTag(4487168u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to call the constructor for the service in registry {0}", serviceRegistryKeyName);
		Type[] constructorSignature = new Type[2]
		{
			typeof(string),
			typeof(SPFarm)
		};
		object[] constructorParameters = new object[2]
		{
			string.Empty,
			SPFarm.Local
		};
		object obj = InvokeServiceConstructor(serviceRegistryKeyName, "SolutionId", "ServiceName", constructorSignature, constructorParameters);
		if (obj == null)
		{
			ULS.SendTraceTag(4487169u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ServicesTask.InstallServiceInConfigDB");
			return null;
		}
		SPService sharepointService = (SPService)obj;
		sharepointService.RunWithConcurrencyRetries(delegate
		{
			serviceInternalName = sharepointService.GetType().ToString();
			if (string.IsNullOrEmpty(sharepointService.TypeName))
			{
				ULS.SendTraceTag(4487170u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No friendly name for service, so using the Type string of the service as a fallback");
				serviceFriendlyName = serviceInternalName;
			}
			else
			{
				serviceFriendlyName = sharepointService.TypeName;
				ULS.SendTraceTag(4487171u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found friendly name for service {0} as {1}", serviceInternalName, serviceFriendlyName);
			}
			ULS.SendTraceTag(4487172u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPService.Update for {0}", serviceInternalName);
			sharepointService.Update(ensure: true);
			ULS.SendTraceTag(4487173u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPService.Update for {0}", serviceInternalName);
			if (onInstallSuccess != null)
			{
				onInstallSuccess(serviceFriendlyName);
			}
			if (provisionService)
			{
				ULS.SendTraceTag(4487174u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPService.Provision for {0}", serviceInternalName);
				sharepointService.Provision();
				ULS.SendTraceTag(4487175u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPService.Provision for {0}", serviceInternalName);
				if (onProvisionSuccess != null)
				{
					onProvisionSuccess(serviceFriendlyName);
				}
			}
			else
			{
				ULS.SendTraceTag(4487176u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Not calling SPService.Provision for {0} because we were told not to provision", serviceInternalName);
			}
		});
		ULS.SendTraceTag(4487177u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceInConfigDB");
		return sharepointService;
	}

	private object GetServiceFromConfigDB(string serviceRegistryKeyName)
	{
		SPService sPService = null;
		GetServiceInfoFromRegistry(serviceRegistryKeyName, "ServiceName", out var assemblyQualifiedName, out var _, out var serviceName);
		Type type = Type.GetType(assemblyQualifiedName, throwOnError: true, ignoreCase: true);
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			throw new ArgumentNullException("SPFarm.Local");
		}
		return (SPService)local.Services.GetValue(type, serviceName);
	}

	private IList<object> InstallServiceApplicationsInConfigDB(string serviceRegistryKeyName, SPService sharepointServiceObject, OnSuccessDelegate onProvisionSuccess)
	{
		ULS.SendTraceTag(5002443u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceApplicationsInConfigDB");
		IList<SPServiceApplication> list = null;
		IServiceStaticDeployment serviceStaticDeployment = sharepointServiceObject as IServiceStaticDeployment;
		IServiceStaticDeploymentMultiple serviceStaticDeploymentMultiple = sharepointServiceObject as IServiceStaticDeploymentMultiple;
		if (serviceStaticDeployment != null)
		{
			if (serviceStaticDeploymentMultiple != null)
			{
				ULS.SendTraceTag(6697927u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "this service {0} has inherted two interfaces", sharepointServiceObject.Name);
			}
			ULS.SendTraceTag(5002444u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to create the SPServiceApplication for {0} in registry", serviceRegistryKeyName);
			SPServiceApplication sPServiceApplication = null;
			list = new List<SPServiceApplication>();
			sPServiceApplication = serviceStaticDeployment.CreateStaticApplication();
			if (null != sPServiceApplication)
			{
				onProvisionSuccess?.Invoke(sPServiceApplication.DisplayName);
				list.Add(sPServiceApplication);
			}
		}
		else if (serviceStaticDeploymentMultiple != null && serviceStaticDeployment == null)
		{
			ULS.SendTraceTag(6697928u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to create the SPServiceApplication for {0} in registry", serviceRegistryKeyName);
			list = serviceStaticDeploymentMultiple.CreateStaticApplications();
			if (list != null && onProvisionSuccess != null)
			{
				foreach (SPServiceApplication item in list)
				{
					if (null != item)
					{
						onProvisionSuccess(item.DisplayName);
					}
				}
			}
		}
		else
		{
			ULS.SendTraceTag(5002445u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPService for {0} does not support static application deployment.", serviceRegistryKeyName);
		}
		IList<object> list2 = new List<object>();
		if (list != null)
		{
			foreach (SPServiceApplication item2 in list)
			{
				if (null != item2)
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	private object InstallServiceProxyInConfigDB(bool provisionProxy, string proxyRegistryKeyName, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
	{
		ULS.SendTraceTag(4487178u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceProxyInConfigDB");
		string proxyInternalName = null;
		string proxyFriendlyName = null;
		if (proxyRegistryKeyName == null || proxyRegistryKeyName.Length == 0)
		{
			throw new ArgumentNullException("proxyRegistryKeyName");
		}
		ULS.SendTraceTag(4487179u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to call the constructor for the proxy in registry {0}", proxyRegistryKeyName);
		Type[] constructorSignature = new Type[2]
		{
			typeof(string),
			typeof(SPFarm)
		};
		object[] constructorParameters = new object[2]
		{
			string.Empty,
			SPFarm.Local
		};
		object obj = InvokeServiceConstructor(proxyRegistryKeyName, "SolutionId", "ServiceProxyName", constructorSignature, constructorParameters);
		if (obj == null)
		{
			ULS.SendTraceTag(4487180u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceProxyInConfigDB");
			return null;
		}
		SPServiceProxy sharepointServiceProxy = (SPServiceProxy)obj;
		sharepointServiceProxy.RunWithConcurrencyRetries(delegate
		{
			proxyInternalName = sharepointServiceProxy.GetType().ToString();
			if (string.IsNullOrEmpty(sharepointServiceProxy.TypeName))
			{
				ULS.SendTraceTag(4487181u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No friendly name for proxy, so using the Type string of the proxy as a fallback");
				proxyFriendlyName = proxyInternalName;
			}
			else
			{
				proxyFriendlyName = sharepointServiceProxy.TypeName;
				ULS.SendTraceTag(4487182u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found friendly name for proxy {0} as {1}", proxyInternalName, proxyFriendlyName);
			}
			ULS.SendTraceTag(4487183u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPServiceProxy.Update for {0}", proxyInternalName);
			sharepointServiceProxy.Update(ensure: true);
			ULS.SendTraceTag(4487184u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPServiceProxy.Update for {0}", proxyInternalName);
			if (onInstallSuccess != null)
			{
				onInstallSuccess(proxyFriendlyName);
			}
			if (provisionProxy)
			{
				ULS.SendTraceTag(4487185u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPServiceProxy.Provision for {0}", proxyInternalName);
				sharepointServiceProxy.Provision();
				ULS.SendTraceTag(4487186u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPServiceProxy.Provision for {0}", proxyInternalName);
				if (onProvisionSuccess != null)
				{
					onProvisionSuccess(proxyFriendlyName);
				}
			}
			else
			{
				ULS.SendTraceTag(4487187u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Not calling SPServiceProxy.Provision for {0} because we were told not to provision", proxyInternalName);
			}
		});
		ULS.SendTraceTag(4487188u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceProxyInConfigDB");
		return sharepointServiceProxy;
	}

	private object InstallServiceInstanceInConfigDB(bool provisionServiceInstance, string serviceInstanceRegistryKeyName, object sharepointServiceObject, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
	{
		ULS.SendTraceTag(4487189u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceInstanceInConfigDB");
		string serviceInstanceFriendlyName = null;
		string serviceInstanceInternalName = null;
		string serviceInternalName = null;
		if (serviceInstanceRegistryKeyName == null || serviceInstanceRegistryKeyName.Length == 0)
		{
			throw new ArgumentNullException("serviceInstanceRegistryKeyName");
		}
		if (sharepointServiceObject == null)
		{
			throw new ArgumentNullException("sharepointServiceObject");
		}
		Type[] constructorSignature = new Type[3]
		{
			typeof(string),
			typeof(SPServer),
			sharepointServiceObject.GetType()
		};
		object[] constructorParameters = new object[3]
		{
			string.Empty,
			SPServer.Local,
			sharepointServiceObject
		};
		object obj = InvokeServiceConstructor(serviceInstanceRegistryKeyName, "SolutionId", "ServiceInstanceName", constructorSignature, constructorParameters);
		if (obj == null)
		{
			ULS.SendTraceTag(4487190u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceInstanceInConfigDB");
			return null;
		}
		SPServiceInstance sharepointServiceInstance = (SPServiceInstance)obj;
		sharepointServiceInstance.RunWithConcurrencyRetries(delegate
		{
			serviceInstanceInternalName = sharepointServiceInstance.GetType().ToString();
			serviceInternalName = sharepointServiceObject.GetType().ToString();
			if (string.IsNullOrEmpty(sharepointServiceInstance.TypeName))
			{
				ULS.SendTraceTag(4487191u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No friendly name for serviceinstance, so using the Type string of the serviceinstance as a fallback");
				serviceInstanceFriendlyName = serviceInstanceInternalName;
			}
			else
			{
				serviceInstanceFriendlyName = sharepointServiceInstance.TypeName;
				ULS.SendTraceTag(4487192u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found friendly name for serviceinstance {0} as {1}", serviceInstanceInternalName, serviceInstanceFriendlyName);
			}
			ULS.SendTraceTag(4487193u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPServiceInstance.Update for instance {0}, service {1}", serviceInstanceInternalName, serviceInternalName);
			sharepointServiceInstance.Update(ensure: true);
			ULS.SendTraceTag(4487194u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPServiceInstance.Update for instance {0}, service {1}", serviceInstanceInternalName, serviceInternalName);
			if (onInstallSuccess != null)
			{
				onInstallSuccess(serviceInstanceFriendlyName);
			}
			if (provisionServiceInstance)
			{
				ULS.SendTraceTag(4487195u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPServiceInstance.Provision for instance {0}, service {1}", serviceInstanceInternalName, serviceInternalName);
				sharepointServiceInstance.Provision();
				ULS.SendTraceTag(4487196u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPServiceInstance.Provision for instance {0}, service {1}", serviceInstanceInternalName, serviceInternalName);
				if (onProvisionSuccess != null)
				{
					onProvisionSuccess(serviceInstanceFriendlyName);
				}
			}
			else
			{
				ULS.SendTraceTag(4487197u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Not calling SPServiceInstance.Provision for instance {0}, service {1} because we were told not to provision", serviceInstanceInternalName, serviceInternalName);
			}
		});
		ULS.SendTraceTag(4487198u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ServicesTask.InstallServiceInstanceInConfigDB");
		return sharepointServiceInstance;
	}

	private object InvokeServiceConstructor(string serviceRegistryKeyName, string solutionIdRegistryName, string serviceNameRegistryName, Type[] constructorSignature, object[] constructorParameters)
	{
		ULS.SendTraceTag(4487199u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InvokeServiceConstructor");
		string serviceName = null;
		string assemblyQualifiedName = null;
		Guid solutionId = Guid.Empty;
		object obj = null;
		if (serviceNameRegistryName == null || serviceNameRegistryName.Length == 0)
		{
			throw new ArgumentNullException("serviceNameRegistryName");
		}
		if (serviceRegistryKeyName == null || serviceRegistryKeyName.Length == 0)
		{
			throw new ArgumentNullException("serviceRegistryKeyName");
		}
		if (solutionIdRegistryName == null || solutionIdRegistryName.Length == 0)
		{
			throw new ArgumentNullException("solutionIdRegistryName");
		}
		if (constructorSignature == null || constructorSignature.Length == 0)
		{
			throw new ArgumentNullException("constructorSignature");
		}
		if (constructorParameters == null || constructorParameters.Length == 0)
		{
			throw new ArgumentNullException("constructorParameters");
		}
		GetServiceInfoFromRegistry(serviceRegistryKeyName, serviceNameRegistryName, out assemblyQualifiedName, out solutionId, out serviceName);
		if (!solutionId.Equals(Guid.Empty) && !PSConfigHelper.ComponentsToRegisterList.Contains(solutionId))
		{
			ULS.SendTraceTag(4487203u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping object instance specified under registry key {0} because Solution Id {1} is not contained in the list of components to be registered", serviceRegistryKeyName, solutionId);
			return null;
		}
		constructorParameters[0] = serviceName;
		obj = InvokeConstructor(assemblyQualifiedName, constructorSignature, constructorParameters);
		ULS.SendTraceTag(4487238u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called the constructor for {0}", assemblyQualifiedName);
		ULS.SendTraceTag(4487239u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InvokeServiceConstructor");
		return obj;
	}

	public static object InvokeConstructor(string assemblyQualifiedName, Type[] constructorSignature, object[] constructorParameters)
	{
		Type type = null;
		ConstructorInfo constructorInfo = null;
		object obj = null;
		if (assemblyQualifiedName == null || assemblyQualifiedName.Length == 0)
		{
			throw new ArgumentNullException("assemblyQualifiedName");
		}
		ULS.SendTraceTag(4487240u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to get the type for assembly {0}", assemblyQualifiedName);
		type = Type.GetType(assemblyQualifiedName, throwOnError: true, ignoreCase: true);
		ULS.SendTraceTag(4487241u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Type for assembly {0} is {1}.  Now, calling the constructor...", assemblyQualifiedName, type.ToString());
		constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, constructorSignature, null);
		if (null == constructorInfo)
		{
			ULS.SendTraceTag(4487242u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The constructor for {0} cannot be found", type.AssemblyQualifiedName);
			throw new NotImplementedException();
		}
		obj = constructorInfo.Invoke(constructorParameters);
		if (obj == null)
		{
			ULS.SendTraceTag(4487243u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The constructor for {0} failed to return a new instance of the object", type.AssemblyQualifiedName);
			throw new InvalidDataException();
		}
		ULS.SendTraceTag(4487244u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully invoked the constructor for assembly {0}.  Object returned is {1}", assemblyQualifiedName, obj.ToString());
		if (!obj.GetType().Equals(type))
		{
			ULS.SendTraceTag(4487245u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The type returned by invoking the constructor is not {0}", type.AssemblyQualifiedName);
			throw new InvalidCastException();
		}
		return obj;
	}

	private string[] GetServiceNamesFromRegistry()
	{
		string[] array = new string[0];
		string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "Services";
		ULS.SendTraceTag(4543068u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Services registry key is {0}", text);
		ULS.SendTraceTag(4543069u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Trying to find registry key path {0} and its sub keys", text);
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text);
		if (registryKey == null)
		{
			string text2 = SPResource.GetString("RegistryKeyFailedToAccess", "HKLM\\" + text);
			ULS.SendTraceTag(4543070u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text2);
			throw new DirectoryNotFoundException(text2);
		}
		if (registryKey.SubKeyCount == 0)
		{
			ULS.SendTraceTag(4543071u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Found registry key {0}, but the SubKeyCount is zero", registryKey.Name);
		}
		else
		{
			array = registryKey.GetSubKeyNames();
		}
		ULS.SendTraceTag(4543072u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found {0} SPService(s) under {1}", array.Length, text);
		return array;
	}

	private void GetServiceInfoFromRegistry(string serviceRegistryKeyName, string serviceNameRegistryName, out string assemblyQualifiedName, out Guid solutionId, out string serviceName)
	{
		assemblyQualifiedName = null;
		solutionId = Guid.Empty;
		serviceName = null;
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(serviceRegistryKeyName);
		if (registryKey == null)
		{
			string text = SPResource.GetString("RegistryKeyFailedToAccess", "HKLM\\" + serviceRegistryKeyName);
			ULS.SendTraceTag(4543073u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text);
			throw new DirectoryNotFoundException(text);
		}
		assemblyQualifiedName = (string)registryKey.GetValue("AssemblyQualifiedName");
		if (string.IsNullOrEmpty(assemblyQualifiedName))
		{
			string text2 = SPResource.GetString("RegistryKeyFailedToAccess", "HKLM\\" + serviceRegistryKeyName + "\\AssemblyQualifiedName");
			ULS.SendTraceTag(4543074u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text2);
			throw new DirectoryNotFoundException(text2);
		}
		ULS.SendTraceTag(4543075u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Retrieved the assembly qualified name {0} from {1}\\{2}", assemblyQualifiedName, serviceRegistryKeyName, "AssemblyQualifiedName");
		string text3 = (string)registryKey.GetValue("SolutionId");
		try
		{
			if (!string.IsNullOrEmpty(text3))
			{
				solutionId = new Guid(text3);
			}
		}
		catch (FormatException ex)
		{
			ULS.SendExceptionTag(4487202u, ULSCat.msoulscat_WSS_General, ex, "Solution id '{0}' from '{1}' is not a valid GUID.", solutionId, "SolutionId");
			throw;
		}
		ULS.SendTraceTag(4543104u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Getting the {0} registry value from under {1}", "ServiceName", serviceRegistryKeyName);
		serviceName = (string)registryKey.GetValue(serviceNameRegistryName);
		if (!string.IsNullOrEmpty(serviceName))
		{
			ULS.SendTraceTag(4543105u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Retrieved the service name {0} from {1}\\{2}", serviceName, serviceRegistryKeyName, serviceNameRegistryName);
		}
		else
		{
			serviceName = string.Empty;
			ULS.SendTraceTag(4543106u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No {0} for {1} in the registry", serviceNameRegistryName, serviceRegistryKeyName);
		}
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009C1 RID: 2497
	internal class SPServiceFactory
	{
		// Token: 0x0600675C RID: 26460 RVA: 0x0030AA32 File Offset: 0x00308C32
		public void InstallServices(bool installServiceInstances, bool provisionServices)
		{
			this.InstallServices(installServiceInstances, provisionServices, null, null);
		}

		// Token: 0x0600675D RID: 26461 RVA: 0x0030AA40 File Offset: 0x00308C40
		public void InstallServices(bool installServiceInstances, bool provisionServices, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
		{
			ULS.SendTraceTag(4487116U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServices");
			"Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "Services";
			string[] serviceNamesFromRegistry = this.GetServiceNamesFromRegistry();
			string[] array = serviceNamesFromRegistry;
			int i = 0;
			while (i < array.Length)
			{
				string text = array[i];
				string text2 = string.Concat(new string[] { "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "\\", "Services", "\\", text });
				ULS.SendTraceTag(4487122U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update SPService in registry at {0} in configdb", new object[] { text2 });
				object obj = null;
				try
				{
					obj = this.InstallServiceInConfigDB(provisionServices, text2, onInstallSuccess, onProvisionSuccess);
				}
				catch (ReflectionTypeLoadException ex)
				{
					ULS.SendTraceTag(4487123U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to install service {0}, skipping this service.  Exception: {1}", new object[]
					{
						text,
						ex.ToString()
					});
					goto IL_012E;
				}
				goto IL_00E7;
				IL_012E:
				i++;
				continue;
				IL_00E7:
				if (obj == null)
				{
					goto IL_012E;
				}
				this.InstallServiceApplicationsInConfigDB(text2, (SPService)obj, onProvisionSuccess);
				ULS.SendTraceTag(4487124U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update the SPService's instances for {0} in registry", new object[] { text2 });
				if (installServiceInstances)
				{
					this.InstallServiceInstances(provisionServices, text2, obj, onInstallSuccess, onProvisionSuccess);
					goto IL_012E;
				}
				goto IL_012E;
			}
			ULS.SendTraceTag(4487125U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ServicesTask.InstallServices");
		}

		// Token: 0x0600675E RID: 26462 RVA: 0x0030ABB4 File Offset: 0x00308DB4
		public void InstallServiceInstances(bool provisionServiceInstances)
		{
			this.InstallServiceInstances(provisionServiceInstances, null, null);
		}

		// Token: 0x0600675F RID: 26463 RVA: 0x0030ABC0 File Offset: 0x00308DC0
		public void InstallServiceInstances(bool provisionServiceInstances, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
		{
			ULS.SendTraceTag(4543063U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceInstances");
			"Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "Services";
			string[] serviceNamesFromRegistry = this.GetServiceNamesFromRegistry();
			foreach (string text in serviceNamesFromRegistry)
			{
				string text2 = string.Concat(new string[] { "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "\\", "Services", "\\", text });
				ULS.SendTraceTag(4543064U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to fetch SPService in registry at {0} from configdb", new object[] { text2 });
				object serviceFromConfigDB = this.GetServiceFromConfigDB(text2);
				if (serviceFromConfigDB == null)
				{
					ULS.SendTraceTag(4543065U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to get service {0}, skipping this service.", new object[] { text });
				}
				else
				{
					ULS.SendTraceTag(4543066U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update the SPService's instances for {0} in registry", new object[] { text2 });
					this.InstallServiceInstances(provisionServiceInstances, text2, serviceFromConfigDB, onInstallSuccess, onProvisionSuccess);
				}
			}
			ULS.SendTraceTag(4543067U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exiting ServicesTask.InstallServiceInstances");
		}

		// Token: 0x06006760 RID: 26464 RVA: 0x0030ACFC File Offset: 0x00308EFC
		private void InstallServiceInstances(bool provisionServiceInstances, string serviceRegistryKeyName, object sharepointServiceObject, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
		{
			ULS.SendTraceTag(4487126U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceInstances");
			if (serviceRegistryKeyName == null || serviceRegistryKeyName.Length == 0)
			{
				throw new ArgumentNullException("serviceRegistryKeyName");
			}
			if (sharepointServiceObject == null)
			{
				throw new ArgumentNullException("sharepointService");
			}
			ULS.SendTraceTag(4487127U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to find registry key path {0} and its sub keys", new object[] { serviceRegistryKeyName });
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(serviceRegistryKeyName))
			{
				if (registryKey == null)
				{
					string @string = SPResource.GetString("RegistryKeyFailedToAccess", new object[] { "HKLM\\" + serviceRegistryKeyName });
					ULS.SendTraceTag(4487128U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, @string);
					throw new DirectoryNotFoundException(@string);
				}
				string[] subKeyNames = registryKey.GetSubKeyNames();
				ULS.SendTraceTag(4487129U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found {0} SPServiceInstance(s) under {1} in the registry", new object[] { subKeyNames.Length, serviceRegistryKeyName });
				foreach (string text in subKeyNames)
				{
					string text2 = serviceRegistryKeyName + "\\" + text;
					ULS.SendTraceTag(4487130U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update service instance in registry at {0} in configdb", new object[] { text2 });
					this.InstallServiceInstanceInConfigDB(provisionServiceInstances, text2, sharepointServiceObject, onInstallSuccess, onProvisionSuccess);
				}
			}
			ULS.SendTraceTag(4487131U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ServicesTask.InstallServiceInstances");
		}

		// Token: 0x06006761 RID: 26465 RVA: 0x0030AE80 File Offset: 0x00309080
		public void InstallServiceProxies(bool provisionProxies)
		{
			this.InstallServiceProxies(provisionProxies, null, null);
		}

		// Token: 0x06006762 RID: 26466 RVA: 0x0030AE8C File Offset: 0x0030908C
		public void InstallServiceProxies(bool provisionProxies, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
		{
			ULS.SendTraceTag(4487132U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceProxies");
			SPFarm local = SPFarm.Local;
			foreach (SPService spservice in local.Services)
			{
				foreach (SPServiceApplication spserviceApplication in spservice.Applications)
				{
					IServiceApplicationStaticDeployment serviceApplicationStaticDeployment = spserviceApplication as IServiceApplicationStaticDeployment;
					if (serviceApplicationStaticDeployment != null)
					{
						using (new SPMonitoredScope("Creating static app proxy.", TraceSeverity.High, new ISPScopedPerformanceMonitor[0]))
						{
							serviceApplicationStaticDeployment.CreateStaticLocalProxy();
						}
					}
				}
			}
			string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "ServiceProxies";
			ULS.SendTraceTag(4487133U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Service Proxies registry key is {0}", new object[] { text });
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text))
			{
				if (registryKey == null)
				{
					string @string = SPResource.GetString("RegistryKeyFailedToAccess", new object[] { "HKLM\\" + text });
					ULS.SendTraceTag(4487134U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, @string);
					throw new DirectoryNotFoundException(@string);
				}
				ULS.SendTraceTag(4487135U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to find registry key path {0} and its sub keys", new object[] { text });
				string[] subKeyNames = registryKey.GetSubKeyNames();
				ULS.SendTraceTag(4487136U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found {0} SPServiceProxy(s) under {1}", new object[] { subKeyNames.Length, text });
				foreach (string text2 in subKeyNames)
				{
					string text3 = string.Concat(new string[] { "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "\\", "ServiceProxies", "\\", text2 });
					ULS.SendTraceTag(4487137U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to update SPServiceProxy in registry at {0} in configdb", new object[] { text3 });
					object obj = this.InstallServiceProxyInConfigDB(provisionProxies, text3, onInstallSuccess, onProvisionSuccess);
				}
			}
			ULS.SendTraceTag(4487138U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceProxies");
		}

		// Token: 0x06006763 RID: 26467 RVA: 0x0030B314 File Offset: 0x00309514
		private object InstallServiceInConfigDB(bool provisionService, string serviceRegistryKeyName, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
		{
			ULS.SendTraceTag(4487139U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceInConfigDB");
			string serviceInternalName = null;
			string serviceFriendlyName = null;
			if (serviceRegistryKeyName == null || serviceRegistryKeyName.Length == 0)
			{
				throw new ArgumentNullException("serviceRegistryKeyName");
			}
			ULS.SendTraceTag(4487168U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to call the constructor for the service in registry {0}", new object[] { serviceRegistryKeyName });
			Type[] array = new Type[]
			{
				typeof(string),
				typeof(SPFarm)
			};
			object[] array2 = new object[]
			{
				string.Empty,
				SPFarm.Local
			};
			object obj = this.InvokeServiceConstructor(serviceRegistryKeyName, "SolutionId", "ServiceName", array, array2);
			if (obj == null)
			{
				ULS.SendTraceTag(4487169U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ServicesTask.InstallServiceInConfigDB");
				return null;
			}
			SPService sharepointService = (SPService)obj;
			sharepointService.RunWithConcurrencyRetries(delegate
			{
				serviceInternalName = sharepointService.GetType().ToString();
				if (string.IsNullOrEmpty(sharepointService.TypeName))
				{
					ULS.SendTraceTag(4487170U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No friendly name for service, so using the Type string of the service as a fallback");
					serviceFriendlyName = serviceInternalName;
				}
				else
				{
					serviceFriendlyName = sharepointService.TypeName;
					ULS.SendTraceTag(4487171U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found friendly name for service {0} as {1}", new object[] { serviceInternalName, serviceFriendlyName });
				}
				ULS.SendTraceTag(4487172U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPService.Update for {0}", new object[] { serviceInternalName });
				sharepointService.Update(true);
				ULS.SendTraceTag(4487173U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPService.Update for {0}", new object[] { serviceInternalName });
				if (onInstallSuccess != null)
				{
					onInstallSuccess(serviceFriendlyName);
				}
				if (provisionService)
				{
					ULS.SendTraceTag(4487174U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPService.Provision for {0}", new object[] { serviceInternalName });
					sharepointService.Provision();
					ULS.SendTraceTag(4487175U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPService.Provision for {0}", new object[] { serviceInternalName });
					if (onProvisionSuccess != null)
					{
						onProvisionSuccess(serviceFriendlyName);
						return;
					}
				}
				else
				{
					ULS.SendTraceTag(4487176U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Not calling SPService.Provision for {0} because we were told not to provision", new object[] { serviceInternalName });
				}
			});
			ULS.SendTraceTag(4487177U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceInConfigDB");
			return sharepointService;
		}

		// Token: 0x06006764 RID: 26468 RVA: 0x0030B450 File Offset: 0x00309650
		private object GetServiceFromConfigDB(string serviceRegistryKeyName)
		{
			string text;
			Guid guid;
			string text2;
			this.GetServiceInfoFromRegistry(serviceRegistryKeyName, "ServiceName", out text, out guid, out text2);
			Type type = Type.GetType(text, true, true);
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new ArgumentNullException("SPFarm.Local");
			}
			return (SPService)local.Services.GetValue(type, text2);
		}

		// Token: 0x06006765 RID: 26469 RVA: 0x0030B4B0 File Offset: 0x003096B0
		private IList<object> InstallServiceApplicationsInConfigDB(string serviceRegistryKeyName, SPService sharepointServiceObject, OnSuccessDelegate onProvisionSuccess)
		{
			ULS.SendTraceTag(5002443U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceApplicationsInConfigDB");
			IList<SPServiceApplication> list = null;
			IServiceStaticDeployment serviceStaticDeployment = sharepointServiceObject as IServiceStaticDeployment;
			IServiceStaticDeploymentMultiple serviceStaticDeploymentMultiple = sharepointServiceObject as IServiceStaticDeploymentMultiple;
			if (serviceStaticDeployment != null)
			{
				if (serviceStaticDeploymentMultiple != null)
				{
					ULS.SendTraceTag(6697927U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "this service {0} has inherted two interfaces", new object[] { sharepointServiceObject.Name });
				}
				ULS.SendTraceTag(5002444U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to create the SPServiceApplication for {0} in registry", new object[] { serviceRegistryKeyName });
				list = new List<SPServiceApplication>();
				SPServiceApplication spserviceApplication = serviceStaticDeployment.CreateStaticApplication();
				if (null != spserviceApplication)
				{
					if (onProvisionSuccess != null)
					{
						onProvisionSuccess(spserviceApplication.DisplayName);
					}
					list.Add(spserviceApplication);
				}
			}
			else
			{
				if (serviceStaticDeploymentMultiple != null && serviceStaticDeployment == null)
				{
					ULS.SendTraceTag(6697928U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Going to create the SPServiceApplication for {0} in registry", new object[] { serviceRegistryKeyName });
					list = serviceStaticDeploymentMultiple.CreateStaticApplications();
					if (list == null || onProvisionSuccess == null)
					{
						goto IL_0152;
					}
					using (IEnumerator<SPServiceApplication> enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SPServiceApplication spserviceApplication2 = enumerator.Current;
							if (null != spserviceApplication2)
							{
								onProvisionSuccess(spserviceApplication2.DisplayName);
							}
						}
						goto IL_0152;
					}
				}
				ULS.SendTraceTag(5002445U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPService for {0} does not support static application deployment.", new object[] { serviceRegistryKeyName });
			}
			IL_0152:
			IList<object> list2 = new List<object>();
			if (list != null)
			{
				foreach (SPServiceApplication spserviceApplication3 in list)
				{
					if (null != spserviceApplication3)
					{
						list2.Add(spserviceApplication3);
					}
				}
			}
			return list2;
		}

		// Token: 0x06006766 RID: 26470 RVA: 0x0030B834 File Offset: 0x00309A34
		private object InstallServiceProxyInConfigDB(bool provisionProxy, string proxyRegistryKeyName, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
		{
			ULS.SendTraceTag(4487178U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceProxyInConfigDB");
			string proxyInternalName = null;
			string proxyFriendlyName = null;
			if (proxyRegistryKeyName == null || proxyRegistryKeyName.Length == 0)
			{
				throw new ArgumentNullException("proxyRegistryKeyName");
			}
			ULS.SendTraceTag(4487179U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to call the constructor for the proxy in registry {0}", new object[] { proxyRegistryKeyName });
			Type[] array = new Type[]
			{
				typeof(string),
				typeof(SPFarm)
			};
			object[] array2 = new object[]
			{
				string.Empty,
				SPFarm.Local
			};
			object obj = this.InvokeServiceConstructor(proxyRegistryKeyName, "SolutionId", "ServiceProxyName", array, array2);
			if (obj == null)
			{
				ULS.SendTraceTag(4487180U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceProxyInConfigDB");
				return null;
			}
			SPServiceProxy sharepointServiceProxy = (SPServiceProxy)obj;
			sharepointServiceProxy.RunWithConcurrencyRetries(delegate
			{
				proxyInternalName = sharepointServiceProxy.GetType().ToString();
				if (string.IsNullOrEmpty(sharepointServiceProxy.TypeName))
				{
					ULS.SendTraceTag(4487181U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No friendly name for proxy, so using the Type string of the proxy as a fallback");
					proxyFriendlyName = proxyInternalName;
				}
				else
				{
					proxyFriendlyName = sharepointServiceProxy.TypeName;
					ULS.SendTraceTag(4487182U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found friendly name for proxy {0} as {1}", new object[] { proxyInternalName, proxyFriendlyName });
				}
				ULS.SendTraceTag(4487183U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPServiceProxy.Update for {0}", new object[] { proxyInternalName });
				sharepointServiceProxy.Update(true);
				ULS.SendTraceTag(4487184U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPServiceProxy.Update for {0}", new object[] { proxyInternalName });
				if (onInstallSuccess != null)
				{
					onInstallSuccess(proxyFriendlyName);
				}
				if (provisionProxy)
				{
					ULS.SendTraceTag(4487185U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPServiceProxy.Provision for {0}", new object[] { proxyInternalName });
					sharepointServiceProxy.Provision();
					ULS.SendTraceTag(4487186U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPServiceProxy.Provision for {0}", new object[] { proxyInternalName });
					if (onProvisionSuccess != null)
					{
						onProvisionSuccess(proxyFriendlyName);
						return;
					}
				}
				else
				{
					ULS.SendTraceTag(4487187U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Not calling SPServiceProxy.Provision for {0} because we were told not to provision", new object[] { proxyInternalName });
				}
			});
			ULS.SendTraceTag(4487188U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceProxyInConfigDB");
			return sharepointServiceProxy;
		}

		// Token: 0x06006767 RID: 26471 RVA: 0x0030BB78 File Offset: 0x00309D78
		private object InstallServiceInstanceInConfigDB(bool provisionServiceInstance, string serviceInstanceRegistryKeyName, object sharepointServiceObject, OnSuccessDelegate onInstallSuccess, OnSuccessDelegate onProvisionSuccess)
		{
			ULS.SendTraceTag(4487189U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InstallServiceInstanceInConfigDB");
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
			Type[] array = new Type[]
			{
				typeof(string),
				typeof(SPServer),
				sharepointServiceObject.GetType()
			};
			object[] array2 = new object[]
			{
				string.Empty,
				SPServer.Local,
				sharepointServiceObject
			};
			object obj = this.InvokeServiceConstructor(serviceInstanceRegistryKeyName, "SolutionId", "ServiceInstanceName", array, array2);
			if (obj == null)
			{
				ULS.SendTraceTag(4487190U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InstallServiceInstanceInConfigDB");
				return null;
			}
			SPServiceInstance sharepointServiceInstance = (SPServiceInstance)obj;
			sharepointServiceInstance.RunWithConcurrencyRetries(delegate
			{
				serviceInstanceInternalName = sharepointServiceInstance.GetType().ToString();
				serviceInternalName = sharepointServiceObject.GetType().ToString();
				if (string.IsNullOrEmpty(sharepointServiceInstance.TypeName))
				{
					ULS.SendTraceTag(4487191U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No friendly name for serviceinstance, so using the Type string of the serviceinstance as a fallback");
					serviceInstanceFriendlyName = serviceInstanceInternalName;
				}
				else
				{
					serviceInstanceFriendlyName = sharepointServiceInstance.TypeName;
					ULS.SendTraceTag(4487192U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found friendly name for serviceinstance {0} as {1}", new object[] { serviceInstanceInternalName, serviceInstanceFriendlyName });
				}
				ULS.SendTraceTag(4487193U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPServiceInstance.Update for instance {0}, service {1}", new object[] { serviceInstanceInternalName, serviceInternalName });
				sharepointServiceInstance.Update(true);
				ULS.SendTraceTag(4487194U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPServiceInstance.Update for instance {0}, service {1}", new object[] { serviceInstanceInternalName, serviceInternalName });
				if (onInstallSuccess != null)
				{
					onInstallSuccess(serviceInstanceFriendlyName);
				}
				if (provisionServiceInstance)
				{
					ULS.SendTraceTag(4487195U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Calling SPServiceInstance.Provision for instance {0}, service {1}", new object[] { serviceInstanceInternalName, serviceInternalName });
					sharepointServiceInstance.Provision();
					ULS.SendTraceTag(4487196U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called SPServiceInstance.Provision for instance {0}, service {1}", new object[] { serviceInstanceInternalName, serviceInternalName });
					if (onProvisionSuccess != null)
					{
						onProvisionSuccess(serviceInstanceFriendlyName);
						return;
					}
				}
				else
				{
					ULS.SendTraceTag(4487197U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Not calling SPServiceInstance.Provision for instance {0}, service {1} because we were told not to provision", new object[] { serviceInstanceInternalName, serviceInternalName });
				}
			});
			ULS.SendTraceTag(4487198U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "ServicesTask.InstallServiceInstanceInConfigDB");
			return sharepointServiceInstance;
		}

		// Token: 0x06006768 RID: 26472 RVA: 0x0030BCC8 File Offset: 0x00309EC8
		private object InvokeServiceConstructor(string serviceRegistryKeyName, string solutionIdRegistryName, string serviceNameRegistryName, Type[] constructorSignature, object[] constructorParameters)
		{
			ULS.SendTraceTag(4487199U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Enter SPServiceFactory.InvokeServiceConstructor");
			string text = null;
			string text2 = null;
			Guid empty = Guid.Empty;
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
			this.GetServiceInfoFromRegistry(serviceRegistryKeyName, serviceNameRegistryName, out text2, out empty, out text);
			if (!empty.Equals(Guid.Empty) && !PSConfigHelper.ComponentsToRegisterList.Contains(empty))
			{
				ULS.SendTraceTag(4487203U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping object instance specified under registry key {0} because Solution Id {1} is not contained in the list of components to be registered", new object[] { serviceRegistryKeyName, empty });
				return null;
			}
			constructorParameters[0] = text;
			object obj = SPServiceFactory.InvokeConstructor(text2, constructorSignature, constructorParameters);
			ULS.SendTraceTag(4487238U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully called the constructor for {0}", new object[] { text2 });
			ULS.SendTraceTag(4487239U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Leave SPServiceFactory.InvokeServiceConstructor");
			return obj;
		}

		// Token: 0x06006769 RID: 26473 RVA: 0x0030BE0C File Offset: 0x0030A00C
		public static object InvokeConstructor(string assemblyQualifiedName, Type[] constructorSignature, object[] constructorParameters)
		{
			if (assemblyQualifiedName == null || assemblyQualifiedName.Length == 0)
			{
				throw new ArgumentNullException("assemblyQualifiedName");
			}
			ULS.SendTraceTag(4487240U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Trying to get the type for assembly {0}", new object[] { assemblyQualifiedName });
			Type type = Type.GetType(assemblyQualifiedName, true, true);
			ULS.SendTraceTag(4487241U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Type for assembly {0} is {1}.  Now, calling the constructor...", new object[]
			{
				assemblyQualifiedName,
				type.ToString()
			});
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, constructorSignature, null);
			if (null == constructor)
			{
				ULS.SendTraceTag(4487242U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The constructor for {0} cannot be found", new object[] { type.AssemblyQualifiedName });
				throw new NotImplementedException();
			}
			object obj = constructor.Invoke(constructorParameters);
			if (obj == null)
			{
				ULS.SendTraceTag(4487243U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The constructor for {0} failed to return a new instance of the object", new object[] { type.AssemblyQualifiedName });
				throw new InvalidDataException();
			}
			ULS.SendTraceTag(4487244U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully invoked the constructor for assembly {0}.  Object returned is {1}", new object[]
			{
				assemblyQualifiedName,
				obj.ToString()
			});
			if (!obj.GetType().Equals(type))
			{
				ULS.SendTraceTag(4487245U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The type returned by invoking the constructor is not {0}", new object[] { type.AssemblyQualifiedName });
				throw new InvalidCastException();
			}
			return obj;
		}

		// Token: 0x0600676A RID: 26474 RVA: 0x0030BF80 File Offset: 0x0030A180
		private string[] GetServiceNamesFromRegistry()
		{
			string[] array = new string[0];
			string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS" + "\\" + "Services";
			ULS.SendTraceTag(4543068U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Services registry key is {0}", new object[] { text });
			ULS.SendTraceTag(4543069U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Trying to find registry key path {0} and its sub keys", new object[] { text });
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text))
			{
				if (registryKey == null)
				{
					string @string = SPResource.GetString("RegistryKeyFailedToAccess", new object[] { "HKLM\\" + text });
					ULS.SendTraceTag(4543070U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, @string);
					throw new DirectoryNotFoundException(@string);
				}
				if (registryKey.SubKeyCount == 0)
				{
					ULS.SendTraceTag(4543071U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Found registry key {0}, but the SubKeyCount is zero", new object[] { registryKey.Name });
				}
				else
				{
					array = registryKey.GetSubKeyNames();
				}
				ULS.SendTraceTag(4543072U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found {0} SPService(s) under {1}", new object[] { array.Length, text });
			}
			return array;
		}

		// Token: 0x0600676B RID: 26475 RVA: 0x0030C0C8 File Offset: 0x0030A2C8
		private void GetServiceInfoFromRegistry(string serviceRegistryKeyName, string serviceNameRegistryName, out string assemblyQualifiedName, out Guid solutionId, out string serviceName)
		{
			assemblyQualifiedName = null;
			solutionId = Guid.Empty;
			serviceName = null;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(serviceRegistryKeyName))
			{
				if (registryKey == null)
				{
					string @string = SPResource.GetString("RegistryKeyFailedToAccess", new object[] { "HKLM\\" + serviceRegistryKeyName });
					ULS.SendTraceTag(4543073U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, @string);
					throw new DirectoryNotFoundException(@string);
				}
				assemblyQualifiedName = (string)registryKey.GetValue("AssemblyQualifiedName");
				if (string.IsNullOrEmpty(assemblyQualifiedName))
				{
					string string2 = SPResource.GetString("RegistryKeyFailedToAccess", new object[] { "HKLM\\" + serviceRegistryKeyName + "\\AssemblyQualifiedName" });
					ULS.SendTraceTag(4543074U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string2);
					throw new DirectoryNotFoundException(string2);
				}
				ULS.SendTraceTag(4543075U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Retrieved the assembly qualified name {0} from {1}\\{2}", new object[] { assemblyQualifiedName, serviceRegistryKeyName, "AssemblyQualifiedName" });
				string text = (string)registryKey.GetValue("SolutionId");
				try
				{
					if (!string.IsNullOrEmpty(text))
					{
						solutionId = new Guid(text);
					}
				}
				catch (FormatException ex)
				{
					ULS.SendExceptionTag(4487202U, ULSCat.msoulscat_WSS_General, ex, "Solution id '{0}' from '{1}' is not a valid GUID.", new object[] { solutionId, "SolutionId" });
					throw;
				}
				ULS.SendTraceTag(4543104U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Getting the {0} registry value from under {1}", new object[] { "ServiceName", serviceRegistryKeyName });
				serviceName = (string)registryKey.GetValue(serviceNameRegistryName);
				if (!string.IsNullOrEmpty(serviceName))
				{
					ULS.SendTraceTag(4543105U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Retrieved the service name {0} from {1}\\{2}", new object[] { serviceName, serviceRegistryKeyName, serviceNameRegistryName });
				}
				else
				{
					serviceName = string.Empty;
					ULS.SendTraceTag(4543106U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No {0} for {1} in the registry", new object[] { serviceNameRegistryName, serviceRegistryKeyName });
				}
			}
		}
	}
}

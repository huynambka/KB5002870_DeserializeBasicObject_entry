using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009BD RID: 2493
	internal sealed class SPServerRoleManager
	{
		// Token: 0x06006731 RID: 26417 RVA: 0x00309094 File Offset: 0x00307294
		internal SPServerRoleManager(SPServer server)
		{
			if (null == server)
			{
				throw new ArgumentNullException("server");
			}
			if (!SPServer.IsLocalAddress(server.Address, true))
			{
				ULS.SendTraceTag(7746133U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The server '{0}' is not the local server.", new object[] { server.Address });
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleManager_ErrorNonLocalServer", new object[0]), "server");
			}
			this.m_Server = server;
		}

		// Token: 0x06006732 RID: 26418 RVA: 0x00309117 File Offset: 0x00307317
		internal static bool IsMinRoleFeatureEnabled()
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OnPremiseMinRole);
		}

		// Token: 0x06006733 RID: 26419 RVA: 0x00309124 File Offset: 0x00307324
		internal static string GetServerRoleName(SPServerRole role)
		{
			switch (role)
			{
			case SPServerRole.Invalid:
				return SPResource.GetString("ServerRole_Invalid", new object[0]);
			case SPServerRole.WebFrontEnd:
				return SPResource.GetString("ServerRole_WebFrontEnd", new object[0]);
			case SPServerRole.Application:
				return SPResource.GetString("ServerRole_Application", new object[0]);
			case SPServerRole.SingleServer:
				return SPResource.GetString("ServerRole_SingleServer", new object[0]);
			case SPServerRole.SingleServerFarm:
				return SPResource.GetString("ServerRole_SingleServerFarm", new object[0]);
			case SPServerRole.DistributedCache:
				return SPResource.GetString("ServerRole_DistributedCache", new object[0]);
			case SPServerRole.Search:
				return SPResource.GetString("ServerRole_Search", new object[0]);
			case SPServerRole.Custom:
				return SPResource.GetString("ServerRole_Custom", new object[0]);
			case SPServerRole.ApplicationWithSearch:
				return SPResource.GetString("ServerRole_ApplicationWithSearch", new object[0]);
			case SPServerRole.WebFrontEndWithDistributedCache:
				return SPResource.GetString("ServerRole_WebFrontEndWithDistributedCache", new object[0]);
			}
			return string.Empty;
		}

		// Token: 0x17001D53 RID: 7507
		// (get) Token: 0x06006734 RID: 26420 RVA: 0x00309219 File Offset: 0x00307419
		internal static SPServerRoleManager LocalOrThrow
		{
			get
			{
				return new SPServerRoleManager(SPServer.LocalOrThrow);
			}
		}

		// Token: 0x06006735 RID: 26421 RVA: 0x003092F8 File Offset: 0x003074F8
		internal void EnsureServerRole(SPServerRole serverRole, bool forceUpdate)
		{
			SPServerRoleManager.ValidateServerRole(new SPServerRole?(serverRole));
			this.m_Server.RunWithConcurrencyRetries(delegate
			{
				if (this.m_Server.Role != serverRole)
				{
					this.m_Server.SetServerRoleInternal(serverRole);
					ULS.SendTraceTag(7746134U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting server role to " + this.m_Server.Role.ToString());
					this.m_Server.Update();
					return;
				}
				if (forceUpdate)
				{
					ULS.SendTraceTag(7746135U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Force updating the server.");
					this.m_Server.Update();
					return;
				}
				ULS.SendTraceTag(7746136U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Skip updating the server since there is no change.");
			});
		}

		// Token: 0x06006736 RID: 26422 RVA: 0x00309347 File Offset: 0x00307547
		internal static bool IsManagedRole(SPServerRole role)
		{
			return SPServerRole.Application == role || SPServerRole.WebFrontEnd == role || SPServerRole.DistributedCache == role || SPServerRole.Search == role || SPServerRole.WebFrontEndWithDistributedCache == role || SPServerRole.ApplicationWithSearch == role || SPServerRole.SingleServerFarm == role;
		}

		// Token: 0x06006737 RID: 26423 RVA: 0x00309369 File Offset: 0x00307569
		internal static bool IsManagedService(SPServiceInstance instance)
		{
			return SPServerRoleManager.IsManagedService(instance.Service);
		}

		// Token: 0x06006738 RID: 26424 RVA: 0x00309376 File Offset: 0x00307576
		internal static bool IsManagedService(SPService service)
		{
			return !(service is SPDatabaseService) && !(service.Name == SPConstants.VssWriterServiceName) && !(service.Name == SPConstants.AdminObjectName);
		}

		// Token: 0x06006739 RID: 26425 RVA: 0x003093A7 File Offset: 0x003075A7
		internal bool ConfigureServer()
		{
			return this.ConfigureServer(true);
		}

		// Token: 0x0600673A RID: 26426 RVA: 0x003093B0 File Offset: 0x003075B0
		internal bool ConfigureServer(bool throwOnFailure)
		{
			bool flag = true;
			if (SPServerRoleManager.IsManagedRole(this.m_Server.Role))
			{
				foreach (SPServiceInstance spserviceInstance in this.m_Server.ServiceInstances)
				{
					try
					{
						this.ConfigureServiceInstance(spserviceInstance);
					}
					catch (Exception ex)
					{
						flag = false;
						if (throwOnFailure)
						{
							throw;
						}
						ULS.SendTraceTag(7946560U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to configure service instance {0} [{1}].  Exception: {2}", new object[]
						{
							spserviceInstance.TypeName,
							spserviceInstance.Id,
							ex.ToString()
						});
					}
				}
				SPTimerServiceInstance value = this.m_Server.ServiceInstances.GetValue<SPTimerServiceInstance>();
				if (value != null)
				{
					try
					{
						this.ConfigureTimerServiceInstance(value);
						return flag;
					}
					catch (Exception ex2)
					{
						flag = false;
						if (throwOnFailure)
						{
							throw;
						}
						ULS.SendTraceTag(7946561U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to configure Timer service.  Exception: {0}", new object[] { ex2.ToString() });
						return flag;
					}
				}
				ULS.SendTraceTag(7746137U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The service instance '{0}' is missing on the server '{1}'.", new object[]
				{
					"WssTimerServiceInstanceTypeName",
					this.m_Server.Address
				});
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_MissingServiceInstanceOnServer", new object[]
				{
					"WssTimerServiceInstanceTypeName",
					this.m_Server.Address
				}));
			}
			return flag;
		}

		// Token: 0x0600673B RID: 26427 RVA: 0x00309554 File Offset: 0x00307754
		internal static void ValidateServerRole(SPServerRole? serverRole)
		{
			if (serverRole == SPServerRole.Invalid || (SPServerRoleManager.IsMinRoleFeatureEnabled() && SPServerRole.SingleServer == serverRole))
			{
				ULS.SendTraceTag(7746138U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The server role '{0}' is not supported.", new object[] { serverRole });
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_UnsupportedRole", new object[] { serverRole }));
			}
		}

		// Token: 0x0600673C RID: 26428 RVA: 0x003095E4 File Offset: 0x003077E4
		internal static void ConfigureServiceInstancesOnFarm(SPService service, bool touchAllServers)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			try
			{
				foreach (SPServiceInstance spserviceInstance in service.Instances)
				{
					if (SPServerRoleManager.IsCompliantWithMinRole(spserviceInstance) == false && (touchAllServers || spserviceInstance.ShouldProvisionInternal(spserviceInstance.Server.Role)))
					{
						SPServerRoleManager.ConfigureServiceInstanceOnServer(spserviceInstance.Server, service);
					}
				}
			}
			catch (SecurityException ex)
			{
				ULS.SendExceptionTag(9183519U, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to configure {0} on farm.", new object[] { (service == null) ? "all services" : ("service '" + service.TypeName + "'") });
				throw ex;
			}
		}

		// Token: 0x0600673D RID: 26429 RVA: 0x003096D8 File Offset: 0x003078D8
		internal static bool ConfigureAllServiceInstancesOnServer(SPServer server, TimeSpan timeout)
		{
			if (null == server)
			{
				throw new ArgumentNullException("server");
			}
			bool flag = false;
			SPServiceAutoProvisionJobDefinition spserviceAutoProvisionJobDefinition;
			try
			{
				flag = SPServerRoleManager.ConfigureServiceInstanceOnServer(server, null, out spserviceAutoProvisionJobDefinition);
			}
			catch (SecurityException ex)
			{
				ULS.SendExceptionTag(9183520U, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to schedule all services on server '{1}'.", new object[] { server.Name });
				spserviceAutoProvisionJobDefinition = null;
				flag = false;
			}
			if (!flag)
			{
				ULS.SendTraceTag(8201545U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to schedule the service auto provision job for server {0}.", new object[] { server.Address });
				return false;
			}
			if (null == spserviceAutoProvisionJobDefinition)
			{
				ULS.SendTraceTag(8201546U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "No service auto provision job is necessary for server {0}.", new object[] { server.Address });
				return true;
			}
			SPTimerJobAsyncResult sptimerJobAsyncResult = SPTimerJobAsyncResult.Create(spserviceAutoProvisionJobDefinition, timeout, null, null);
			bool flag2;
			try
			{
				sptimerJobAsyncResult.End();
				ULS.SendTraceTag(8201547U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The service auto provision job on server {0} has finished successfully.", new object[] { server.Address });
				flag2 = true;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8201548U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The service auto provision job on server {0} has failed. Error: {1}", new object[] { server.Address, ex2 });
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0600673E RID: 26430 RVA: 0x00309830 File Offset: 0x00307A30
		internal static void ConfigureServiceInstanceOnServer(SPServer server, SPService service)
		{
			if (null == server)
			{
				throw new ArgumentNullException("server");
			}
			if (null == service)
			{
				throw new ArgumentNullException("service");
			}
			try
			{
				SPServiceAutoProvisionJobDefinition spserviceAutoProvisionJobDefinition;
				SPServerRoleManager.ConfigureServiceInstanceOnServer(server, service, out spserviceAutoProvisionJobDefinition);
			}
			catch (SecurityException ex)
			{
				ULS.SendExceptionTag(9183521U, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to configure {0} on server '{1}'.", new object[]
				{
					(service == null) ? "all services" : ("service '" + service.TypeName + "'"),
					server.Name
				});
				throw ex;
			}
		}

		// Token: 0x0600673F RID: 26431 RVA: 0x003098D4 File Offset: 0x00307AD4
		internal static bool? IsCompliantWithMinRole(SPServiceInstance instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			if (!SPServerRoleManager.IsManagedRole(instance.Server.Role) || !SPServerRoleManager.IsManagedService(instance))
			{
				return null;
			}
			SPService spservice = (SPService)SPFarm.Local.GetObject(instance.Service.Id);
			bool flag = instance.ShouldProvisionInternal(instance.Server.Role) && spservice.AutoProvision;
			switch (instance.Status)
			{
			case SPObjectStatus.Online:
			case SPObjectStatus.Provisioning:
				return new bool?(flag);
			case SPObjectStatus.Disabled:
			case SPObjectStatus.Unprovisioning:
				return new bool?(!flag);
			}
			return null;
		}

		// Token: 0x06006740 RID: 26432 RVA: 0x00309990 File Offset: 0x00307B90
		internal void ConfigureServiceInstance(SPServiceInstance serviceInstance)
		{
			if (serviceInstance == null)
			{
				throw new ArgumentNullException("serviceInstance");
			}
			if (SPServerRoleManager.IsCompliantWithMinRole(serviceInstance) != false)
			{
				ULS.SendTraceTag(8185563U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping configuring service instance '{0}' on server '{1}', since it is already compliant with MinRole.", new object[]
				{
					serviceInstance.TypeName,
					this.m_Server.Name
				});
				return;
			}
			SPService spservice = (SPService)SPFarm.Local.GetObject(serviceInstance.Service.Id);
			if (spservice.AutoProvision && serviceInstance.ShouldProvisionInternal(this.m_Server.Role))
			{
				ULS.SendTraceTag(8185564U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning service instance '{0}' on server '{1}'.", new object[]
				{
					serviceInstance.TypeName,
					this.m_Server.Name
				});
				this.ProvisionServiceInstance(serviceInstance);
				return;
			}
			if (!spservice.AutoProvision)
			{
				ULS.SendTraceTag(8185565U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning service instance '{0}' on server '{1}', because the service is not enabled on farm level.", new object[]
				{
					serviceInstance.TypeName,
					this.m_Server.Name
				});
			}
			else
			{
				ULS.SendTraceTag(8185566U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning service instance '{0}' on server '{1}', because the service instance is not in compliance with the server's role.", new object[]
				{
					serviceInstance.TypeName,
					this.m_Server.Name
				});
			}
			this.UnprovisionServiceInstance(serviceInstance);
		}

		// Token: 0x06006741 RID: 26433 RVA: 0x00309AFC File Offset: 0x00307CFC
		internal static bool? IsServerCompliantWithRole(SPServer server)
		{
			if (!SPServerRoleManager.IsMinRoleFeatureEnabled())
			{
				ULS.SendTraceTag(8778208U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "MinRole is not available in this farm.  Skipping server role compliance check.");
				return null;
			}
			if (!SPServerRoleManager.IsManagedRole(server.Role))
			{
				ULS.SendTraceTag(8778209U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The role assigned to this server is '{0}', which is not managed by MinRole. Skipping server role compliance check.", new object[] { server.Role });
				return null;
			}
			SPTimerServiceInstance value = server.ServiceInstances.GetValue<SPTimerServiceInstance>();
			if (value == null)
			{
				return new bool?(false);
			}
			if (!SPServerRoleManager.IsTimerServiceInstanceCompliantWithRole(value))
			{
				return new bool?(false);
			}
			bool flag = false;
			foreach (SPServiceInstance spserviceInstance in server.ServiceInstances)
			{
				ULS.SendTraceTag(8778210U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Checking service instance: {0}, Full name: {1}, Instance: {2}, ID: {3}, System service: {4}, Status: {5}, Service instance compatible with this role: {6}, Service enabled in this farm: {7}", new object[]
				{
					spserviceInstance.TypeName,
					spserviceInstance.GetType().FullName,
					spserviceInstance.Instance,
					spserviceInstance.Id,
					spserviceInstance.SystemService,
					spserviceInstance.Status,
					spserviceInstance.ShouldProvisionInternal(server.Role),
					spserviceInstance.Service.AutoProvision
				});
				if (!SPServerRoleManager.IsManagedService(spserviceInstance))
				{
					ULS.SendTraceTag(9000776U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Skip checking the service instance {0} [{1}] since it is not managed by MinRole.", new object[] { spserviceInstance.TypeName, spserviceInstance.Id });
				}
				else
				{
					SPService spservice = (SPService)SPFarm.Local.GetObject(spserviceInstance.Service.Id);
					bool? flag2 = SPServerRoleManager.IsCompliantWithMinRole(spserviceInstance);
					if (flag2 == false)
					{
						ULS.SendTraceTag(8778211U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Service instance {0} [{1}] is not compliant with server role {2} on server {3}.  System service: {4}, Service instance status: {5}, Service instance compatible with this role: {6}, Service enabled in this farm: {7}", new object[]
						{
							spserviceInstance.TypeName,
							spserviceInstance.Id,
							server.Role,
							server.Name,
							spserviceInstance.SystemService,
							spserviceInstance.Status,
							spserviceInstance.ShouldProvisionInternal(server.Role),
							spserviceInstance.Service.AutoProvision
						});
						return new bool?(false);
					}
					if (flag2 == null)
					{
						ULS.SendTraceTag(8915104U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The status of the service instance {0} [{1}] can't be determined", new object[] { spserviceInstance.TypeName, spserviceInstance.Id });
						flag = true;
					}
				}
			}
			if (flag)
			{
				return null;
			}
			return new bool?(true);
		}

		// Token: 0x06006742 RID: 26434 RVA: 0x0030A000 File Offset: 0x00308200
		internal void ProvisionServiceInstance(SPServiceInstance serviceInstance)
		{
			this.ConfigureServiceInstanceInternal(serviceInstance, delegate
			{
				ULS.SendTraceTag(8753507U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Provisioning service instance '{0}' on server '{1}'.", new object[]
				{
					serviceInstance.TypeName,
					this.m_Server.Name
				});
				SPService spservice = (SPService)SPFarm.Local.GetObject(serviceInstance.Service.Id);
				if (!spservice.AutoProvision)
				{
					ULS.SendTraceTag(8185567U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping provisioning service instance '{0}' on server '{1}', because the service is not enabled on farm level.", new object[]
					{
						serviceInstance.TypeName,
						this.m_Server.Name
					});
					return;
				}
				if (!serviceInstance.ShouldProvisionInternal(this.m_Server.Role))
				{
					ULS.SendTraceTag(8185568U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping provisioning service instance '{0}' on server '{1}', because the service instance is not compatible with the server's role.", new object[]
					{
						serviceInstance.TypeName,
						this.m_Server.Name
					});
					return;
				}
				if (SPObjectStatus.Disabled == serviceInstance.Status)
				{
					serviceInstance.Provision();
					ULS.SendTraceTag(8753536U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully provisioned service instance '{0}'.", new object[] { serviceInstance.TypeName });
					return;
				}
				if (serviceInstance.Status == SPObjectStatus.Online || SPObjectStatus.Provisioning == serviceInstance.Status)
				{
					ULS.SendTraceTag(7746139U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Service instance '{0}' is online or being provisioned. Skip provisioning.", new object[] { serviceInstance.TypeName });
					return;
				}
				ULS.SendTraceTag(7746140U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot provision the service instance '{0}' because its current status is '{1}'", new object[] { serviceInstance.TypeName, serviceInstance.Status });
			});
		}

		// Token: 0x06006743 RID: 26435 RVA: 0x0030A1EC File Offset: 0x003083EC
		internal void UnprovisionServiceInstance(SPServiceInstance serviceInstance)
		{
			this.ConfigureServiceInstanceInternal(serviceInstance, delegate
			{
				ULS.SendTraceTag(8753537U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Unprovisioning service instance '{0}' on server '{1}'.", new object[]
				{
					serviceInstance.TypeName,
					this.m_Server.Name
				});
				SPService spservice = (SPService)SPFarm.Local.GetObject(serviceInstance.Service.Id);
				if (spservice.AutoProvision && serviceInstance.ShouldProvisionInternal(this.m_Server.Role))
				{
					ULS.SendTraceTag(8185569U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping unprovisioning service instance '{0}' on server '{1}', because the service is enabled on farm level and it is compatible to the server's role.", new object[]
					{
						serviceInstance.TypeName,
						this.m_Server.Name
					});
					return;
				}
				if (serviceInstance.Status == SPObjectStatus.Online)
				{
					serviceInstance.Unprovision();
					ULS.SendTraceTag(8753538U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned service instance '{0}'.", new object[] { serviceInstance.TypeName });
					return;
				}
				if (SPObjectStatus.Disabled == serviceInstance.Status || SPObjectStatus.Unprovisioning == serviceInstance.Status)
				{
					ULS.SendTraceTag(7746141U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Service instance '{0}' is disabled or being un-provisioned. Skip un-provisioning.", new object[] { serviceInstance.TypeName });
					return;
				}
				ULS.SendTraceTag(7746142U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot unprovision the service instance '{0}' because its current status is '{1}'", new object[] { serviceInstance.TypeName, serviceInstance.Status });
			});
		}

		// Token: 0x06006744 RID: 26436 RVA: 0x0030A228 File Offset: 0x00308428
		internal static bool IsTimerServiceInstanceCompliantWithRole(SPTimerServiceInstance timerServiceInstance)
		{
			bool flag;
			bool flag2;
			SPServerRoleManager.GetTimerJobConfiguration(timerServiceInstance.Server.Role, out flag, out flag2);
			if (timerServiceInstance.AllowContentDatabaseJobs != flag || timerServiceInstance.AllowServiceJobs != flag2)
			{
				ULS.SendTraceTag(7946562U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Timer service jobs configuration is not compliant with server role {0} on server {1}. Current AllowContentDatabaseJobs: {2}, Exepected AllowContentDatabaseJobs: {3}, Current AllowServiceJobs: {4}, Expected AllowServiceJobs: {5}", new object[]
				{
					timerServiceInstance.Server.Role,
					timerServiceInstance.Server.Name,
					timerServiceInstance.AllowContentDatabaseJobs,
					flag,
					timerServiceInstance.AllowServiceJobs,
					flag2
				});
				return false;
			}
			return true;
		}

		// Token: 0x06006745 RID: 26437 RVA: 0x0030A2CC File Offset: 0x003084CC
		internal static void GetTimerJobConfiguration(SPServerRole serverRole, out bool allowContentDatabaseJob, out bool allowServiceJob)
		{
			if (serverRole == SPServerRole.WebFrontEnd || serverRole == SPServerRole.DistributedCache || serverRole == SPServerRole.WebFrontEndWithDistributedCache)
			{
				allowContentDatabaseJob = false;
				allowServiceJob = false;
				return;
			}
			allowContentDatabaseJob = true;
			allowServiceJob = true;
		}

		// Token: 0x06006746 RID: 26438 RVA: 0x0030A2F8 File Offset: 0x003084F8
		internal static bool DoesServiceSupportServiceApplications(SPService service)
		{
			IServiceAdministration serviceAdministration = service as IServiceAdministration;
			if (serviceAdministration != null)
			{
				Type[] applicationTypes = serviceAdministration.GetApplicationTypes();
				if (applicationTypes.Length > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006747 RID: 26439 RVA: 0x0030A320 File Offset: 0x00308520
		internal static bool? IsServiceCompliantWithMinRole(SPService service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			if (!SPServerRoleManager.IsManagedService(service))
			{
				return null;
			}
			using (IEnumerator<SPServiceInstance> enumerator = service.Instances.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (SPServerRoleManager.IsCompliantWithMinRole(enumerator.Current) == false)
					{
						return new bool?(false);
					}
				}
			}
			return new bool?(true);
		}

		// Token: 0x06006748 RID: 26440 RVA: 0x0030A3D8 File Offset: 0x003085D8
		internal static IEnumerable<SPService> GetProcessingServices()
		{
			return from SPServiceAutoProvisionJobDefinition autoProvisionJobDefinition in SPFarm.LocalOrThrow.TimerService.JobDefinitions.Where<SPJobDefinition>((SPJobDefinition jobDefinition) => jobDefinition is SPServiceAutoProvisionJobDefinition)
				select autoProvisionJobDefinition.TargetService into service
				where service != null
				select service;
		}

		// Token: 0x06006749 RID: 26441 RVA: 0x0030A464 File Offset: 0x00308664
		private void ConfigureServiceInstanceInternal(SPServiceInstance serviceInstance, Action configureAction)
		{
			if (serviceInstance == null)
			{
				throw new ArgumentNullException("serviceInstance");
			}
			if (serviceInstance.Server != this.m_Server)
			{
				ULS.SendTraceTag(9000777U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The service instance '{0}' is not owned by the local server.", new object[] { serviceInstance.Id });
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleManager_ErrorNonLocalServiceInstance", new object[0]));
			}
			if (!SPServerRoleManager.IsManagedService(serviceInstance))
			{
				ULS.SendTraceTag(9000778U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skip configuring service instance '{0}' since it isn't managed by MinRole.", new object[] { serviceInstance.TypeName });
				return;
			}
			configureAction();
		}

		// Token: 0x0600674A RID: 26442 RVA: 0x0030A518 File Offset: 0x00308718
		private void ConfigureTimerServiceInstance(SPTimerServiceInstance timerServiceInstance)
		{
			bool flag;
			bool flag2;
			SPServerRoleManager.GetTimerJobConfiguration(this.m_Server.Role, out flag, out flag2);
			timerServiceInstance.AllowContentDatabaseJobs = flag;
			timerServiceInstance.AllowServiceJobs = flag2;
			timerServiceInstance.Update();
		}

		// Token: 0x0600674B RID: 26443 RVA: 0x0030A550 File Offset: 0x00308750
		private static bool ConfigureServiceInstanceOnServer(SPServer server, SPService service, out SPServiceAutoProvisionJobDefinition jobDefinition)
		{
			jobDefinition = null;
			bool flag2;
			try
			{
				bool flag = false;
				if (null == service)
				{
					flag = SPServerRoleManager.IsServerCompliantWithRole(server) == false;
				}
				else
				{
					foreach (SPServiceInstance spserviceInstance in server.ServiceInstances)
					{
						if (service == spserviceInstance.Service && SPServerRoleManager.IsCompliantWithMinRole(spserviceInstance) == false)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(8185560U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skip configuring '{0}' on server '{1}'. Everything is already in order.", new object[]
					{
						(service == null) ? "all services" : service.TypeName,
						server.Name
					});
					flag2 = true;
				}
				else
				{
					ULS.SendTraceTag(8185561U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scheduling service autoprovision job for '{0}' on server '{1}'.", new object[]
					{
						(service == null) ? "all services" : service.TypeName,
						server.Name
					});
					jobDefinition = new SPServiceAutoProvisionJobDefinition(server, service);
					SPTimerJobUtility.ScheduleOneTimeJob(jobDefinition);
					flag2 = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(8185562U, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to schedule server role job for '{0}' on server '{1}'", new object[]
				{
					(service == null) ? "all services" : service.TypeName,
					server.Name
				});
				if (ex is SecurityException)
				{
					throw ex;
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x04003D7A RID: 15738
		private readonly SPServer m_Server;
	}
}

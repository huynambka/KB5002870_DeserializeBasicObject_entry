using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPServerRoleManager
{
	private readonly SPServer m_Server;

	internal static SPServerRoleManager LocalOrThrow => new SPServerRoleManager(SPServer.LocalOrThrow);

	internal SPServerRoleManager(SPServer server)
	{
		if (null == server)
		{
			throw new ArgumentNullException("server");
		}
		if (!SPServer.IsLocalAddress(server.Address))
		{
			ULS.SendTraceTag(7746133u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The server '{0}' is not the local server.", server.Address);
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleManager_ErrorNonLocalServer"), "server");
		}
		m_Server = server;
	}

	internal static bool IsMinRoleFeatureEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OnPremiseMinRole);
	}

	internal static string GetServerRoleName(SPServerRole role)
	{
		return role switch
		{
			SPServerRole.Application => SPResource.GetString("ServerRole_Application"), 
			SPServerRole.DistributedCache => SPResource.GetString("ServerRole_DistributedCache"), 
			SPServerRole.Invalid => SPResource.GetString("ServerRole_Invalid"), 
			SPServerRole.Search => SPResource.GetString("ServerRole_Search"), 
			SPServerRole.SingleServer => SPResource.GetString("ServerRole_SingleServer"), 
			SPServerRole.SingleServerFarm => SPResource.GetString("ServerRole_SingleServerFarm"), 
			SPServerRole.Custom => SPResource.GetString("ServerRole_Custom"), 
			SPServerRole.WebFrontEnd => SPResource.GetString("ServerRole_WebFrontEnd"), 
			SPServerRole.ApplicationWithSearch => SPResource.GetString("ServerRole_ApplicationWithSearch"), 
			SPServerRole.WebFrontEndWithDistributedCache => SPResource.GetString("ServerRole_WebFrontEndWithDistributedCache"), 
			_ => string.Empty, 
		};
	}

	internal void EnsureServerRole(SPServerRole serverRole, bool forceUpdate)
	{
		ValidateServerRole(serverRole);
		m_Server.RunWithConcurrencyRetries(delegate
		{
			if (m_Server.Role != serverRole)
			{
				m_Server.SetServerRoleInternal(serverRole);
				ULS.SendTraceTag(7746134u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting server role to " + m_Server.Role);
				m_Server.Update();
			}
			else if (forceUpdate)
			{
				ULS.SendTraceTag(7746135u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Force updating the server.");
				m_Server.Update();
			}
			else
			{
				ULS.SendTraceTag(7746136u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Skip updating the server since there is no change.");
			}
		});
	}

	internal static bool IsManagedRole(SPServerRole role)
	{
		if (SPServerRole.Application != role && SPServerRole.WebFrontEnd != role && SPServerRole.DistributedCache != role && SPServerRole.Search != role && SPServerRole.WebFrontEndWithDistributedCache != role && SPServerRole.ApplicationWithSearch != role)
		{
			return SPServerRole.SingleServerFarm == role;
		}
		return true;
	}

	internal static bool IsManagedService(SPServiceInstance instance)
	{
		return IsManagedService(instance.Service);
	}

	internal static bool IsManagedService(SPService service)
	{
		if (!(service is SPDatabaseService) && !(service.Name == SPConstants.VssWriterServiceName))
		{
			return !(service.Name == SPConstants.AdminObjectName);
		}
		return false;
	}

	internal bool ConfigureServer()
	{
		return ConfigureServer(throwOnFailure: true);
	}

	internal bool ConfigureServer(bool throwOnFailure)
	{
		bool result = true;
		if (IsManagedRole(m_Server.Role))
		{
			foreach (SPServiceInstance serviceInstance in m_Server.ServiceInstances)
			{
				try
				{
					ConfigureServiceInstance(serviceInstance);
				}
				catch (Exception ex)
				{
					result = false;
					if (throwOnFailure)
					{
						throw;
					}
					ULS.SendTraceTag(7946560u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to configure service instance {0} [{1}].  Exception: {2}", serviceInstance.TypeName, serviceInstance.Id, ex.ToString());
				}
			}
			SPTimerServiceInstance value = m_Server.ServiceInstances.GetValue<SPTimerServiceInstance>();
			if (!(value != null))
			{
				ULS.SendTraceTag(7746137u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The service instance '{0}' is missing on the server '{1}'.", "WssTimerServiceInstanceTypeName", m_Server.Address);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_MissingServiceInstanceOnServer", "WssTimerServiceInstanceTypeName", m_Server.Address));
			}
			try
			{
				ConfigureTimerServiceInstance(value);
			}
			catch (Exception ex2)
			{
				result = false;
				if (throwOnFailure)
				{
					throw;
				}
				ULS.SendTraceTag(7946561u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Failed to configure Timer service.  Exception: {0}", ex2.ToString());
			}
		}
		return result;
	}

	internal static void ValidateServerRole(SPServerRole? serverRole)
	{
		SPServerRole? sPServerRole = serverRole;
		if ((sPServerRole.GetValueOrDefault() == SPServerRole.Invalid && sPServerRole.HasValue) || (IsMinRoleFeatureEnabled() && SPServerRole.SingleServer == serverRole))
		{
			ULS.SendTraceTag(7746138u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The server role '{0}' is not supported.", serverRole);
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRole_UnsupportedRole", serverRole));
		}
	}

	internal static void ConfigureServiceInstancesOnFarm(SPService service, bool touchAllServers)
	{
		if (service == null)
		{
			throw new ArgumentNullException("service");
		}
		try
		{
			foreach (SPServiceInstance instance in service.Instances)
			{
				bool? flag = IsCompliantWithMinRole(instance);
				if (flag != true && flag.HasValue && (touchAllServers || instance.ShouldProvisionInternal(instance.Server.Role)))
				{
					ConfigureServiceInstanceOnServer(instance.Server, service);
				}
			}
		}
		catch (SecurityException ex)
		{
			ULS.SendExceptionTag(9183519u, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to configure {0} on farm.", (service == null) ? "all services" : ("service '" + service.TypeName + "'"));
			throw ex;
		}
	}

	internal static bool ConfigureAllServiceInstancesOnServer(SPServer server, TimeSpan timeout)
	{
		if (null == server)
		{
			throw new ArgumentNullException("server");
		}
		bool flag = false;
		SPServiceAutoProvisionJobDefinition jobDefinition;
		try
		{
			flag = ConfigureServiceInstanceOnServer(server, null, out jobDefinition);
		}
		catch (SecurityException ex)
		{
			ULS.SendExceptionTag(9183520u, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to schedule all services on server '{1}'.", server.Name);
			jobDefinition = null;
			flag = false;
		}
		if (!flag)
		{
			ULS.SendTraceTag(8201545u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to schedule the service auto provision job for server {0}.", server.Address);
			return false;
		}
		if (null == jobDefinition)
		{
			ULS.SendTraceTag(8201546u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "No service auto provision job is necessary for server {0}.", server.Address);
			return true;
		}
		SPTimerJobAsyncResult sPTimerJobAsyncResult = SPTimerJobAsyncResult.Create(jobDefinition, timeout, null, null);
		try
		{
			sPTimerJobAsyncResult.End();
			ULS.SendTraceTag(8201547u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The service auto provision job on server {0} has finished successfully.", server.Address);
			return true;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8201548u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The service auto provision job on server {0} has failed. Error: {1}", server.Address, ex2);
			return false;
		}
	}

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
			ConfigureServiceInstanceOnServer(server, service, out var _);
		}
		catch (SecurityException ex)
		{
			ULS.SendExceptionTag(9183521u, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to configure {0} on server '{1}'.", (service == null) ? "all services" : ("service '" + service.TypeName + "'"), server.Name);
			throw ex;
		}
	}

	internal static bool? IsCompliantWithMinRole(SPServiceInstance instance)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		if (!IsManagedRole(instance.Server.Role) || !IsManagedService(instance))
		{
			return null;
		}
		SPService sPService = (SPService)SPFarm.Local.GetObject(instance.Service.Id);
		bool flag = instance.ShouldProvisionInternal(instance.Server.Role) && sPService.AutoProvision;
		switch (instance.Status)
		{
		case SPObjectStatus.Online:
		case SPObjectStatus.Provisioning:
			return flag;
		case SPObjectStatus.Disabled:
		case SPObjectStatus.Unprovisioning:
			return !flag;
		default:
			return null;
		}
	}

	internal void ConfigureServiceInstance(SPServiceInstance serviceInstance)
	{
		if (serviceInstance == null)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		if (IsCompliantWithMinRole(serviceInstance) != false)
		{
			ULS.SendTraceTag(8185563u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping configuring service instance '{0}' on server '{1}', since it is already compliant with MinRole.", serviceInstance.TypeName, m_Server.Name);
			return;
		}
		SPService sPService = (SPService)SPFarm.Local.GetObject(serviceInstance.Service.Id);
		if (sPService.AutoProvision && serviceInstance.ShouldProvisionInternal(m_Server.Role))
		{
			ULS.SendTraceTag(8185564u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning service instance '{0}' on server '{1}'.", serviceInstance.TypeName, m_Server.Name);
			ProvisionServiceInstance(serviceInstance);
			return;
		}
		if (!sPService.AutoProvision)
		{
			ULS.SendTraceTag(8185565u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning service instance '{0}' on server '{1}', because the service is not enabled on farm level.", serviceInstance.TypeName, m_Server.Name);
		}
		else
		{
			ULS.SendTraceTag(8185566u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning service instance '{0}' on server '{1}', because the service instance is not in compliance with the server's role.", serviceInstance.TypeName, m_Server.Name);
		}
		UnprovisionServiceInstance(serviceInstance);
	}

	internal static bool? IsServerCompliantWithRole(SPServer server)
	{
		if (!IsMinRoleFeatureEnabled())
		{
			ULS.SendTraceTag(8778208u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "MinRole is not available in this farm.  Skipping server role compliance check.");
			return null;
		}
		if (!IsManagedRole(server.Role))
		{
			ULS.SendTraceTag(8778209u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The role assigned to this server is '{0}', which is not managed by MinRole. Skipping server role compliance check.", server.Role);
			return null;
		}
		SPTimerServiceInstance value = server.ServiceInstances.GetValue<SPTimerServiceInstance>();
		if (value == null)
		{
			return false;
		}
		if (!IsTimerServiceInstanceCompliantWithRole(value))
		{
			return false;
		}
		bool flag = false;
		foreach (SPServiceInstance serviceInstance in server.ServiceInstances)
		{
			ULS.SendTraceTag(8778210u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Checking service instance: {0}, Full name: {1}, Instance: {2}, ID: {3}, System service: {4}, Status: {5}, Service instance compatible with this role: {6}, Service enabled in this farm: {7}", serviceInstance.TypeName, serviceInstance.GetType().FullName, serviceInstance.Instance, serviceInstance.Id, serviceInstance.SystemService, serviceInstance.Status, serviceInstance.ShouldProvisionInternal(server.Role), serviceInstance.Service.AutoProvision);
			if (!IsManagedService(serviceInstance))
			{
				ULS.SendTraceTag(9000776u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Skip checking the service instance {0} [{1}] since it is not managed by MinRole.", serviceInstance.TypeName, serviceInstance.Id);
				continue;
			}
			_ = (SPService)SPFarm.Local.GetObject(serviceInstance.Service.Id);
			bool? flag2 = IsCompliantWithMinRole(serviceInstance);
			if (flag2 == false)
			{
				ULS.SendTraceTag(8778211u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Service instance {0} [{1}] is not compliant with server role {2} on server {3}.  System service: {4}, Service instance status: {5}, Service instance compatible with this role: {6}, Service enabled in this farm: {7}", serviceInstance.TypeName, serviceInstance.Id, server.Role, server.Name, serviceInstance.SystemService, serviceInstance.Status, serviceInstance.ShouldProvisionInternal(server.Role), serviceInstance.Service.AutoProvision);
				return false;
			}
			if (!flag2.HasValue)
			{
				ULS.SendTraceTag(8915104u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The status of the service instance {0} [{1}] can't be determined", serviceInstance.TypeName, serviceInstance.Id);
				flag = true;
			}
		}
		if (flag)
		{
			return null;
		}
		return true;
	}

	internal void ProvisionServiceInstance(SPServiceInstance serviceInstance)
	{
		ConfigureServiceInstanceInternal(serviceInstance, delegate
		{
			ULS.SendTraceTag(8753507u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Provisioning service instance '{0}' on server '{1}'.", serviceInstance.TypeName, m_Server.Name);
			SPService sPService = (SPService)SPFarm.Local.GetObject(serviceInstance.Service.Id);
			if (!sPService.AutoProvision)
			{
				ULS.SendTraceTag(8185567u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping provisioning service instance '{0}' on server '{1}', because the service is not enabled on farm level.", serviceInstance.TypeName, m_Server.Name);
			}
			else if (!serviceInstance.ShouldProvisionInternal(m_Server.Role))
			{
				ULS.SendTraceTag(8185568u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping provisioning service instance '{0}' on server '{1}', because the service instance is not compatible with the server's role.", serviceInstance.TypeName, m_Server.Name);
			}
			else if (SPObjectStatus.Disabled == serviceInstance.Status)
			{
				serviceInstance.Provision();
				ULS.SendTraceTag(8753536u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully provisioned service instance '{0}'.", serviceInstance.TypeName);
			}
			else if (serviceInstance.Status == SPObjectStatus.Online || SPObjectStatus.Provisioning == serviceInstance.Status)
			{
				ULS.SendTraceTag(7746139u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Service instance '{0}' is online or being provisioned. Skip provisioning.", serviceInstance.TypeName);
			}
			else
			{
				ULS.SendTraceTag(7746140u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot provision the service instance '{0}' because its current status is '{1}'", serviceInstance.TypeName, serviceInstance.Status);
			}
		});
	}

	internal void UnprovisionServiceInstance(SPServiceInstance serviceInstance)
	{
		ConfigureServiceInstanceInternal(serviceInstance, delegate
		{
			ULS.SendTraceTag(8753537u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Unprovisioning service instance '{0}' on server '{1}'.", serviceInstance.TypeName, m_Server.Name);
			SPService sPService = (SPService)SPFarm.Local.GetObject(serviceInstance.Service.Id);
			if (sPService.AutoProvision && serviceInstance.ShouldProvisionInternal(m_Server.Role))
			{
				ULS.SendTraceTag(8185569u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping unprovisioning service instance '{0}' on server '{1}', because the service is enabled on farm level and it is compatible to the server's role.", serviceInstance.TypeName, m_Server.Name);
			}
			else if (serviceInstance.Status == SPObjectStatus.Online)
			{
				serviceInstance.Unprovision();
				ULS.SendTraceTag(8753538u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned service instance '{0}'.", serviceInstance.TypeName);
			}
			else if (SPObjectStatus.Disabled == serviceInstance.Status || SPObjectStatus.Unprovisioning == serviceInstance.Status)
			{
				ULS.SendTraceTag(7746141u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Service instance '{0}' is disabled or being un-provisioned. Skip un-provisioning.", serviceInstance.TypeName);
			}
			else
			{
				ULS.SendTraceTag(7746142u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Cannot unprovision the service instance '{0}' because its current status is '{1}'", serviceInstance.TypeName, serviceInstance.Status);
			}
		});
	}

	internal static bool IsTimerServiceInstanceCompliantWithRole(SPTimerServiceInstance timerServiceInstance)
	{
		GetTimerJobConfiguration(timerServiceInstance.Server.Role, out var allowContentDatabaseJob, out var allowServiceJob);
		if (timerServiceInstance.AllowContentDatabaseJobs != allowContentDatabaseJob || timerServiceInstance.AllowServiceJobs != allowServiceJob)
		{
			ULS.SendTraceTag(7946562u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Timer service jobs configuration is not compliant with server role {0} on server {1}. Current AllowContentDatabaseJobs: {2}, Exepected AllowContentDatabaseJobs: {3}, Current AllowServiceJobs: {4}, Expected AllowServiceJobs: {5}", timerServiceInstance.Server.Role, timerServiceInstance.Server.Name, timerServiceInstance.AllowContentDatabaseJobs, allowContentDatabaseJob, timerServiceInstance.AllowServiceJobs, allowServiceJob);
			return false;
		}
		return true;
	}

	internal static void GetTimerJobConfiguration(SPServerRole serverRole, out bool allowContentDatabaseJob, out bool allowServiceJob)
	{
		if (serverRole == SPServerRole.WebFrontEnd || serverRole == SPServerRole.DistributedCache || serverRole == SPServerRole.WebFrontEndWithDistributedCache)
		{
			allowContentDatabaseJob = false;
			allowServiceJob = false;
		}
		else
		{
			allowContentDatabaseJob = true;
			allowServiceJob = true;
		}
	}

	internal static bool DoesServiceSupportServiceApplications(SPService service)
	{
		if (service is IServiceAdministration serviceAdministration)
		{
			Type[] applicationTypes = serviceAdministration.GetApplicationTypes();
			if (applicationTypes.Length > 0)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool? IsServiceCompliantWithMinRole(SPService service)
	{
		if (service == null)
		{
			throw new ArgumentNullException("service");
		}
		if (!IsManagedService(service))
		{
			return null;
		}
		foreach (SPServiceInstance instance in service.Instances)
		{
			if (IsCompliantWithMinRole(instance) == false)
			{
				return false;
			}
		}
		return true;
	}

	internal static IEnumerable<SPService> GetProcessingServices()
	{
		return from SPServiceAutoProvisionJobDefinition autoProvisionJobDefinition in SPFarm.LocalOrThrow.TimerService.JobDefinitions.Where((SPJobDefinition jobDefinition) => jobDefinition is SPServiceAutoProvisionJobDefinition)
			select autoProvisionJobDefinition.TargetService into service
			where service != null
			select service;
	}

	private void ConfigureServiceInstanceInternal(SPServiceInstance serviceInstance, Action configureAction)
	{
		if (serviceInstance == null)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		if (serviceInstance.Server != m_Server)
		{
			ULS.SendTraceTag(9000777u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The service instance '{0}' is not owned by the local server.", serviceInstance.Id);
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerRoleManager_ErrorNonLocalServiceInstance"));
		}
		if (!IsManagedService(serviceInstance))
		{
			ULS.SendTraceTag(9000778u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skip configuring service instance '{0}' since it isn't managed by MinRole.", serviceInstance.TypeName);
		}
		else
		{
			configureAction();
		}
	}

	private void ConfigureTimerServiceInstance(SPTimerServiceInstance timerServiceInstance)
	{
		GetTimerJobConfiguration(m_Server.Role, out var allowContentDatabaseJob, out var allowServiceJob);
		timerServiceInstance.AllowContentDatabaseJobs = allowContentDatabaseJob;
		timerServiceInstance.AllowServiceJobs = allowServiceJob;
		timerServiceInstance.Update();
	}

	private static bool ConfigureServiceInstanceOnServer(SPServer server, SPService service, out SPServiceAutoProvisionJobDefinition jobDefinition)
	{
		jobDefinition = null;
		try
		{
			bool flag = false;
			if (null == service)
			{
				flag = IsServerCompliantWithRole(server) == false;
			}
			else
			{
				foreach (SPServiceInstance serviceInstance in server.ServiceInstances)
				{
					if (service == serviceInstance.Service && IsCompliantWithMinRole(serviceInstance) == false)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(8185560u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skip configuring '{0}' on server '{1}'. Everything is already in order.", (service == null) ? "all services" : service.TypeName, server.Name);
				return true;
			}
			ULS.SendTraceTag(8185561u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scheduling service autoprovision job for '{0}' on server '{1}'.", (service == null) ? "all services" : service.TypeName, server.Name);
			jobDefinition = new SPServiceAutoProvisionJobDefinition(server, service);
			SPTimerJobUtility.ScheduleOneTimeJob(jobDefinition);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(8185562u, ULSCat.msoulscat_WSS_Topology, ex, "FAILED to schedule server role job for '{0}' on server '{1}'", (service == null) ? "all services" : service.TypeName, server.Name);
			if (ex is SecurityException)
			{
				throw ex;
			}
			return false;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[Guid("077F24BA-28F8-4B4C-B981-DD68A02CA479")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPServiceApplication : SPPersistedUpgradableObject, IServiceApplicationAdministration
{
	internal const string BaseIdentityUriString = "urn:schemas-microsoft-com:sharepoint:service:";

	internal const string AudienceUriString = "urn:schemas-microsoft-com:sharepoint:service";

	private static object s_SynchronizationLock = new object();

	[Persisted]
	private SPServiceApplicationProxyGroup m_ServiceApplicationProxyGroup;

	[Persisted]
	private string m_SerializedAdministrationAcl;

	private SPCentralAdministrationAcl m_AdministrationAcl;

	private bool m_IsUpdate = true;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	protected Dictionary<string, string> Details => m_Details.Value;

	internal static SPServiceApplication Current
	{
		get
		{
			SPServiceApplication result = null;
			SPServiceApplicationConfigurationSection sPServiceApplicationConfigurationSection = (SPServiceApplicationConfigurationSection)ConfigurationManager.GetSection("microsoft.sharepoint/serviceApplications");
			if (sPServiceApplicationConfigurationSection != null)
			{
				Guid applicationId = sPServiceApplicationConfigurationSection.ApplicationId;
				if (Guid.Empty != applicationId)
				{
					SPFarm local = SPFarm.Local;
					if (null != local)
					{
						result = local.GetObject(applicationId) as SPServiceApplication;
					}
				}
			}
			return result;
		}
	}

	public SPService Service => (SPService)base.Parent;

	public override string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			if (base.Name != value)
			{
				base.Name = value;
				Details["Name"] = value;
			}
		}
	}

	public virtual SPPersistedObjectCollection<SPServiceInstance> ServiceInstances => ((SPService)base.Parent).Instances;

	internal virtual IEnumerable<SPServiceInstance> LocalServiceInstances => GetServiceInstances(SPServer.Local);

	public SPServiceApplicationProxyGroup ServiceApplicationProxyGroup
	{
		get
		{
			SPServiceApplicationProxyGroup serviceApplicationProxyGroup = m_ServiceApplicationProxyGroup;
			if (null == serviceApplicationProxyGroup)
			{
				return SPServiceApplicationProxyGroup.GetDefault(base.Farm);
			}
			return serviceApplicationProxyGroup;
		}
		set
		{
			if (ServiceApplicationProxyGroup != value)
			{
				Details["ServiceApplicationProxyGroup"] = ((value != null) ? value.DisplayName : "");
			}
			if (value == SPServiceApplicationProxyGroup.GetDefault(base.Farm))
			{
				m_ServiceApplicationProxyGroup = null;
			}
			else
			{
				m_ServiceApplicationProxyGroup = value;
			}
		}
	}

	protected virtual SPNamedCentralAdministrationRights[] AdministrationAccessRights => new SPNamedCentralAdministrationRights[1] { SPNamedCentralAdministrationRights.FullControl };

	public virtual Guid ApplicationClassId => GetType().GUID;

	public virtual Version ApplicationVersion => new Version("1.0.0.0");

	public virtual SPAdministrationLink ManageLink => null;

	public virtual SPAdministrationLink PropertiesLink => null;

	public virtual SPAdministrationLink PermissionsLink => null;

	protected SPServiceApplication()
	{
	}

	protected SPServiceApplication(string name, SPService service)
		: base(name, service)
	{
		Status = SPObjectStatus.Disabled;
		if (service != null)
		{
			Details["Service"] = service.TypeName;
		}
		m_IsUpdate = false;
	}

	internal virtual IEnumerable<SPServiceInstance> GetServiceInstances(SPServer server)
	{
		if (!(null != server))
		{
			yield break;
		}
		foreach (SPServiceInstance serviceInstance in ServiceInstances)
		{
			if (serviceInstance.Server == server)
			{
				yield return serviceInstance;
			}
		}
	}

	public override void Update()
	{
		base.Update();
		if (m_IsUpdate)
		{
			if (Details.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.ServiceApplication.Edit", DisplayName, Details);
			}
		}
		else
		{
			SPAdministratorActionProvider.LogAdministratorAction("Administration.ServiceApplication.New", DisplayName, Details);
			m_IsUpdate = true;
		}
	}

	public override void Delete()
	{
		SPAdministratorActionProvider.LogAdministratorAction("Administration.ServiceApplication.Remove", DisplayName, null);
		base.Delete();
	}

	public IAsyncResult BeginProvision(AsyncCallback callback, object state)
	{
		ULS.SendTraceTag(1718039671u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Beginning asynchronous provisioning for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		IAsyncResult asyncResult = null;
		if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
		{
			if (SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				ULS.SendTraceTag(7905500u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			SPServiceProvisioningDelegate sPServiceProvisioningDelegate = SPServiceApplicationProvisioningAssistant.ExecuteProvisioningTask;
			return sPServiceProvisioningDelegate.BeginInvoke(SPServiceApplicationProvisioningTask.Provision, this, WindowsIdentity.GetCurrent(), ULS.CorrelationGet(), callback, state);
		}
		SPServiceApplicationProvisioningJobDefinition jobDefinition = new SPServiceApplicationProvisioningJobDefinition(this, SPServiceApplicationProvisioningTask.Provision);
		return SPTimerJobUtility.RunOneTimeJob(jobDefinition, SPConstants.DefaultAsynchronousJobTimeout, callback, state);
	}

	public void EndProvision(IAsyncResult asyncResult)
	{
		ULS.SendTraceTag(1718039672u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ending asynchronous provisioning for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
		{
			if (SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				ULS.SendTraceTag(7905501u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			if (!(asyncResult is AsyncResult asyncResult2))
			{
				throw new InvalidOperationException();
			}
			if (!(asyncResult2.AsyncDelegate is SPServiceProvisioningDelegate sPServiceProvisioningDelegate))
			{
				throw new InvalidOperationException();
			}
			sPServiceProvisioningDelegate.EndInvoke(asyncResult);
		}
		else
		{
			if (!(asyncResult is SPTimerJobAsyncResult sPTimerJobAsyncResult))
			{
				throw new InvalidOperationException();
			}
			sPTimerJobAsyncResult.End();
		}
		ULS.SendTraceTag(1718039673u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed waiting for asynchronous provisioning for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
	}

	public override void Provision()
	{
		if (!base.WasCreated)
		{
			throw new InvalidOperationException("Object must be updated before it can be provisioned.");
		}
		base.Provision();
		ULS.SendTraceTag(1718039674u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Raising the OnDependentProcessIdentityChanged event for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		OnDependentProcessIdentityChanged();
		Status = SPObjectStatus.Online;
		Update();
	}

	public IAsyncResult BeginUnprovision(AsyncCallback callback, object state)
	{
		ULS.SendTraceTag(1718039856u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Beginning asynchronous unprovisioning for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		IAsyncResult asyncResult = null;
		if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
		{
			if (SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				ULS.SendTraceTag(7905502u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			SPServiceProvisioningDelegate sPServiceProvisioningDelegate = SPServiceApplicationProvisioningAssistant.ExecuteProvisioningTask;
			return sPServiceProvisioningDelegate.BeginInvoke(SPServiceApplicationProvisioningTask.Unprovision, this, WindowsIdentity.GetCurrent(), ULS.CorrelationGet(), callback, state);
		}
		SPServiceApplicationProvisioningJobDefinition jobDefinition = new SPServiceApplicationProvisioningJobDefinition(this, SPServiceApplicationProvisioningTask.Unprovision);
		return SPTimerJobUtility.RunOneTimeJob(jobDefinition, SPConstants.DefaultAsynchronousJobTimeout, callback, state);
	}

	public void EndUnprovision(IAsyncResult asyncResult)
	{
		ULS.SendTraceTag(1718039857u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ending asynchronous unprovisioning for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		if (SPServerRole.SingleServerFarm == SPServer.LocalServerRole || SPServerRole.SingleServer == SPServer.LocalServerRole)
		{
			if (SPServerRole.SingleServer == SPServer.LocalServerRole)
			{
				ULS.SendTraceTag(7905503u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			if (!(asyncResult is AsyncResult asyncResult2))
			{
				throw new InvalidOperationException();
			}
			if (!(asyncResult2.AsyncDelegate is SPServiceProvisioningDelegate sPServiceProvisioningDelegate))
			{
				throw new InvalidOperationException();
			}
			sPServiceProvisioningDelegate.EndInvoke(asyncResult);
		}
		else
		{
			if (!(asyncResult is SPTimerJobAsyncResult sPTimerJobAsyncResult))
			{
				throw new InvalidOperationException();
			}
			sPTimerJobAsyncResult.End();
		}
		ULS.SendTraceTag(1718039858u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed waiting for asynchronous unprovisioning for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
	}

	public sealed override void Unprovision()
	{
		Unprovision(deleteData: false);
	}

	public virtual void Unprovision(bool deleteData)
	{
		ULS.SendTraceTag(1718039859u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		base.Unprovision();
		Status = SPObjectStatus.Disabled;
		Update();
	}

	protected virtual void ProvisionInstances()
	{
		if (SPServer.LocalServerRole == SPServerRole.SingleServerFarm || SPServer.LocalServerRole == SPServerRole.SingleServer)
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(7905504u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			SPServer local = SPServer.Local;
			if (!(null != local))
			{
				return;
			}
			{
				foreach (SPServiceInstance serviceInstance in ServiceInstances)
				{
					if (null != serviceInstance && serviceInstance.Server == local)
					{
						ULS.SendTraceTag(1718039860u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Provisioning the local service instance for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
						if (SPServerRoleManager.IsMinRoleFeatureEnabled() && serviceInstance.Service.AutoProvision)
						{
							SPServerRoleManager.LocalOrThrow.ProvisionServiceInstance(serviceInstance);
						}
						if (serviceInstance.Status == SPObjectStatus.Online)
						{
							ProvisionLocal(serviceInstance);
						}
						ULS.SendTraceTag(1718039861u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully provisioned the local service instance for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
					}
				}
				return;
			}
		}
		if (!SPServerRoleManager.IsMinRoleFeatureEnabled() && !ExistsOnlineServiceInstance())
		{
			ULS.SendTraceTag(8185605u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No service instances exist for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
			return;
		}
		ULS.SendTraceTag(1718039863u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scheduling service application instance provisioning job for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		SPServiceApplicationInstanceProvisioningJobDefinition jobDefinition = new SPServiceApplicationInstanceProvisioningJobDefinition(this, SPServiceApplicationInstanceProvisioningTask.ProvisionLocal);
		SPTimerJobAsyncResult sPTimerJobAsyncResult = SPTimerJobUtility.RunOneTimeJob(jobDefinition, SPConstants.DefaultAsynchronousJobTimeout, null, null);
		if (!SPManager.PeekIsUpgradeRunning() && SPFarm.Joined)
		{
			ULS.SendTraceTag(1718039864u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Waiting for service application instance provisioning job to complete for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
			sPTimerJobAsyncResult.End();
			ULS.SendTraceTag(1718039865u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed waiting for the service application instance provisioning job for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		}
	}

	protected virtual void UnprovisionInstances()
	{
		if (SPServer.LocalServerRole == SPServerRole.SingleServerFarm || SPServer.LocalServerRole == SPServerRole.SingleServer)
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(7905505u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			SPServer local = SPServer.Local;
			if (!(null != local))
			{
				return;
			}
			{
				foreach (SPServiceInstance serviceInstance in local.ServiceInstances)
				{
					if (null != serviceInstance && serviceInstance.Status == SPObjectStatus.Online)
					{
						ULS.SendTraceTag(1718039905u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the local service instance for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
						UnprovisionLocal(serviceInstance);
						if (SPServerRoleManager.IsMinRoleFeatureEnabled() && !Service.AutoProvision)
						{
							SPServerRoleManager.LocalOrThrow.UnprovisionServiceInstance(serviceInstance);
						}
						ULS.SendTraceTag(1718039906u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Successfully unprovisioned the local service instance for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
					}
				}
				return;
			}
		}
		if (!SPServerRoleManager.IsMinRoleFeatureEnabled() && !ExistsOnlineServiceInstance())
		{
			ULS.SendTraceTag(1718039907u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "No online service instances exist for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
			return;
		}
		ULS.SendTraceTag(1718039908u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scheduling service application instance unprovisioning job for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		SPServiceApplicationInstanceProvisioningJobDefinition jobDefinition = new SPServiceApplicationInstanceProvisioningJobDefinition(this, SPServiceApplicationInstanceProvisioningTask.UnprovisionLocal);
		SPTimerJobAsyncResult sPTimerJobAsyncResult = SPTimerJobUtility.RunOneTimeJob(jobDefinition, SPConstants.DefaultAsynchronousJobTimeout, null, null);
		if (!SPManager.PeekIsUpgradeRunning())
		{
			ULS.SendTraceTag(1718039909u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Waiting for service application instance unprovisioning job to complete for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
			sPTimerJobAsyncResult.End();
			ULS.SendTraceTag(1718039910u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The service application instance unprovisioning job has completed for service application with name '{0}' and type '{1}'.", Name, GetType().FullName);
		}
	}

	protected virtual void ProvisionLocal(SPServiceInstance serviceInstance)
	{
		if (null == serviceInstance)
		{
			throw new ArgumentNullException("serviceInstance");
		}
		if (serviceInstance.Server != SPServer.Local)
		{
			throw new InvalidOperationException(SPResource.GetString("ProvisionServiceApplicationNotLocalException"));
		}
	}

	protected virtual void UnprovisionLocal(SPServiceInstance serviceInstance)
	{
		if (null == serviceInstance)
		{
			throw new ArgumentNullException("serviceInstance");
		}
	}

	public virtual SPCentralAdministrationSecurity GetAdministrationAccessControl()
	{
		SPCentralAdministrationAcl acl = new SPCentralAdministrationAcl(m_SerializedAdministrationAcl);
		return new SPCentralAdministrationSecurity(AdministrationAccessRights, acl);
	}

	public virtual void SetAdministrationAccessControl(SPCentralAdministrationSecurity security)
	{
		if (base.PersistedStoreProvider != null && !base.PersistedStoreProvider.DoesCurrentUserHaveWritePermission(this))
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		if (security == null)
		{
			throw new ArgumentNullException("security");
		}
		string serializedAdministrationAcl = null;
		SPCentralAdministrationAcl sPCentralAdministrationAcl = (SPCentralAdministrationAcl)security.ToAcl();
		if (sPCentralAdministrationAcl != null)
		{
			serializedAdministrationAcl = sPCentralAdministrationAcl.Serialize();
		}
		string serializedAdministrationAcl2 = m_SerializedAdministrationAcl;
		try
		{
			sPCentralAdministrationAcl.OnUpdate();
			m_SerializedAdministrationAcl = serializedAdministrationAcl;
			Update();
		}
		catch
		{
			m_SerializedAdministrationAcl = serializedAdministrationAcl2;
			throw;
		}
		m_AdministrationAcl = sPCentralAdministrationAcl;
	}

	internal bool InternalCheckAdministrationAccess(SPCentralAdministrationRights rights)
	{
		return CheckAdministrationAccess(rights);
	}

	protected virtual bool CheckAdministrationAccess(SPCentralAdministrationRights rights)
	{
		if (base.Farm.CurrentUserIsAdministrator())
		{
			return true;
		}
		if (m_AdministrationAcl == null)
		{
			return false;
		}
		return m_AdministrationAcl.DoesUserHavePermissions(rights);
	}

	protected virtual void DemandAdministrationAccess(SPCentralAdministrationRights accessRights)
	{
		if (!CheckAdministrationAccess(accessRights))
		{
			throw new SecurityException();
		}
	}

	public virtual bool IsConnected(SPServiceApplicationProxy proxy)
	{
		return false;
	}

	internal IEnumerable<SPServiceApplicationProxy> GetLocalConnectedProxies()
	{
		foreach (SPServiceProxy serviceProxy in base.Farm.ServiceProxies)
		{
			foreach (SPServiceApplicationProxy proxy in serviceProxy.ApplicationProxies)
			{
				if (IsConnected(proxy))
				{
					yield return proxy;
				}
			}
		}
	}

	protected internal virtual bool MigrateUserAccount(Guid subscriptionId, string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
	{
		return MigrateAccount(oldPrincipalName, newPrincipalName, allowedOldBinaryIds);
	}

	protected internal virtual bool MigrateGroupAccount(Guid subscriptionId, string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
	{
		return MigrateAccount(oldPrincipalName, newPrincipalName, allowedOldBinaryIds);
	}

	private bool MigrateAccount(string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds)
	{
		SPCentralAdministrationAcl sPCentralAdministrationAcl = (SPCentralAdministrationAcl)GetAdministrationAccessControl().ToAcl();
		bool flag = sPCentralAdministrationAcl.MigrateUserAccount(oldPrincipalName, newPrincipalName, allowedOldBinaryIds);
		if (flag)
		{
			SPCentralAdministrationSecurity administrationAccessControl = new SPCentralAdministrationSecurity(AdministrationAccessRights, sPCentralAdministrationAcl);
			SetAdministrationAccessControl(administrationAccessControl);
		}
		return flag;
	}

	protected virtual IEnumerable<SecurityIdentifier> GetDependentProcessIdentities()
	{
		HashSet<SecurityIdentifier> dependentProcessIdentities = new HashSet<SecurityIdentifier>();
		foreach (SPServiceApplicationProxy localConnectedProxy in GetLocalConnectedProxies())
		{
			foreach (SPServiceApplicationProxyGroup serviceApplicationProxyGroup in base.Farm.ServiceApplicationProxyGroups)
			{
				if (!serviceApplicationProxyGroup.Contains(localConnectedProxy))
				{
					continue;
				}
				SPWebService contentService = SPWebService.ContentService;
				if (!(null != contentService))
				{
					continue;
				}
				foreach (SPWebApplication webApplication in contentService.WebApplications)
				{
					if (webApplication.ServiceApplicationProxyGroup == serviceApplicationProxyGroup)
					{
						SPApplicationPool applicationPool = webApplication.ApplicationPool;
						if (null != applicationPool)
						{
							dependentProcessIdentities.Add(applicationPool.GetCurrentSecurityIdentifier());
						}
					}
				}
			}
		}
		SPTimerService timerService = base.Farm.TimerService;
		if (null != timerService)
		{
			SPProcessIdentity processIdentity = timerService.ProcessIdentity;
			if (null != processIdentity)
			{
				dependentProcessIdentities.Add(processIdentity.CurrentSecurityIdentifier);
			}
		}
		foreach (SecurityIdentifier item in dependentProcessIdentities)
		{
			yield return item;
		}
	}

	protected virtual void OnDependentProcessIdentityChanged()
	{
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		if (string.IsNullOrEmpty(m_SerializedAdministrationAcl))
		{
			m_AdministrationAcl = null;
		}
		else
		{
			m_AdministrationAcl = new SPCentralAdministrationAcl(m_SerializedAdministrationAcl);
		}
	}

	protected override bool HasAdditionalUpdateAccess()
	{
		bool result = false;
		try
		{
			result = CheckAdministrationAccess(SPCentralAdministrationRights.Write);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1651341110u, ULSCat.msoulscat_WSS_Topology, ex);
		}
		return result;
	}

	private bool ExistsOnlineServiceInstance()
	{
		bool result = false;
		foreach (SPServiceInstance serviceInstance in ServiceInstances)
		{
			if (serviceInstance.Status == SPObjectStatus.Online)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal static void RaiseDependentProcessIdentityChangedEvent(SPFarm farm)
	{
		if (!(null == farm))
		{
			UpdateApplicationsOnDependantProcessIdentityChanged(farm);
		}
	}

	internal static void UpdateApplicationsOnDependantProcessIdentityChanged(SPFarm farm)
	{
		if (null == farm)
		{
			throw new ArgumentNullException("farm");
		}
		if (SPServiceBackupRestoreUtilities.ShouldSuppressEventsForRestore())
		{
			return;
		}
		lock (s_SynchronizationLock)
		{
			foreach (SPService service in farm.Services)
			{
				foreach (SPServiceApplication application in service.Applications)
				{
					IServiceApplicationAdministration serviceApplicationAdministration = application;
					if (serviceApplicationAdministration != null)
					{
						try
						{
							serviceApplicationAdministration.OnDependentProcessIdentityChanged();
						}
						catch (Exception ex)
						{
							ULSEvent.eventWSS_OnDependentProcessIdentityChangedEventFailure.Send(application.DisplayName, ex.Message);
							ULS.SendExceptionTag(1702311540u, ULSCat.msoulscat_WSS_Topology, ex);
						}
					}
				}
			}
		}
	}

	void IServiceApplicationAdministration.ProvisionLocal(SPServiceInstance serviceInstance)
	{
		ProvisionLocal(serviceInstance);
	}

	void IServiceApplicationAdministration.UnprovisionLocal(SPServiceInstance serviceInstance)
	{
		UnprovisionLocal(serviceInstance);
	}

	void IServiceApplicationAdministration.OnDependentProcessIdentityChanged()
	{
		OnDependentProcessIdentityChanged();
	}
}

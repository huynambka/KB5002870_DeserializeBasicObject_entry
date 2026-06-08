using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("BD974662-5B9A-4841-9C59-7168D07B2D90")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPServiceApplicationInstanceProvisioningJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private SPServiceApplicationInstanceProvisioningTask m_Task;

	[Persisted]
	private Guid m_ApplicationId;

	public override string Description => SPResource.GetString("ServiceApplicationInstanceProvisioningJobDescription");

	public override string DisplayName => SPResource.GetString("ServiceApplicationInstanceProvisioningJobTitle");

	public SPServiceApplicationInstanceProvisioningJobDefinition()
	{
	}

	public SPServiceApplicationInstanceProvisioningJobDefinition(SPServiceApplication application, SPServiceApplicationInstanceProvisioningTask task)
		: base(GetJobName(application), application.Service, null, SPJobLockType.None)
	{
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		m_ApplicationId = application.Id;
		m_Task = task;
		base.RunOnDisabledServiceInstances = true;
	}

	internal static string GetJobName(SPServiceApplication application)
	{
		return application.Name;
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPServer local = SPServer.Local;
		if (null == local)
		{
			return;
		}
		SPServiceApplication sPServiceApplication = (SPServiceApplication)base.Farm.GetObject(m_ApplicationId);
		if (null == sPServiceApplication)
		{
			return;
		}
		IServiceApplicationAdministration serviceApplicationAdministration = sPServiceApplication;
		if (serviceApplicationAdministration == null)
		{
			throw new InvalidOperationException();
		}
		foreach (SPServiceInstance serviceInstance in sPServiceApplication.ServiceInstances)
		{
			if (!(null != serviceInstance) || !(serviceInstance.Server == local))
			{
				continue;
			}
			SPService sPService = serviceInstance.Service;
			if (SPServerRoleManager.IsMinRoleFeatureEnabled())
			{
				sPService = (SPService)SPConfigurationDatabase.Local.GetObject(serviceInstance.Service.Id, checkInMemoryCache: false, checkFileSystemCache: false);
			}
			switch (m_Task)
			{
			case SPServiceApplicationInstanceProvisioningTask.ProvisionLocal:
				if (SPServerRoleManager.IsMinRoleFeatureEnabled() && sPService.AutoProvision)
				{
					SPServerRoleManager.LocalOrThrow.ProvisionServiceInstance(serviceInstance);
				}
				if (serviceInstance.Status == SPObjectStatus.Online)
				{
					serviceApplicationAdministration.ProvisionLocal(serviceInstance);
				}
				break;
			case SPServiceApplicationInstanceProvisioningTask.UnprovisionLocal:
				if (serviceInstance.Status == SPObjectStatus.Online)
				{
					serviceApplicationAdministration.UnprovisionLocal(serviceInstance);
					if (SPServerRoleManager.IsMinRoleFeatureEnabled() && !sPService.AutoProvision)
					{
						SPServerRoleManager.LocalOrThrow.UnprovisionServiceInstance(serviceInstance);
					}
				}
				break;
			default:
				throw new InvalidOperationException();
			}
		}
	}
}

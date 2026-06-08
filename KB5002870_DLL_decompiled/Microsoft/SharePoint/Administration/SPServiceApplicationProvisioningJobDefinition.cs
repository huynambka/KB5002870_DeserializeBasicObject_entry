using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("B2820908-7A3C-45F0-8CE8-27BD1224E1A0")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPServiceApplicationProvisioningJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private SPServiceApplicationProvisioningTask m_Task;

	[Persisted]
	private Guid m_ApplicationId;

	[Persisted]
	private SPUnprovisionOptions m_unprovisionOptions;

	public override string Description => SPResource.GetString("Svc_ServiceApplicationProvisioningJobDescription");

	public override string DisplayName => SPResource.GetString("Svc_ServiceApplicationProvisioningJobTitle");

	public SPServiceApplicationProvisioningJobDefinition()
	{
	}

	public SPServiceApplicationProvisioningJobDefinition(SPServiceApplication application, SPServiceApplicationProvisioningTask task)
		: this(application, task, SPUnprovisionOptions.None)
	{
	}

	public SPServiceApplicationProvisioningJobDefinition(SPServiceApplication application, SPServiceApplicationProvisioningTask task, SPUnprovisionOptions unprovisionOptions)
		: base(GetJobName(application), SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		m_ApplicationId = application.Id;
		m_Task = task;
		m_unprovisionOptions = unprovisionOptions;
		base.RunOnDisabledServiceInstances = true;
	}

	internal static string GetJobName(SPServiceApplication application)
	{
		return application.Id.ToString();
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPServiceApplication sPServiceApplication = (SPServiceApplication)base.ConfigurationDatabase.GetObject(m_ApplicationId);
		if (null == sPServiceApplication)
		{
			return;
		}
		switch (m_Task)
		{
		case SPServiceApplicationProvisioningTask.Provision:
			sPServiceApplication.Provision();
			break;
		case SPServiceApplicationProvisioningTask.Unprovision:
		{
			bool deleteData = (m_unprovisionOptions & SPUnprovisionOptions.DeleteUserData) != 0;
			bool flag = (m_unprovisionOptions & SPUnprovisionOptions.DeleteObject) != 0;
			sPServiceApplication.Unprovision(deleteData);
			if (flag)
			{
				sPServiceApplication.Delete();
			}
			break;
		}
		default:
			throw new InvalidOperationException();
		}
	}
}

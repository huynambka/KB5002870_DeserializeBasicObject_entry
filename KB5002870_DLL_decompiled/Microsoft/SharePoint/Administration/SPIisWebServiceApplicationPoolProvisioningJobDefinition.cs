using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("1C964FF0-A4C3-4A02-9F3C-D53FF94C1CE3")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPIisWebServiceApplicationPoolProvisioningJobDefinition : SPJobDefinition
{
	[Persisted]
	private SPIisWebServiceApplicationPoolProvisioningOptions m_ProvisioningOptions;

	public override string DisplayName => SPResource.GetString("WebSvc_IisWebServiceApplicationPoolProvisioningJobTitle");

	public override string Description => SPResource.GetString("WebSvc_IisWebServiceApplicationPoolProvisioningJobDescription");

	public SPIisWebServiceApplicationPoolProvisioningJobDefinition()
	{
	}

	private SPIisWebServiceApplicationPoolProvisioningJobDefinition(SPService parentService, string jobName, SPIisWebServiceApplicationPoolProvisioningOptions provisioningOptions)
		: base(jobName, parentService, null, SPJobLockType.None)
	{
		m_ProvisioningOptions = provisioningOptions;
	}

	public static void ScheduleJobNow(SPIisWebServiceApplicationPool applicationPool, SPIisWebServiceApplicationPoolProvisioningOptions provisioningOptions)
	{
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			return;
		}
		SPService timerService = local.TimerService;
		if (null == timerService)
		{
			return;
		}
		string jobName = GetJobName(applicationPool);
		SPIisWebServiceApplicationPoolProvisioningJobDefinition value = timerService.JobDefinitions.GetValue<SPIisWebServiceApplicationPoolProvisioningJobDefinition>(jobName);
		if (null != value)
		{
			try
			{
				value.Delete();
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1668232502u, ULSCat.msoulscat_WSS_Topology, ex, "Ignoring failure to delete prior job definition '{0}' of type '{1}'.", jobName, value.GetType().Name);
			}
		}
		value = new SPIisWebServiceApplicationPoolProvisioningJobDefinition(timerService, jobName, provisioningOptions);
		value.Schedule = new SPOneTimeSchedule(DateTime.Now);
		value.SkipOriginatingServer = true;
		value.Update(ensure: true);
	}

	private static string GetJobName(SPIisWebServiceApplicationPool applicationPool)
	{
		if (null == applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		return applicationPool.Id.ToString();
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPIisWebServiceSettings sPIisWebServiceSettings = SPIisWebServiceSettings.GetDefault(base.Farm);
		if (!(null != sPIisWebServiceSettings))
		{
			return;
		}
		foreach (SPIisWebServiceApplicationPool applicationPool in sPIisWebServiceSettings.ApplicationPools)
		{
			try
			{
				applicationPool.ProvisionLocal(m_ProvisioningOptions);
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSSJobExecutionFailed.Send(DisplayName, base.Id.ToString(), ex.Message);
				ULS.SendExceptionTag(1668232504u, ULSCat.msoulscat_WSS_Topology, ex);
			}
		}
	}
}

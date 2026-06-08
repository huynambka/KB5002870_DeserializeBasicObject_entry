using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("BE87D866-20EB-4757-B8BA-4704D59CA29E")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPServiceApplicationSecurityJobDefinition : SPFirstAvailableServiceJobDefinition
{
	private const string JobName = "SPServiceApplicationSecurityJob";

	public override string Description => SPResource.GetString("Svc_ServiceApplicationSecurityJobDescription");

	public override string DisplayName => SPResource.GetString("Svc_ServiceApplicationSecurityJobTitle");

	public SPServiceApplicationSecurityJobDefinition()
	{
	}

	private SPServiceApplicationSecurityJobDefinition(SPService parentService)
		: base("SPServiceApplicationSecurityJob", parentService)
	{
	}

	public static void ScheduleJobNow(SPFarm farm)
	{
		if (null == farm)
		{
			return;
		}
		SPService timerService = farm.TimerService;
		if (null == timerService)
		{
			return;
		}
		SPServiceApplicationSecurityJobDefinition value = timerService.JobDefinitions.GetValue<SPServiceApplicationSecurityJobDefinition>("SPServiceApplicationSecurityJob");
		if (null != value)
		{
			try
			{
				value.Delete();
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1664381546u, ULSCat.msoulscat_WSS_Topology, ex, "Ignoring failure to delete prior Service Application Security job definition");
			}
		}
		value = new SPServiceApplicationSecurityJobDefinition(timerService);
		value.Schedule = new SPOneTimeSchedule(DateTime.Now);
		value.Update(ensure: true);
	}

	public override void Execute(SPJobState jobState)
	{
		SPServiceApplication.UpdateApplicationsOnDependantProcessIdentityChanged(base.Farm);
	}
}

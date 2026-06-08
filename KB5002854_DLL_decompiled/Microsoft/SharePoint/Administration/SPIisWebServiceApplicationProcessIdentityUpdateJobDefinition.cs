using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[Guid("782FB10B-35D1-49a3-B840-FDA15CEF69C4")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition : SPFirstAvailableServiceJobDefinition
{
	private const string JobNamePrefix = "job-iiswebserviceapplication-update";

	[Persisted]
	private Guid m_ApplicationPoolId;

	public override string DisplayName => SPResource.GetString("WebSvc_IisWebServiceApplicationProcessIdentityUpdateJobTitle");

	public override string Description => SPResource.GetString("WebSvc_IisWebServiceApplicationProcessIdentityUpdateJobDescription");

	public SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition()
	{
	}

	private SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition(SPService parentService, string jobName, SPIisWebServiceApplicationPool applicationPool)
		: base(jobName, parentService)
	{
		m_ApplicationPoolId = applicationPool.Id;
	}

	public static void ScheduleNowAndWait(SPIisWebServiceApplicationPool applicationPool)
	{
		if (null == applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		SPJobDefinition sPJobDefinition = ScheduleNow(applicationPool);
		if (null != sPJobDefinition && !SPManager.PeekIsUpgradeRunning())
		{
			sPJobDefinition.WaitForCompletion(TimeSpan.FromMinutes(30.0));
		}
	}

	private static SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition ScheduleNow(SPIisWebServiceApplicationPool applicationPool)
	{
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			return null;
		}
		SPService timerService = local.TimerService;
		if (null == timerService)
		{
			return null;
		}
		string jobName = GetJobName(applicationPool);
		SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition value = timerService.JobDefinitions.GetValue<SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition>(jobName);
		if (null != value)
		{
			try
			{
				value.Delete();
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(1702311538u, ULSCat.msoulscat_WSS_Topology, ex, "Ignoring failure to delete prior job definition '{0}' of type '{1}'.", jobName, value.GetType().Name);
			}
		}
		value = new SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition(timerService, jobName, applicationPool);
		value.Schedule = new SPOneTimeSchedule(DateTime.Now);
		value.Update(ensure: true);
		return value;
	}

	private static string GetJobName(SPIisWebServiceApplicationPool applicationPool)
	{
		if (null == applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[2]
		{
			"job-iiswebserviceapplication-update",
			applicationPool.Id.ToString()
		});
	}

	public override void Execute(SPJobState jobState)
	{
		SPIisWebServiceApplicationPool sPIisWebServiceApplicationPool = base.Farm.GetObject(m_ApplicationPoolId) as SPIisWebServiceApplicationPool;
		if (!(null == sPIisWebServiceApplicationPool))
		{
			sPIisWebServiceApplicationPool.UpdateDependentApplications();
		}
	}
}

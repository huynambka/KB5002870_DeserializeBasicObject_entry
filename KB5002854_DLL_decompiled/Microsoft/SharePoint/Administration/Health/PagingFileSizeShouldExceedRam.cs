using System;
using System.Management;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PagingFileSizeShouldExceedRam : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_PagingFileSizeShouldExceedRam", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_PagingFileSizeShouldExceedRam", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_PagingFileSizeShouldExceedRam", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)2;

	public override long KnowledgeBaseArticleId => 142687L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)2;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		uint pageFileSizeInMb = GetPageFileSizeInMb();
		if (pageFileSizeInMb != 0 && (double)pageFileSizeInMb / (double)GetPhysicalRamSizeInMb() < 1.4)
		{
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}

	private static uint GetPageFileSizeInMb()
	{
		return (uint)GetOSProperty("Win32_PageFileSetting", "MaximumSize");
	}

	private static ulong GetPhysicalRamSizeInMb()
	{
		return (ulong)GetOSProperty("Win32_OperatingSystem", "TotalVisibleMemorySize") / 1024;
	}

	private static object GetOSProperty(string propertyClass, string propertyName)
	{
		using (ManagementClass managementClass = new ManagementClass(propertyClass))
		{
			using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementClass.GetInstances().GetEnumerator();
			if (managementObjectEnumerator.MoveNext())
			{
				ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
				using (managementObject)
				{
					return managementObject[propertyName];
				}
			}
		}
		return 0u;
	}
}

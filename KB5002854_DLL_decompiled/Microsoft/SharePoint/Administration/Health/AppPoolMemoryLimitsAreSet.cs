using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AppPoolMemoryLimitsAreSet : SPHealthAnalysisRule
{
	private List<string> m_ApplicationPools = new List<string>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_AppPoolMemoryLimitsAreSet", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string applicationPool in m_ApplicationPools)
			{
				stringBuilder.AppendFormat("{0}, ", applicationPool);
			}
			if (stringBuilder.Length > 2)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return SPResource.GetString("HealthRule_Explanation_AppPoolMemoryLimitsAreSet", new object[1] { stringBuilder.ToString() });
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_AppPoolMemoryLimitsAreSet", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)2;

	public override long KnowledgeBaseArticleId => 142692L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)2;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPWebService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		foreach (SPApplicationPool item in (SPPersistedObjectCollection<SPApplicationPool>)(object)SPWebService.ContentService.ApplicationPools)
		{
			SPIisApplicationPool val = new SPIisApplicationPool(((SPPersistedObject)item).Name);
			try
			{
				if (val.PeriodicRestartPrivateMemory != 0 || (val.PeriodicRestartMemory != 0 && val.PeriodicRestartMemory != 512000))
				{
					m_ApplicationPools.Add(((SPPersistedObject)item).Name);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (m_ApplicationPools.Count <= 0)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}
}

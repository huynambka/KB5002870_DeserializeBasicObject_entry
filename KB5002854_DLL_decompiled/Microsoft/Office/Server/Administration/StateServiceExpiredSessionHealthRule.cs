using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.Server.Administration;

[Guid("2A978D91-0347-4b41-A774-98DD0220A4F3")]
internal class StateServiceExpiredSessionHealthRule : SPHealthAnalysisRule
{
	public override long KnowledgeBaseArticleId => 162097L;

	public override string Summary => StringResourceManager.GetString("StateServiceDeleteSessionsJobSummary");

	public override string Explanation => StringResourceManager.GetString("StateServiceDeleteSessionsJobExplanation");

	public override string Remedy => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StateServiceDeleteSessionsJobRemedy"), new object[1] { ((SPPersistedObject)(object)SPAdministrationWebApplication.Local != (SPPersistedObject)null) ? ((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0).AbsoluteUri : "/" });

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.ServiceType = typeof(SPTimerService);
			val.Scope = (SPHealthCheckScope)0;
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1651862329u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceExpiredSessionHealthRule.Check - Invalid farm");
				return (SPHealthCheckStatus)0;
			}
			bool flag = false;
			using (IEnumerator<StateDatabase> enumerator = new SPPersistedTypeCollection<StateDatabase>(local).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					_ = enumerator.Current;
					flag = true;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(1651862576u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceExpiredSessionHealthRule.Check - No StateDatabases found.");
				return (SPHealthCheckStatus)0;
			}
			foreach (SPJobDefinition item in (SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local.TimerService).JobDefinitions)
			{
				if (item is StateServiceExpiredSessionJobDefinition && !item.IsDisabled)
				{
					ULS.SendTraceTag(1651862577u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceExpiredSessionHealthRule.Check Passed");
					return (SPHealthCheckStatus)0;
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
		ULS.SendTraceTag(1651862579u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateServiceExpiredSessionHealthRule.Check Failed");
		return (SPHealthCheckStatus)1;
	}
}

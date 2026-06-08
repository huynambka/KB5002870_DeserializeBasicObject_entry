using System;
using System.Collections;
using System.Linq;
using Microsoft.Office.ConversionServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;

namespace Microsoft.Office.Word.Server.Service.Health;

public class SettingsOutOfRange : SPHealthAnalysisRule
{
	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override string Explanation => ResourceHelper.GetString(LocStringId.HealthRuleSettingsOutOfRangeExplanation);

	public override string Remedy => ResourceHelper.GetString(LocStringId.HealthRuleSettingsOutOfRangeRemedy);

	public override string Summary => ResourceHelper.GetString(LocStringId.HealthRuleSettingsOutOfRangeSummary);

	public override long KnowledgeBaseArticleId => 178315L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(WordService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if ((int)SPServer.LocalServerRole != 2 && (int)SPServer.LocalServerRole != 4 && (int)SPServer.LocalServerRole != 3)
		{
			return (SPHealthCheckStatus)0;
		}
		WordService wordService = WordService.FindService(SPFarm.Local, throwIfNotFound: true);
		foreach (WordServiceApplication item in ((IEnumerable)((SPService)wordService).Applications).OfType<WordServiceApplication>())
		{
			if (!CheckServiceApp(item))
			{
				return (SPHealthCheckStatus)1;
			}
		}
		return (SPHealthCheckStatus)0;
	}

	private bool CheckServiceApp(WordServiceApplication serviceApp)
	{
		Log.TraceTag(1832024434u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Total Active Processes = {1:N}", serviceApp, serviceApp.TotalActiveProcesses);
		Log.TraceTag(1832024435u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Conversions Per Instance = {1:N}", serviceApp, serviceApp.ConversionsPerInstance);
		Log.TraceTag(1832024436u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Timer Job Frequency = {1:N} minutes", serviceApp, serviceApp.TimerJobFrequency.Hours * 60 + serviceApp.TimerJobFrequency.Minutes);
		int num = serviceApp.TotalActiveProcesses * serviceApp.ConversionsPerInstance / (serviceApp.TimerJobFrequency.Hours * 60 + serviceApp.TimerJobFrequency.Minutes);
		Log.TraceTag(1832024437u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Actual Ratio = {1:N}; Golden Ratio = {2:N}", serviceApp, num, serviceApp.GoldenRatio);
		if (num > serviceApp.GoldenRatio)
		{
			return false;
		}
		int processorCount = Environment.ProcessorCount;
		Log.TraceTag(1832024438u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: {1}: Processor Count = {2:N}; Total Active Processes = {3:N}", serviceApp, SPServer.Local, processorCount, serviceApp.TotalActiveProcesses);
		if (serviceApp.TotalActiveProcesses > processorCount)
		{
			return false;
		}
		return true;
	}
}

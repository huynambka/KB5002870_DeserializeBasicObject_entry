using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("02A2B215-61CB-4C13-A050-E9F626A4E846")]
public sealed class PurgeArdbJob : AnalyticsJobBase
{
	public const string AnalysisName = "PurgeArdb";

	private const int JobVersion = 2;

	private Dictionary<string, string> config;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(4.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.UsageAnalytics.Analysis.PurgeArdb.PurgeArdb, Microsoft.Ceres.UsageAnalytics.Analysis, Version={0}, Culture=neutral, PublicKeyToken={1}";

	private Dictionary<string, string> AnalysisConfig
	{
		get
		{
			if (config == null)
			{
				try
				{
					config = base.AnalysisEngineAgent.GetAnalysisConfiguration("PurgeArdb");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36815691u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "{0} Unable to get Analysis Configuration: {1}", new object[2] { base.UlsPrefix, ex.Message }));
					throw;
				}
			}
			return config;
		}
		set
		{
			config = value;
		}
	}

	public PurgeArdbJob()
	{
	}

	public PurgeArdbJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "PurgeArdb", parent)
	{
	}

	internal override bool CanStart()
	{
		AnalysisConfig = null;
		if (PurgeArdbStateMachine.Done(AnalysisConfig))
		{
			ULS.SendTraceTag(36815690u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Analysis has completed the final step and will not be started", new object[1] { base.UlsPrefix });
			return false;
		}
		return true;
	}

	internal override void PreStartTasks()
	{
		base.PreStartTasks();
		string text = PurgeArdbTimestamps.SetInitial(DateTime.UtcNow, AnalysisConfig);
		PurgeArdbStateMachine.SetInitialStep(AnalysisConfig);
		ULS.SendTraceTag(36815692u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Starting analysis in step {1} with timerange: {2}", new object[3]
		{
			base.UlsPrefix,
			PurgeArdbStateMachine.CurrentStep(AnalysisConfig),
			text
		});
		base.AnalysisEngineAgent.SetAnalysisConfiguration("PurgeArdb", AnalysisConfig);
	}

	internal override void OnAnalysisCompleted()
	{
		PurgeArdbStepChange purgeArdbStepChange = PurgeArdbStateMachine.SetNextStep(AnalysisConfig);
		base.AnalysisEngineAgent.SetAnalysisConfiguration("PurgeArdb", AnalysisConfig);
		ULS.SendTraceTag(36815693u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Previous step {1}, next step is {2}", new object[3] { base.UlsPrefix, purgeArdbStepChange.Previous, purgeArdbStepChange.Next });
		if (purgeArdbStepChange.Next == PurgeArdbStep.Done)
		{
			ULS.SendTraceTag(36815694u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Completed all steps. Clearing caches to free up space and avoid keeping data.", new object[1] { base.UlsPrefix });
			base.ClearAnalysis();
		}
	}

	public override void ClearAnalysis()
	{
		base.ClearAnalysis();
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			IAnalysisEngineAgent analysisEngine = AnalyticsJobUtils.GetAnalysisEngine(val, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
			base.AnalysisEngineAgent = analysisEngine;
			PurgeArdbStepChange purgeArdbStepChange = PurgeArdbStateMachine.Reset(AnalysisConfig);
			ULS.SendTraceTag(36815695u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Reset step to {1} (previous step {2})", new object[3] { base.UlsPrefix, purgeArdbStepChange.Next, purgeArdbStepChange.Previous });
			PurgeArdbTimestamps.Clear(AnalysisConfig);
			base.AnalysisEngineAgent.SetAnalysisConfiguration("PurgeArdb", AnalysisConfig);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}

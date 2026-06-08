using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchAnalytics.Analytics.DataExtractor;
using Microsoft.Ceres.SearchAnalytics.Analytics.FeedbackAnalysis;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("30F3E837-0F66-49FE-803F-88A92D3A8554")]
public sealed class FeedbackAnalysisJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	public const string AnalysisName = "FeedbackAnalysis";

	private const string EnabledKey = "FeedbackAnalysisEnabled";

	private const string ExperimentsKey = "Experiments";

	private const string RunLoggingKey = "RunLogging";

	private const string LastLoggingRunTimeKey = "LastLoggingRunTime";

	private const string AnalysisRuntimeOverrideConfigKey = "AnalysisRuntimeOverride";

	private const string LastLogFeaturesTimeOverrideKey = "LastLogFeaturesTimeOverride";

	[Persisted]
	private string localUlsLogSourceName;

	[Persisted]
	private DateTime runTimeWithOverrideParams;

	[Persisted]
	private string experimentIdWithOverrideParams;

	private readonly TimeSpan timeBetweenLoggingRuns = TimeSpan.FromDays(1.0);

	private DateTime currentRunTime = DateTime.UtcNow;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(1.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal string LocalUlsLogSourceName
	{
		get
		{
			return localUlsLogSourceName;
		}
		set
		{
			SetValue(ref localUlsLogSourceName, value);
		}
	}

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.FeedbackAnalysis.FeedbackAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public FeedbackAnalysisJob()
	{
		SetAnalysisSchedule();
	}

	public FeedbackAnalysisJob(Guid searchServiceApplicationId, SPPersistedObject parent)
		: base(searchServiceApplicationId, "FeedbackAnalysis", parent)
	{
		SetAnalysisSchedule();
	}

	internal override void DoStartAnalysis()
	{
		try
		{
			Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("FeedbackAnalysis");
			bool result = true;
			if (analysisConfiguration.ContainsKey("FeedbackAnalysisEnabled") && bool.TryParse(analysisConfiguration["FeedbackAnalysisEnabled"], out result) && !result)
			{
				ULS.SendTraceTag(16843072u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: Feedback analysis is disabled by analysis configuration. Not starting analysis.", new object[1] { LocalUlsLogSourceName });
				return;
			}
			currentRunTime = (analysisConfiguration.ContainsKey("AnalysisRuntimeOverride") ? DateTime.Parse(analysisConfiguration["AnalysisRuntimeOverride"], CultureInfo.InvariantCulture) : DateTime.UtcNow);
			DateTime dateTime = (analysisConfiguration.ContainsKey("LastLoggingRunTime") ? DateTime.Parse(analysisConfiguration["LastLoggingRunTime"], CultureInfo.InvariantCulture) : DateTime.MinValue);
			bool flag = currentRunTime - dateTime >= timeBetweenLoggingRuns;
			if (!flag)
			{
				flag = currentRunTime.AddMinutes(base.SchedulingInterval.TotalMinutes / 2.0) - dateTime >= timeBetweenLoggingRuns;
			}
			analysisConfiguration["RunLogging"] = flag.ToString(CultureInfo.InvariantCulture);
			if (flag)
			{
				if (analysisConfiguration.ContainsKey("LogFeatures") && bool.Parse(analysisConfiguration["LogFeatures"]))
				{
					DateTime dateTime2 = DateTime.MinValue;
					if (analysisConfiguration.ContainsKey("LastLogFeaturesTimeOverride"))
					{
						dateTime2 = DateTime.Parse(analysisConfiguration["LastLogFeaturesTimeOverride"], CultureInfo.InvariantCulture);
						ULS.SendTraceTag(6412369u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: Logging graph features with override last log time: {1}", new object[2] { LocalUlsLogSourceName, dateTime2 });
					}
					else if (dateTime > DateTime.MinValue)
					{
						AnalysisInfo analysis = base.AnalysisEngineAgent.GetAnalysis("PopularWithPeople");
						DateTime? lastRunCompletedStartTime = analysis.LastRunCompletedStartTime;
						if (lastRunCompletedStartTime.HasValue)
						{
							dateTime2 = lastRunCompletedStartTime.Value;
						}
						ULS.SendTraceTag(6412370u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: Logging graph features with last PWP log time: {1}", new object[2] { LocalUlsLogSourceName, dateTime2 });
					}
					analysisConfiguration["LastLogFeaturesTime"] = dateTime.ToString(CultureInfo.InvariantCulture);
				}
				analysisConfiguration["LastLoggingRunTime"] = currentRunTime.ToString(CultureInfo.InvariantCulture);
			}
			string text = (analysisConfiguration["DataExtractorLoggingLevel"] = DataExtractor.GetDataExtractorLoggingLevelFromAnalysisConfig(base.AnalysisEngineAgent.GetAnalysisConfiguration("PopularWithPeople")));
			ULS.SendTraceTag(5817792u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: DataExtractor logging level is {1}", new object[2] { LocalUlsLogSourceName, text });
			string queuedExperiments = FAHasOverrideParametersToPassOn(analysisConfiguration);
			UpdateThatAnalysisConfigWithExperiments(queuedExperiments, "PeopleRelations");
			UpdateThatAnalysisConfigWithExperiments(queuedExperiments, "PopularWithPeople");
			UpdateThatAnalysisConfigWithExperiments(queuedExperiments, "GraphIndexFeeder");
			base.AnalysisEngineAgent.SetAnalysisConfiguration("FeedbackAnalysis", analysisConfiguration);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5817793u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Error setting config parameters in FeedbackAnalysis. Exception: {0}", new object[1] { ex.Message });
		}
		base.DoStartAnalysis();
	}

	private string FAHasOverrideParametersToPassOn(Dictionary<string, string> faConfig)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Invalid comparison between Unknown and I4
		string text = (faConfig.ContainsKey("Experiments") ? faConfig["Experiments"] : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		ExperimentCollection val = ExperimentCollection.FromString(text);
		bool flag = false;
		Experiment val2 = val.GetCurrentExperiment();
		bool flag2 = false;
		if (val2 != null)
		{
			if ((int)val2.State == 1 && val2.TimeLiveStart == FeedbackAnalysisConstants.ALongTimeFromNow)
			{
				DateTime? mostLikelyTimeOfStartOfCurrent = GetMostLikelyTimeOfStartOfCurrent(val);
				if (mostLikelyTimeOfStartOfCurrent.HasValue && mostLikelyTimeOfStartOfCurrent.Value < currentRunTime)
				{
					val.MarkExperimentStartedAt(val2.ExperimentId, mostLikelyTimeOfStartOfCurrent.Value);
					ULS.SendTraceTag(5817794u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "FeedbackAnalysis timer-job started ExperimentId = " + val2.ExperimentId + " at " + mostLikelyTimeOfStartOfCurrent.Value);
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(6148950u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "FeedbackAnalysis timer-job ExperimentId = " + val2.ExperimentId + " doesnt yet have a TimeLiveStart, waiting for PR/PwP/GIF to complete a run using the override parameters");
				}
			}
			if ((int)val2.State == 1 && val2.TimeLiveStart != FeedbackAnalysisConstants.ALongTimeFromNow && val2.TimeLiveStart.Add(val2.TargetEndTime - val2.TargetStartTime) <= currentRunTime)
			{
				val.MarkCurrentExperimentCompletedAt(currentRunTime);
				flag = true;
				ResetParameterFlags(val2.ExperimentId);
				flag2 = true;
			}
		}
		if (val2 == null || flag2)
		{
			Experiment nextAvailableExperiment = val.GetNextAvailableExperiment();
			if (nextAvailableExperiment != null)
			{
				nextAvailableExperiment.State = (ExperimentState)1;
				val.CurrentExperimentId = nextAvailableExperiment.ExperimentId;
				val2 = val.GetCurrentExperiment();
				FlagParameterDistribution(val2.ExperimentId);
				flag = true;
			}
			else
			{
				val2 = null;
			}
		}
		string text2 = ((object)val).ToString();
		if (flag)
		{
			faConfig["Experiments"] = text2;
		}
		if (val2 == null)
		{
			return string.Empty;
		}
		return text2;
	}

	private DateTime? GetMostLikelyTimeOfStartOfCurrent(ExperimentCollection experiments)
	{
		DateTime? time = null;
		if (experiments.CurrentExperimentId == experimentIdWithOverrideParams)
		{
			List<Model> modelDefinitionsFor = experiments.GetModelDefinitionsFor(experiments.CurrentExperimentId);
			CompletedRunOfAnalysisWithParamsFromFA("PeopleRelations", modelDefinitionsFor, ref time);
			CompletedRunOfAnalysisWithParamsFromFA("PopularWithPeople", modelDefinitionsFor, ref time);
			CompletedRunOfAnalysisWithParamsFromFA("GraphIndexFeeder", modelDefinitionsFor, ref time);
		}
		return time;
	}

	private void UpdateThatAnalysisConfigWithExperiments(string queuedExperiments, string dependentAnalysisName)
	{
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration(dependentAnalysisName);
		analysisConfiguration["Experiments"] = queuedExperiments;
		base.AnalysisEngineAgent.SetAnalysisConfiguration(dependentAnalysisName, analysisConfiguration);
	}

	private void CompletedRunOfAnalysisWithParamsFromFA(string analysisName, List<Model> modelsInExperiment, ref DateTime? time)
	{
		bool flag = false;
		foreach (Model item in modelsInExperiment)
		{
			if (item.AnalysisNameToOverrideFeatureWeights.ContainsKey(analysisName))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		try
		{
			AnalysisInfo analysis = base.AnalysisEngineAgent.GetAnalysis(analysisName);
			DateTime dateTime = analysis.LastRunCompletedStartTime ?? DateTime.MaxValue;
			DateTime value = analysis.LastRunCompletedTime ?? DateTime.MinValue;
			if (dateTime.CompareTo(runTimeWithOverrideParams) > 0 && (!time.HasValue || (time.HasValue && value.CompareTo(time) > 0)))
			{
				time = value;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5817797u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, LocalUlsLogSourceName + " : Error obtaining runtimes of {0} for book-keeping. Exception: {1}", new object[2] { analysisName, ex.Message });
		}
	}

	private void FlagParameterDistribution(string experimentId)
	{
		runTimeWithOverrideParams = currentRunTime;
		experimentIdWithOverrideParams = experimentId;
		ULS.SendTraceTag(5817796u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, LocalUlsLogSourceName + " : PopularWithPeople, PeopleRelations and GIF timer jobs will be run with override parameters for ExperimentId = " + experimentId);
	}

	private void ResetParameterFlags(string experimentId)
	{
		runTimeWithOverrideParams = DateTime.MinValue;
		experimentIdWithOverrideParams = string.Empty;
		ULS.SendTraceTag(5817795u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, LocalUlsLogSourceName + " : ExperimentId = " + experimentId + " completed at " + currentRunTime);
	}

	protected override void ExecuteInternal(IAnalysisEngineAgent analysisEngine)
	{
		LocalUlsLogSourceName = string.Format(CultureInfo.InvariantCulture, "{0}Timerjob-{1}", new object[2]
		{
			((SPPersistedObject)this).Name,
			base.SsaId
		});
		base.ExecuteInternal(analysisEngine);
	}

	internal override void OnAnalysisCompleted()
	{
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("FeedbackAnalysis");
		StringBuilder stringBuilder = new StringBuilder();
		if (analysisConfiguration.ContainsKey("FeedbackAnalysisEnabled") && bool.TryParse(analysisConfiguration["FeedbackAnalysisEnabled"], out var result) && result)
		{
			stringBuilder.AppendFormat("FeedbackAnalysisEnabled={0}\t", bool.TrueString);
		}
		else
		{
			stringBuilder.AppendFormat("FeedbackAnalysisEnabled={0}\t", bool.FalseString);
		}
		if (analysisConfiguration.ContainsKey("AnalysisRuntimeOverride"))
		{
			stringBuilder.AppendFormat("AnalysisRuntime={0}\t", analysisConfiguration["AnalysisRuntimeOverride"]);
		}
		else
		{
			stringBuilder.AppendFormat("AnalysisRuntime={0}\t", DateTime.UtcNow);
		}
		if (analysisConfiguration.ContainsKey("LastLoggingRunTime"))
		{
			stringBuilder.AppendFormat("LastLoggingRunTimeKey={0}\t", analysisConfiguration["LastLoggingRunTime"]);
		}
		if (analysisConfiguration.ContainsKey("RunLogging"))
		{
			stringBuilder.AppendFormat("RunLoggingKey={0}\t", analysisConfiguration["RunLogging"]);
		}
		string arg = (analysisConfiguration.ContainsKey("Experiments") ? analysisConfiguration["Experiments"] : string.Empty);
		stringBuilder.AppendFormat("Experiments={0}", arg);
		stringBuilder.AppendFormat("runTimeWithOverrideParams={0}\t", runTimeWithOverrideParams.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat("experimentIdWithOverrideParams={0}\t", experimentIdWithOverrideParams);
		ULS.SendTraceTag(6317589u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: Analysis completed with the following parameters = {1}", new object[2]
		{
			LocalUlsLogSourceName,
			stringBuilder.ToString()
		});
		base.OnAnalysisCompleted();
	}
}

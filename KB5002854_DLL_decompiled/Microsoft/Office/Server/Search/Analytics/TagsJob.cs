using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("303C23CE-D84E-44F6-A64A-4B419D388352")]
public sealed class TagsJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	private const string FullRematchKey = "FullRematch";

	private const string DetectOrphanTagNodesKey = "DetectOrphanTagNodes";

	private const string FullRematchIntervalKey = "FullRematchInterval";

	private const int DefaultFullRematchIntervalInHours = 6;

	private const string DetectOrphanTagNodesIntervalKey = "DetectOrphanTagNodesInterval";

	private const int DefaultDetectOrphanTagNodesIntervalInHours = 24;

	public const string AnalysisName = "Tags";

	[Persisted]
	private DateTime lastFullRematch = DateTime.MinValue;

	[Persisted]
	private DateTime lastDetectOrphanTagNodes = DateTime.MinValue;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromMinutes(20.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal DateTime LastFullRematch
	{
		get
		{
			return lastFullRematch;
		}
		set
		{
			SetValue(ref lastFullRematch, value);
		}
	}

	internal DateTime LastDetectOrphanTagNodes
	{
		get
		{
			return lastDetectOrphanTagNodes;
		}
		set
		{
			SetValue(ref lastDetectOrphanTagNodes, value);
		}
	}

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.Tags.TagsAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public TagsJob()
	{
		SetAnalysisSchedule();
	}

	public TagsJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "Tags", parent)
	{
		SetAnalysisSchedule();
	}

	internal override void PreStartTasks()
	{
		base.PreStartTasks();
		LinksStoreCollection linksStores = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName).LinksStores;
		TagsTableAndSprocsHelper tagsTableAndSprocsHelper = new TagsTableAndSprocsHelper(new LinksStoreCollectionWrapper(linksStores));
		ULS.SendTraceTag(5817753u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Ensuring TagsTable & Sprocs exists. Provision what is missing.");
		tagsTableAndSprocsHelper.CreateObjects();
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("Tags");
		HandleFullRematch(analysisConfiguration);
		HandleDetectOrphanTagNodes(analysisConfiguration);
		HandleTenantMoveImportRename(analysisConfiguration, linksStores);
		base.AnalysisEngineAgent.SetAnalysisConfiguration("Tags", analysisConfiguration);
	}

	private void HandleTenantMoveImportRename(Dictionary<string, string> config, LinksStoreCollection lsc)
	{
		IEnumerable<SearchLinksDatabase> databases = lsc.Select((LinksStore store) => store.Database);
		AnalyticsJobUtils.RenameImportTablesForAnalysis("Tags", databases);
		config["ProcessImportTables"] = (AnalyticsJobUtils.ProcessingTablesExists("Tags", databases) ? bool.TrueString : bool.FalseString);
	}

	private void HandleFullRematch(Dictionary<string, string> analysisConfig)
	{
		int num = (analysisConfig.ContainsKey("FullRematchInterval") ? int.Parse(analysisConfig["FullRematchInterval"], CultureInfo.InvariantCulture) : 6);
		DateTime currentTime = Scheduler.CurrentTime;
		if (num >= 0 && LastFullRematch.AddHours(num) <= currentTime)
		{
			ULS.SendTraceTag(7909464u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "Time to do a full rematch for content ids");
			analysisConfig["FullRematch"] = bool.TrueString;
		}
		else
		{
			analysisConfig["FullRematch"] = bool.FalseString;
		}
	}

	private void HandleDetectOrphanTagNodes(Dictionary<string, string> analysisConfig)
	{
		int num = (analysisConfig.ContainsKey("DetectOrphanTagNodesInterval") ? int.Parse(analysisConfig["DetectOrphanTagNodesInterval"], CultureInfo.InvariantCulture) : 24);
		DateTime currentTime = Scheduler.CurrentTime;
		if (num >= 0 && LastDetectOrphanTagNodes.AddHours(num) <= currentTime)
		{
			ULS.SendTraceTag(7909465u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "Time to detect orphan tag nodes");
			analysisConfig["DetectOrphanTagNodes"] = bool.TrueString;
			LastDetectOrphanTagNodes = currentTime;
		}
		else
		{
			analysisConfig["DetectOrphanTagNodes"] = bool.FalseString;
		}
	}

	internal override void OnAnalysisCompleted()
	{
		base.OnAnalysisCompleted();
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("Tags");
		HandleTenantMoveCompleted(analysisConfiguration);
		HandleFullRematchCompleted(analysisConfiguration);
		base.AnalysisEngineAgent.SetAnalysisConfiguration("Tags", analysisConfiguration);
	}

	private void HandleTenantMoveCompleted(Dictionary<string, string> analysisConfig)
	{
		SearchServiceApplication searchServiceApplication = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		if (analysisConfig.ContainsKey("ProcessImportTables") && analysisConfig["ProcessImportTables"] == bool.TrueString)
		{
			analysisConfig["ProcessImportTables"] = bool.FalseString;
			IEnumerable<SearchLinksDatabase> databases = searchServiceApplication.LinksStores.Select((LinksStore store) => store.Database);
			AnalyticsJobUtils.DropImportTablesForAnalysis("Tags", databases);
		}
	}

	private void HandleFullRematchCompleted(Dictionary<string, string> analysisConfig)
	{
		if (analysisConfig.ContainsKey("FullRematch") && analysisConfig["FullRematch"] == bool.TrueString)
		{
			LastFullRematch = CurrentRunStartTime;
		}
	}

	internal override bool CanStart()
	{
		List<Tuple<string, bool>> list = new List<Tuple<string, bool>>();
		list.Add(new Tuple<string, bool>("SignalStoreInput", item2: true));
		List<Tuple<string, bool>> deps = list;
		return HasAnyOfDependenciesRunSinceLastSchedule(deps);
	}

	protected override void ExecuteInternal(IAnalysisEngineAgent analysisEngine)
	{
		if (analysisEngine == null)
		{
			throw new ArgumentNullException("analysisEngine");
		}
		AnalysisInfo analysis = analysisEngine.GetAnalysis(((SPPersistedObject)this).Name);
		if (analysis.CacheClear)
		{
			ULS.SendTraceTag(7909466u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Detected cache clear, scheduling next run immediately", new object[1] { base.UlsPrefix });
			NextScheduledRun = DateTime.Now;
		}
		base.ExecuteInternal(analysisEngine);
	}
}

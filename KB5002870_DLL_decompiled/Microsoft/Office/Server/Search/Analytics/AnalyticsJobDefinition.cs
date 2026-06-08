using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Flighting;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("205563AE-E747-495A-AF99-D6C0118512AA")]
public class AnalyticsJobDefinition : SPJobDefinition
{
	internal static readonly string JobScheduleString = "every 10 minutes";

	internal static readonly string UlsPrefix = "[Analytics Timer Job]";

	private static Dictionary<string, string> _supportedAnalysisJobTypeStrings = new Dictionary<string, string>
	{
		{
			"SearchAnalytics",
			typeof(SearchAnalyticsJob).AssemblyQualifiedName
		},
		{
			"SearchReports",
			typeof(SearchReportsJob).AssemblyQualifiedName
		},
		{
			"UsageAnalytics",
			typeof(SimpleUsageAnalyticsJob).AssemblyQualifiedName
		}
	};

	private static Dictionary<string, string> _spoAnalysisJobTypeStrings = new Dictionary<string, string>();

	private static Dictionary<string, string> _graphAnalyticsJobTypeStrings = new Dictionary<string, string>
	{
		{
			"FeedbackAnalysis",
			typeof(FeedbackAnalysisJob).AssemblyQualifiedName
		},
		{
			"BuzzCounts",
			typeof(BuzzCountsJob).AssemblyQualifiedName
		},
		{
			"GraphIndexFeeder",
			typeof(GraphIndexFeederJob).AssemblyQualifiedName
		},
		{
			"PeopleRelations",
			typeof(PeopleRelationsJob).AssemblyQualifiedName
		},
		{
			"SignalStoreInput",
			typeof(SignalStoreInputJob).AssemblyQualifiedName
		},
		{
			"PopularWithPeople",
			typeof(PopularWithPeopleJob).AssemblyQualifiedName
		},
		{
			"TagCompletion",
			typeof(TagCompletionJob).AssemblyQualifiedName
		},
		{
			"Tags",
			typeof(TagsJob).AssemblyQualifiedName
		},
		{
			"Doc2DocRecommendations",
			typeof(Doc2DocRecommendationsJob).AssemblyQualifiedName
		},
		{
			"Sites",
			typeof(SitesJob).AssemblyQualifiedName
		}
	};

	private static Dictionary<string, string> _unSupportedAnalysisJobTypeStrings = new Dictionary<string, string>
	{
		{
			"ExternalContent",
			typeof(ExternalContentJob).AssemblyQualifiedName
		},
		{
			"EmailNotifications",
			typeof(EmailNotificationsJob).AssemblyQualifiedName
		},
		{
			"ModernGroups",
			typeof(ModernGroupsJob).AssemblyQualifiedName
		},
		{
			"PeopleExpertiseExtractor",
			typeof(PeopleExpertiseExtractorJob).AssemblyQualifiedName
		},
		{
			"PeopleDictionaryCompilation",
			typeof(PeopleDictionaryCompilationJob).AssemblyQualifiedName
		},
		{
			"QueryCompletionAnalysis",
			typeof(QueryCompletionAnalysisJob).AssemblyQualifiedName
		},
		{
			"QueryCompletionPersonalization",
			typeof(QueryCompletionPersonalizationAnalysisJob).AssemblyQualifiedName
		}
	};

	private static List<List<object>> DarkAnalysesJobInfo = new List<List<object>>
	{
		new List<object>
		{
			"AzureInput",
			typeof(AzureInputJob).AssemblyQualifiedName,
			"TWSAzureInputJob",
			false
		},
		new List<object>
		{
			"Changelog",
			typeof(ChangelogJob).AssemblyQualifiedName,
			"TWSChangelogJob",
			false
		},
		new List<object>
		{
			"LinksStoreInput",
			typeof(LinksStoreInputJob).AssemblyQualifiedName,
			"TWSRemoveLinksStoreInput",
			true
		},
		new List<object>
		{
			"PurgeArdb",
			typeof(PurgeArdbJob).AssemblyQualifiedName,
			"TWSPurgeArdbJob",
			false
		}
	};

	[Persisted]
	private readonly string _ssaDisplayName;

	[Persisted]
	private readonly Guid _ssaId;

	[Persisted]
	private DateTime _timeToLogSignalStoreStatistics = DateTime.UtcNow;

	[Persisted]
	private int _detectMisbehavingUsersNumberOfSignalsThreshold = 600;

	private string EventLogPrefix => string.Format(CultureInfo.InvariantCulture, "Analytics timer job-{0}", new object[1] { _ssaId });

	private static Dictionary<string, string> SupportedAnalysisJobTypeStrings
	{
		get
		{
			Dictionary<string, string> dictionary = _supportedAnalysisJobTypeStrings;
			if (SearchAdminUtils.IsSpo())
			{
				Dictionary<string, string> dictionary2 = (IsFeatureEnabled("TWSDisableGraphAnalytics") ? new Dictionary<string, string>() : _graphAnalyticsJobTypeStrings);
				dictionary = MergeJobs(new Dictionary<string, string>[3] { _supportedAnalysisJobTypeStrings, _spoAnalysisJobTypeStrings, dictionary2 });
			}
			RegisterDarkAnalyses(dictionary);
			return dictionary;
		}
	}

	private static Dictionary<string, string> UnsupportedAnalysisJobTypeStrings
	{
		get
		{
			Dictionary<string, string> dictionary = _unSupportedAnalysisJobTypeStrings;
			if (!SearchAdminUtils.IsSpo())
			{
				dictionary = MergeJobs(new Dictionary<string, string>[3] { _unSupportedAnalysisJobTypeStrings, _spoAnalysisJobTypeStrings, _graphAnalyticsJobTypeStrings });
			}
			if (IsFeatureEnabled("TWSDisableGraphAnalytics"))
			{
				dictionary = MergeJobs(new Dictionary<string, string>[2] { dictionary, _graphAnalyticsJobTypeStrings });
			}
			RegisterDarkAnalyses(dictionary, register: false);
			return dictionary;
		}
	}

	private static Dictionary<string, Type> SupportedAnalysisJobTypes => GetAnalysisJobTypes(SupportedAnalysisJobTypeStrings);

	private static Dictionary<string, Type> UnsupportedAnalysisJobTypes => GetAnalysisJobTypes(UnsupportedAnalysisJobTypeStrings);

	public IEnumerable<AnalyticsJobBase> Analyses
	{
		get
		{
			IList<AnalyticsJobBase> list = new List<AnalyticsJobBase>();
			foreach (KeyValuePair<string, Type> supportedAnalysisJobType in SupportedAnalysisJobTypes)
			{
				AnalyticsJobBase persistedObject;
				try
				{
					persistedObject = GetPersistedObject(supportedAnalysisJobType.Key, supportedAnalysisJobType.Value);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3150175u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Failed to retrieve persisted object with type {1} for analysis {2}. Will try again later: {3}", new object[4] { UlsPrefix, supportedAnalysisJobType.Value, supportedAnalysisJobType.Key, ex });
					continue;
				}
				if ((SPPersistedObject)(object)persistedObject != (SPPersistedObject)null)
				{
					list.Add(persistedObject);
				}
			}
			return list;
		}
	}

	public override string DisplayName => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Analytics_TimerJobName, CultureInfo.CurrentUICulture), new object[1] { _ssaDisplayName });

	public override string Description => StringResourceManager.GetStringWithCultureInfo(LocStringId.Analytics_TimerJobDesc, CultureInfo.CurrentUICulture);

	public AnalyticsJobDefinition()
	{
	}

	public AnalyticsJobDefinition(Guid ssaId, string ssaDisplayName, SearchService service, SearchServiceApplication application)
		: base(GetName(ssaId), (SPService)(object)service, GetServer(application), (SPJobLockType)2)
	{
		_ssaDisplayName = ssaDisplayName;
		_ssaId = ssaId;
	}

	private static void RegisterDarkAnalyses(Dictionary<string, string> jobs, bool register = true, bool logToUls = false)
	{
		foreach (List<object> item in DarkAnalysesJobInfo)
		{
			string text = (string)item[0];
			string value = (string)item[1];
			bool flag = IsFeatureEnabled(item[2]);
			if ((bool)item[3])
			{
				flag = !flag;
			}
			if ((register && flag) || (!register && !flag))
			{
				if (logToUls)
				{
					ULS.SendTraceTag(3549088u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "Dark code for {0} job is [{1}]", new object[2]
					{
						text,
						register ? "ENABLED" : "DISABLED"
					});
				}
				jobs[text] = value;
			}
			else if (((register && !flag) || (!register && flag)) && jobs.ContainsKey(text))
			{
				jobs.Remove(text);
			}
		}
	}

	private static bool IsFeatureEnabled(object feature)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (feature is string)
		{
			Flighting.InitializeSharePointFlighting();
			return Flighting.IsFeatureEnabled((string)feature);
		}
		ExpFeatureId val = (ExpFeatureId)feature;
		return VariantConfiguration.IsFeatureEnabled(val);
	}

	private static Dictionary<string, string> MergeJobs(IEnumerable<Dictionary<string, string>> jobCollections)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (Dictionary<string, string> jobCollection in jobCollections)
		{
			foreach (KeyValuePair<string, string> item in jobCollection)
			{
				if (!dictionary.ContainsKey(item.Key))
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		return dictionary;
	}

	private static void AddSupportedJobType(string analysisName, string typeName)
	{
		_supportedAnalysisJobTypeStrings[analysisName] = typeName;
	}

	private static void RemoveSupportedJobType(string analysisName)
	{
		_supportedAnalysisJobTypeStrings.Remove(analysisName);
	}

	private static void AddUnsupportedJobType(string analysisName, string typeName)
	{
		_unSupportedAnalysisJobTypeStrings[analysisName] = typeName;
	}

	private static void RemoveUnsupportedJobType(string analysisName)
	{
		_unSupportedAnalysisJobTypeStrings.Remove(analysisName);
	}

	private static Dictionary<string, Type> GetAnalysisJobTypes(Dictionary<string, string> analysesJobTypeStrings)
	{
		Dictionary<string, Type> dictionary = new Dictionary<string, Type>();
		foreach (KeyValuePair<string, string> analysesJobTypeString in analysesJobTypeStrings)
		{
			string text = analysesJobTypeString.Value;
			try
			{
				text = string.Format(CultureInfo.InvariantCulture, analysesJobTypeString.Value, new object[2] { "16.0.0.0", "71e9bce111e9429c" });
				Type type = Type.GetType(text);
				if (type == null)
				{
					throw new AnalyticsJobDefinitionException("Type.GetType() returned null");
				}
				dictionary[analysesJobTypeString.Key] = type;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3150168u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Failed to get job type {1} for analysis {2}, will try again later. Error: {3}", new object[4] { UlsPrefix, text, analysesJobTypeString.Key, ex });
			}
		}
		return dictionary;
	}

	internal static void RegisterAnalysis(string analysisName, string jobTypeName)
	{
		if (SupportedAnalysisJobTypeStrings.ContainsKey(analysisName))
		{
			throw new ArgumentException("Analysis already registered");
		}
		AddSupportedJobType(analysisName, jobTypeName);
		ULS.SendTraceTag(3150169u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Registered analysis {1} with job type {2} in the analytics timer job", new object[3] { UlsPrefix, analysisName, jobTypeName });
	}

	internal void RegisterAnalyses()
	{
		RegisterMissingPersistedObjects();
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, _ssaId, EventLogPrefix, ((SPPersistedObject)this).DisplayName);
		try
		{
			RegisterMissingAnalyses(AnalyticsJobUtils.GetAnalysisEngine(val, EventLogPrefix, ((SPPersistedObject)this).DisplayName));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void UnregisterRemovedAnalyses(IAnalysisEngineAgent analysisEngine)
	{
		foreach (KeyValuePair<string, Type> unsupportedAnalysisJobType in UnsupportedAnalysisJobTypes)
		{
			string analysisName = unsupportedAnalysisJobType.Key;
			Type value = unsupportedAnalysisJobType.Value;
			try
			{
				AnalyticsJobBase persistedObject = GetPersistedObject(analysisName, value);
				if ((SPPersistedObject)(object)persistedObject != (SPPersistedObject)null)
				{
					((SPPersistedObject)persistedObject).Delete();
					ULS.SendTraceTag(3150170u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Deleted persisted object with job type {1} for analysis {2}", new object[3] { UlsPrefix, value, analysisName });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3150171u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Failed to deleted persisted object with job type {1} for analysis {2}. Will try again later: {3}", new object[4] { UlsPrefix, value, analysisName, ex });
			}
			try
			{
				if (analysisEngine.GetAnalyses().Any((AnalysisInfo registered) => string.Equals(registered.Name, analysisName, StringComparison.OrdinalIgnoreCase)))
				{
					analysisEngine.UnregisterAnalysis(analysisName);
					ULS.SendTraceTag(3150172u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Unregistered analysis {1} with job type {2} from the analysis engine", new object[3] { UlsPrefix, analysisName, value });
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(3150173u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Failed to unregister analysis {1} with job type {2} from the analysis engine. Will try again later: {3}", new object[4] { UlsPrefix, analysisName, value, ex2 });
			}
		}
	}

	internal static void UnregisterAnalysis(string analysisName)
	{
		if (!SupportedAnalysisJobTypeStrings.ContainsKey(analysisName))
		{
			throw new KeyNotFoundException("Analysis is not registered");
		}
		string typeName = SupportedAnalysisJobTypeStrings[analysisName];
		RemoveSupportedJobType(analysisName);
		AddUnsupportedJobType(analysisName, typeName);
		ULS.SendTraceTag(3150174u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Analysis {1} unregistered from the analytics timer job", new object[2] { UlsPrefix, analysisName });
	}

	internal static void RemoveAnalysisType(string analysisName)
	{
		RemoveSupportedJobType(analysisName);
		RemoveUnsupportedJobType(analysisName);
	}

	private AnalyticsJobBase GetPersistedObject(string analysisName, Type jobType)
	{
		Type typeFromHandle = typeof(AnalyticsJobDefinition);
		MethodInfo method = typeFromHandle.GetMethod("GetChild", new Type[1] { typeof(string) });
		MethodInfo methodInfo = method.MakeGenericMethod(jobType);
		return (AnalyticsJobBase)methodInfo.Invoke(this, new object[1] { analysisName });
	}

	private void AddPersistedObject(Type jobType)
	{
		Type[] types = new Type[2]
		{
			typeof(Guid),
			typeof(SPPersistedObject)
		};
		AnalyticsJobBase analyticsJobBase;
		try
		{
			ConstructorInfo constructor = jobType.GetConstructor(types);
			if (constructor == null)
			{
				throw new AnalyticsJobDefinitionException("Analytics job object missing constructor: (Guid ssaId, SPPersistedObject parent)");
			}
			analyticsJobBase = (AnalyticsJobBase)constructor.Invoke(new object[2] { _ssaId, this });
			if ((SPPersistedObject)(object)analyticsJobBase == (SPPersistedObject)null)
			{
				throw new AnalyticsJobDefinitionException("Analytics job object was null");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3150176u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)10, "{0} Failed to create new persisted object of type {1}: {2}", new object[3] { UlsPrefix, jobType, ex });
			return;
		}
		try
		{
			((SPPersistedObject)analyticsJobBase).Update();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3150177u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Failed to update new persisted object of type {1}, will try again later. Error: {2}", new object[3] { UlsPrefix, jobType, ex2 });
		}
	}

	private void RegisterMissingPersistedObjects()
	{
		foreach (KeyValuePair<string, Type> supportedAnalysisJobType in SupportedAnalysisJobTypes)
		{
			AnalyticsJobBase persistedObject;
			try
			{
				persistedObject = GetPersistedObject(supportedAnalysisJobType.Key, supportedAnalysisJobType.Value);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3150178u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Failed to retrieve persisted object with type {1} for analysis {2}. Will try again later: {3}", new object[4] { UlsPrefix, supportedAnalysisJobType.Value, supportedAnalysisJobType.Key, ex });
				continue;
			}
			if ((SPPersistedObject)(object)persistedObject == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(3150179u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Registering missing persisted object with type {1} for analysis {2}", new object[3] { UlsPrefix, supportedAnalysisJobType.Value, supportedAnalysisJobType.Key });
				AddPersistedObject(supportedAnalysisJobType.Value);
			}
		}
	}

	public AnalyticsJobBase GetAnalysis(Type type)
	{
		foreach (AnalyticsJobBase analysis in Analyses)
		{
			if (((object)analysis).GetType() == type)
			{
				return analysis;
			}
		}
		return null;
	}

	private void AddAnalysisJobs(SPPersistedObject parent)
	{
		Type[] types = new Type[2]
		{
			typeof(Guid),
			typeof(SPPersistedObject)
		};
		foreach (KeyValuePair<string, Type> supportedAnalysisJobType in SupportedAnalysisJobTypes)
		{
			ULS.SendTraceTag(2168006u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Creating {1} to handle the {2} analysis", new object[3] { UlsPrefix, supportedAnalysisJobType.Value, supportedAnalysisJobType.Key });
			AnalyticsJobBase analyticsJobBase = (AnalyticsJobBase)supportedAnalysisJobType.Value.GetConstructor(types).Invoke(new object[2] { _ssaId, parent });
			((SPPersistedObject)analyticsJobBase).Update();
		}
	}

	private static string GetName(Guid ssaId)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.Analytics_TimerJobName), new object[1] { ssaId });
	}

	private void RegisterMissingAnalyses(IAnalysisEngineAgent analysisEngine)
	{
		IList<AnalysisInfo> analyses = analysisEngine.GetAnalyses();
		Dictionary<Type, string> dictionary = SupportedAnalysisJobTypes.ToDictionary((KeyValuePair<string, Type> x) => x.Value, (KeyValuePair<string, Type> x) => x.Key);
		foreach (AnalyticsJobBase analysis in Analyses)
		{
			if (!dictionary.ContainsKey(((object)analysis).GetType()))
			{
				ULS.SendTraceTag(3150208u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)10, "{0} Missing name for analysis type {1}", new object[2]
				{
					UlsPrefix,
					((object)analysis).GetType()
				});
				continue;
			}
			string name = dictionary[((object)analysis).GetType()];
			if (!analyses.Any((AnalysisInfo registered) => string.Equals(registered.Name, name, StringComparison.OrdinalIgnoreCase)))
			{
				ULS.SendTraceTag(3150209u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Registering Analysis {1} ({2}) with analysis engine", new object[3] { UlsPrefix, name, analysis.AnalysisTypeName });
				try
				{
					analysisEngine.RegisterAnalysis(name, analysis.AnalysisTypeName);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3150210u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Failed to register analysis {1} with analysis engine, will try again: {2}", new object[3] { UlsPrefix, name, ex });
				}
			}
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (((SPJobDefinition)this).IsDisabled || (int)((SPPersistedObject)this).Status != 0)
		{
			ULS.SendTraceTag(1975119u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Job is disabled or service not online: IsDisabled={1} Status={2}", new object[3]
			{
				UlsPrefix,
				((SPJobDefinition)this).IsDisabled,
				((SPPersistedObject)this).Status
			});
			return;
		}
		GenerateAnalyticsSprocsAndTables(checkForExisting: true);
		ExecuteAnalyticsJobs();
		if (SearchAdminUtils.IsSpo())
		{
			bool ssaPaused = IsSSAPaused();
			ExecuteSignalStoreJobs(ssaPaused, new VariantConfigurationWrapper());
		}
	}

	internal virtual bool IsSSAPaused()
	{
		SearchServiceApplication searchServiceApplication = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, _ssaId, EventLogPrefix, _ssaDisplayName);
		return searchServiceApplication.IsPaused() != 0;
	}

	internal SearchServiceApplication GetSSA()
	{
		return AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, _ssaId, EventLogPrefix, _ssaDisplayName);
	}

	internal void CreateSignalStoreAndSetPermissions(Microsoft.Office.Server.Search.Analytics.SignalStore.SignalStore store)
	{
		try
		{
			ULS.SendTraceTag(6877325u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)100, "{0} Calling create signal store in timerjob", new object[1] { UlsPrefix });
			store.CreateSignalStoreAndSetPermissions();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6877326u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)10, "{0} Got an exception when trying to create signal store and set permissions with exception {1}", new object[2] { UlsPrefix, ex });
		}
	}

	internal virtual bool ExecuteSignalStoreJobs(bool ssaPaused, IVariantConfiguration variantConfiguration)
	{
		if (ssaPaused)
		{
			ULS.SendTraceTag(4825891u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} SSA is paused, will skip SignalStore jobs", new object[1] { UlsPrefix });
			return false;
		}
		SearchServiceApplication sSA = GetSSA();
		AnalyticsReportingStoreCollectionWrapper item = new AnalyticsReportingStoreCollectionWrapper(sSA.AnalyticsReportingStores);
		List<AbstractSignalStorePartitionCollection> list = new List<AbstractSignalStorePartitionCollection>();
		list.Add(item);
		Microsoft.Office.Server.Search.Analytics.SignalStore.SignalStore store = new Microsoft.Office.Server.Search.Analytics.SignalStore.SignalStore(new SignalStoreDbCollection(list));
		CreateSignalStoreAndSetPermissions(store);
		DeleteExpiredSignals();
		LogSignalStoreStatistics();
		if (variantConfiguration.IsFeatureEnabled(((object)(ExpFeatureId)26).ToString()))
		{
			DetectMisbehavingUsersAndAddToExclusionList();
			UnblockExpiredUsersInExcludedUsersList();
		}
		return true;
	}

	internal void GenerateAnalyticsSprocsAndTables(bool checkForExisting)
	{
		LinksStoreCollection linksStores = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, _ssaId, UlsPrefix, ((SPPersistedObject)this).DisplayName).LinksStores;
		LinksStoreCollectionWrapper linksStoreCollectionWrapper = new LinksStoreCollectionWrapper(linksStores);
		DOUSprocHelper dOUSprocHelper = new DOUSprocHelper(linksStoreCollectionWrapper);
		if (checkForExisting)
		{
			ULS.SendTraceTag(22157397u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Checking if DOU sproc exists.", new object[1] { UlsPrefix });
			if (dOUSprocHelper.DOUSprocExists())
			{
				ULS.SendTraceTag(22157398u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Found the DOU sproc, no need to create new analytics sprocs.", new object[1] { UlsPrefix });
				return;
			}
		}
		ULS.SendTraceTag(22157399u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Ensuring tables, sprocs and other SQL resources exists for analytics. Provision what is missing.", new object[1] { UlsPrefix });
		TagsTableAndSprocsHelper tagsTableAndSprocsHelper = new TagsTableAndSprocsHelper(linksStoreCollectionWrapper);
		tagsTableAndSprocsHelper.CreateObjects();
		BuzzCountTableAndSprocsHelper buzzCountTableAndSprocsHelper = new BuzzCountTableAndSprocsHelper(linksStoreCollectionWrapper);
		buzzCountTableAndSprocsHelper.CreateBuzzCountsTablesAndSprocs();
		FollowsTableAndSprocsHelper followsTableAndSprocsHelper = new FollowsTableAndSprocsHelper(linksStoreCollectionWrapper);
		followsTableAndSprocsHelper.CreateObjects();
		InfeedTableAndSprocsHelper infeedTableAndSprocsHelper = new InfeedTableAndSprocsHelper(linksStoreCollectionWrapper);
		infeedTableAndSprocsHelper.CreateInfeedTablesAndSprocs();
		SignalStoreInputTableAndSprocsHelper signalStoreInputTableAndSprocsHelper = new SignalStoreInputTableAndSprocsHelper(linksStoreCollectionWrapper);
		signalStoreInputTableAndSprocsHelper.CreateBatchLookupTypeAndSproc();
		ULS.SendTraceTag(22157400u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Done provisioning SQL resources for analytics. Will provision the DOU sproc", new object[1] { UlsPrefix });
		dOUSprocHelper.CreateDOUSprocs();
		ULS.SendTraceTag(22157401u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Done provisioning DOU sproc.", new object[1] { UlsPrefix });
	}

	internal virtual void ExecuteAnalyticsJobs()
	{
		try
		{
			Dictionary<string, string> jobs = new Dictionary<string, string>();
			RegisterDarkAnalyses(jobs, register: true, logToUls: true);
			RegisterDarkAnalyses(jobs, register: false, logToUls: true);
			RegisterMissingPersistedObjects();
			SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, _ssaId, EventLogPrefix, ((SPPersistedObject)this).DisplayName);
			try
			{
				IAnalysisEngineAgent analysisEngine = AnalyticsJobUtils.GetAnalysisEngine(val, EventLogPrefix, ((SPPersistedObject)this).DisplayName);
				RegisterMissingAnalyses(analysisEngine);
				UnregisterRemovedAnalyses(analysisEngine);
				ULS.SendTraceTag(1975120u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Initiating the timerjobs for individual analyses", new object[1] { UlsPrefix });
				foreach (AnalyticsJobBase analysis in Analyses)
				{
					try
					{
						AnalyticsJobBase analyticsJobBase = (AnalyticsJobBase)((SPPersistedObject)analysis).Clone();
						analyticsJobBase.Execute(analysisEngine);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1975121u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Timerjob for {1} failed to run: {2}", new object[3]
						{
							UlsPrefix,
							((SPPersistedObject)analysis).Name,
							ex
						});
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1975122u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Unable to run analytics jobs. Will try again next timerjob poll. Exception: {1}", new object[2] { UlsPrefix, ex2 });
		}
		ULS.SendTraceTag(1975123u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)100, "{0} Timerjobs for individual analyses done", new object[1] { UlsPrefix });
	}

	private void LogSignalStoreStatistics()
	{
		try
		{
			if (!(_timeToLogSignalStoreStatistics <= DateTime.UtcNow))
			{
				return;
			}
			_timeToLogSignalStoreStatistics = DateTime.UtcNow.AddHours(2.0);
			((SPPersistedObject)this).Update();
			SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, _ssaId, EventLogPrefix, ((SPPersistedObject)this).DisplayName));
			SignalStoreStatisticsSummary signalStoreStatistics = searchAnalyticsApi.SignalStore.GetSignalStoreStatistics();
			foreach (SignalStoreStatistics signalStoreStatistics2 in signalStoreStatistics.SignalStoreStatisticsList)
			{
				SlapiLogSignalStoreStatistics(signalStoreStatistics2);
			}
			SlapiLogSignalStoreStatistics(signalStoreStatistics.AggregatedSignalStoreStatistics);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4338690u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Error while fetching signal store statistics and logging to SLAPI. Will try again next timerjob poll. Exception: {1}", new object[2] { UlsPrefix, ex });
		}
	}

	private static void SlapiLogSignalStoreStatistics(SignalStoreStatistics s)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		SignalStoreDatabaseStatistics val = new SignalStoreDatabaseStatistics(s.LinksStoreName, s.ServerTotalDiskMb, s.ServerFreeDiskMb, s.SignalStoreDbLogTotalMb, s.SignalStoreDbLogUsedMb, s.SignalStoreDbLogFreeMb, s.SignalStoreDbTotalMb, s.SignalStoreDbFreeMb, s.SignalCount, s.SignalStoreTotalMb, s.SignalStoreDataMb, s.SignalStoreIndexSizeMb, s.SignalStoreFreeMb, s.AvgSignalFootPrintInBytes);
		((SPSimpleUsageEvent)val).WriteLog();
	}

	private void DeleteExpiredSignals()
	{
		try
		{
			SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, _ssaId, EventLogPrefix, ((SPPersistedObject)this).DisplayName));
			searchAnalyticsApi.SignalStore.DeleteExpiredSignals();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3760776u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Error while checking for expired signals. Will try again next timerjob poll. Exception: {1}", new object[2] { UlsPrefix, ex });
		}
	}

	private void DetectMisbehavingUsersAndAddToExclusionList()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, _ssaId, EventLogPrefix, ((SPPersistedObject)this).DisplayName));
			DateTime utcNow = DateTime.UtcNow;
			DateTime fromTime = utcNow.AddMinutes(-10.0);
			searchAnalyticsApi.SignalStore.DetectMisbehavingUsersAndAddToExclusionList(fromTime, utcNow, _detectMisbehavingUsersNumberOfSignalsThreshold);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4580114u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Error while detecting misbehaving users. Will try again next timerjob poll. Exception: {1}", new object[2] { UlsPrefix, ex });
		}
		finally
		{
			stopwatch.Stop();
			ULS.SendTraceTag(4580115u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Used {1} seconds detecting misbehaving users.", new object[2]
			{
				UlsPrefix,
				stopwatch.Elapsed.TotalSeconds
			});
		}
	}

	private void UnblockExpiredUsersInExcludedUsersList()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, _ssaId, EventLogPrefix, ((SPPersistedObject)this).DisplayName));
			TimeSpan timeSinceExpired = new TimeSpan(60, 0, 0, 0);
			searchAnalyticsApi.SignalStore.UnblockExpiredUsersInExcludedUsersList(timeSinceExpired);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4580116u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Error while unblocking expired users in excluded users list. Will try again next timerjob poll. Exception: {1}", new object[2] { UlsPrefix, ex });
		}
		finally
		{
			stopwatch.Stop();
			ULS.SendTraceTag(4580117u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Used {1} seconds unblocking expired users.", new object[2]
			{
				UlsPrefix,
				stopwatch.Elapsed.TotalSeconds
			});
		}
	}

	internal void SetDetectMisbehavingUsersNumberOfSignalsThreshold(int threshold)
	{
		_detectMisbehavingUsersNumberOfSignalsThreshold = threshold;
		((SPPersistedObject)this).Update();
	}

	internal static void RegisterJob(SearchServiceApplication application)
	{
		Guid id = ((SPPersistedObject)application).Id;
		ULS.SendTraceTag(1975124u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Register Analytics Timer Job for SSA {1}", new object[2] { UlsPrefix, id });
		SearchService local = SearchService.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1975125u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Search service not found, registering job failed for SSA {1}", new object[2] { UlsPrefix, id });
			return;
		}
		AnalyticsJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local).JobDefinitions).GetValue<AnalyticsJobDefinition>(GetName(id));
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1975126u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Analytics timer job already registered for SSA {1}", new object[2] { UlsPrefix, id });
			return;
		}
		ULS.SendTraceTag(1975127u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)100, "{0} Analytics timer job for SSA {1}", new object[2] { UlsPrefix, id });
		value = new AnalyticsJobDefinition(id, ((SPPersistedObject)application).DisplayName, local, application);
		SPSchedule schedule = SPSchedule.FromString(JobScheduleString);
		((SPJobDefinition)value).Schedule = schedule;
		((SPJobDefinition)value).IsDisabled = false;
		((SPPersistedObject)value).Update();
		value.AddAnalysisJobs((SPPersistedObject)(object)value);
		ULS.SendTraceTag(1975128u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Analytics timer job installed for SSA {1}", new object[2] { UlsPrefix, id });
	}

	internal static void UnregisterJob(SearchServiceApplication application)
	{
		SearchService local = SearchService.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1975129u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Failed to get Search Service. Aborting job unregistration", new object[1] { UlsPrefix });
			return;
		}
		AnalyticsJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local).JobDefinitions).GetValue<AnalyticsJobDefinition>(GetName(((SPPersistedObject)application).Id));
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1975130u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} DELETING: {1}", new object[2] { UlsPrefix, "AnalyticsJobDefinition" });
			((SPPersistedObject)value).Delete();
		}
	}

	internal static void UpgradeJob(SearchServiceApplication application)
	{
		string name = GetName(((SPPersistedObject)application).Id);
		ULS.SendTraceTag(1975131u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)20, "{0} Upgrading timer job {1}", new object[2] { UlsPrefix, name });
		SearchService local = SearchService.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1975132u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Failed to get Search Service. Aborting job upgrade", new object[1] { UlsPrefix });
			return;
		}
		AnalyticsJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local).JobDefinitions).GetValue<AnalyticsJobDefinition>(name);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1975133u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Timer job {1} not registered. Aborting job upgrade", new object[2] { UlsPrefix, name });
			return;
		}
		foreach (AnalyticsJobBase analysis in value.Analyses)
		{
			try
			{
				analysis.UpgradeJob();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1975134u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)15, "{0} Upgrade job failed for {1}. Exception: {2}", new object[3]
				{
					UlsPrefix,
					((SPPersistedObject)analysis).Name,
					ex
				});
				throw;
			}
		}
		((SPPersistedObject)value).Update();
		ULS.SendTraceTag(1975135u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Upgrade of timer job {1} complete", new object[2] { UlsPrefix, name });
	}

	private static SPServer GetServer(SearchServiceApplication application)
	{
		SPServer val = null;
		if ((SPPersistedObject)(object)application != (SPPersistedObject)null)
		{
			SearchServiceInstance searchServiceInstance = null;
			try
			{
				if (application.AdminComponent != null)
				{
					searchServiceInstance = application.AdminComponent.Server;
				}
				else
				{
					ULS.SendTraceTag(1975136u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} GetServer: SSA.AdminComponent == null", new object[1] { UlsPrefix });
				}
			}
			catch (Exception)
			{
			}
			if ((SPPersistedObject)(object)searchServiceInstance != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1975137u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} GetServer: Binding timer job to AdminComponent server", new object[1] { UlsPrefix });
				val = ((SPServiceInstance)searchServiceInstance).Server;
			}
			else
			{
				ULS.SendTraceTag(1975138u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} GetServer: Binding timer job to local server, no AdminComponent exists", new object[1] { UlsPrefix });
				val = SPServer.Local;
			}
		}
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null && val.Address != null)
		{
			ULS.SendTraceTag(1975139u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} GetServer: Bound timer job to {1}", new object[2] { UlsPrefix, val.Address });
		}
		return val;
	}
}

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.ContentEngine.NlpEvaluators;
using Microsoft.Ceres.ContentEngine.Processing.BuiltIn;
using Microsoft.Ceres.ContentEngine.Processing.Security;
using Microsoft.Ceres.CoreServices.Services.Configuration;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.InteractionEngine.Component;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Ims;
using Microsoft.Office.Server.Search.Query.Pipeline.Executors;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.Processing;
using Microsoft.Office.Server.Search.Query.SS14ImsLookup;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

public class QueryPipelineComponent : AbstractContainerConfigurable, IQueryPipelineService, ISchemaService, IInjectionResolved
{
	internal const string ProductivitySearchFlowName = "Microsoft.ProductivitySearchFlow";

	internal const string BestBetProviderFlowName = "Microsoft.BestBetProviderFlow";

	internal const string OpenSearchProviderFlowName = "Microsoft.OpenSearchProviderFlow";

	internal const string PersonalFavoritesProviderFlowName = "Microsoft.PersonalFavoritesProviderFlow";

	internal const string ExchangeSearchProviderFlowName = "Microsoft.ExchangeSearchProviderFlow";

	internal const string ParserExecutorName = "ParserExecutor";

	internal const string PostProcessorExecutorName = "PostProcessorExecutor";

	internal const string IndexLookupExecutorName = "IndexLookupExecutor";

	internal const string PeoplePreprocessorExecutorName = "PeoplePreprocessorExecutor";

	internal const string LinguisticQueryProcessingExecutorName = "LinguisticQueryProcessingExecutor";

	internal const string RecommendationSecurityTrimmerExecutorName = "RecommendationSecurityTrimmerExecutor";

	internal const string LinguisticPSFlowQueryProcessingExecutorName = "LinguisticPSFlowQueryProcessingExecutor";

	internal const string PropertyRetrievalFlowName = "Microsoft.PropertyRetrievalSearchFlow";

	internal const string ExploreSearchFlowName = "Microsoft.ExploreSearchFlow";

	internal const string SharePointSearchProviderFlow = "Microsoft.SharePointSearchProviderFlow";

	internal const string AllowPartialResultsPropertyName = "AllowPartialResults";

	internal const string QueryDateTimeCulturePropertyName = "QueryDateTimeCulture";

	internal const string FailOnParseExceptionPropertyName = "FailOnParseException";

	internal const string HasParseExceptionPropertyName = "HasParseException";

	internal const string WordBreakerLanguageName = "WordBreakerLanguage";

	internal const string TrimSelectPropertiesName = "TrimSelectProperties";

	private static string componentName = typeof(QueryPipelineComponent).FullName;

	internal static readonly Guid DefaultTenantId = new Guid("0C37852B-34D0-418E-91C6-2AC25AF4BE5B");

	internal static HashSet<string> MandatoryColumnPropertiesList = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "DocId" };

	internal static HashSet<string> RemoveMetaPropertyCandidateList = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private IEvaluatorBinder _QueryPipelineEvaluatorBinder;

	private QueryPipelineDatabase _QueryPipelineDatabase;

	private ExecutionModeCacheManager _ExecutionCacheManager;

	private EvaluationModeCacheManager _EvaluationCacheManager;

	private IEvaluationService _EvaluationService;

	private IOperatorDecorator _Decorator;

	private INodeLocal _NodeLocal;

	private string _NodeName = string.Empty;

	private QueryWatcher _queryWatcher = new QueryWatcher();

	private bool _Initialized;

	private ConcurrentDictionary<string, FixedFlowExecutorPool<QueryPipelineFlowExecutor>> _FlowExecutors = new ConcurrentDictionary<string, FixedFlowExecutorPool<QueryPipelineFlowExecutor>>();

	private ConcurrentDictionary<string, FlowExecutorPool<QueryPipelineFlowExecutor>> _MegaOperatorExecutors = new ConcurrentDictionary<string, FlowExecutorPool<QueryPipelineFlowExecutor>>();

	private QueryPipelineOperatorSource _QueryPipelineOperatorSource;

	private object schemaMutex = new object();

	private static ISchemaCatalogLookup schemaLookup;

	private readonly object _SourceBuilderLock = new object();

	private readonly object _EvaluatorBinderLock = new object();

	private static object _SyncRoot = new object();

	private bool isQueryPipelineEvaluatorBinderNotNull;

	private bool isContextTransformationEvaluatorBinderNotNull;

	private bool isSS14ImsLookupEvaluatorBinderNotNull;

	private bool isNlpEvaluatorBinderNotNull;

	private bool isCieEvaluatorBinderNotNull;

	private bool isMarsLookupEvaluatorBinderNotNull;

	private bool isSecurityEvaluatorBinderNotNull;

	private ConcurrentDictionary<Guid, Schema> _SchemaCollection = new ConcurrentDictionary<Guid, Schema>();

	public override Type ConfigurationType => typeof(IQueryPipelineComponentConfig);

	[Exposed]
	public IQueryPipelineService QueryPipelineService => this;

	[Injected]
	public IFlowHandleRegistry FlowHandleRegistry { get; set; }

	internal IEvaluatorBinder NlpEvaluatorBinder { get; private set; }

	internal IEvaluatorBinder ContextTransformationEvaluatorBinder { get; private set; }

	internal IEvaluatorBinder SS14ImsLookupEvaluatorBinder { get; private set; }

	internal IEvaluatorBinder CieEvaluatorBinder { get; private set; }

	internal IEvaluatorBinder MarsLookupEvaluatorBinder { get; private set; }

	internal IEvaluatorBinder SecurityEvaluatorBinder { get; private set; }

	[Exposed]
	public IEvaluatorBinder QueryPipelineEvaluatorBinder
	{
		get
		{
			if (_QueryPipelineEvaluatorBinder == null)
			{
				lock (_EvaluatorBinderLock)
				{
					if (_QueryPipelineEvaluatorBinder == null)
					{
						_QueryPipelineEvaluatorBinder = (IEvaluatorBinder)(object)new QueryPipelineEvaluatorBinder(this);
						isQueryPipelineEvaluatorBinderNotNull = true;
						SetEvaluationServiceInQueryPipelineEvaluatorBinder();
						SetOperatorDecoratorInQueryPipelineEvaluatorBinder();
						SetNodeLocalInQueryPipelineEvaluatorBinder();
						NodeName = ((_NodeLocal == null) ? "UnknownComponent" : NodeLocal.NodeProperties["Node.Name"].ToString());
					}
				}
			}
			return _QueryPipelineEvaluatorBinder;
		}
	}

	[Exposed]
	public INamedPlugInRegistration<OperatorBase> PlugInRegistration
	{
		get
		{
			lock (_SourceBuilderLock)
			{
				if (_QueryPipelineOperatorSource == null)
				{
					_QueryPipelineOperatorSource = new QueryPipelineOperatorSource(this);
				}
			}
			return _QueryPipelineOperatorSource.PlugInRegistration;
		}
	}

	[Injected]
	public INodeLocal NodeLocal
	{
		get
		{
			return _NodeLocal;
		}
		set
		{
			_NodeLocal = value;
			SetNodeLocalInQueryPipelineEvaluatorBinder();
			Guid result;
			if (_NodeLocal == null || !_NodeLocal.NodeProperties.TryGetValue("Managed.Node.SystemDisplayName", out var value2))
			{
				SearchApplicationId = Guid.Empty;
			}
			else if (value2 == null || !Guid.TryParse(value2.ToString(), out result))
			{
				SearchApplicationId = Guid.Empty;
			}
			else
			{
				SearchApplicationId = result;
			}
		}
	}

	[Injected(Optional = true)]
	public ISchemaCatalogLookup SchemaLookup
	{
		get
		{
			return schemaLookup;
		}
		set
		{
			if (value != null)
			{
				lock (schemaMutex)
				{
					schemaLookup = value;
				}
			}
		}
	}

	public virtual SearchServiceApplication SearchApplication
	{
		get
		{
			if (!(SearchApplicationId == Guid.Empty))
			{
				return SearchServiceApplication.GetApplication(SearchApplicationId);
			}
			return null;
		}
	}

	internal virtual Func<Guid, ISearchServiceApplicationAccessor> SsaFactoryMethod => SsaAccessorCreator;

	public string NodeName
	{
		get
		{
			return _NodeName;
		}
		private set
		{
			if (value != null)
			{
				_NodeName = value;
			}
		}
	}

	private Guid SearchApplicationId { get; set; }

	internal QueryPipelineDatabase Database => _QueryPipelineDatabase;

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (newConfiguration != null)
		{
			IQueryPipelineComponentConfig queryPipelineComponentConfig = newConfiguration as IQueryPipelineComponentConfig;
			if (queryPipelineComponentConfig == null)
			{
				throw new ConfigException(string.Concat("Wrong configuration type recieved. Expected: ", typeof(IQueryPipelineComponentConfig), " but was: ", newConfiguration.GetType()));
			}
		}
	}

	[Injected]
	public void SetEvaluationService(IEvaluationService service)
	{
		_EvaluationService = service;
		SetEvaluationServiceInQueryPipelineEvaluatorBinder();
	}

	[Injected]
	public void SetOperatorDecorator(IOperatorDecorator decorator)
	{
		_Decorator = decorator;
		SetOperatorDecoratorInQueryPipelineEvaluatorBinder();
	}

	[Injected(Multiple = true, Retracted = "EvaluatorBinderRetracted")]
	public void AddEvaluatorBinder(IEvaluatorBinder binder)
	{
		lock (_EvaluatorBinderLock)
		{
			if (((object)binder).GetType() == typeof(NlpEvaluatorBinder))
			{
				NlpEvaluatorBinder = binder;
				isNlpEvaluatorBinderNotNull = true;
			}
			else if (((object)binder).GetType() == typeof(ContextTransformationEvaluatorBinder))
			{
				ContextTransformationEvaluatorBinder = binder;
				isContextTransformationEvaluatorBinderNotNull = true;
			}
			else if (((object)binder).GetType() == typeof(EvaluatorBinder))
			{
				SS14ImsLookupEvaluatorBinder = binder;
				isSS14ImsLookupEvaluatorBinderNotNull = true;
			}
			if (((object)binder).GetType() == typeof(CieEvaluatorsBinder))
			{
				CieEvaluatorBinder = binder;
				isCieEvaluatorBinderNotNull = true;
			}
			if (((object)binder).GetType() == typeof(MarsLookupEvaluatorBinder))
			{
				MarsLookupEvaluatorBinder = binder;
				isMarsLookupEvaluatorBinderNotNull = true;
			}
			if (((object)binder).GetType() == typeof(SecurityEvaluatorBinder))
			{
				SecurityEvaluatorBinder = binder;
				isSecurityEvaluatorBinderNotNull = true;
			}
		}
	}

	public void EvaluatorBinderRetracted(IEvaluatorBinder binder)
	{
		lock (_EvaluatorBinderLock)
		{
			if (((object)binder).GetType() == typeof(NlpEvaluatorBinder))
			{
				NlpEvaluatorBinder = null;
				isNlpEvaluatorBinderNotNull = false;
			}
			else if (((object)binder).GetType() == typeof(ContextTransformationEvaluatorBinder))
			{
				ContextTransformationEvaluatorBinder = null;
				isContextTransformationEvaluatorBinderNotNull = false;
			}
			else if (((object)binder).GetType() == typeof(EvaluatorBinder))
			{
				SS14ImsLookupEvaluatorBinder = null;
				isSS14ImsLookupEvaluatorBinderNotNull = false;
			}
			if (((object)binder).GetType() == typeof(CieEvaluatorsBinder))
			{
				CieEvaluatorBinder = null;
				isCieEvaluatorBinderNotNull = false;
			}
			if (((object)binder).GetType() == typeof(MarsLookupEvaluatorBinder))
			{
				MarsLookupEvaluatorBinder = null;
				isMarsLookupEvaluatorBinderNotNull = false;
			}
			if (((object)binder).GetType() == typeof(SecurityEvaluatorBinder))
			{
				SecurityEvaluatorBinder = null;
				isSecurityEvaluatorBinderNotNull = false;
			}
		}
	}

	private ISearchServiceApplicationAccessor SsaAccessorCreator(Guid ssaId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return (ISearchServiceApplicationAccessor)new SearchServiceApplicationAccessor(SearchServiceApplication.GetApplication(ssaId));
	}

	public override void Activating()
	{
		((AbstractContainerManaged)this).Activating();
		lock (_SyncRoot)
		{
			Initialize(SearchApplicationId);
		}
	}

	public QueryExecutionContext PrepareQueryExecutionContext(Guid correlationId, QueryProperties properties)
	{
		if (!_Initialized)
		{
			Initialize((Guid)properties["SearchApplicationId"]);
		}
		if (properties.ContainsKey("EvaluationOnly") && (bool)properties["EvaluationOnly"])
		{
			return _EvaluationCacheManager.PrepareQueryExecutionContext(correlationId, properties);
		}
		return _ExecutionCacheManager.PrepareQueryExecutionContext(correlationId, properties);
	}

	public void RemoveQueryExecutionContext(Guid correlationId)
	{
		if (_ExecutionCacheManager.ContainsKey(correlationId))
		{
			_ExecutionCacheManager.DeleteQueryExecutionContext(correlationId);
		}
		else if (_EvaluationCacheManager.ContainsKey(correlationId))
		{
			_EvaluationCacheManager.DeleteQueryExecutionContext(correlationId);
		}
	}

	public virtual QueryExecutionContext GetQueryExecutionContext(Guid correlationId)
	{
		if (_ExecutionCacheManager != null && _EvaluationCacheManager != null)
		{
			if (_ExecutionCacheManager.ContainsKey(correlationId))
			{
				return _ExecutionCacheManager.GetQueryExecutionContext(correlationId);
			}
			if (_EvaluationCacheManager.ContainsKey(correlationId))
			{
				return _EvaluationCacheManager.GetQueryExecutionContext(correlationId);
			}
		}
		return null;
	}

	public QueryConfiguration GetQueryConfiguration(Guid correlationId)
	{
		return GetQueryExecutionContext(correlationId)?.Configuration;
	}

	public IDataReader GetQueryStatisticsReader(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string[] queries, CultureInfo culture)
	{
		return Database.GetQueryStatisticsReader(tenantId, siteId, webId, sourceId, queries, culture);
	}

	public QuerySuggestionResults GetQuerySuggestionsWithResults(Guid tenantId, Guid siteId, Guid webId, Guid sourceId, string queryText, CultureInfo culture, bool enableStemming, int iNumberOfSuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms, int titleTruncationMark1, int titleTruncationMark2, bool fZeroTermsSuggestions)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		QuerySuggestions val = new QuerySuggestions(tenantId, siteId, webId, sourceId, queryText, culture, enableStemming, iNumberOfSuggestions, iNumberOfResultSuggestions, fPreQuerySuggestions, fHitHighlighting, fCapitalizeFirstLetters, fPrefixMatchAllTerms, SearchApplication, titleTruncationMark1, titleTruncationMark2, fZeroTermsSuggestions);
		return val.GetSuggestions();
	}

	public ResultTableCollection ExecuteFlow(string flowName, KeywordQueryProperties keywordProperties, int timeout)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		IQueryPipelineFlowExecutor queryPipelineFlowExecutor = null;
		IRecord val = null;
		ResultTableCollection result = null;
		try
		{
			queryPipelineFlowExecutor = GetExecutorForFlow(flowName);
			val = ((queryPipelineFlowExecutor != null) ? ExecuteFlowInternal(queryPipelineFlowExecutor, keywordProperties, flowName, timeout) : ExecuteFlowInternal(flowName, keywordProperties, timeout));
			if (val != null)
			{
				IField val2 = null;
				if (val.Descriptor.Type.Contains("Result"))
				{
					val2 = val["Result"];
				}
				else if (val.Descriptor.Type.Contains("result"))
				{
					val2 = val["result"];
				}
				else
				{
					ULS.SendTraceTag(1437843u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ResultTableRecord did not contain Result field");
				}
				if (val2 != null && val2.Value != null)
				{
					result = (ResultTableCollection)val2.Value;
				}
			}
		}
		finally
		{
			if (queryPipelineFlowExecutor != null)
			{
				ReleaseExecutorForFlow(flowName, (QueryPipelineFlowExecutor)queryPipelineFlowExecutor);
			}
		}
		return result;
	}

	private IRecord ExecuteFlowInternal(string flowName, KeywordQueryProperties keywordProperties, int timeout)
	{
		IList<IClaimsIdentity> claimsIdentities = GetClaimsIdentities();
		IRecord val = null;
		EvaluationResult val2 = FlowHandleRegistry.ExecuteFlow(flowName, (InputData)(object)new QueryPropertiesInputData(keywordProperties, claimsIdentities), timeout);
		try
		{
			if (val2.FailCause != null)
			{
				ExtractFailureAndThrow(val2, flowName);
			}
			val = val2.GetRecords("Primary", timeout).FirstOrDefault();
			if (val == null)
			{
				if (!val2.IsRunning(true) && val2.FailCause != null)
				{
					ExtractFailureAndThrow(val2, flowName);
				}
				else
				{
					ExceptionUtilities.TranslateExceptionToImsServiceFaultException((Exception)new EvaluateException($"Unknown failure inside '{flowName}'"));
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return val;
	}

	private void ExtractFailureAndThrow(EvaluationResult result, string flowName)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		if (result.FailCause is InvalidRefinementException && result.FailCause.InnerException != null && result.FailCause.InnerException is InvalidRefinementException ex)
		{
			InvalidPropertyException ex2 = new InvalidPropertyException("RefinementFilters", ex.Message, (Exception)ex);
			ULS.SendTraceTag(1455265u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExecuteFlowInternal Flow:" + flowName + " InvalidPropertyException: " + Logs.ExceptionInfo((Exception)(object)ex2));
			ExceptionUtilities.TranslateExceptionToImsServiceFaultException((Exception)(object)ex2);
		}
		if (result.FailCause is ParseException && result.FailCause.InnerException != null && result.FailCause.InnerException is ParseException ex3)
		{
			QueryMalformedException ex4 = new QueryMalformedException(ex3.Message, (Exception)ex3);
			ULS.SendTraceTag(2101780u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExecuteFlowInternal Flow:" + flowName + " QueryMalformedException: " + Logs.ExceptionInfo((Exception)(object)ex4));
			ExceptionUtilities.TranslateExceptionToImsServiceFaultException((Exception)(object)ex4);
		}
		if (result.FailCause is CommonEvaluationException && result.FailCause.InnerException != null)
		{
			ULS.SendTraceTag(2101781u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExecuteFlowInternal Flow:" + flowName + " CommonEvaluationException: " + Logs.ExceptionInfo(result.FailCause.InnerException));
			ExceptionUtilities.TranslateExceptionToImsServiceFaultException(result.FailCause.InnerException);
		}
		Exception failCause = result.FailCause;
		EvaluationException ex5 = (EvaluationException)(object)((failCause is EvaluationException) ? failCause : null);
		if (ex5 != null && ((Exception)(object)ex5).InnerException != null)
		{
			ULS.SendTraceTag(1455266u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExecuteFlowInternal Flow:" + flowName + " EvaluationException: " + Logs.ExceptionInfo(((Exception)(object)ex5).InnerException));
			ExceptionUtilities.TranslateExceptionToImsServiceFaultException(((Exception)(object)ex5).InnerException);
		}
		ULS.SendTraceTag(1455267u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExecuteFlowInternal Flow:" + flowName + " Exception: " + Logs.ExceptionInfo(result.FailCause));
		ExceptionUtilities.TranslateExceptionToImsServiceFaultException(result.FailCause);
	}

	private IRecord ExecuteFlowInternal(IQueryPipelineFlowExecutor executor, KeywordQueryProperties keywordProperties, string flowName, int timeout)
	{
		long num = 0L;
		if (timeout > 0)
		{
			num = _queryWatcher.Begin((Action)executor.AbortOnTimeout, (long)timeout, flowName, Guid.Empty, ((QueryProperties)keywordProperties).CorrelationId.ToString());
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199879u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : The query timeout is {0} ms, FlowName {1}", new object[2]
			{
				((QueryProperties)keywordProperties).Timeout,
				flowName
			});
		}
		IRecord val = null;
		try
		{
			return executor.Execute(keywordProperties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2172435u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExecuteFlowInternal FlowExecutor:" + flowName + " Exception: " + Logs.ExceptionInfo(ex));
			throw;
		}
		finally
		{
			if (num > 0)
			{
				_queryWatcher.End(num);
			}
		}
	}

	public PropertyInformation GetPropertyInformation(string PropertyName, Guid SearchServiceApplicationId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		Schema cachedSchema = GetCachedSchema(SearchServiceApplicationId);
		if (cachedSchema.AllManagedProperties.Contains(PropertyName))
		{
			ManagedProperty val = cachedSchema.AllManagedProperties[PropertyName];
			return new PropertyInformation(val);
		}
		return null;
	}

	public ManagedProperty GetManagedProperty(string PropertyName, Guid SearchServiceApplicationId)
	{
		Schema cachedSchema = GetCachedSchema(SearchServiceApplicationId);
		if (cachedSchema.AllManagedProperties.Contains(PropertyName))
		{
			return cachedSchema.AllManagedProperties[PropertyName];
		}
		return null;
	}

	public virtual HashSet<string> GetAAMEnabledProperties(Guid SearchServiceApplicationId)
	{
		HashSet<string> hashSet = new HashSet<string>();
		Schema cachedSchema = GetCachedSchema(SearchServiceApplicationId);
		foreach (ManagedProperty allManagedProperty in cachedSchema.AllManagedProperties)
		{
			if (allManagedProperty.UseAAMMapping)
			{
				hashSet.Add(allManagedProperty.Name);
			}
		}
		return hashSet;
	}

	public ISchemaCatalogLookup GetSchemaLookup()
	{
		return schemaLookup;
	}

	internal HashSet<string> GetUnsafeForAnonymousProperties(Guid tenantId, Guid siteId, string indexSystem)
	{
		ISchemaCatalogLookup val = GetSchemaLookup();
		if (val == null)
		{
			ULS.SendTraceTag(2484352u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SchemaCatalogLookup is null, cannot retrieve UnsafeForAnonymous information");
			return null;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<IndexSystemField> indexFields = val.GetIndexFields(val.GetSchemaId(tenantId, siteId, indexSystem));
		foreach (IndexSystemField item in indexFields)
		{
			if (!item.SafeForAnonymous)
			{
				hashSet.Add(item.Name);
			}
		}
		return hashSet;
	}

	internal static IndexSystemField GetIndexSystemField(ISchemaCatalogLookup lookup, string name, Guid tenantId, Guid siteCollectionId, string indexSystem, out int schemaId)
	{
		schemaId = int.MinValue;
		if (lookup == null)
		{
			ULS.SendTraceTag(2212888u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SchemaCatalogLookup is null, cannot retrieve type information");
			return null;
		}
		schemaId = lookup.GetSchemaId(tenantId, siteCollectionId, indexSystem);
		if (schemaId == int.MinValue)
		{
			ULS.SendTraceTag(2212889u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"Schema not found for tenant {tenantId} site collection {siteCollectionId} index system {indexSystem}");
			return null;
		}
		return lookup.GetIndexField(schemaId, name);
	}

	internal static bool GetPropertyType(ISchemaCatalogLookup lookup, string name, Guid tenantId, Guid siteCollectionId, string indexSystem, bool logMissingField, out Type type, out string trueName)
	{
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected I4, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected I4, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		type = typeof(string);
		trueName = "";
		int schemaId;
		IndexSystemField indexSystemField = GetIndexSystemField(lookup, name, tenantId, siteCollectionId, indexSystem, out schemaId);
		if (indexSystemField == null)
		{
			if (logMissingField)
			{
				ULS.SendTraceTag(2212890u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"Didn't find property in schema id {schemaId} for tenant {tenantId} site collection {siteCollectionId} in index system {indexSystem}");
			}
			return false;
		}
		trueName = lookup.GetPhysicalFieldName(schemaId, name) ?? name;
		if (indexSystemField.HasMultipleValues)
		{
			IndexSystemFieldType type2 = indexSystemField.Type;
			switch (type2 - 1)
			{
			case 0:
				type = typeof(List<string>);
				break;
			case 1:
				type = typeof(List<long>);
				break;
			case 2:
				type = typeof(List<double>);
				break;
			case 3:
				type = typeof(List<decimal>);
				break;
			case 4:
				type = typeof(List<DateTime>);
				break;
			case 5:
				type = typeof(List<bool>);
				break;
			case 6:
				type = typeof(List<byte[]>);
				break;
			default:
				type = typeof(List<string>);
				ULS.SendTraceTag(2479758u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"Unrecognized property type {((object)indexSystemField.Type).ToString()} for field with lookup name {name}, field name in schema id {schemaId} for tenant {tenantId.ToString()} site collection {siteCollectionId.ToString()} index system {indexSystem}. Defaulting to List<String> type");
				break;
			}
		}
		else
		{
			IndexSystemFieldType type3 = indexSystemField.Type;
			switch (type3 - 1)
			{
			case 0:
				type = typeof(string);
				break;
			case 1:
				type = typeof(long);
				break;
			case 2:
				type = typeof(double);
				break;
			case 3:
				type = typeof(decimal);
				break;
			case 4:
				type = typeof(DateTime);
				break;
			case 5:
				type = typeof(bool);
				break;
			case 6:
				type = typeof(byte[]);
				break;
			default:
				ULS.SendTraceTag(2212891u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, $"Unrecognized property type {((object)indexSystemField.Type).ToString()} for field with lookup name {name}, field name in schema id {schemaId} for tenant {tenantId.ToString()} site collection {siteCollectionId.ToString()} index system {indexSystem}. Defaulting to string type");
				break;
			}
		}
		ULS.SendTraceTag(2212892u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, $"Property with lookup name {name} has type {type.FullName}, schema id={schemaId} for tenant={tenantId.ToString()} site collection={siteCollectionId.ToString()} index system={indexSystem}");
		return true;
	}

	private Schema GetCachedSchema(Guid SearchServiceApplicationId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		Schema value = null;
		if (_SchemaCollection != null && !_SchemaCollection.TryGetValue(SearchServiceApplicationId, out value))
		{
			SearchServiceApplication application = SearchServiceApplication.GetApplication(SearchServiceApplicationId);
			if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
			{
				throw new ArgumentOutOfRangeException("SearchServiceApplicationId");
			}
			using (SecurityContext.RevertToSelf())
			{
				try
				{
					value = new Schema(application, true);
				}
				catch (Exception ex)
				{
					throw new SearchQueryException("Errors occurred when getting the schema.", ex);
				}
				_SchemaCollection.TryAdd(SearchServiceApplicationId, value);
			}
		}
		return value;
	}

	private void SetEvaluationServiceInQueryPipelineEvaluatorBinder()
	{
		if (_QueryPipelineEvaluatorBinder != null && _EvaluationService != null)
		{
			((QueryPipelineEvaluatorBinder)(object)_QueryPipelineEvaluatorBinder).EvaluationService = _EvaluationService;
		}
	}

	private void SetOperatorDecoratorInQueryPipelineEvaluatorBinder()
	{
		if (_QueryPipelineEvaluatorBinder != null && _Decorator != null)
		{
			((QueryPipelineEvaluatorBinder)(object)_QueryPipelineEvaluatorBinder).Decorator = _Decorator;
		}
	}

	private void SetNodeLocalInQueryPipelineEvaluatorBinder()
	{
		if (_QueryPipelineEvaluatorBinder != null && _NodeLocal != null)
		{
			((QueryPipelineEvaluatorBinder)(object)_QueryPipelineEvaluatorBinder).NodeLocal = _NodeLocal;
		}
	}

	private void RegisterFlowExecutors()
	{
		RegisterExecutorForProductivitySearchFlow();
		RegisterExecutorForBestBetProviderFlow();
		RegisterExecutorForPersonalFavoritesProviderFlow();
		RegisterExecutorForOpenSearchProviderFlow();
		RegisterExecutorForExchangeSearchProviderFlow();
		RegisterExecutorForParserOperator();
		RegisterExecutorForPSFlowLinguistics();
		RegisterExecutorForPostProcessorOperator();
		RegisterExecutorForIndexLookupOperator();
		RegisterExecutorForPeoplePreprocessorOperator();
		RegisterExecutorForLinguisticQueryProcessingOperator();
		RegisterExecutorForRecommendationSecurityTrimmerOperator();
	}

	private void RegisterExecutorForProductivitySearchFlow()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[2] { QueryPipelineEvaluatorBinder, NlpEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		ProductivitySearchFlowExecutorFactory productivitySearchFlowExecutorFactory = new ProductivitySearchFlowExecutorFactory(evaluatorBinders, this);
		FixedFlowExecutorPool<QueryPipelineFlowExecutor> val = new FixedFlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)productivitySearchFlowExecutorFactory);
		val.PrepareExecutorPool();
		_FlowExecutors.TryAdd("Microsoft.ProductivitySearchFlow", val);
	}

	private void RegisterExecutorForBestBetProviderFlow()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[1] { QueryPipelineEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		BestBetProviderFlowExecutorFactory bestBetProviderFlowExecutorFactory = new BestBetProviderFlowExecutorFactory(evaluatorBinders, this);
		FixedFlowExecutorPool<QueryPipelineFlowExecutor> val = new FixedFlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)bestBetProviderFlowExecutorFactory);
		val.PrepareExecutorPool();
		_FlowExecutors.TryAdd("Microsoft.BestBetProviderFlow", val);
	}

	private void RegisterExecutorForPersonalFavoritesProviderFlow()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[1] { QueryPipelineEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		PersonalFavoritesProviderFlowExecutorFactory personalFavoritesProviderFlowExecutorFactory = new PersonalFavoritesProviderFlowExecutorFactory(evaluatorBinders, this);
		FixedFlowExecutorPool<QueryPipelineFlowExecutor> val = new FixedFlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)personalFavoritesProviderFlowExecutorFactory);
		val.PrepareExecutorPool();
		_FlowExecutors.TryAdd("Microsoft.PersonalFavoritesProviderFlow", val);
	}

	private void RegisterExecutorForOpenSearchProviderFlow()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[2] { QueryPipelineEvaluatorBinder, SS14ImsLookupEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		OpenSearchProviderFlowExecutorFactory openSearchProviderFlowExecutorFactory = new OpenSearchProviderFlowExecutorFactory(evaluatorBinders, this);
		FixedFlowExecutorPool<QueryPipelineFlowExecutor> val = new FixedFlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)openSearchProviderFlowExecutorFactory);
		val.PrepareExecutorPool();
		_FlowExecutors.TryAdd("Microsoft.OpenSearchProviderFlow", val);
	}

	private void RegisterExecutorForParserOperator()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[2] { QueryPipelineEvaluatorBinder, ContextTransformationEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		ParserExecutorFactory parserExecutorFactory = new ParserExecutorFactory(evaluatorBinders, this);
		FlowExecutorPool<QueryPipelineFlowExecutor> value = new FlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)parserExecutorFactory);
		_MegaOperatorExecutors.TryAdd("ParserExecutor", value);
	}

	private void RegisterExecutorForPostProcessorOperator()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[2] { QueryPipelineEvaluatorBinder, SS14ImsLookupEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		PostProcessorExecutorFactory postProcessorExecutorFactory = new PostProcessorExecutorFactory(evaluatorBinders, this);
		FlowExecutorPool<QueryPipelineFlowExecutor> value = new FlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)postProcessorExecutorFactory);
		_MegaOperatorExecutors.TryAdd("PostProcessorExecutor", value);
	}

	private void RegisterExecutorForIndexLookupOperator()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[7] { QueryPipelineEvaluatorBinder, ContextTransformationEvaluatorBinder, SS14ImsLookupEvaluatorBinder, NlpEvaluatorBinder, CieEvaluatorBinder, MarsLookupEvaluatorBinder, SecurityEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		IndexLookupExecutorFactory indexLookupExecutorFactory = new IndexLookupExecutorFactory(evaluatorBinders, this);
		FlowExecutorPool<QueryPipelineFlowExecutor> value = new FlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)indexLookupExecutorFactory);
		_MegaOperatorExecutors.TryAdd("IndexLookupExecutor", value);
	}

	private void RegisterExecutorForPeoplePreprocessorOperator()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[2] { QueryPipelineEvaluatorBinder, NlpEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		PeoplePreprocessorExecutorFactory peoplePreprocessorExecutorFactory = new PeoplePreprocessorExecutorFactory(evaluatorBinders, this);
		FlowExecutorPool<QueryPipelineFlowExecutor> value = new FlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)peoplePreprocessorExecutorFactory);
		_MegaOperatorExecutors.TryAdd("PeoplePreprocessorExecutor", value);
	}

	private void RegisterExecutorForLinguisticQueryProcessingOperator()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[7] { QueryPipelineEvaluatorBinder, ContextTransformationEvaluatorBinder, SS14ImsLookupEvaluatorBinder, NlpEvaluatorBinder, CieEvaluatorBinder, SecurityEvaluatorBinder, MarsLookupEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		LinguisticQueryProcessingExecutorFactory linguisticQueryProcessingExecutorFactory = new LinguisticQueryProcessingExecutorFactory(evaluatorBinders, this);
		FlowExecutorPool<QueryPipelineFlowExecutor> value = new FlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)linguisticQueryProcessingExecutorFactory);
		_MegaOperatorExecutors.TryAdd("LinguisticQueryProcessingExecutor", value);
	}

	private void RegisterExecutorForRecommendationSecurityTrimmerOperator()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[7] { QueryPipelineEvaluatorBinder, ContextTransformationEvaluatorBinder, SS14ImsLookupEvaluatorBinder, NlpEvaluatorBinder, CieEvaluatorBinder, SecurityEvaluatorBinder, MarsLookupEvaluatorBinder };
		RecommendationSecurityTrimmerExecutorFactory recommendationSecurityTrimmerExecutorFactory = new RecommendationSecurityTrimmerExecutorFactory(evaluatorBinders, this);
		FlowExecutorPool<QueryPipelineFlowExecutor> value = new FlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)recommendationSecurityTrimmerExecutorFactory);
		_MegaOperatorExecutors.TryAdd("RecommendationSecurityTrimmerExecutor", value);
	}

	private void RegisterExecutorForPSFlowLinguistics()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[2] { QueryPipelineEvaluatorBinder, NlpEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		LinguisticPSFlowQueryProcessingExecutorFactory linguisticPSFlowQueryProcessingExecutorFactory = new LinguisticPSFlowQueryProcessingExecutorFactory(evaluatorBinders, this);
		FixedFlowExecutorPool<QueryPipelineFlowExecutor> value = new FixedFlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)linguisticPSFlowQueryProcessingExecutorFactory);
		_FlowExecutors.TryAdd("LinguisticPSFlowQueryProcessingExecutor", value);
	}

	private void RegisterExecutorForExchangeSearchProviderFlow()
	{
		IEvaluatorBinder[] evaluatorBinders = (IEvaluatorBinder[])(object)new IEvaluatorBinder[1] { QueryPipelineEvaluatorBinder };
		CheckEvaluatorBindersNotNull(evaluatorBinders);
		ExchangeSearchProviderFlowExecutorFactory exchangeSearchProviderFlowExecutorFactory = new ExchangeSearchProviderFlowExecutorFactory(evaluatorBinders, this);
		FixedFlowExecutorPool<QueryPipelineFlowExecutor> value = new FixedFlowExecutorPool<QueryPipelineFlowExecutor>((FlowExecutorFactory<QueryPipelineFlowExecutor>)exchangeSearchProviderFlowExecutorFactory);
		_FlowExecutors.TryAdd("Microsoft.ExchangeSearchProviderFlow", value);
	}

	internal QueryPipelineFlowExecutor GetExecutorForFlow(string flowName)
	{
		QueryPipelineFlowExecutor result = null;
		FixedFlowExecutorPool<QueryPipelineFlowExecutor> value = null;
		if (_FlowExecutors.TryGetValue(flowName, out value))
		{
			result = value.GetExecutor();
		}
		return result;
	}

	internal void ReleaseExecutorForFlow(string flowName, QueryPipelineFlowExecutor flowExecutor)
	{
		FixedFlowExecutorPool<QueryPipelineFlowExecutor> value = null;
		if (_FlowExecutors.TryGetValue(flowName, out value))
		{
			value.ReleaseExecutor(flowExecutor);
		}
	}

	internal virtual QueryPipelineFlowExecutor GetExecutorForOperator(string executorName, FlowExecutorDescriptor descriptor, string parentFlowName)
	{
		QueryPipelineFlowExecutor queryPipelineFlowExecutor = null;
		FlowExecutorPool<QueryPipelineFlowExecutor> value = null;
		if (_MegaOperatorExecutors.TryGetValue(executorName, out value))
		{
			queryPipelineFlowExecutor = value.GetExecutor(descriptor);
			queryPipelineFlowExecutor.ParentFlowName = parentFlowName;
		}
		return queryPipelineFlowExecutor;
	}

	internal virtual void ReleaseExecutorForOperator(string executorName, QueryPipelineFlowExecutor flowExecutor)
	{
		if (flowExecutor != null)
		{
			FlowExecutorPool<QueryPipelineFlowExecutor> value = null;
			if (_MegaOperatorExecutors.TryGetValue(executorName, out value))
			{
				value.ReleaseExecutor(flowExecutor);
			}
		}
	}

	private void Initialize(Guid searchApplicationId)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		lock (_SyncRoot)
		{
			if (!_Initialized)
			{
				if (searchApplicationId == Guid.Empty)
				{
					ULS.SendTraceTag(2142746u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchApplicationId is null, not initializing QueryPipelineComponent");
					return;
				}
				SearchApplicationId = searchApplicationId;
				_QueryPipelineDatabase = new QueryPipelineDatabase(SearchApplication);
				_ExecutionCacheManager = new ExecutionModeCacheManager(this);
				_EvaluationCacheManager = new EvaluationModeCacheManager(this);
				ResetPerformanceCounters();
				RegisterFlowExecutors();
				PrepareFlows();
				_Initialized = true;
				ULS.SendTraceTag(2142747u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Initialized QueryPipelineComponent for search application id {0}", SearchApplicationId.ToString());
			}
		}
	}

	private void PrepareFlows()
	{
		FlowHandleRegistry.PrepareFlow(SearchProvider.LocalSharePointProviderFlow);
		FlowHandleRegistry.PrepareFlow(SearchProvider.LocalPeopleProviderFlow);
	}

	internal IMarsLookupService GetMarsLookupService()
	{
		if (!(MarsLookupEvaluatorBinder is MarsLookupEvaluatorBinder marsLookupEvaluatorBinder))
		{
			return null;
		}
		return marsLookupEvaluatorBinder.GetMarsLookupService();
	}

	internal IList<IClaimsIdentity> GetClaimsIdentities()
	{
		List<IClaimsIdentity> list = new List<IClaimsIdentity>();
		if (Thread.CurrentPrincipal == null)
		{
			ULS.SendTraceTag(1437844u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Thread.CurrentPrincipal is null");
			return list;
		}
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		IClaimsPrincipal val = (IClaimsPrincipal)((currentPrincipal is IClaimsPrincipal) ? currentPrincipal : null);
		if (val == null)
		{
			ULS.SendTraceTag(1437845u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Thread.CurrentPrincipal is not IClaimsPrincipal but {0}", Thread.CurrentPrincipal.GetType().FullName);
			return list;
		}
		foreach (IClaimsIdentity identity in val.Identities)
		{
			list.Add(identity);
		}
		return list;
	}

	internal static string MapCultureToLanguage(IReadOnlyPropertyCollection queryProperties)
	{
		string text = null;
		string text2 = null;
		object obj = default(object);
		if (queryProperties.TryGetValue("Culture", ref obj))
		{
			text2 = obj.ToString();
		}
		if (string.IsNullOrEmpty(text2))
		{
			return "";
		}
		if (text2.StartsWith("zh-HK", StringComparison.Ordinal))
		{
			return "zh-TW";
		}
		if (text2.StartsWith("zh-MO", StringComparison.Ordinal))
		{
			return "zh-TW";
		}
		if (text2.StartsWith("zh-SG", StringComparison.Ordinal))
		{
			return "zh-CN";
		}
		if (text2.StartsWith("zh-CN", StringComparison.Ordinal))
		{
			return "zh-CN";
		}
		if (text2.StartsWith("zh-TW", StringComparison.Ordinal))
		{
			return "zh-TW";
		}
		return Regex.Replace(text2, "^(?<language>[^-]+)-.*", "${language}");
	}

	private void ResetPerformanceCounters()
	{
		if (FlowHandleRegistry.PerfCounter != null)
		{
			FlowHandleRegistry.PerfCounter.Set((Counter)173, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)174, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)175, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)176, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)177, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)178, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)179, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)180, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)181, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)182, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)183, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)184, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)185, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)186, 0L);
			FlowHandleRegistry.PerfCounter.Set((Counter)187, 0L);
		}
	}

	private void CheckEvaluatorBindersNotNull(IEnumerable<IEvaluatorBinder> evaluatorBinders)
	{
		lock (_EvaluatorBinderLock)
		{
			bool flag = false;
			foreach (IEvaluatorBinder evaluatorBinder in evaluatorBinders)
			{
				if (evaluatorBinder == null)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				string message = string.Empty;
				if (!isQueryPipelineEvaluatorBinderNotNull)
				{
					message = "Unable to register executors properly since QueryPipelineEvaluatorBinder is null";
				}
				else if (!isContextTransformationEvaluatorBinderNotNull)
				{
					message = "Unable to register executors properly since ContextTransformationEvaluatorBinder is null";
				}
				else if (!isSS14ImsLookupEvaluatorBinderNotNull)
				{
					message = "Unable to register executors properly since SS14ImsLookupEvaluatorBinder is null";
				}
				else if (!isNlpEvaluatorBinderNotNull)
				{
					message = "Unable to register executors properly since NlpEvaluatorBinder is null";
				}
				else if (!isCieEvaluatorBinderNotNull)
				{
					message = "Unable to register executors properly since CieEvaluatorBinder is null";
				}
				else if (!isSecurityEvaluatorBinderNotNull)
				{
					message = "Unable to register executors properly since SecurityEvaluatorBinder is null";
				}
				else if (!isMarsLookupEvaluatorBinderNotNull)
				{
					message = "Unable to register executors properly since MarsLookupEvaluatorBinder is null";
				}
				throw new ArgumentNullException("evaluatorBinders", message);
			}
		}
	}

	public bool IsResolved()
	{
		lock (_EvaluatorBinderLock)
		{
			return isContextTransformationEvaluatorBinderNotNull && isSS14ImsLookupEvaluatorBinderNotNull && isNlpEvaluatorBinderNotNull && isCieEvaluatorBinderNotNull && isSecurityEvaluatorBinderNotNull && isMarsLookupEvaluatorBinderNotNull;
		}
	}
}

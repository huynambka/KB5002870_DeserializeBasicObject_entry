using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.NlpOperators.AnnotationResolver;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.ContentEngine.Operators.BuiltIn.Iterators;
using Microsoft.Ceres.ContentEngine.Util;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing.Executor;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.LookupOptions;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.Transformers;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal sealed class LinguisticQueryProcessingExecutor : QueryPipelineFlowExecutor
{
	private const string QueryTreeFieldName = "QueryTree";

	private const string ScoringAttributeName = "Score";

	private const string ValueAttributeName = "value";

	private const string WeightAttributeName = "weight";

	private const string SuggestionAttributeName = "Fuzzy";

	private const string QuerySegmentName = "querysegment";

	private const string TokenAnnotationName = "token";

	private const string StopwordEntityName = "stopword";

	private const string SpellcheckEntityName = "spellcheck";

	private const string SpellcheckEntityNameExclusions = "qsc_excl";

	private const string SpellcheckEntityNameKnownWords = "qsc_known_word";

	private const string SpellcheckDynamicDictionaryAttributeName = "dynamic";

	private const string ThesaurusEntityName = "synonym_annot";

	private const string LinguisticsCategoryName = "Linguistics";

	private const string QuerySpellingSecurityTrimmingCategoryName = "QuerySpellingSecurityTrimming";

	private static string componentName = typeof(LinguisticQueryProcessingExecutor).FullName;

	private DictionaryLookupOperator _stopwordLookup;

	private DictionaryLookupOperator _staticQuerySpellingCorrection;

	private DictionaryLookupOperator _checkKnownWords;

	private DictionaryLookupOperator _dynamicQuerySpellingCorrection;

	private DictionaryLookupOperator _querySpellingCorrectionInclusions;

	private DictionaryLookupOperator _querySpellingCorrectionDontSuggest;

	private AnnotationResolverOperator _querySpellingCorrectionFilterSuggestions;

	private QuerySuggestionOperator _querySuggestion;

	private DictionaryLookupOperator _thesaurusLookupLanguageIndependent;

	private DictionaryLookupOperator _thesaurusLookupLanguageDependent;

	private QueryTreeModifierOperator _thesaurusTreeModifier;

	private StemmerOperator _optimizedStemmer;

	private StemmerOperator _spellingVariantsStemmer;

	private ProducerOperatorExecutor<DictionaryLookupOperator> _stopwordLookupExecutor;

	private ProducerOperatorExecutor<DictionaryLookupOperator> _staticQuerySpellingCorrectionExecutor;

	private ProducerOperatorExecutor<DictionaryLookupOperator> _checkKnownWordsExecutor;

	private ProducerOperatorExecutor<DictionaryLookupOperator> _dynamicQuerySpellingCorrectionExecutor;

	private ProducerOperatorExecutor<DictionaryLookupOperator> _querySpellingCorrectionInclusionsExecutor;

	private ProducerOperatorExecutor<DictionaryLookupOperator> _querySpellingCorrectionDontSuggestExecutor;

	private ProducerOperatorExecutor<AnnotationResolverOperator> _querySpellingCorrectionFilterSuggestionsExecutor;

	private ProducerOperatorExecutor<QuerySuggestionOperator> _querySuggestionExecutor;

	private ProducerOperatorExecutor<DictionaryLookupOperator> _thesaurusLookupLanguageIndependentExecutor;

	private ProducerOperatorExecutor<DictionaryLookupOperator> _thesaurusLookupLanguageDependentExecutor;

	private ProducerOperatorExecutor<QueryTreeModifierOperator> _thesaurusTreeModifierExecutor;

	private ProducerOperatorExecutor<StemmerOperator> _optimizedStemmerExecutor;

	private ProducerOperatorExecutor<StemmerOperator> _spellingVariantsStemmerExecutor;

	private static ITransformer _queryNormalizer;

	private bool securityTrimmingEnabled;

	private bool useDynamicDictionary;

	private int QuerySpellingCorrectionSuggestionThreshold { get; set; }

	private int QuerySpellingCorrectionTokenLimit { get; set; }

	private double QuerySpellingCorrectionDictionaryCoefficient { get; set; }

	private double StemWeight { get; set; }

	private double SynonymWeight { get; set; }

	private string LanguageField { get; set; }

	private bool DisableQuerySuggestion { get; set; }

	private IndexLookupExecutor IndexLookupExecutor { get; set; }

	internal bool RunningUnittest { get; set; }

	internal LinguisticQueryProcessingExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService)
	{
		_queryNormalizer = TransformerFactory.Instance.Get((Transformation)2);
		if (descriptor is LinguisticQueryProcessingExecutorDescriptor linguisticQueryProcessingExecutorDescriptor)
		{
			QuerySpellingCorrectionSuggestionThreshold = linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionSuggestionThreshold;
			QuerySpellingCorrectionTokenLimit = linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionTokenLimit;
			QuerySpellingCorrectionDictionaryCoefficient = linguisticQueryProcessingExecutorDescriptor.QuerySpellingCorrectionDictionaryCoefficient;
			StemWeight = linguisticQueryProcessingExecutorDescriptor.StemWeight;
			SynonymWeight = linguisticQueryProcessingExecutorDescriptor.SynonymWeight;
			LanguageField = linguisticQueryProcessingExecutorDescriptor.LanguageField;
			DisableQuerySuggestion = linguisticQueryProcessingExecutorDescriptor.DisableQuerySuggestion;
		}
		else
		{
			ULS.SendTraceTag(2404997u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Got a NULL linguisticsDescriptor in LinguisticQueryProcessingExecutor constructor!");
		}
		SetupOperators();
	}

	private void SetupOperators()
	{
		_stopwordLookup = new DictionaryLookupOperator
		{
			DictionaryPackage = "Microsoft.StopwordDictionary",
			OutputAnnotationName = "stopword",
			MatchingInput = MatchingInput.SingleTokens,
			Anchoring = Anchoring.Anywhere,
			InputField = "QueryTree"
		};
		if (!DisableQuerySuggestion)
		{
			_checkKnownWords = new DictionaryLookupOperator
			{
				DictionaryPackage = "Microsoft.System_Dictionaries_Spellcheck",
				OutputAnnotationName = "qsc_known_word",
				MatchingInput = MatchingInput.SingleTokens,
				Anchoring = Anchoring.Anywhere,
				InputField = "QueryTree"
			};
			_staticQuerySpellingCorrection = new DictionaryLookupOperator
			{
				DictionaryPackage = "Microsoft.System_Dictionaries_Spellcheck",
				OutputAnnotationName = "spellcheck",
				MatchingInput = MatchingInput.SingleTokens,
				EditDistanceBoundary = 2,
				SimilarityThreshold = 0.77,
				FuzzyMatchAlgorithm = FuzzyMatchAlgorithm.Levenshtein,
				InputField = "QueryTree",
				Label = "QSC"
			};
			_dynamicQuerySpellingCorrection = new DictionaryLookupOperator
			{
				DictionaryPackage = "Microsoft.System_Dictionaries_Spellcheck_align",
				OutputAnnotationName = "spellcheck",
				MatchingInput = MatchingInput.SingleTokens,
				EditDistanceBoundary = 2,
				SimilarityThreshold = 0.77,
				FuzzyMatchAlgorithm = FuzzyMatchAlgorithm.Levenshtein,
				InputField = "QueryTree"
			};
			_querySpellingCorrectionInclusions = new DictionaryLookupOperator
			{
				DictionaryPackage = "Microsoft.UserDictionaries.Spellcheck.Inclusions",
				OutputAnnotationName = "spellcheck",
				MatchingInput = MatchingInput.SingleTokens,
				EditDistanceBoundary = 2,
				SimilarityThreshold = 0.77,
				FuzzyMatchAlgorithm = FuzzyMatchAlgorithm.Levenshtein,
				InputField = "QueryTree"
			};
			_querySpellingCorrectionDontSuggest = new DictionaryLookupOperator
			{
				DictionaryPackage = "Microsoft.UserDictionaries.Spellcheck.DontSuggest",
				OutputAnnotationName = "qsc_excl",
				MatchingInput = MatchingInput.Annotations,
				InputAnnotationName = "spellcheck",
				InputAnnotationAttribute = "Fuzzy",
				MatchPolicy = (MatchPolicy)0,
				FuzzyMatchAlgorithm = FuzzyMatchAlgorithm.None,
				InputField = "QueryTree"
			};
			_querySpellingCorrectionFilterSuggestions = new AnnotationResolverOperator
			{
				Entity = "spellcheck",
				Rules = new Collection<PropertyRule>
				{
					new PropertyRule("qsc_excl", "intersects"),
					new PropertyRule("qsc_known_word", "intersects"),
					new PropertyRule("NoSpellcheck", "intersects")
				},
				InputField = "QueryTree"
			};
			_querySuggestion = new QuerySuggestionOperator
			{
				InputField = "QueryTree",
				QueryTextField = "OriginalQueryText",
				OutputField = "QuerySuggestion",
				Label = "QuerySuggestion",
				LanguageField = LanguageField
			};
		}
		_thesaurusLookupLanguageIndependent = new DictionaryLookupOperator
		{
			InputField = "QueryTree",
			InputAnnotationName = "token",
			MatchingInput = MatchingInput.AnnotationsAdvanced,
			ProcessingScope = string.Format(CultureInfo.InvariantCulture, "Name == \"{0}\" && GetAttribute(\"isPhrase\") != \"true\"", new object[1] { "querysegment" }),
			OutputAnnotationName = "synonym_annot",
			MatchPolicy = (MatchPolicy)0,
			StringLevelAnchoring = (StringLevelAnchoring)3,
			CharacterLevelAnchoring = (CharacterLevelAnchoring)2,
			MultipleMatching = true,
			DictionaryPackage = "Microsoft.UserDictionaries.Thesaurus.LanguageIndependent"
		};
		_thesaurusLookupLanguageDependent = new DictionaryLookupOperator
		{
			InputField = "QueryTree",
			InputAnnotationName = "token",
			MatchingInput = MatchingInput.AnnotationsAdvanced,
			ProcessingScope = string.Format(CultureInfo.InvariantCulture, "Name == \"{0}\" && GetAttribute(\"isPhrase\") != \"true\"", new object[1] { "querysegment" }),
			OutputAnnotationName = "synonym_annot",
			MatchPolicy = (MatchPolicy)0,
			StringLevelAnchoring = (StringLevelAnchoring)3,
			CharacterLevelAnchoring = (CharacterLevelAnchoring)2,
			MultipleMatching = true,
			DictionaryPackage = "Microsoft.UserDictionaries.Thesaurus.LanguageDependent"
		};
		_thesaurusTreeModifier = new QueryTreeModifierOperator
		{
			InputField = "QueryTree",
			QueryModificationMode = (UpdateMode)0,
			AnnotationName = "synonym_annot",
			AttributeName = "Synonym"
		};
		_optimizedStemmer = new StemmerOperator
		{
			InputField = "QueryTree",
			AnnotationName = "token",
			LanguageField = LanguageField,
			StemmingMode = StemmerType.Optimized,
			MaxStemCount = 20,
			StemWeight = StemWeight
		};
		_spellingVariantsStemmer = new StemmerOperator
		{
			InputField = "QueryTree",
			AnnotationName = "token",
			LanguageField = LanguageField,
			StemmingMode = StemmerType.SpellingVariants,
			MaxStemCount = 20,
			StemWeight = StemWeight
		};
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = null;
		operatorFlow = (DisableQuerySuggestion ? new OperatorFlow(base.InputOperator, _stopwordLookup, _thesaurusLookupLanguageIndependent, _thesaurusLookupLanguageDependent, _thesaurusTreeModifier, _optimizedStemmer, base.OutputOperator) : new OperatorFlow(base.InputOperator, _stopwordLookup, _querySpellingCorrectionInclusions, _staticQuerySpellingCorrection, _querySpellingCorrectionDontSuggest, (OperatorBase)(object)_querySpellingCorrectionFilterSuggestions, _querySuggestion, _thesaurusLookupLanguageIndependent, _thesaurusLookupLanguageDependent, _thesaurusTreeModifier, _optimizedStemmer, base.OutputOperator));
		operatorFlow.AddEdge(base.InputOperator, _stopwordLookup);
		if (!DisableQuerySuggestion)
		{
			operatorFlow.AddEdge(_stopwordLookup, _querySpellingCorrectionInclusions);
			operatorFlow.AddEdge(_querySpellingCorrectionInclusions, _staticQuerySpellingCorrection);
			operatorFlow.AddEdge(_staticQuerySpellingCorrection, _querySpellingCorrectionDontSuggest);
			operatorFlow.AddEdge(_querySpellingCorrectionDontSuggest, (OperatorBase)(object)_querySpellingCorrectionFilterSuggestions);
			operatorFlow.AddEdge((OperatorBase)(object)_querySpellingCorrectionFilterSuggestions, _querySuggestion);
			operatorFlow.AddEdge(_querySuggestion, _thesaurusLookupLanguageDependent);
		}
		else
		{
			operatorFlow.AddEdge(_stopwordLookup, _thesaurusLookupLanguageDependent);
		}
		operatorFlow.AddEdge(_thesaurusLookupLanguageDependent, _thesaurusLookupLanguageIndependent);
		operatorFlow.AddEdge(_thesaurusLookupLanguageIndependent, _thesaurusTreeModifier);
		operatorFlow.AddEdge(_thesaurusTreeModifier, _optimizedStemmer);
		operatorFlow.AddEdge(_optimizedStemmer, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		_stopwordLookupExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_stopwordLookup, base.InputHolder.OutputProperties, true, (FlowExecutor)(object)this, false);
		if (!DisableQuerySuggestion)
		{
			if (!RunningUnittest)
			{
				FlowExecutorDescriptor descriptor = (FlowExecutorDescriptor)(object)new IndexLookupExecutorDescriptor(((FlowExecutor)this).Descriptor.InputDescriptor);
				QueryPipelineFlowExecutor executorForOperator = ((QueryPipelineComponent)base.QueryPipelineService).GetExecutorForOperator("IndexLookupExecutor", descriptor, base.ParentFlowName);
				IndexLookupExecutor = (IndexLookupExecutor)executorForOperator;
			}
			_querySpellingCorrectionInclusionsExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_querySpellingCorrectionInclusions, _stopwordLookupExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
			_staticQuerySpellingCorrectionExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_staticQuerySpellingCorrection, _querySpellingCorrectionInclusionsExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
			_checkKnownWordsExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_checkKnownWords, _querySpellingCorrectionInclusionsExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
			_dynamicQuerySpellingCorrectionExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_dynamicQuerySpellingCorrection, _querySpellingCorrectionInclusionsExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
			_querySpellingCorrectionDontSuggestExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_querySpellingCorrectionDontSuggest, _querySpellingCorrectionInclusionsExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
			_querySpellingCorrectionFilterSuggestionsExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<AnnotationResolverOperator>(_querySpellingCorrectionFilterSuggestions, _querySpellingCorrectionDontSuggestExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
			_querySuggestionExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QuerySuggestionOperator>(_querySuggestion, _querySpellingCorrectionFilterSuggestionsExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
			_thesaurusLookupLanguageDependentExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_thesaurusLookupLanguageDependent, _querySuggestionExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		}
		else
		{
			_thesaurusLookupLanguageDependentExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_thesaurusLookupLanguageDependent, _stopwordLookupExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		}
		_thesaurusLookupLanguageIndependentExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<DictionaryLookupOperator>(_thesaurusLookupLanguageIndependent, _thesaurusLookupLanguageDependentExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_thesaurusTreeModifierExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<QueryTreeModifierOperator>(_thesaurusTreeModifier, _thesaurusLookupLanguageIndependentExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_optimizedStemmerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<StemmerOperator>(_optimizedStemmer, _thesaurusTreeModifierExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		_spellingVariantsStemmerExecutor = base.ExecutorFactory.CreateProducerBasedExecutor<StemmerOperator>(_spellingVariantsStemmer, _thesaurusTreeModifierExecutor.OutputProperties, true, (FlowExecutor)(object)this, false);
		if (!DisableQuerySuggestion)
		{
			base.OutputProperties = _querySuggestionExecutor.OutputProperties;
		}
		else
		{
			base.OutputProperties = _thesaurusTreeModifierExecutor.OutputProperties;
		}
	}

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QueryCount, 1L);
		StartTimer("Linguistics");
		bool flag = DictionaryFunctions.GetResourceProperty("Microsoft.LinguisticComponentsStatus", "thesaurusEnabled") != "False";
		bool flag2 = DictionaryFunctions.GetResourceProperty("Microsoft.LinguisticComponentsStatus", "stemmingEnabled") != "False";
		bool flag3 = !DisableQuerySuggestion && DictionaryFunctions.GetResourceProperty("Microsoft.LinguisticComponentsStatus", "querySpellingEnabled") != "False";
		IRecord val;
		try
		{
			val = base.InputHolder.ProcessRecord(inputRecord);
			IField obj = val["QueryTree"];
			ITreeNodeField val2 = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
			ITextualField val3 = null;
			if (val2 != null)
			{
				val3 = ((ITreeNodeField)val["QueryTree"]).TextualView;
			}
			if (val2 == null || val3 == null)
			{
				if (!DisableQuerySuggestion)
				{
					val = _querySuggestionExecutor.ProcessProducerRecord(val);
				}
				return val;
			}
			val = _stopwordLookupExecutor.ProcessProducerRecord(val);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				IAnnotationStoreReader val4 = ((IAnnotatableField)val3).AnnotationStore.OpenReader();
				try
				{
					ULS.SendTraceTag(2199885u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Stopword annotations: {0}", new object[1] { string.Join(",", val4.Query((Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "stopword"), (SortOrder)0, true)) });
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			if (!DisableQuerySuggestion && flag3)
			{
				if ((int)val["EnableSpellcheck"].Value == 1)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2199886u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Not running spelling correction: EnableSpellcheck={0}", new object[1] { val["EnableSpellcheck"].Value });
					}
				}
				else
				{
					val = RunQuerySpellingCorrection(val3, val);
				}
			}
			else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199887u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Query spelling correction is disabled (LinguisticComponentsStatus.QuerySpellingEnabled = false)");
			}
			if (!DisableQuerySuggestion)
			{
				val = _querySuggestionExecutor.ProcessProducerRecord(val);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2199888u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Query suggestion");
				}
			}
			if (flag)
			{
				val = RunThesaurusLookup(val3, val);
			}
			else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199889u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Thesauarus lookup is disabled (LinguisticComponentsStatus.ThesaurusEnabled = false)");
			}
			if (flag2)
			{
				val = RunStemmer(val3, val);
			}
			else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199890u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Stemming is disabled (LinguisticComponentsStatus.StemmingEnabled = false)");
			}
		}
		finally
		{
			StopTimer("Linguistics");
		}
		return val;
	}

	private IRecord RunStemmer(ITextualField inputTextual, IRecord record)
	{
		if ((bool)record["EnableStemming"].Value)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199891u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Running optimized stemmer (EnableStemming={0})", new object[1] { record["EnableStemming"].Value });
			}
			record = _optimizedStemmerExecutor.ProcessProducerRecord(record);
		}
		else
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199892u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Running spelling variants stemmer (EnableStemming={0})", new object[1] { record["EnableStemming"].Value });
			}
			record = _spellingVariantsStemmerExecutor.ProcessProducerRecord(record);
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			IAnnotationStoreReader val = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReader();
			try
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2199893u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Lemma annotations from stemmer");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return record;
	}

	private IRecord RunThesaurusLookup(ITextualField inputTextual, IRecord record)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199894u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Before thesaurus tree modification");
		}
		SearchServiceApplication searchApplication = ((QueryPipelineComponent)base.QueryPipelineService).SearchApplication;
		if ((SPPersistedObject)(object)searchApplication != (SPPersistedObject)null && searchApplication.ResetSynonymWeightToOne)
		{
			SynonymWeight = 1.0;
		}
		record = _thesaurusLookupLanguageDependentExecutor.ProcessProducerRecord(record);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			IAnnotationStoreReader val = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReader();
			try
			{
				ULS.SendTraceTag(2199895u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Thesauarus lookup: Got {0} synonym annotations from language dependent dictionary.", new object[1] { val.Query((Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "synonym_annot"), (SortOrder)0, true).Count() });
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		record = _thesaurusLookupLanguageIndependentExecutor.ProcessProducerRecord(record);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			IAnnotationStoreReader val2 = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReader();
			try
			{
				ULS.SendTraceTag(2199896u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Thesauarus lookup: Got {0} synonym annotations from language dependent + independent dictionary.", new object[1] { val2.Query((Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "synonym_annot"), (SortOrder)0, true).Count() });
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		AddWeightsToThesaurusAnnotations(inputTextual);
		record = _thesaurusTreeModifierExecutor.ProcessProducerRecord(record);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199897u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : After thesaurus tree modification");
		}
		return record;
	}

	private IRecord RunQuerySpellingCorrection(ITextualField inputTextual, IRecord record)
	{
		IAnnotationStoreReader val = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReader();
		int num;
		try
		{
			num = AnnotationStoreReaderConvenience.Query(val, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "token"), false).Count();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199898u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Checking token count {0} against limit {1}", new object[2] { num, QuerySpellingCorrectionTokenLimit });
		}
		if (num >= QuerySpellingCorrectionTokenLimit)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199899u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Token count is above limit, will not run query spelling correction");
			}
			return record;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199900u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Token count is below limit, will run query spelling correction");
		}
		useDynamicDictionary = DictionaryFunctions.GetResourceProperty("Microsoft.QuerySpellingCorrectionProperties", "spellingDictionary") == "Dynamic";
		securityTrimmingEnabled = DictionaryFunctions.GetResourceProperty("Microsoft.QuerySpellingCorrectionProperties", "securityTrimmingEnabled") == "True";
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199901u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: useDynamicDictionary={0}, securityTrimmingEnabled={1}", new object[2] { useDynamicDictionary, securityTrimmingEnabled });
		}
		if (useDynamicDictionary)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199902u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Using dynamic dictionary");
			}
			record = _dynamicQuerySpellingCorrectionExecutor.ProcessProducerRecord(record);
			AddDynamicAttributeToAnnotations(inputTextual);
			record = _checkKnownWordsExecutor.ProcessProducerRecord(record);
		}
		else
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199903u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Using static dictionary");
			}
			record = _staticQuerySpellingCorrectionExecutor.ProcessProducerRecord(record);
		}
		record = _querySpellingCorrectionInclusionsExecutor.ProcessProducerRecord(record);
		record = _querySpellingCorrectionDontSuggestExecutor.ProcessProducerRecord(record);
		IAnnotationStoreReader val2 = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReader();
		try
		{
			ULS.SendTraceTag(2199904u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : QSC: Query Annotated:");
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		record = _querySpellingCorrectionFilterSuggestionsExecutor.ProcessProducerRecord(record);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			IAnnotationStoreReader val3 = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReader();
			try
			{
				ULS.SendTraceTag(2199905u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Annotations after filtering");
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		if (inputTextual == null || ((IAnnotatableField)inputTextual).AnnotationStore == null)
		{
			throw new ArgumentException("TextualView or its annotation store was null!");
		}
		int numberOfSuggestions = 0;
		PostProcessSpellingSuggestions(record, inputTextual, ref numberOfSuggestions);
		ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingSuggestions, (long)numberOfSuggestions);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199906u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: After PostProcess");
		}
		return record;
	}

	private static void AddDynamicAttributeToAnnotations(ITextualField inputTextual)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		IAnnotationStoreReadWriter val = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReadWriter(string.Empty);
		try
		{
			IEnumerable<IAnnotation> enumerable = ((IAnnotationStoreReader)val).Query((Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "spellcheck"), (SortOrder)0, true);
			foreach (IAnnotation item in enumerable)
			{
				IUpdatableAnnotation val2 = item.ForUpdate();
				((IUpdatableAnnotationAttributes)val2).SetAttribute("dynamic", string.Empty);
				val.Update(val2);
			}
			val.Checkpoint(Range.MaxRange);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AddWeightsToThesaurusAnnotations(ITextualField inputTextual)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		string text = SynonymWeight.ToString(CultureInfo.InvariantCulture);
		IAnnotationStoreReadWriter val = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReadWriter(string.Empty);
		try
		{
			IEnumerable<IAnnotation> enumerable = ((IAnnotationStoreReader)val).Query((Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "synonym_annot"), (SortOrder)0, true);
			foreach (IAnnotation item in enumerable)
			{
				IUpdatableAnnotation val2 = item.ForUpdate();
				((IUpdatableAnnotationAttributes)val2).SetAttribute("weight", text);
				val.Update(val2);
			}
			val.Checkpoint(Range.MaxRange);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void PostProcessSpellingSuggestions(IRecord record, ITextualField inputTextual, ref int numberOfSuggestions)
	{
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		IAnnotationStoreReadWriter val = ((IAnnotatableField)inputTextual).AnnotationStore.OpenReadWriter(string.Empty);
		try
		{
			IEnumerable<IAnnotation> enumerable = ((IAnnotationStoreReader)val).Query((Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "spellcheck"), (SortOrder)0, true);
			long num = -1L;
			string text = string.Empty;
			List<IUpdatableAnnotation> list = new List<IUpdatableAnnotation>();
			foreach (IAnnotation item in enumerable)
			{
				IUpdatableAnnotation val2 = item.ForUpdate();
				double attributeValueAsDouble = LinguisticQueryProcessingUtils.GetAttributeValueAsDouble(item, "Score", true);
				int attributeValueAsInt = LinguisticQueryProcessingUtils.GetAttributeValueAsInt32(item, "value", false);
				double num2 = 255.0;
				if (attributeValueAsInt != 0)
				{
					num2 = ComputeScore(attributeValueAsDouble, attributeValueAsInt);
				}
				((IUpdatableAnnotationAttributes)val2).SetAttribute("Score", num2.ToString(CultureInfo.InvariantCulture));
				val.Remove(item);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2199907u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Spellcheck annotation: Updating: {0} -> {1} (threshold = {2})", new object[3] { attributeValueAsDouble, num2, QuerySpellingCorrectionSuggestionThreshold });
				}
				Range range = val2.Range;
				if (((Range)(ref range)).Start > num)
				{
					if (!string.IsNullOrEmpty(text))
					{
						AddFilteredSuggestions(record, text, val, list, ref numberOfSuggestions);
					}
					list.Clear();
					list.Insert(0, val2);
					ITransformer queryNormalizer = _queryNormalizer;
					Range range2 = val2.Range;
					long start = ((Range)(ref range2)).Start;
					Range range3 = val2.Range;
					text = queryNormalizer.Normalize(((IAnnotatableField)inputTextual).Read(start, ((Range)(ref range3)).End));
					Range range4 = item.Range;
					num = ((Range)(ref range4)).Start;
				}
				else
				{
					int num3 = 0;
					for (double attributeValueAsDouble2 = LinguisticQueryProcessingUtils.GetAttributeValueAsDouble((IAnnotation)(object)val2, "Score", true); num3 < list.Count && CompareValues(attributeValueAsDouble2, LinguisticQueryProcessingUtils.GetAttributeValueAsDouble((IAnnotation)(object)list[num3], "Score", true), (SortOrder)1); num3++)
					{
					}
					list.Insert(num3, val2);
				}
			}
			AddFilteredSuggestions(record, text, val, list, ref numberOfSuggestions);
			val.Checkpoint(Range.MaxRange);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void AddFilteredSuggestions(IRecord record, string originalTerm, IAnnotationStoreReadWriter rw, IEnumerable<IUpdatableAnnotation> sortedAnnotations, ref int numberOfSuggestions)
	{
		bool flag = true;
		foreach (IUpdatableAnnotation sortedAnnotation in sortedAnnotations)
		{
			double attributeValueAsDouble = LinguisticQueryProcessingUtils.GetAttributeValueAsDouble((IAnnotation)(object)sortedAnnotation, "Score", true);
			if (attributeValueAsDouble < (double)QuerySpellingCorrectionSuggestionThreshold)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2199936u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Skipping annotation (and following) since {0} is below threshold", new object[1] { attributeValueAsDouble });
				}
				break;
			}
			string attribute = ((IAnnotationAttributes)sortedAnnotation).GetAttribute("Fuzzy");
			if (attribute == null)
			{
				ULS.SendTraceTag(2199937u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Could not find annotation attribute in spelling annotation; skipping this annotation.");
			}
			string text = _queryNormalizer.Normalize(attribute);
			if (originalTerm == text)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2199938u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: Skipping original term (and following with lower score)");
				}
				break;
			}
			if (useDynamicDictionary && ((IAnnotationAttributes)sortedAnnotation).GetAttribute("dynamic") != null && securityTrimmingEnabled && IsSecurityTrimmed(record, text))
			{
				flag = false;
				continue;
			}
			if (flag)
			{
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingSecurityTrimmingNoEffect, 1L);
			}
			sortedAnnotation.Name = "spellcheck";
			rw.Add(sortedAnnotation);
			numberOfSuggestions++;
			break;
		}
	}

	private bool IsSecurityTrimmed(IRecord record, string suggestedTerm)
	{
		if (RunningUnittest)
		{
			return false;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199939u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: SecTrim: Running on term");
		}
		IRecord recordForSecurityTrimming = LinguisticQueryProcessingUtils.GetRecordForSecurityTrimming(record, suggestedTerm, "QueryTree");
		if (recordForSecurityTrimming == null)
		{
			ULS.SendTraceTag(2199940u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Could not create record for security trimming");
			return true;
		}
		StartTimer("QuerySpellingSecurityTrimming");
		try
		{
			ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingSecurityTrimmingQueries, 1L);
			recordForSecurityTrimming = IndexLookupExecutor.Execute(recordForSecurityTrimming);
			IField obj = recordForSecurityTrimming["Metadata"];
			IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			if (val == null)
			{
				ULS.SendTraceTag(2199941u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Could not retrieve query metadata from record");
				return true;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199942u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: SecTrim: Got metadata output");
				ULS.SendTraceTag(2199943u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: SecTrim: Got record output");
			}
			string value = val["TotalHits"].Value.ToString();
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(2199944u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Could not retrieve total hits from field");
				return true;
			}
			int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199945u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : QSC: SecTrim: Returned {0} hits", new object[1] { num });
			}
			return num == 0;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2199946u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Failed to send security trimming query: {0}", new object[1] { Logs.ExceptionInfo(ex) });
			ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingSecurityTrimmingTimeouts, 1L);
			return true;
		}
		finally
		{
			StopTimer("QuerySpellingSecurityTrimming");
		}
	}

	private static bool CompareValues<T>(T v1, T v2, SortOrder sortOrder) where T : IComparable<T>
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)sortOrder == 0)
		{
			return v1.CompareTo(v2) >= 0;
		}
		return v1.CompareTo(v2) <= 0;
	}

	private int ComputeScore(double score, int dictionaryWeight)
	{
		return Convert.ToInt32(Math.Round(255.0 * score - QuerySpellingCorrectionDictionaryCoefficient * (double)dictionaryWeight, MidpointRounding.AwayFromZero));
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		throw new NotImplementedException();
	}

	public override void Reset()
	{
		base.Reset();
		if (IndexLookupExecutor != null)
		{
			((FlowExecutor)IndexLookupExecutor).Reset();
		}
	}

	protected override void OnDispose()
	{
		((FlowExecutor)this).OnDispose();
		if (IndexLookupExecutor != null)
		{
			((QueryPipelineComponent)base.QueryPipelineService).ReleaseExecutorForOperator("IndexLookupExecutor", IndexLookupExecutor);
			IndexLookupExecutor = null;
		}
	}
}

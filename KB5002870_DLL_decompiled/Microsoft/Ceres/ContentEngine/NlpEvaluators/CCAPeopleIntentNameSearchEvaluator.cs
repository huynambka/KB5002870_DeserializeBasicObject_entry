using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.Phonetic;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class CCAPeopleIntentNameSearchEvaluator : ProducerEvaluator<CCAPeopleIntentNameSearchOperator>
{
	private sealed class CCAPeopleIntentNameSearchProducer : AbstractExtractingProducer<CCAPeopleIntentNameSearchOperator>
	{
		private int m_languageFieldIndex;

		private int m_tenantFieldIndex;

		private int m_rankingModelIdFieldIndex;

		private ICCASearcher m_ccaNameSearcher;

		private static string componentName = typeof(CCAPeopleIntentNameSearchProducer).Name;

		private CCAAnalysis ProcessCore(ITextualField field, IAnnotationStoreReader reader, string language, Guid tenantId, out Dictionary<QueryWord, List<MinedTerm>> minedResultCollection, out string nonFuzzyMatchedString)
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			CCAAnalysis cCAAnalysis = CCAAnalysis.Failed;
			nonFuzzyMatchedString = null;
			minedResultCollection = null;
			string text = ((TextReader)(object)((IContentReaderCursorField)field).ContentReader).ReadToEnd();
			if (string.IsNullOrEmpty(text))
			{
				return CCAAnalysis.DirtyQuery;
			}
			nonFuzzyMatchedString = Utilities.FetchNonFuzzedTerms(text);
			text = Utilities.CleanUpString(text);
			if (string.IsNullOrEmpty(text))
			{
				return CCAAnalysis.DirtyQuery;
			}
			QueryWord val = new QueryWord(text, 0L, (long)text.Length, language, tenantId);
			List<MinedTerm> minedResultCollection2 = null;
			if (m_ccaNameSearcher != null)
			{
				cCAAnalysis = m_ccaNameSearcher.ExecuteSearcher(val, out minedResultCollection2);
			}
			if (cCAAnalysis == CCAAnalysis.AltNames)
			{
				minedResultCollection = new Dictionary<QueryWord, List<MinedTerm>>();
				minedResultCollection.Add(val, minedResultCollection2);
			}
			return cCAAnalysis;
		}

		public CCAPeopleIntentNameSearchProducer(CCAPeopleIntentNameSearchOperator op, IEvaluationContext context, IEvaluationService service, IOperatorDecorator decorator)
			: base(context, RequiredContext.FullRecord, (AbstractExtractingOperator<CCAPeopleIntentNameSearchOperator>)op)
		{
			m_ccaNameSearcher = CCASearcherFactory.GetCCASearcher((CCANameSearchType)2, service, decorator);
		}

		protected override void Initialize()
		{
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			base.Initialize();
			m_languageFieldIndex = ((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.LanguageField);
			m_tenantFieldIndex = ((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.TenantIdField);
			m_rankingModelIdFieldIndex = ((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.RankingModelIdField);
			Dictionary<CCAExposedProperties, string> dictionary = new Dictionary<CCAExposedProperties, string>();
			dictionary.Add(CCAExposedProperties.ProjectionModelCatalog, ((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.ProjectionModel);
			dictionary.Add(CCAExposedProperties.MinedResultsThreshold, ((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.MaximumAnnotations.HasValue ? ((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.MaximumAnnotations.ToString() : null);
			Dictionary<CCAExposedProperties, string> exposedProperties = dictionary;
			string initErrorMessg = null;
			if (!m_ccaNameSearcher.InitializeSearcher(exposedProperties, out initErrorMessg))
			{
				throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Failed to Initialize the Fuzzy Searcher. Exception: {0}.", new object[1] { initErrorMessg }));
			}
		}

		public override IEnumerable<IRecord> Process(IRecord inputRecord, IField field, IUpdateableRecord holder, IAnnotationStoreReader reader, IAnnotation scopeAnnotation)
		{
			Guid rankingModelId = Guid.Empty;
			IStringField rankingModelField = (IStringField)((IFieldTuple)inputRecord)[m_rankingModelIdFieldIndex];
			if (!((IField)rankingModelField).IsNull())
			{
				Guid.TryParse(rankingModelField.StringValue, out rankingModelId);
			}
			if (Constants.UnSupportedRankingModelsIds.Contains(rankingModelId))
			{
				ULS.SendTraceTag(2457880u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : The current query record has Ranking Model Id: {0}. People Name Intent is not enabled for this Ranking model.", new object[1] { rankingModelId });
				yield break;
			}
			Guid tenant = (Guid)((IFieldTuple)inputRecord)[m_tenantFieldIndex].Value;
			string initErrMessage = null;
			Stopwatch bootStrapSearcherStopwatch = new Stopwatch();
			bootStrapSearcherStopwatch.Start();
			bool initResult;
			try
			{
				initResult = m_ccaNameSearcher.BootStrapSearcher(tenant, out initErrMessage);
			}
			finally
			{
				bootStrapSearcherStopwatch.Stop();
				ULS.SendTraceTag(3471450u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)((bootStrapSearcherStopwatch.ElapsedMilliseconds > 100) ? 50 : 100), componentName + " : BootStrapSearcher for tenant {0} took {1} milliseconds.", new object[2] { tenant, bootStrapSearcherStopwatch.ElapsedMilliseconds });
			}
			if (!initResult)
			{
				ULS.SendTraceTag(2457881u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)20, componentName + " : Boot-Strapping of the Fuzzy name searcher is not complete. Reason: {0}.", new object[1] { initErrMessage });
				yield break;
			}
			string language = (string)((IFieldTuple)inputRecord)[m_languageFieldIndex].Value;
			if (string.IsNullOrEmpty(language))
			{
				language = "en";
			}
			ITextualField nameField = (ITextualField)field;
			if (nameField == null || ((IAnnotatableField)nameField).AnnotationStore == null)
			{
				ULS.SendTraceTag(2457882u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Failed to process record. Input field is invalid");
				yield break;
			}
			Dictionary<QueryWord, List<MinedTerm>> minedResultCollection = null;
			string nonFuzzyMatchedString = null;
			DateTime startWatch = DateTime.MinValue;
			bool ULSTraceLevelVerbose = ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100);
			if (ULSTraceLevelVerbose)
			{
				startWatch = DateTime.UtcNow;
			}
			CCAAnalysis retVal = ProcessCore(nameField, reader, language, tenant, out minedResultCollection, out nonFuzzyMatchedString);
			if (ULSTraceLevelVerbose)
			{
				DateTime utcNow = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow - startWatch;
				ULS.SendTraceTag(2457883u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : NameIntent_WatchAnalysis: Intent Fuzzy name searcher took time: {0} Milliseconds to mine candidates.", new object[1] { timeSpan.TotalMilliseconds });
			}
			switch (retVal)
			{
			case CCAAnalysis.UnSupported:
				ULS.SendTraceTag(2457884u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)20, componentName + " : Fuzzy analysis is not supported for query language: {0}.", new object[1] { language });
				break;
			case CCAAnalysis.Failed:
				ULS.SendTraceTag(2457885u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Fuzzy analysis failed for the given query. Check logs for more information.");
				break;
			case CCAAnalysis.DirtyQuery:
				ULS.SendTraceTag(2457886u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200, componentName + " : Input query does not fit the requirements of the intent-matcher.");
				break;
			case CCAAnalysis.NoAltNames:
				ULS.SendTraceTag(2457887u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200, componentName + " : Fuzzy analysis did not mine any candidates for the given query.");
				break;
			case CCAAnalysis.AltNames:
				ULS.SendTraceTag(2457888u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200, componentName + " : Fuzzy analysis succeeded for the input query.");
				break;
			}
			IUpdateableBucketField attributes = (IUpdateableBucketField)holder[Extracts.AttributesFieldNumber];
			if (retVal != CCAAnalysis.AltNames)
			{
				yield break;
			}
			Dictionary<QueryWord, List<MinedTerm>>.Enumerator enumerator = minedResultCollection.GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<QueryWord, List<MinedTerm>> current = enumerator.Current;
				QueryWord queryWord = current.Key;
				List<MinedTerm> minedResults = current.Value;
				if (minedResults == null)
				{
					continue;
				}
				foreach (MinedTerm minedresult in minedResults)
				{
					attributes.Clear();
					string minedCandidateTerm = (string.IsNullOrEmpty(nonFuzzyMatchedString) ? minedresult.CandidateTerm : (minedresult.CandidateTerm + " " + nonFuzzyMatchedString));
					attributes.AddField(((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.AttributeRuleName, (IField)(object)StandardFields.GetStandardStringField(((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.AttributeRuleValue), (ITypeDescriptor)(object)BuiltInTypes.StringType);
					attributes.AddField(((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.AttributeName, (IField)(object)StandardFields.GetStandardStringField(minedCandidateTerm), (ITypeDescriptor)(object)BuiltInTypes.StringType);
					attributes.AddField("confidence", (IField)(object)StandardFields.GetStandardStringField(minedresult.Confidence.ToString()), (ITypeDescriptor)(object)BuiltInTypes.StringType);
					((IRecord)(object)holder).SetText(nameField, new Range(queryWord.Start, queryWord.End));
					((IRecord)(object)holder).SetStart(queryWord.Start);
					((IRecord)(object)holder).SetEnd(queryWord.End);
					((IRecord)(object)holder).SetName(((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.EntityName);
					((IRecord)(object)holder).SetType(((RecordProducerBase<CCAPeopleIntentNameSearchOperator>)(object)this).Operator.EntityType);
					yield return (IRecord)(object)holder;
				}
			}
		}
	}

	public IEvaluationService QueryService { get; private set; }

	public IOperatorDecorator Decorator { get; private set; }

	public CCAPeopleIntentNameSearchEvaluator(IEvaluationService service, IOperatorDecorator decorator)
	{
		QueryService = service;
		Decorator = decorator;
	}

	protected override IRecordProducer GetProducer(CCAPeopleIntentNameSearchOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new CCAPeopleIntentNameSearchProducer(op, context, QueryService, Decorator);
	}
}

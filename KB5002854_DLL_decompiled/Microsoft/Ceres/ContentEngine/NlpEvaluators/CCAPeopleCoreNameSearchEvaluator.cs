using System;
using System.Collections.Generic;
using System.Globalization;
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

internal class CCAPeopleCoreNameSearchEvaluator : ProducerEvaluator<CCAPeopleCoreNameSearchOperator>
{
	private sealed class CCAPeopleCoreNameSearchProducer : AbstractExtractingProducer<CCAPeopleCoreNameSearchOperator>
	{
		private int m_languageFieldIndex;

		private int m_tenantFieldIndex;

		private int m_enablePhoneticsFieldIndex;

		private int m_queryField;

		private int m_correlationIdFieldIndex;

		private int m_parentCorrelationIdFieldIndex;

		private int m_rankingModelIdFieldIndex;

		private ICCASearcher m_ccaNameSearcher;

		private static string componentName = typeof(CCAPeopleCoreNameSearchProducer).Name;

		private void ProcessCore(IRecord inputRecord, ITextualField nameField, IAnnotationStoreReader reader, string language, Guid tenantId, IAnnotation scopeAnnotation, out int numAnnotations, out Dictionary<QueryWord, List<MinedTerm>> minedResultCollection)
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Expected O, but got Unknown
			minedResultCollection = null;
			numAnnotations = 0;
			string text = (string)((IFieldTuple)inputRecord)[m_queryField].Value;
			text = Utilities.CleanUpString(text);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string[] array = Utilities.Tokenize(text);
			if (array == null || array.Length < 1)
			{
				return;
			}
			Range window = ((scopeAnnotation != null) ? scopeAnnotation.Range : Range.TotalRange);
			IAnnotation[] array2 = AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)delegate(IAnnotation x)
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				if (x.Name == ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.AnnotationName)
				{
					Range range5 = x.Range;
					if (((Range)(ref range5)).Start >= ((Range)(ref window)).Start)
					{
						Range range6 = x.Range;
						return ((Range)(ref range6)).End <= ((Range)(ref window)).End;
					}
				}
				return false;
			}, false).ToArray();
			if (array2 == null || array2.Length == 0)
			{
				return;
			}
			numAnnotations = array2.Length;
			if (numAnnotations > Constants.MaximumAllowableTokens)
			{
				return;
			}
			int num = Constants.MaximumAllowableQueryTokenCollection[1] + Language.IncrementMaximumAllowableQueryTermThreshold(language);
			bool lowerMiningThreshold = ((numAnnotations > num) ? true : false);
			IAnnotation[] array3 = array2;
			foreach (IAnnotation val in array3)
			{
				Range range = val.Range;
				long start = ((Range)(ref range)).Start;
				Range range2 = val.Range;
				string text2 = ((IAnnotatableField)nameField).Read(start, ((Range)(ref range2)).End);
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				text2 = text2.Trim().ToLowerInvariant();
				if (Language.IgnoreSpecificAnnotations(language) && !array.Contains(text2))
				{
					continue;
				}
				string text3 = text2;
				Range range3 = val.Range;
				long start2 = ((Range)(ref range3)).Start;
				Range range4 = val.Range;
				QueryWord val2 = new QueryWord(text3, start2, ((Range)(ref range4)).End, language, tenantId);
				val2.LowerMiningThreshold = lowerMiningThreshold;
				List<MinedTerm> minedResultCollection2 = null;
				CCAAnalysis cCAAnalysis = m_ccaNameSearcher.ExecuteSearcher(val2, out minedResultCollection2);
				CCAAnalysis cCAAnalysis2 = cCAAnalysis;
				if (cCAAnalysis2 == CCAAnalysis.UnSupported)
				{
					ULS.SendTraceTag(2457867u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)20, componentName + " : Fuzzy name analysis is not supported for query language: {0}.", new object[1] { val2.Locale });
				}
				if (minedResultCollection2 != null)
				{
					if (minedResultCollection == null)
					{
						minedResultCollection = new Dictionary<QueryWord, List<MinedTerm>>();
					}
					minedResultCollection.Add(val2, minedResultCollection2);
				}
			}
		}

		public CCAPeopleCoreNameSearchProducer(CCAPeopleCoreNameSearchOperator op, IEvaluationContext context, IEvaluationService service, IOperatorDecorator decorator)
			: base(context, RequiredContext.FullRecord, (AbstractExtractingOperator<CCAPeopleCoreNameSearchOperator>)op, (UpdateMode?)(UpdateMode)4, op.EntityName)
		{
			m_ccaNameSearcher = CCASearcherFactory.GetCCASearcher((CCANameSearchType)1, service, decorator);
		}

		protected override void Initialize()
		{
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			base.Initialize();
			m_languageFieldIndex = ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.LanguageField);
			m_tenantFieldIndex = ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.TenantIdField);
			m_rankingModelIdFieldIndex = ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.RankingModelIdField);
			m_enablePhoneticsFieldIndex = ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.EnablePhoneticsField);
			m_queryField = ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.QueryField);
			m_correlationIdFieldIndex = ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.CorrelationIdField);
			m_parentCorrelationIdFieldIndex = ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.ParentCorrelationIdField);
			Dictionary<CCAExposedProperties, string> dictionary = new Dictionary<CCAExposedProperties, string>();
			dictionary.Add(CCAExposedProperties.ProjectionModelCatalog, ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.ProjectionModel);
			dictionary.Add(CCAExposedProperties.MinedResultsThreshold, ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.MaximumAnnotations.HasValue ? ((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.MaximumAnnotations.ToString() : null);
			Dictionary<CCAExposedProperties, string> exposedProperties = dictionary;
			string initErrorMessg = null;
			if (!m_ccaNameSearcher.InitializeSearcher(exposedProperties, out initErrorMessg))
			{
				throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Failed to Initialize the Fuzzy Searcher. Exception: {0}.", new object[1] { initErrorMessg }));
			}
		}

		public override IEnumerable<IRecord> Process(IRecord inputRecord, IField field, IUpdateableRecord holder, IAnnotationStoreReader reader, IAnnotation scopeAnnotation)
		{
			Guid tenant = (Guid)((IFieldTuple)inputRecord)[m_tenantFieldIndex].Value;
			Guid correlationId = (Guid)((IFieldTuple)inputRecord)[m_correlationIdFieldIndex].Value;
			Guid parentCorrelationId = (Guid)((IFieldTuple)inputRecord)[m_parentCorrelationIdFieldIndex].Value;
			if (!object.Equals(correlationId, parentCorrelationId))
			{
				ULS.SendTraceTag(2457872u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Core Fuzzy Searcher will not mine additional candidates for tenant: {0) as the input query record with correlationId: {1} and parentCorrelationId: {2} is an Intent query.", new object[3] { tenant, correlationId, parentCorrelationId });
				yield break;
			}
			bool enablePhonetics = (bool)((IFieldTuple)inputRecord)[m_enablePhoneticsFieldIndex].Value;
			if (!enablePhonetics)
			{
				ULS.SendTraceTag(2457873u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : The current query record on tenant: {0} has the EnablePhonetic field set to: {1}. People Fuzzy Name Analysis is disabled for this record.", new object[2] { tenant, enablePhonetics });
				yield break;
			}
			Guid rankingModelId = Guid.Empty;
			IStringField rankingModelField = (IStringField)((IFieldTuple)inputRecord)[m_rankingModelIdFieldIndex];
			if (!((IField)rankingModelField).IsNull())
			{
				Guid.TryParse(rankingModelField.StringValue, out rankingModelId);
			}
			if (Constants.UnSupportedRankingModelsIds.Contains(rankingModelId))
			{
				ULS.SendTraceTag(2457874u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : The current query record has Ranking Model Id: {0}. Fuzzy Name Search is not enabled for this Ranking model on tenant: {1).", new object[2] { rankingModelId, tenant });
				yield break;
			}
			string initErrMessage = null;
			if (!m_ccaNameSearcher.BootStrapSearcher(tenant, out initErrMessage))
			{
				ULS.SendTraceTag(2457875u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)20, componentName + " : Boot-Strapping of the Fuzzy name searcher is not complete on tenant: {0}. Reason: {1}.", new object[2] { tenant, initErrMessage });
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
				ULS.SendTraceTag(2457876u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Failed to process record. Input field is invalid");
				yield break;
			}
			Dictionary<QueryWord, List<MinedTerm>> minedResultCollection = null;
			int numAnnotations = 0;
			DateTime startWatch = DateTime.MinValue;
			bool ULSTraceLevelVerbose = ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100);
			if (ULSTraceLevelVerbose)
			{
				startWatch = DateTime.UtcNow;
			}
			ProcessCore(inputRecord, nameField, reader, language, tenant, scopeAnnotation, out numAnnotations, out minedResultCollection);
			if (ULSTraceLevelVerbose)
			{
				DateTime utcNow = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow - startWatch;
				ULS.SendTraceTag(2457877u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : CoreName_WatchAnalysis: Core Fuzzy name searcher took time: {0} Milliseconds to mine candidates.", new object[1] { timeSpan.TotalMilliseconds });
			}
			if (minedResultCollection == null)
			{
				yield break;
			}
			double confidenceMultiplier = ((numAnnotations == 1) ? Constants.SingleAnnotationConfidenceMultiplier : 1.0);
			IUpdateableBucketField attributes = (IUpdateableBucketField)holder[Extracts.AttributesFieldNumber];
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
					attributes.AddField(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.AttributeName, (IField)(object)StandardFields.GetStandardStringField(minedresult.CandidateTerm), (ITypeDescriptor)(object)BuiltInTypes.StringType);
					attributes.AddField("weight", (IField)(object)StandardFields.GetStandardDoubleField((double?)(confidenceMultiplier * minedresult.Confidence)), (ITypeDescriptor)(object)BuiltInTypes.DoubleType);
					((IRecord)(object)holder).SetText(nameField, new Range(queryWord.Start, queryWord.End));
					((IRecord)(object)holder).SetStart(queryWord.Start);
					((IRecord)(object)holder).SetEnd(queryWord.End);
					((IRecord)(object)holder).SetName(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.EntityName);
					((IRecord)(object)holder).SetType(((RecordProducerBase<CCAPeopleCoreNameSearchOperator>)(object)this).Operator.EntityType);
					yield return (IRecord)(object)holder;
				}
			}
		}
	}

	public IEvaluationService QueryService { get; private set; }

	public IOperatorDecorator Decorator { get; private set; }

	public CCAPeopleCoreNameSearchEvaluator(IEvaluationService service, IOperatorDecorator decorator)
	{
		QueryService = service;
		Decorator = decorator;
	}

	protected override IRecordProducer GetProducer(CCAPeopleCoreNameSearchOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new CCAPeopleCoreNameSearchProducer(op, context, QueryService, Decorator);
	}
}

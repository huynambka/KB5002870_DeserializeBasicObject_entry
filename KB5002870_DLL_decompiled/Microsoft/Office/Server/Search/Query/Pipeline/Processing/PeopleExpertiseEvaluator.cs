using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.Phonetic;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.Query.ExpertiseSearch;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class PeopleExpertiseEvaluator : QueryPipelineEvaluatorBase<PeopleExpertiseOperator>
{
	private sealed class PeopleExpertiseProducer : QueryPipelineProducerBase<PeopleExpertiseOperator>
	{
		private ExpertiseLookupService m_expertiseFeedbackService;

		private int m_languageFieldIndex;

		private int m_rankingModelFieldIndex;

		private int m_refinementFiltersFieldIndex;

		private int m_inputFieldIndex;

		private int m_searchServiceApplicationFieldIndex;

		private int m_sourceIdFieldIndex;

		private int m_tenantIdFieldIndex;

		private int m_correlationIdInputFieldIndex;

		private int m_parentCorrelationIdFieldIndex;

		private IUpdateableRecord m_extractsHolder;

		private IExpertiseSearcher m_searcher;

		private static TokenNode GetTokenNode(IAnnotation annotation, string token)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			TokenNode val = new TokenNode(token);
			Range range = annotation.Range;
			((TreeNode)val).Start = ((Range)(ref range)).Start;
			Range range2 = annotation.Range;
			((TreeNode)val).End = ((Range)(ref range2)).End;
			return val;
		}

		private bool ScopeRestriction(TreeNodeField inputQueryTreeNodeField, IAnnotation annotation, out string errMessage)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Expected O, but got Unknown
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Expected O, but got Unknown
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Expected O, but got Unknown
			errMessage = null;
			Range range = annotation.Range;
			long start = ((Range)(ref range)).Start;
			Range range2 = annotation.Range;
			long end = ((Range)(ref range2)).End;
			TreeNode treePredecessor;
			StringNode stringNodeAncestor;
			ScopeNode scopeNodeAncestor;
			TreeNode val = TreeNodeField.CommonAncestor(inputQueryTreeNodeField.TreeNode, start, end, out treePredecessor, out stringNodeAncestor, out scopeNodeAncestor);
			if (scopeNodeAncestor != null)
			{
				errMessage = string.Format(CultureInfo.InvariantCulture, "ScopeNode with Scope:{0} exists.", new object[1] { scopeNodeAncestor.Scope });
				return false;
			}
			AndNode val2 = new AndNode();
			((TreeNode)val2).Start = start;
			((TreeNode)val2).End = end;
			AndNode val3 = val2;
			OrNode val4 = (OrNode)(object)((val is OrNode) ? val : null);
			if (val4 == null)
			{
				if (val == treePredecessor.FirstChild)
				{
					((TreeNode)val3).FirstChild = treePredecessor.FirstChild;
					((TreeNode)val3).NextSibling = treePredecessor.FirstChild.NextSibling;
					treePredecessor.FirstChild.NextSibling = null;
					treePredecessor.FirstChild = (TreeNode)(object)val3;
				}
				else
				{
					((TreeNode)val3).FirstChild = treePredecessor.NextSibling;
					((TreeNode)val3).NextSibling = treePredecessor.NextSibling.NextSibling;
					treePredecessor.NextSibling.NextSibling = null;
					treePredecessor.NextSibling = (TreeNode)(object)val3;
				}
			}
			else
			{
				((TreeNode)val3).FirstChild = val.FirstChild;
				((TreeNode)val3).NextSibling = val.FirstChild.NextSibling;
				val.FirstChild.NextSibling = null;
				val.FirstChild = (TreeNode)(object)val3;
			}
			string value = annotation.Attributes.First((KeyValuePair<string, string> x) => x.Key.Equals(annotation.Name, StringComparison.InvariantCulture)).Value;
			string[] array = value.Split(Constants.AnnotationTokenSeparator, StringSplitOptions.RemoveEmptyEntries);
			TreeNode node;
			if (array.Length > 1)
			{
				AndNode val5 = new AndNode();
				string[] array2 = array;
				foreach (string token in array2)
				{
					((GroupNode)val5).AddNode((TreeNode)(object)GetTokenNode(annotation, token));
				}
				node = (TreeNode)(object)val5;
			}
			else
			{
				node = (TreeNode)(object)GetTokenNode(annotation, value);
			}
			ScopeNode val6 = new ScopeNode(annotation.Name);
			((UnaryNode)val6).Node = node;
			ScopeNode val7 = val6;
			((GroupNode)val3).AddNode((TreeNode)(object)val7);
			return true;
		}

		private void UpdateTreeWithScope(IAnnotationStoreReader reader, TreeNodeField inputQueryTreeNodeField)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200031u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People Expertise Searcher attempting to update query tree with Scope: {0}.", new object[1] { Constants.DefaultExpertiseScopeName }));
			}
			bool flag = false;
			foreach (IAnnotation item in AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)((IAnnotation annotation) => annotation.Name == Constants.DefaultExpertiseScopeName), false))
			{
				string errMessage = null;
				if (!ScopeRestriction(inputQueryTreeNodeField, item, out errMessage))
				{
					ULS.SendTraceTag(2200032u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People Expertise Searcher failed to update the query tree with the scope restriction: Reason: {0}.", new object[1] { errMessage }));
				}
			}
		}

		private IEnumerable<IRecord> GenerateExpertiseAnnotations(IField nameField, IUpdateableRecord holder, QueryWord queryWord, List<MinedTerm> minedResultCollection)
		{
			if (minedResultCollection == null || minedResultCollection.Count == 0)
			{
				yield break;
			}
			IUpdateableBucketField attributes = (IUpdateableBucketField)holder[Extracts.AttributesFieldNumber];
			foreach (MinedTerm minedResult in minedResultCollection)
			{
				if (minedResult != null)
				{
					attributes.Clear();
					attributes.AddField(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.AttributeName, (IField)(object)StandardFields.GetStandardStringField(Microsoft.Office.Server.Search.Query.ExpertiseSearch.Utilities.CleanUpString(minedResult.CandidateTerm)), (ITypeDescriptor)(object)BuiltInTypes.StringType);
					attributes.AddField("weight", (IField)(object)StandardFields.GetStandardDoubleField((double?)minedResult.Confidence), (ITypeDescriptor)(object)BuiltInTypes.DoubleType);
					attributes.AddField("matchExact", (IField)(object)StandardFields.GetStandardBooleanField((bool?)true), (ITypeDescriptor)(object)BuiltInTypes.BooleanType);
					((IRecord)(object)holder).SetText(nameField, new Range(queryWord.Start, queryWord.End));
					((IRecord)(object)holder).SetStart(queryWord.Start);
					((IRecord)(object)holder).SetEnd(queryWord.End);
					((IRecord)(object)holder).SetName(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.EntityName);
					((IRecord)(object)holder).SetType(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.EntityType);
					yield return (IRecord)(object)holder;
				}
			}
		}

		private IEnumerable<IRecord> GenerateScopeAnnotations(ITextualField nameField, IUpdateableRecord holder, IAnnotationStoreReader reader)
		{
			IUpdateableBucketField attributes = (IUpdateableBucketField)holder[Extracts.AttributesFieldNumber];
			IAnnotation[] annotations = AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.AnnotationName), false).ToArray();
			try
			{
				IAnnotation[] array = annotations;
				foreach (IAnnotation annotation in array)
				{
					Range range = annotation.Range;
					long start = ((Range)(ref range)).Start;
					Range range2 = annotation.Range;
					string annotationToken = ((IAnnotatableField)nameField).Read(start, ((Range)(ref range2)).End);
					if (!string.IsNullOrEmpty(annotationToken))
					{
						attributes.Clear();
						attributes.AddField(Constants.DefaultExpertiseScopeName, (IField)(object)StandardFields.GetStandardStringField(annotationToken), (ITypeDescriptor)(object)BuiltInTypes.StringType);
						Range range3 = annotation.Range;
						long start2 = ((Range)(ref range3)).Start;
						Range range4 = annotation.Range;
						((IRecord)(object)holder).SetText(nameField, new Range(start2, ((Range)(ref range4)).End));
						Range range5 = annotation.Range;
						((IRecord)(object)holder).SetStart(((Range)(ref range5)).Start);
						Range range6 = annotation.Range;
						((IRecord)(object)holder).SetEnd(((Range)(ref range6)).End);
						((IRecord)(object)holder).SetName(Constants.DefaultExpertiseScopeName);
						yield return (IRecord)(object)holder;
					}
				}
			}
			finally
			{
			}
		}

		private void WriteToAnnotationStore(IAnnotationStoreReadWriter writer, IEnumerable<IRecord> producer)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			foreach (IRecord item in producer)
			{
				writer.AddCommand(Extracts.ToAnnotationCommand(writer, item, (AnnotationDetail)2, '/', '/', null));
			}
		}

		private IEnumerable<IAnnotation> GetInputChunks(IAnnotationStoreReader reader)
		{
			foreach (IAnnotation item in AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "querysegment" && x.Attributes.All((KeyValuePair<string, string> attr) => attr.Key != "isPhrase")), false))
			{
				yield return item;
			}
		}

		private bool CanPerformFeedbackQuery(ITextualField nameField, Guid tenantId, bool isSubstrateQuery, string queryLanguage, out string errMessage)
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			errMessage = null;
			ICCASearcher cCASearcher = CCASearcherFactory.GetCCASearcher((CCANameSearchType)3, null, null);
			if (!cCASearcher.BootStrapSearcher(tenantId, out errMessage))
			{
				errMessage = string.Format(CultureInfo.InvariantCulture, "Boot-strapping of Name Searcher for Tenant: {0} is not complete. Not performing feedback query until the cache is built. This is by design.", new object[1] { tenantId });
				return false;
			}
			bool flag = false;
			HashSet<int> docIdContainer = null;
			IAnnotationStoreReader val = ((IAnnotatableField)nameField).AnnotationStore.OpenReader();
			try
			{
				foreach (IAnnotation inputChunk in GetInputChunks(val))
				{
					Range window = ((inputChunk != null) ? inputChunk.Range : Range.TotalRange);
					IAnnotation[] array = AnnotationStoreReaderConvenience.Query(val, (Func<IAnnotation, bool>)delegate(IAnnotation x)
					{
						//IL_001e: Unknown result type (might be due to invalid IL or missing references)
						//IL_0023: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						//IL_003e: Unknown result type (might be due to invalid IL or missing references)
						if (x.Name == ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.AnnotationName)
						{
							Range range3 = x.Range;
							if (((Range)(ref range3)).Start >= ((Range)(ref window)).Start)
							{
								Range range4 = x.Range;
								return ((Range)(ref range4)).End <= ((Range)(ref window)).End;
							}
						}
						return false;
					}, false).ToArray();
					if (array == null && array.Length <= 0)
					{
						continue;
					}
					flag = true;
					IAnnotation[] array2 = array;
					foreach (IAnnotation val2 in array2)
					{
						Range range = val2.Range;
						long start = ((Range)(ref range)).Start;
						Range range2 = val2.Range;
						string text = ((IAnnotatableField)nameField).Read(start, ((Range)(ref range2)).End);
						if (!string.IsNullOrEmpty(text))
						{
							double occurrence = 0.0;
							HashSet<int> docIds = null;
							CCANameTriState cCANameTriState = cCASearcher.VerifyIfNameTermExists(tenantId, text, Constants.NameTermOccurrenceThreshold, out occurrence, out docIds);
							if (cCANameTriState == CCANameTriState.Unknown || (cCANameTriState == CCANameTriState.Exists && !Microsoft.Office.Server.Search.Query.ExpertiseSearch.Utilities.CanPerformFeedbackQuery(occurrence, queryLanguage, ref docIdContainer, docIds)))
							{
								errMessage = string.Format(CultureInfo.InvariantCulture, "The Name directory is empty or the query term:{0} is mined as a name term.", new object[1] { text });
								flag = false;
								break;
							}
						}
					}
					flag = flag && (isSubstrateQuery || array.Length > 1);
					if (!flag)
					{
						break;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return flag;
		}

		private ExpertiseAnalysis ProcessFeedbackQuery(ITextualField inputQueryTextField, ITreeNodeField inputQueryTreeNodeField, Guid tenantId, Guid searchApplicationId, Guid correlationId, string queryLanguage, bool isSubstrateQuery, IList<string> refinementFilters, out string errMessage)
		{
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			ExpertiseAnalysis expertiseAnalysis = ExpertiseAnalysis.NoAltNames;
			errMessage = null;
			string text = ((TextReader)(object)((IContentReaderCursorField)inputQueryTextField).ContentReader).ReadToEnd();
			if (string.IsNullOrEmpty(text))
			{
				errMessage = string.Format(CultureInfo.InvariantCulture, "Input Query String: {0} will not be further processed as it is empty.", new object[1] { text });
				return ExpertiseAnalysis.DirtyQuery;
			}
			if (!CanPerformFeedbackQuery(inputQueryTextField, tenantId, isSubstrateQuery, queryLanguage, out errMessage))
			{
				errMessage = string.Format(CultureInfo.InvariantCulture, "People Expertise Searcher not performing feedback processing for Query: {0} on Tenant: {1}. Reason: {2}", new object[3] { text, tenantId, errMessage });
				return ExpertiseAnalysis.DirtyQuery;
			}
			QueryWord generatedQueryWord = new QueryWord(text, 0L, inputQueryTextField.ContentSize, queryLanguage, isSubstrateQuery);
			m_expertiseFeedbackService.ExecuteQuery(inputQueryTreeNodeField.TreeNode, Constants.DefaultExpertiseSelectProperties, Constants.DefaultExpertiseMaximumRowLimit, tenantId, searchApplicationId, Constants.PseudoFeedbackQueryRankingModelId, correlationId, refinementFilters, ref generatedQueryWord, out errMessage);
			if (generatedQueryWord == null || generatedQueryWord.Count < 1)
			{
				errMessage = string.Format(CultureInfo.InvariantCulture, "Expertise Feedback query did not return any results for input query:{0} on Tenant:{1} for SearchApplicationId:{2}", new object[3] { text, tenantId, searchApplicationId });
				return ExpertiseAnalysis.NoAltNames;
			}
			List<MinedTerm> minedResultCollection = null;
			expertiseAnalysis = m_searcher.ExecuteSearcher(generatedQueryWord, out minedResultCollection, out errMessage);
			if (expertiseAnalysis == ExpertiseAnalysis.AltNames)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					foreach (MinedTerm item in minedResultCollection)
					{
						_ = item;
						ULS.SendTraceTag(2424922u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People Expertise Searcher Mined Alternate Name"));
					}
				}
				try
				{
					IAnnotationStoreReadWriter val = ((IAnnotatableField)inputQueryTextField).AnnotationStore.OpenReadWriter(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.Label);
					try
					{
						IEnumerable<IRecord> producer = GenerateExpertiseAnnotations((IField)(object)inputQueryTextField, m_extractsHolder, generatedQueryWord, minedResultCollection);
						WriteToAnnotationStore(val, producer);
						val.Checkpoint(Range.MaxRange);
						if (inputQueryTreeNodeField != null && !string.IsNullOrEmpty(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.EntityName) && !string.IsNullOrEmpty(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.AttributeName))
						{
							((TreeNodeField)(object)inputQueryTreeNodeField).UpdateTreeNode((UpdateMode)4, ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.EntityName, ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.AttributeName);
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					errMessage = string.Format(CultureInfo.InvariantCulture, "ProcessFeedbackQuery failed with  exception: {0} for input query:{1} on Tenant:{2} for SearchApplicationId:{3} while attempting to generate annotations", ex.Message, text, tenantId, searchApplicationId);
					expertiseAnalysis = ExpertiseAnalysis.Failed;
				}
				finally
				{
					((IRecord)(object)m_extractsHolder).Clear();
				}
			}
			return expertiseAnalysis;
		}

		private ExpertiseAnalysis ProcessExpertiseCore(IRecord inputRecord, out string errMessage)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected O, but got Unknown
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			ExpertiseAnalysis expertiseAnalysis = ExpertiseAnalysis.NoAltNames;
			errMessage = null;
			try
			{
				Guid guid = ((IGuidField)((IFieldTuple)inputRecord)[m_searchServiceApplicationFieldIndex]).GuidValue ?? Guid.Empty;
				if (object.Equals(guid, Guid.Empty))
				{
					errMessage = string.Format(CultureInfo.InvariantCulture, "Field: SearchServiceApplicationId: {0} is invalid. Cannot proceed with expertise evaluation for the current record.", new object[1] { guid });
					return ExpertiseAnalysis.Failed;
				}
				Guid guid2 = ((IGuidField)((IFieldTuple)inputRecord)[m_correlationIdInputFieldIndex]).GuidValue ?? Guid.Empty;
				Guid guid3 = ((IGuidField)((IFieldTuple)inputRecord)[m_parentCorrelationIdFieldIndex]).GuidValue ?? Guid.Empty;
				bool isSubstrateQuery = object.Equals(guid2, guid3);
				Guid guid4 = ((IGuidField)((IFieldTuple)inputRecord)[m_tenantIdFieldIndex]).GuidValue ?? Guid.Empty;
				string empty = string.Empty;
				IStringField val = (IStringField)((IFieldTuple)inputRecord)[m_languageFieldIndex];
				empty = (((IField)val).IsNull() ? "en" : val.StringValue);
				IField obj = inputRecord[((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.InputField];
				ITreeNodeField val2 = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
				if (val2 == null)
				{
					errMessage = string.Format(CultureInfo.InvariantCulture, "Field Type {0} in the input record is invalid.", new object[1] { ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.InputField });
					return ExpertiseAnalysis.DirtyQuery;
				}
				ITextualField textualView = val2.TextualView;
				if (textualView == null || ((IAnnotatableField)textualView).AnnotationStore == null)
				{
					errMessage = string.Format(CultureInfo.InvariantCulture, "Textual View of input field: {0} is invalid.", new object[1] { ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.InputField });
					return ExpertiseAnalysis.DirtyQuery;
				}
				IList<string> refinementFilters = null;
				if (((IFieldTuple)inputRecord)[m_refinementFiltersFieldIndex] is IListField<string> val3 && !((IField)val3).IsNull())
				{
					refinementFilters = val3.List;
				}
				expertiseAnalysis = ProcessFeedbackQuery(textualView, val2, guid4, guid, guid2, empty, isSubstrateQuery, refinementFilters, out errMessage);
				try
				{
					IAnnotationStoreReader val4 = ((IAnnotatableField)textualView).AnnotationStore.OpenReader();
					try
					{
						IAnnotationStoreReadWriter val5 = ((IAnnotatableField)textualView).AnnotationStore.OpenReadWriter(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.Label);
						try
						{
							IEnumerable<IRecord> producer = GenerateScopeAnnotations(textualView, m_extractsHolder, val4);
							WriteToAnnotationStore(val5, producer);
							val5.Checkpoint(Range.MaxRange);
							if (val2 != null)
							{
								UpdateTreeWithScope(val4, (TreeNodeField)(object)val2);
							}
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				catch (Exception ex)
				{
					errMessage = string.Format(CultureInfo.InvariantCulture, "ProcessExpertiseCore failed with  exception: {0} Tenant:{1} for SearchApplicationId:{2} while attempting to restrict query to expertise scope", new object[3] { ex.Message, guid4, guid });
					expertiseAnalysis = ExpertiseAnalysis.Failed;
				}
				finally
				{
					((IRecord)(object)m_extractsHolder).Clear();
				}
			}
			catch (Exception ex2)
			{
				errMessage = string.Format(CultureInfo.InvariantCulture, "Exception: {0} encountered while executing People Expertise Search.", new object[1] { ex2.Message });
				return ExpertiseAnalysis.Failed;
			}
			return expertiseAnalysis;
		}

		internal PeopleExpertiseProducer(IQueryPipelineService queryPipelineService, IEvaluationService evaluationService, IOperatorDecorator decorator)
			: base(queryPipelineService)
		{
			m_searcher = new PeopleExpertiseSearch();
			m_expertiseFeedbackService = new ExpertiseLookupService(evaluationService, decorator, queryPipelineService);
		}

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			m_languageFieldIndex = ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.LanguageField);
			m_inputFieldIndex = ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.InputField);
			m_rankingModelFieldIndex = ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.RankingModelField);
			m_refinementFiltersFieldIndex = ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.RefinementFiltersField);
			m_searchServiceApplicationFieldIndex = ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SearchApplicationIdFieldName);
			m_sourceIdFieldIndex = ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SourceIdFieldName);
			m_tenantIdFieldIndex = ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.TenantIdField);
			m_correlationIdInputFieldIndex = ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.CorrelationIdField);
			m_parentCorrelationIdFieldIndex = ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.ParentCorrelationIdField);
			Dictionary<ExpertiseExposedProperties, string> dictionary = new Dictionary<ExpertiseExposedProperties, string>();
			dictionary.Add(ExpertiseExposedProperties.MinedResultsThreshold, ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.MaximumAnnotations.HasValue ? ((RecordProducerBase<PeopleExpertiseOperator>)(object)this).Operator.MaximumAnnotations.ToString() : null);
			Dictionary<ExpertiseExposedProperties, string> exposedProperties = (exposedProperties = dictionary);
			string initErrorMessg = null;
			if (!m_searcher.InitializeSearcher(exposedProperties, out initErrorMessg))
			{
				throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Failed to Initialize the Expertise Searcher. Exception: {0}.", new object[1] { initErrorMessg }));
			}
			m_extractsHolder = Extracts.CreateRecord((AnnotationDetail)3);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Expected O, but got Unknown
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Expected O, but got Unknown
			string errMessage = null;
			ExpertiseAnalysis expertiseAnalysis = ExpertiseAnalysis.NoAltNames;
			Guid guid = ((IGuidField)((IFieldTuple)record)[m_sourceIdFieldIndex]).GuidValue ?? Guid.Empty;
			Guid result = Guid.Empty;
			IStringField val = (IStringField)((IFieldTuple)record)[m_rankingModelFieldIndex];
			if (!((IField)val).IsNull())
			{
				Guid.TryParse(val.StringValue, out result);
			}
			if (Constants.SupportedRankingModelsIds.Contains(result) && object.Equals(guid, Constants.PeopleSourceGuid))
			{
				DateTime dateTime = DateTime.MinValue;
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					dateTime = DateTime.UtcNow;
				}
				expertiseAnalysis = ProcessExpertiseCore(record, out errMessage);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					DateTime utcNow = DateTime.UtcNow;
					TimeSpan timeSpan = utcNow - dateTime;
					ULS.SendTraceTag(2200034u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "PeopleExpertise_WatchAnalysis: Took total time: {0} Milliseconds to mine expertise information.", new object[1] { timeSpan.TotalMilliseconds }));
				}
				PeopleSearchInstrumentation val2 = new PeopleSearchInstrumentation("PeopleExpertise", expertiseAnalysis.ToString());
				((SPSimpleUsageEvent)val2).WriteLog();
				switch (expertiseAnalysis)
				{
				case ExpertiseAnalysis.DirtyQuery:
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2200035u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People Expertise Search Analysis report: {0}.", new object[1] { errMessage }));
					}
					break;
				case ExpertiseAnalysis.NoAltNames:
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(2200064u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People Expertise Search did not mine alternate names: {0}.", new object[1] { errMessage }));
					}
					break;
				case ExpertiseAnalysis.AltNames:
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(2200065u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People Expertise Search mined alternate names: {0}.", new object[1] { errMessage }));
					}
					break;
				case ExpertiseAnalysis.Failed:
					ULS.SendTraceTag(2200066u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People Expertise Search failed with the following exception: {0}.", new object[1] { errMessage }));
					break;
				}
			}
			else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200067u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "The current query record has Ranking Model Id: {0}. People Expertise Search is not enabled for this Ranking model.", new object[1] { result }));
			}
			((TransformationBasedProducer<PeopleExpertiseOperator>)this).SetNextRecord();
		}
	}

	private static string componentName = typeof(PeopleExpertiseEvaluator).FullName;

	public IEvaluationService EvaluationService { get; private set; }

	public IOperatorDecorator Decorator { get; private set; }

	internal PeopleExpertiseEvaluator(IQueryPipelineService service, IEvaluationService evalService, IOperatorDecorator decorator)
		: base(service)
	{
		EvaluationService = evalService;
		Decorator = decorator;
	}

	protected override IRecordProducer GetProducer(PeopleExpertiseOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PeopleExpertiseProducer(base.QueryPipelineService, EvaluationService, Decorator);
	}
}

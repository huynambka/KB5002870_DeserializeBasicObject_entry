using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.PeopleNickNames;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class PeopleNickNamesEvaluator : QueryPipelineEvaluatorBase<PeopleNickNamesOperator>
{
	private sealed class PeopleNickNamesProducer : QueryPipelineProducerBase<PeopleNickNamesOperator>
	{
		private int m_languageFieldIndex;

		private int m_tenantFieldIndex;

		private int m_inputFieldIndex;

		private int m_rankingModelIdFieldIndex;

		private int m_enableNicknamesFieldIndex;

		private int m_searchServiceApplicationFieldIndex;

		private int m_correlationIdFieldIndex;

		private int m_parentCorrelationIdFieldIndex;

		private IUpdateableRecord m_extractsHolder;

		private INickNamesSearcher m_searcher;

		internal PeopleNickNamesProducer(IQueryPipelineService service)
			: base(service)
		{
			m_searcher = NickNamesSearcherFactory.GetSearcher();
		}

		private IEnumerable<IAnnotation> GetInputChunks(IAnnotationStoreReader reader)
		{
			foreach (IAnnotation item in AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "querysegment" && x.Attributes.All((KeyValuePair<string, string> attr) => attr.Key != "isPhrase")), false))
			{
				yield return item;
			}
		}

		private IEnumerable<IRecord> GenerateAnnotations(IField nameField, int numAnnotations, IUpdateableRecord holder, Dictionary<QueryWord, List<MinedTerm>> minedResultCollection)
		{
			if (minedResultCollection == null || minedResultCollection.Count == 0)
			{
				yield break;
			}
			IUpdateableBucketField attributes = (IUpdateableBucketField)holder[Extracts.AttributesFieldNumber];
			double confidenceMultiplier = ((numAnnotations == 1) ? Constants.SingleAnnotationConfidenceMultiplier : 1.0);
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
					attributes.AddField(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.AttributeName, (IField)(object)StandardFields.GetStandardStringField(minedresult.CandidateTerm), (ITypeDescriptor)(object)BuiltInTypes.StringType);
					attributes.AddField("weight", (IField)(object)StandardFields.GetStandardDoubleField((double?)(confidenceMultiplier * minedresult.Confidence)), (ITypeDescriptor)(object)BuiltInTypes.DoubleType);
					((IRecord)(object)holder).SetText(nameField, new Range(queryWord.Start, queryWord.End));
					((IRecord)(object)holder).SetStart(queryWord.Start);
					((IRecord)(object)holder).SetEnd(queryWord.End);
					((IRecord)(object)holder).SetName(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.EntityName);
					((IRecord)(object)holder).SetType(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.EntityType);
					yield return (IRecord)(object)holder;
				}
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

		private NickNamesAnalysis ProcessQuery(ITextualField inputQueryTextField, IAnnotationStoreReader reader, Guid tenantId, int queryLcid, IAnnotation scopeAnnotation, out int numAnnotations, out Dictionary<QueryWord, List<MinedTerm>> minedResultCollection, out string outMessage)
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			NickNamesAnalysis result = NickNamesAnalysis.NoAltNames;
			numAnnotations = 0;
			minedResultCollection = null;
			outMessage = null;
			Range window = ((scopeAnnotation != null) ? scopeAnnotation.Range : Range.TotalRange);
			IAnnotation[] array = AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)delegate(IAnnotation x)
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				if (x.Name == ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.AnnotationName)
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
			if (array == null || array.Length == 0)
			{
				base.Logger.Warning(string.Format(CultureInfo.InvariantCulture, "Query record does not contain any annotations of type: {0}. Not proceeding with nick name Analysis for this query record.", new object[1] { ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.AnnotationName }), new object[0]);
				return result;
			}
			numAnnotations = array.Length;
			IAnnotation[] array2 = array;
			foreach (IAnnotation val in array2)
			{
				Range range = val.Range;
				long start = ((Range)(ref range)).Start;
				Range range2 = val.Range;
				string text = ((IAnnotatableField)inputQueryTextField).Read(start, ((Range)(ref range2)).End);
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				Range range3 = val.Range;
				long start2 = ((Range)(ref range3)).Start;
				Range range4 = val.Range;
				QueryWord queryWord = new QueryWord(text, start2, ((Range)(ref range4)).End, queryLcid, tenantId);
				List<MinedTerm> minedResultCollection2 = null;
				NickNamesAnalysis nickNamesAnalysis = m_searcher.ExecuteSearcher(queryWord, out minedResultCollection2);
				if (nickNamesAnalysis == NickNamesAnalysis.AltNames)
				{
					if (minedResultCollection == null)
					{
						minedResultCollection = new Dictionary<QueryWord, List<MinedTerm>>();
					}
					minedResultCollection.Add(queryWord, minedResultCollection2);
				}
			}
			if (minedResultCollection != null && minedResultCollection.Count > 0)
			{
				result = NickNamesAnalysis.AltNames;
				outMessage = string.Format(CultureInfo.InvariantCulture, "Nickname Analysis for (TenantId:{0} Query Locale:{1}) mined alternate nicknames for the input query. Nickname expansion will take place.", new object[2] { tenantId, queryLcid });
			}
			else
			{
				outMessage = string.Format(CultureInfo.InvariantCulture, "Nickname Analysis for (TenantId:{0} Query Locale:{1}) did not find alternate nicknames for the input query. No additional nickname expansion will take place.", new object[2] { tenantId, queryLcid });
			}
			return result;
		}

		private NickNamesAnalysis ProcessCore(IRecord inputRecord, out string outMessage)
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Expected O, but got Unknown
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Expected O, but got Unknown
			//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
			NickNamesAnalysis nickNamesAnalysis = NickNamesAnalysis.NoAltNames;
			outMessage = null;
			Guid guid = (Guid)((IFieldTuple)inputRecord)[m_tenantFieldIndex].Value;
			Guid guid2 = (Guid)((IFieldTuple)inputRecord)[m_correlationIdFieldIndex].Value;
			Guid guid3 = (Guid)((IFieldTuple)inputRecord)[m_parentCorrelationIdFieldIndex].Value;
			if (!object.Equals(guid2, guid3))
			{
				outMessage = string.Format(CultureInfo.InvariantCulture, "Not doing Nickname expansion as input query with correlationId: {0} and parentCorrelationId: {1} on Tenant: {2} is an intent query.", new object[3] { guid2, guid3, guid });
				return NickNamesAnalysis.Unsupported;
			}
			bool flag = (bool)((IFieldTuple)inputRecord)[m_enableNicknamesFieldIndex].Value;
			if (!flag)
			{
				outMessage = string.Format(CultureInfo.InvariantCulture, "The current query record on tenant: {0} has the EnableNicknames field set to: {1}. Nickname Expansion is disabled for this record.", new object[2] { guid, flag });
				return NickNamesAnalysis.Unsupported;
			}
			Guid result = Guid.Empty;
			IStringField val = (IStringField)((IFieldTuple)inputRecord)[m_rankingModelIdFieldIndex];
			if (!((IField)val).IsNull())
			{
				Guid.TryParse(val.StringValue, out result);
			}
			if (Constants.UnSupportedRankingModelsIds.Contains(result))
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200068u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Not doing Nickname expansion as the input query on tenant: {0} has a Ranking Model Id: {1}. NickName Expansion is not enabled for this Ranking model.", new object[2] { guid, result }));
				}
				return NickNamesAnalysis.Unsupported;
			}
			string queryLang = (string)((IFieldTuple)inputRecord)[m_languageFieldIndex].Value;
			int queryLCID = 0;
			if (!Language.ValidateLanguageAndFetchLcid(queryLang, out queryLCID, out outMessage))
			{
				return NickNamesAnalysis.Unsupported;
			}
			if (SearchAdminUtils.IsSpo())
			{
				Language.MapSurrogateVariantsToSupportedLocale(ref queryLCID);
			}
			Guid guid4 = Guid.Empty;
			IGuidField val2 = (IGuidField)((IFieldTuple)inputRecord)[m_searchServiceApplicationFieldIndex];
			if (!((IField)val2).IsNull())
			{
				guid4 = val2.GuidValue ?? Guid.Empty;
			}
			if (object.Equals(guid4, Guid.Empty))
			{
				outMessage = string.Format(CultureInfo.InvariantCulture, "Field: SearchServiceApplicationId: {0} is invalid. Cannot proceed with NickNames expansion for the current record.", new object[1] { guid4 });
				return NickNamesAnalysis.Failed;
			}
			if (!m_searcher.BootStrapSearcher(guid4, guid, queryLCID, out outMessage))
			{
				return NickNamesAnalysis.Failed;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200069u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Proceeding to next stage."));
			}
			try
			{
				IField obj = inputRecord[((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.InputField];
				ITreeNodeField val3 = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
				if (val3 == null)
				{
					outMessage = string.Format(CultureInfo.InvariantCulture, "Field Type {0} in the input record is invalid. Unable to perform Nickname expansion for the given query record.", new object[1] { ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.InputField });
					return NickNamesAnalysis.DirtyQuery;
				}
				ITextualField textualView = val3.TextualView;
				if (textualView == null || ((IAnnotatableField)textualView).AnnotationStore == null)
				{
					outMessage = string.Format(CultureInfo.InvariantCulture, "Field Type {0} in the input record is invalid. Unable to perform Nickname expansion for the given query record.", new object[1] { ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.InputField });
					return NickNamesAnalysis.DirtyQuery;
				}
				IAnnotationStoreReader val4 = ((IAnnotatableField)textualView).AnnotationStore.OpenReader();
				try
				{
					IAnnotationStoreReadWriter val5 = ((IAnnotatableField)textualView).AnnotationStore.OpenReadWriter(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.Label);
					try
					{
						foreach (IAnnotation inputChunk in GetInputChunks(val4))
						{
							Dictionary<QueryWord, List<MinedTerm>> minedResultCollection = null;
							int numAnnotations = 0;
							nickNamesAnalysis = ProcessQuery(textualView, val4, guid, queryLCID, inputChunk, out numAnnotations, out minedResultCollection, out outMessage);
							if (nickNamesAnalysis == NickNamesAnalysis.AltNames)
							{
								IEnumerable<IRecord> producer = GenerateAnnotations((IField)(object)textualView, numAnnotations, m_extractsHolder, minedResultCollection);
								WriteToAnnotationStore(val5, producer);
							}
						}
						val5.Checkpoint(Range.MaxRange);
						if (val3 != null && !string.IsNullOrEmpty(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.EntityName) && !string.IsNullOrEmpty(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.AttributeName))
						{
							((TreeNodeField)(object)val3).UpdateTreeNode((UpdateMode)4, ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.EntityName, ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.AttributeName);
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
				outMessage = string.Format(CultureInfo.InvariantCulture, "Encountered exception:{0} during Nickname Expansion for (TenantId:{1} Query Locale:{2}). Unable to perform Nickname-Expansion for the given query record.", new object[3] { ex.Message, guid, queryLCID });
				return NickNamesAnalysis.Failed;
			}
			finally
			{
				((IRecord)(object)m_extractsHolder).Clear();
			}
			return nickNamesAnalysis;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			m_languageFieldIndex = ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.LanguageField);
			m_tenantFieldIndex = ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.TenantIdField);
			m_inputFieldIndex = ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.InputField);
			m_rankingModelIdFieldIndex = ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.RankingModelIdField);
			m_enableNicknamesFieldIndex = ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.EnableNicknamesField);
			m_searchServiceApplicationFieldIndex = ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.SearchApplicationIdField);
			m_correlationIdFieldIndex = ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.CorrelationIdField);
			m_parentCorrelationIdFieldIndex = ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.ParentCorrelationIdField);
			Dictionary<NickNamesExposedProperties, string> dictionary = new Dictionary<NickNamesExposedProperties, string>();
			dictionary.Add(NickNamesExposedProperties.MinedResultsThreshold, ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.MaximumAnnotations.HasValue ? ((RecordProducerBase<PeopleNickNamesOperator>)(object)this).Operator.MaximumAnnotations.ToString() : null);
			Dictionary<NickNamesExposedProperties, string> exposedProperties = dictionary;
			string initErrorMessg = null;
			if (!m_searcher.InitializeSearcher(exposedProperties, out initErrorMessg))
			{
				throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Failed to Initialize the People Nick-Names Searcher. Exception: {0}.", new object[1] { initErrorMessg }));
			}
			m_extractsHolder = Extracts.CreateRecord((AnnotationDetail)3);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Expected O, but got Unknown
			DateTime dateTime = DateTime.MinValue;
			string outMessage = null;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				dateTime = DateTime.UtcNow;
			}
			NickNamesAnalysis nickNamesAnalysis = ProcessCore(record, out outMessage);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				DateTime utcNow = DateTime.UtcNow;
				TimeSpan timeSpan = utcNow - dateTime;
				ULS.SendTraceTag(2200070u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "NicknameExpansion_WatchAnalysis: Took time: {0} Milliseconds to mine nicknames.", new object[1] { timeSpan.TotalMilliseconds }));
			}
			PeopleSearchInstrumentation val = new PeopleSearchInstrumentation("PeopleNickNames", nickNamesAnalysis.ToString());
			((SPSimpleUsageEvent)val).WriteLog();
			switch (nickNamesAnalysis)
			{
			case NickNamesAnalysis.Failed:
				ULS.SendTraceTag(2200071u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People NickNames analysis failure report."));
				break;
			case NickNamesAnalysis.Unsupported:
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200072u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People NickNames analysis failure report."));
				}
				break;
			case NickNamesAnalysis.AltNames:
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200073u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People NickNames analysis mined alternate names."));
				}
				break;
			case NickNamesAnalysis.NoAltNames:
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200074u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People NickNames analysis did not mine alternate names."));
				}
				break;
			case NickNamesAnalysis.DirtyQuery:
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200075u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "People NickNames analysis failure report: {0}.", new object[1] { outMessage }));
				}
				break;
			}
			((TransformationBasedProducer<PeopleNickNamesOperator>)this).SetNextRecord();
		}
	}

	private static string componentName = typeof(PeopleNickNamesEvaluator).FullName;

	internal PeopleNickNamesEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(PeopleNickNamesOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PeopleNickNamesProducer(base.QueryPipelineService);
	}
}

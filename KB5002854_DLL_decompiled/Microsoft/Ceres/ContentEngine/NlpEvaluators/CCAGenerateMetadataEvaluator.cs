using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.Phonetic;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class CCAGenerateMetadataEvaluator : ProducerEvaluator<CCAGenerateMetadataOperator>
{
	private sealed class CCAMetadataProducer : TransformationBasedProducer<CCAGenerateMetadataOperator>
	{
		private Dictionary<string, CCANameProjector> m_localeToProjectorMapping;

		private int m_languageFieldIndex;

		private int m_pronunciationsFieldIndex;

		private IUpdateableStringField m_ccaMetadataField;

		private object lockObject;

		private static string componentName = typeof(CCAMetadataProducer).Name;

		private object LockObject
		{
			get
			{
				if (lockObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref lockObject, value, null);
				}
				return lockObject;
			}
		}

		public string ProjectionModelCatalog { get; private set; }

		private CCAAnalysis FetchCCAProjector(string inputLang, out string supportedLang, out CCANameProjector projector)
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected O, but got Unknown
			supportedLang = string.Empty;
			projector = null;
			inputLang = inputLang.Trim().ToLowerInvariant();
			if (Language.SurrogateToSupportedLocaleMapping.ContainsKey(inputLang))
			{
				supportedLang = Language.SurrogateToSupportedLocaleMapping[inputLang];
				lock (LockObject)
				{
					if (m_localeToProjectorMapping.ContainsKey(supportedLang))
					{
						projector = m_localeToProjectorMapping[supportedLang];
					}
					else
					{
						CCANameProjector val = new CCANameProjector(true, supportedLang, ProjectionModelCatalog);
						if (!val.LoadCCAProjector())
						{
							ULS.SendTraceTag(2457827u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Fuzzy metadata generation failed to load resource for language: {0}.", new object[1] { supportedLang });
							return CCAAnalysis.Failed;
						}
						CCANameProjector val2 = (m_localeToProjectorMapping[supportedLang] = val);
						projector = val2;
					}
				}
				return CCAAnalysis.ProceedToNextStage;
			}
			ULS.SendTraceTag(2457826u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Fuzzy metadata generation is not supported for language: {0}.", new object[1] { supportedLang });
			return CCAAnalysis.UnSupported;
		}

		private void WriteAnnotationsToOutputField(IEnumerable<IRecord> producer)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (IRecord item in producer)
			{
				IRecord val = item;
				if (val == null)
				{
					continue;
				}
				KeyValuePair<string, string>[] attributes = val.GetAttributes();
				KeyValuePair<string, string>[] array = attributes;
				for (int i = 0; i < array.Length; i++)
				{
					KeyValuePair<string, string> keyValuePair = array[i];
					if (string.Equals(keyValuePair.Key, ((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.CCAMetadataField, StringComparison.OrdinalIgnoreCase))
					{
						stringBuilder.Append(keyValuePair.Value);
					}
				}
			}
			if (stringBuilder.Length > 0)
			{
				((IUpdateableField)m_ccaMetadataField).Value = string.Concat(((IUpdateableField)m_ccaMetadataField).Value, stringBuilder.ToString().Trim());
				ULS.SendTraceTag(2457856u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)200, componentName + " : Generated CCA Metadata :{0}.", new object[1] { ((IUpdateableField)m_ccaMetadataField).Value });
			}
		}

		private IEnumerable<IRecord> ProcessCore(ITextualField nameField, IUpdateableRecord extractsHolder, IAnnotationStoreReader reader, string[] originalNameTokens, CCANameProjector projector, string language)
		{
			StringBuilder cacheEntryBuilder = new StringBuilder();
			HashSet<string> processedAnnotations = new HashSet<string>();
			long hashCode = default(long);
			string projectionVector = default(string);
			foreach (IAnnotation annotation in AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == ((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.AnnotationName), false))
			{
				Range range = annotation.Range;
				long start = ((Range)(ref range)).Start;
				Range range2 = annotation.Range;
				string annotationToken = Utilities.CleanUpString(((IAnnotatableField)nameField).Read(start, ((Range)(ref range2)).End));
				if (!string.IsNullOrEmpty(annotationToken) && !processedAnnotations.Contains(annotationToken) && (!Language.IgnoreSpecificAnnotations(language) || originalNameTokens.Contains(annotationToken)))
				{
					projector.GenerateCCAMetadata(annotationToken, ref hashCode, ref projectionVector);
					if (hashCode != 0 && !string.IsNullOrEmpty(projectionVector))
					{
						processedAnnotations.Add(annotationToken);
						cacheEntryBuilder.Clear();
						cacheEntryBuilder.Append(language).Append(Constants.DefaultMemoryContainerSeperator[0]);
						cacheEntryBuilder.Append(annotationToken).Append(Constants.DefaultMemoryContainerSeperator[0]);
						cacheEntryBuilder.Append(hashCode.ToString()).Append(Constants.DefaultMemoryContainerSeperator[0]);
						cacheEntryBuilder.Append(projectionVector).Append(Constants.DefaultMemoryContainerSeperator[0]);
						string ccametadataString = cacheEntryBuilder.ToString();
						((IRecord)(object)extractsHolder).SetAttributes(new Dictionary<string, string> { 
						{
							((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.CCAMetadataField,
							ccametadataString
						} }, 1);
						Range range3 = annotation.Range;
						long start2 = ((Range)(ref range3)).Start;
						Range range4 = annotation.Range;
						((IRecord)(object)extractsHolder).SetText(nameField, new Range(start2, ((Range)(ref range4)).End));
						Range range5 = annotation.Range;
						((IRecord)(object)extractsHolder).SetStart(((Range)(ref range5)).Start);
						Range range6 = annotation.Range;
						((IRecord)(object)extractsHolder).SetEnd(((Range)(ref range6)).End);
						((IRecord)(object)extractsHolder).SetName(((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.EntityName);
						((IRecord)(object)extractsHolder).SetType(((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.EntityType);
						yield return (IRecord)(object)extractsHolder;
					}
				}
			}
		}

		private CCAAnalysis ProcessNameRecord(IRecord record)
		{
			((IUpdateableField)m_ccaMetadataField).Value = null;
			IField obj = ((IFieldTuple)record)[m_pronunciationsFieldIndex];
			ITextualField val = (ITextualField)(object)((obj is ITextualField) ? obj : null);
			if (val == null || ((IAnnotatableField)val).AnnotationStore == null)
			{
				return CCAAnalysis.Success;
			}
			string text = ((TextReader)(object)((IContentReaderCursorField)val).ContentReader).ReadToEnd();
			if (string.IsNullOrEmpty(text))
			{
				return CCAAnalysis.DirtyName;
			}
			text = Utilities.CleanUpString(text);
			if (string.IsNullOrEmpty(text))
			{
				return CCAAnalysis.DirtyName;
			}
			string[] array = Utilities.Tokenize(text);
			if (array == null || array.Length < 1)
			{
				return CCAAnalysis.DirtyName;
			}
			string text2 = (string)((IFieldTuple)record)[m_languageFieldIndex].Value;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "en";
			}
			CCANameProjector projector = null;
			string supportedLang;
			CCAAnalysis cCAAnalysis = FetchCCAProjector(text2, out supportedLang, out projector);
			if (cCAAnalysis != CCAAnalysis.ProceedToNextStage)
			{
				return cCAAnalysis;
			}
			if (projector == null)
			{
				return CCAAnalysis.Failed;
			}
			IAnnotationStoreReader val2 = ((IAnnotatableField)val).AnnotationStore.OpenReader();
			try
			{
				IUpdateableRecord extractsHolder = Extracts.CreateRecord((AnnotationDetail)3);
				IEnumerable<IRecord> producer = ProcessCore(val, extractsHolder, val2, array, projector, supportedLang);
				WriteAnnotationsToOutputField(producer);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return CCAAnalysis.Success;
		}

		public CCAMetadataProducer()
		{
			m_localeToProjectorMapping = new Dictionary<string, CCANameProjector>();
		}

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			m_languageFieldIndex = ((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.LanguageField);
			m_pronunciationsFieldIndex = ((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.PronunciationsField);
			m_ccaMetadataField = (IUpdateableStringField)handler.GetHolderFor(((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.CCAMetadataField);
			ProjectionModelCatalog = ((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).Operator.ProjectionModel;
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				CCAAnalysis cCAAnalysis = ProcessNameRecord(record);
				if (cCAAnalysis == CCAAnalysis.Failed)
				{
					ULS.SendTraceTag(2457859u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : Fuzzy metadata generation failed for the current record. Check logs for more details.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2457860u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Fuzzy analysis failed with the following exception: {0}. Check the logs for more details.", new object[1] { ex.Message });
			}
			((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).OutputProperties.Holder.Metadata.CommitRecord = record.Metadata.CommitRecord;
			((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).OutputProperties.Holder.Metadata.FlushRecord = record.Metadata.FlushRecord;
			((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).OutputProperties.Holder.Metadata.RecordMetaType = record.Metadata.RecordMetaType;
			((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).OutputProperties.Holder.Metadata.SequenceId = record.Metadata.SequenceId;
			base.SetNextRecord();
		}

		protected override void ReleaseManagedResources()
		{
			((RecordProducerBase<CCAGenerateMetadataOperator>)(object)this).ReleaseManagedResources();
			if (m_localeToProjectorMapping != null && m_localeToProjectorMapping.Count > 0)
			{
				m_localeToProjectorMapping.Clear();
			}
		}
	}

	protected override IRecordProducer GetProducer(CCAGenerateMetadataOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new CCAMetadataProducer();
	}
}

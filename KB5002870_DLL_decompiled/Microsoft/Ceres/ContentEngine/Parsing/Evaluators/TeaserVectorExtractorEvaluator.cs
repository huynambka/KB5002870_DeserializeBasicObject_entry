using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Parsing.Operators;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class TeaserVectorExtractorEvaluator : ProducerEvaluator<TeaserVectorExtractorOperator>
{
	private sealed class TeaserVectorExtractorProducer : CieSingleOutputProducer<TeaserVectorExtractorOperator>
	{
		private IUpdateableRecord holder;

		private int[] fieldMap;

		private int contentFieldPos;

		private int formatIdFieldPos;

		private int sectionNamesPos;

		private int sectionIndexesPos;

		public TeaserVectorExtractorProducer(IEvaluationContext context)
			: base(context)
		{
		}

		public override void ProcessRecord(IRecord record)
		{
			if (record != null)
			{
				Records.UpdateWithHolesFrom(holder, record, fieldMap);
				holder.Metadata.UpdateFrom(record.Metadata);
				IList<string> list = new List<string>();
				IList<string> list2 = new List<string>();
				Extract(list, list2);
				holder[sectionNamesPos].Value = list;
				holder[sectionIndexesPos].Value = list2;
				((SingleOutputProducer<TeaserVectorExtractorOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
			}
		}

		protected override void Initialize()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Initialize();
			IRecordTypeDescriptor recordType = ((OperatorBase)(object)((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType;
			IRecordTypeDescriptor recordType2 = ((OperatorBase)(object)((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator).SingleOutput.RecordSetType.RecordType;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(recordType2);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			fieldMap = RecordTypeDescriptors.FindMapTo(recordType2, recordType);
			contentFieldPos = recordType.Position(((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator.ContentField);
			formatIdFieldPos = recordType.Position(((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator.FormatIdField);
			sectionNamesPos = recordType2.Position(((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator.AnnotationOutputField);
			sectionIndexesPos = recordType2.Position(((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator.IndexOutputField);
		}

		private void Extract(IList<string> sectionNames, IList<string> sectionIndexes)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected O, but got Unknown
			string stringValue = ((IStringField)holder[formatIdFieldPos]).StringValue;
			if (!((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator.FormatInclusionList.Contains(stringValue) || ((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator.MaxMatches == 0)
			{
				return;
			}
			ITextualField val = (ITextualField)holder[contentFieldPos];
			IAnnotationStoreReader val2 = ((IAnnotatableField)val).AnnotationStore.OpenReader();
			foreach (IAnnotation item in AnnotationStoreReaderConvenience.Query(val2, (Func<IAnnotation, bool>)((IAnnotation x) => ((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator.AnnotationNameList.Contains(x.Name)), false))
			{
				string surfaceForm = GetSurfaceForm(item, val);
				if (surfaceForm != null)
				{
					sectionNames.Add(surfaceForm);
					sectionIndexes.Add(GetIndex(item));
					if (sectionNames.Count == ((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator.MaxMatches)
					{
						break;
					}
				}
			}
		}

		private string GetIndex(IAnnotation annotation)
		{
			foreach (string attributePriority in ((RecordProducerBase<TeaserVectorExtractorOperator>)(object)this).Operator.AttributePriorityList)
			{
				string attribute = ((IAnnotationAttributes)annotation).GetAttribute(attributePriority);
				if (attribute != null)
				{
					return attribute;
				}
				double numericalAttribute = ((IAnnotationAttributes)annotation).GetNumericalAttribute(attributePriority);
				if (numericalAttribute != -1.0)
				{
					return Convert.ToString(numericalAttribute, CultureInfo.InvariantCulture);
				}
			}
			return string.Empty;
		}

		private string GetSurfaceForm(IAnnotation annotation, ITextualField content)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if (content == null)
			{
				return null;
			}
			Range range = annotation.Range;
			long start = ((Range)(ref range)).Start;
			Range range2 = annotation.Range;
			return ((IAnnotatableField)content).Read(start, ((Range)(ref range2)).End);
		}
	}

	protected override IRecordProducer GetProducer(TeaserVectorExtractorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new TeaserVectorExtractorProducer(context);
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

public class AnnotationBasedClipperEvaluator : ProducerEvaluator<AnnotationBasedClipperOperator>
{
	private sealed class AnnotationBasedClipperProducer : SingleOutputProducer<AnnotationBasedClipperOperator>
	{
		private int inputFieldPosition;

		private IUpdateableTextualField outputField;

		private IUpdateableRecord holder;

		private int[] fieldMap;

		internal AnnotationBasedClipperProducer()
		{
		}

		protected override void Initialize()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Expected O, but got Unknown
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Expected O, but got Unknown
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Initialize();
			inputFieldPosition = ((OperatorBase)(object)((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator.InputField);
			if (inputFieldPosition < 0)
			{
				throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Cannot locate field {0} in input record.", new object[1] { ((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator.InputField }));
			}
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).OutputType.RecordType);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			int num = ((OperatorBase)(object)((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator).SingleOutput.RecordSetType.RecordType.Position(((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator.OutputField);
			if (num < 0)
			{
				throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Cannot locate field {0} in output record.", new object[1] { ((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator.OutputField }));
			}
			outputField = (IUpdateableTextualField)holder[num];
			IRecordTypeDescriptor recordType = ((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).OutputProperties.RecordSetType.RecordType;
			fieldMap = RecordTypeDescriptors.FindMapTo(recordType, ((OperatorBase)(object)((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType);
		}

		public override void ProcessRecord(IRecord record)
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected O, but got Unknown
			Records.UpdateWithHolesFrom(holder, record, fieldMap);
			holder.Metadata.UpdateFrom(record.Metadata);
			ITextualField val = (ITextualField)((IFieldTuple)record)[inputFieldPosition];
			IAnnotationStoreReader val2 = ((IAnnotatableField)val).AnnotationStore.OpenReader();
			IEnumerable<IAnnotation> enumerable = AnnotationStoreReaderConvenience.Query(val2, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == ((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator.AnnotationName), false);
			IEnumerator<IAnnotation> enumerator = enumerable.GetEnumerator();
			enumerator.MoveNext();
			if (enumerator.Current == null)
			{
				if (((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator.PreserveInput)
				{
					((IUpdateableField)outputField).UpdateFrom((IField)(object)val);
				}
				else
				{
					outputField.ResetFieldAndAnnotations(string.Empty);
				}
			}
			else
			{
				outputField.ResetFieldAndAnnotations();
				ClipAnnotations(val, val2, enumerable);
			}
			val2.Close();
			base.SetNextRecord((IRecord)(object)holder);
		}

		private void ClipAnnotations(ITextualField inputField, IAnnotationStoreReader inputReader, IEnumerable<IAnnotation> searchedAnnotations)
		{
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
			IAnnotationStoreReadWriter val = ((IAnnotatableField)outputField).AnnotationStore.OpenReadWriter(((OperatorBase)(object)((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator).Label);
			HashSet<string> hashSet = new HashSet<string>();
			IDictionary<string, IList<IAnnotation>> dictionary = new Dictionary<string, IList<IAnnotation>>();
			IDictionary<string, long> dictionary2 = new Dictionary<string, long>();
			IEnumerable<IAnnotation> enumerable = AnnotationStoreReaderConvenience.Query(inputReader);
			foreach (IAnnotation item in enumerable)
			{
				if (!dictionary2.ContainsKey(item.Name))
				{
					hashSet.Add(item.Name);
					dictionary2[item.Name] = -1L;
					dictionary[item.Name] = new List<IAnnotation>();
				}
				dictionary[item.Name].Add(item);
			}
			IDictionary<string, IEnumerator<IAnnotation>> dictionary3 = new Dictionary<string, IEnumerator<IAnnotation>>();
			foreach (string item2 in hashSet)
			{
				dictionary3[item2] = dictionary[item2].GetEnumerator();
				dictionary3[item2].MoveNext();
			}
			bool flag = true;
			long num = 0L;
			long num2 = 0L;
			foreach (IAnnotation searchedAnnotation in searchedAnnotations)
			{
				Range range = searchedAnnotation.Range;
				long start = ((Range)(ref range)).Start;
				Range range2 = searchedAnnotation.Range;
				string text = ((IAnnotatableField)inputField).Read(start, ((Range)(ref range2)).End);
				Range range3 = searchedAnnotation.Range;
				long start2 = ((Range)(ref range3)).Start;
				Range range4 = searchedAnnotation.Range;
				long end = ((Range)(ref range4)).End;
				num += start2 - num2;
				bool flag2 = text.Length != text.TrimStart().Length;
				if (!flag && !flag2 && start2 > num2)
				{
					outputField.Append(" ");
					num--;
				}
				outputField.Append(text);
				IEnumerable<IAnnotation> enumerable2 = AnnotationStoreReaderConvenience.Query(inputReader, (Func<IAnnotation, bool>)delegate(IAnnotation x)
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_001c: Unknown result type (might be due to invalid IL or missing references)
					Range range7 = x.Range;
					if (((Range)(ref range7)).Start >= start2)
					{
						Range range8 = x.Range;
						if (((Range)(ref range8)).End <= end)
						{
							return x.Name != ((RecordProducerBase<AnnotationBasedClipperOperator>)(object)this).Operator.AnnotationName;
						}
					}
					return false;
				}, false);
				foreach (IAnnotation item3 in enumerable2)
				{
					Range range5 = item3.Range;
					long start3 = ((Range)(ref range5)).Start - num;
					Range range6 = item3.Range;
					IUpdatableAnnotation val2 = CopyAnnotationWithNewRange(item3, start3, ((Range)(ref range6)).End - num);
					val.Add(val2);
				}
				IList<string> list = new List<string>();
				foreach (string item4 in hashSet)
				{
					IEnumerator<IAnnotation> enumerator6 = dictionary3[item4];
					dictionary2[item4] = AddIntersectingStructuralAnnotations(enumerator6, start2, end, num, dictionary2[item4], val);
					if (enumerator6.Current == null)
					{
						list.Add(item4);
					}
				}
				foreach (string item5 in list)
				{
					hashSet.Remove(item5);
					dictionary3.Remove(item5);
					dictionary2.Remove(item5);
				}
				num2 = end;
				flag = text.Length != text.TrimEnd().Length;
			}
			foreach (string item6 in hashSet)
			{
				if (dictionary2[item6] >= 0)
				{
					IUpdatableAnnotation val3 = CopyAnnotationWithNewRange(dictionary3[item6].Current, dictionary2[item6], num2 - num);
					val.Add(val3);
				}
			}
			val.Checkpoint(Range.MaxRange);
			((IAnnotationStoreReader)val).Close();
			outputField.Seal();
		}

		private static long AddIntersectingStructuralAnnotations(IEnumerator<IAnnotation> annotationEnumerator, long clippingStart, long clippingEnd, long numRemovedChars, long pendingStart, IAnnotationStoreReadWriter outputReadWriter)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			if (pendingStart >= 0)
			{
				Range range = annotationEnumerator.Current.Range;
				long end = ((Range)(ref range)).End;
				if (end > clippingEnd)
				{
					return pendingStart;
				}
				long end2 = ((end > clippingStart) ? (end - numRemovedChars) : (clippingStart - numRemovedChars));
				IUpdatableAnnotation val = CopyAnnotationWithNewRange(annotationEnumerator.Current, pendingStart, end2);
				outputReadWriter.Add(val);
				annotationEnumerator.MoveNext();
			}
			while (annotationEnumerator.Current != null)
			{
				Range range2 = annotationEnumerator.Current.Range;
				if (((Range)(ref range2)).End > clippingStart)
				{
					break;
				}
				annotationEnumerator.MoveNext();
			}
			if (annotationEnumerator.Current == null)
			{
				return -1L;
			}
			IAnnotation current = annotationEnumerator.Current;
			Range range3 = current.Range;
			if (((Range)(ref range3)).Start < clippingStart)
			{
				Range range4 = current.Range;
				if (((Range)(ref range4)).End > clippingEnd)
				{
					return clippingStart - numRemovedChars;
				}
				long start = clippingStart - numRemovedChars;
				Range range5 = current.Range;
				IUpdatableAnnotation val2 = CopyAnnotationWithNewRange(current, start, ((Range)(ref range5)).End - numRemovedChars);
				outputReadWriter.Add(val2);
				annotationEnumerator.MoveNext();
			}
			while (annotationEnumerator.Current != null)
			{
				Range range6 = annotationEnumerator.Current.Range;
				if (((Range)(ref range6)).End > clippingEnd)
				{
					break;
				}
				annotationEnumerator.MoveNext();
			}
			if (annotationEnumerator.Current == null)
			{
				return -1L;
			}
			Range range7 = annotationEnumerator.Current.Range;
			if (((Range)(ref range7)).Start < clippingEnd)
			{
				Range range8 = annotationEnumerator.Current.Range;
				return ((Range)(ref range8)).Start - numRemovedChars;
			}
			return -1L;
		}

		private static IUpdatableAnnotation CopyAnnotationWithNewRange(IAnnotation sourceAnnotation, long start, long end)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			IUpdatableAnnotation val = sourceAnnotation.ForUpdate();
			val.Id = -1;
			val.Range = Range.Create(start, end);
			return val;
		}
	}

	protected override IRecordProducer GetProducer(AnnotationBasedClipperOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new AnnotationBasedClipperProducer();
	}
}

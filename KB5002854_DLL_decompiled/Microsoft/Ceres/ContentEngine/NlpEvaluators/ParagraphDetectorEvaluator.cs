using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.ParagraphDetector;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.Util.Exceptions;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations.Structural;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class ParagraphDetectorEvaluator : ProducerEvaluator<ParagraphDetectorOperator>
{
	private sealed class ParagraphDetectorProducer : SingleOutputProducer<ParagraphDetectorOperator>
	{
		private long paragraphBegin;

		private bool annotateParagraphs = true;

		private bool provideSentences;

		private bool annotateSentences;

		private IUpdateableRecord holder;

		private IUpdateableTextualField textualField;

		private IEvaluationContext ctx;

		public ParagraphDetectorProducer(ParagraphDetectorOperator op, IEvaluationContext context)
		{
			ctx = context;
		}

		protected override void Initialize()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected O, but got Unknown
			((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Initialize();
			if (!string.IsNullOrEmpty(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.SentenceAnnotationName))
			{
				provideSentences = true;
			}
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).OutputType.RecordType);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<ParagraphDetectorOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			int num = ((RecordProducerBase<ParagraphDetectorOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.InputField);
			ref IUpdateableTextualField reference = ref textualField;
			IUpdateableField obj = holder[num];
			reference = (IUpdateableTextualField)(object)((obj is IUpdateableTextualField) ? obj : null);
		}

		public override void ProcessRecord(IRecord record)
		{
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0662: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
			if (record == null)
			{
				return;
			}
			holder.UpdateFrom(record);
			holder.Metadata.UpdateFrom(record.Metadata);
			if (Fields.IsNull((IField)(object)textualField))
			{
				if (ctx.Logger.IsFinest())
				{
					ctx.Logger.Finest("Paragraph detector received a textual field with a null value, skipping record.", new object[0]);
				}
				base.SetNextRecord((IRecord)(object)holder);
				return;
			}
			if (((IAnnotatableField)textualField).AnnotationStore == null)
			{
				ctx.Logger.Warning("Paragraph detector received a null annotation store, skipping record.", new object[0]);
				base.SetNextRecord((IRecord)(object)holder);
				return;
			}
			IAnnotationStoreReadWriter val = ((IAnnotatableField)textualField).AnnotationStore.OpenReadWriter(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.Label);
			try
			{
				if (val == null)
				{
					ctx.Logger.Info("Paragraph detector received a null writer to the annotation store. Skipping record.", new object[0]);
					base.SetNextRecord((IRecord)(object)holder);
					return;
				}
				if (((IAnnotatableField)textualField).AnnotationStore.HasAnnotations(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.ParagraphAnnotationName))
				{
					if (!provideSentences)
					{
						base.SetNextRecord((IRecord)(object)holder);
						return;
					}
					if (((IAnnotatableField)textualField).AnnotationStore.HasAnnotations(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.SentenceAnnotationName))
					{
						base.SetNextRecord((IRecord)(object)holder);
						return;
					}
					annotateParagraphs = false;
					annotateSentences = true;
				}
				else
				{
					annotateParagraphs = true;
					if (provideSentences)
					{
						annotateSentences = !((IAnnotatableField)textualField).AnnotationStore.HasAnnotations(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.SentenceAnnotationName);
					}
					else
					{
						annotateSentences = false;
					}
				}
				SentenceDetector.Interval interval = new SentenceDetector.Interval(0, 0);
				bool flag = false;
				long num = -1L;
				foreach (Range item in GetChunksToProcess((IAnnotationStoreReader)(object)val, textualField as TextualField, ((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.ParagraphAnnotationName))
				{
					Range current = item;
					string substring;
					try
					{
						substring = ((IField)(object)textualField).GetSubstring(current);
					}
					catch (ArgumentException ex)
					{
						if (ctx.Logger.IsFine())
						{
							ctx.Logger.Fine("Can't get chunk content, skipping paragraph and sentence detection at chunk ({0}, {1}): {2}", new object[3]
							{
								((Range)(ref current)).Start,
								((Range)(ref current)).End,
								ex
							});
						}
						base.SetNextRecord((IRecord)(object)holder);
						return;
					}
					num = ((Range)(ref current)).Start;
					IEnumerator<SentenceDetector.Interval> enumerator2 = SentenceDetector.GetSentences(substring).GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							if (((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Aborted)
							{
								throw CtsProcessingErrors.CreateError(3110, (Exception)new TimeoutException(), new object[0]);
							}
							int num2 = (int)num + enumerator2.Current.Begin;
							int num3 = (int)num + enumerator2.Current.End;
							if (annotateSentences)
							{
								if (num2 < num3)
								{
									IUpdatableAnnotation val2 = val.Create(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.SentenceAnnotationName, Range.Create((long)num2, (long)num3), (StructuralTypes)2);
									val.Add(val2);
								}
								else if (ctx.Logger.IsFine())
								{
									ctx.Logger.Fine("Skipping annotation of inconsistent sentence at [{0}, {1})", new object[2] { num2, num3 });
								}
							}
							if (annotateParagraphs)
							{
								if (!flag)
								{
									flag = true;
									paragraphBegin = num2;
									interval.Define(num2, num2);
								}
								if (interval.End < num2)
								{
									string text = ((IAnnotatableField)textualField).Read((long)interval.End, (long)num2);
									if (text != null && text.Contains("\n"))
									{
										if (paragraphBegin < interval.End)
										{
											IUpdatableAnnotation val3 = val.Create(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.ParagraphAnnotationName, Range.Create(paragraphBegin, (long)interval.End), (StructuralTypes)1);
											val.Add(val3);
											paragraphBegin = num2;
										}
										else if (ctx.Logger.IsFine())
										{
											ctx.Logger.Fine("Skipping annotation of inconsistent paragraph at [{0}, {1})", new object[2] { paragraphBegin, interval.End });
										}
									}
								}
								else if (interval.End != num2 && ctx.Logger.IsFine())
								{
									ctx.Logger.Fine("Skipping annotation of inconsistent paragraph at [{0}, {1})", new object[2] { paragraphBegin, interval.End });
								}
								interval.Define(num2, num3);
							}
							else if (interval.End != num2 && ctx.Logger.IsFine())
							{
								ctx.Logger.Fine("Skipping inconsistent paragraph detection at [{0}, {1})", new object[2] { interval.End, num2 });
							}
							interval.Define(num2, num3);
						}
					}
					catch (IndexOutOfRangeException)
					{
						if (ctx.Logger.IsFine())
						{
							ctx.Logger.Fine("Stopping paragraph extraction for current chunk. Out of range when iterating through sentences", new object[0]);
						}
					}
				}
				if (annotateParagraphs && num != -1)
				{
					if (paragraphBegin < interval.End)
					{
						IUpdatableAnnotation val4 = val.Create(((RecordProducerBase<ParagraphDetectorOperator>)(object)this).Operator.ParagraphAnnotationName, Range.Create(paragraphBegin, (long)interval.End), (StructuralTypes)1);
						val.Add(val4);
					}
					else if (ctx.Logger.IsFine())
					{
						ctx.Logger.Fine("Skipping annotation of inconsistent last paragraph at [{0}, {1})", new object[2] { paragraphBegin, interval.End });
					}
				}
				else if (ctx.Logger.IsFine())
				{
					ctx.Logger.Fine("Skipping annotation of inconsistent last paragraph at [{0}, {1})", new object[2] { paragraphBegin, interval.End });
				}
				val.Checkpoint(Range.MaxRange);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			base.SetNextRecord((IRecord)(object)holder);
		}

		private static IEnumerable<Range> GetChunksToProcess(IAnnotationStoreReader reader, TextualField inputContent, string processingScope)
		{
			bool foundScope = false;
			if (reader != null)
			{
				foreach (IAnnotation a in AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == processingScope), false))
				{
					foundScope = true;
					yield return a.Range;
				}
			}
			long estimatedSizeLeft = inputContent.ContentSize;
			long start = 0L;
			if (foundScope)
			{
				yield break;
			}
			while (estimatedSizeLeft > 0)
			{
				if (estimatedSizeLeft > 500000)
				{
					long end = start + 500000;
					yield return Range.Create(start, end);
					estimatedSizeLeft -= 500000;
					start = end + 1;
				}
				else
				{
					long end = start + estimatedSizeLeft;
					yield return Range.Create(start, end);
					estimatedSizeLeft = 0L;
				}
			}
		}
	}

	protected override IRecordProducer GetProducer(ParagraphDetectorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ParagraphDetectorProducer(op, context);
	}
}

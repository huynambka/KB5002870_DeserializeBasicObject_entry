using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations.Structural;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichFields.TextualAnalysis;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.Transformers;
using Microsoft.Ceres.NlpBase.WordBreaker;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class TermExtractorEvaluator : ProducerEvaluator<TermExtractorOperator>
{
	private sealed class TermExtractorProducer : SingleOutputProducer<TermExtractorOperator>
	{
		private const int IdealBufferSize = 1000;

		private IUpdateableTextualField outputField;

		private readonly IRecordSetTypeDescriptor type;

		private IUpdateableRecord holder;

		private readonly TermExtractorOperator op;

		private Regex filterRegex;

		private readonly IEvaluationContext context;

		private ITransformer tokenTransformer;

		private char[] buffer = new char[1000];

		public TermExtractorProducer(TermExtractorOperator op, IRecordSetTypeDescriptor inputType, IEvaluationContext context)
		{
			type = inputType;
			this.op = op;
			this.context = context;
		}

		protected override void Initialize()
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected O, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			((RecordProducerBase<TermExtractorOperator>)(object)this).Initialize();
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<TermExtractorOperator>)(object)this).OutputType.RecordType);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<TermExtractorOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<TermExtractorOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			int num = ((RecordProducerBase<TermExtractorOperator>)(object)this).OutputType.RecordType.Position(op.TermField);
			outputField = (IUpdateableTextualField)holder[num];
			if (!string.IsNullOrEmpty(op.FilterRegex))
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
				{
					ULS.SendTraceTag(2218194u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": " + string.Format(CultureInfo.InvariantCulture, "Initialize: Regex=<name>{0}</name>", new object[1] { op.FilterRegex }));
				}
				filterRegex = new Regex(op.FilterRegex, RegexOptions.Compiled);
			}
			tokenTransformer = TransformerFactory.Instance.Get((Transformation)5);
		}

		public override void ProcessRecord(IRecord r)
		{
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected O, but got Unknown
			holder.UpdateFrom(r, r.Descriptor.Count);
			TextualField textualField = new TextualField();
			int offset = 0;
			int tokenCount = 0;
			IAnnotationStoreReadWriter val = textualField.AnnotationStore.OpenReadWriter(string.Empty);
			try
			{
				foreach (string inputField in op.InputFields)
				{
					int num = type.RecordType.Position(inputField);
					if (num < 0)
					{
						continue;
					}
					if (RecordImplDescriptors.FieldNames(r.Descriptor).Contains(inputField))
					{
						ITextualField val2 = (ITextualField)holder[num];
						if (val2 != null && ((IField)val2).Value != null && ((IAnnotatableField)val2).AnnotationStore != null)
						{
							TransformingSeekableTextReader normalizingReader = tokenTransformer.GetNormalizingReader(((IContentReaderCursorField)val2).ContentReader);
							try
							{
								IAnnotationStoreReader val3 = ((IAnnotatableField)val2).AnnotationStore.OpenReader();
								try
								{
									CreateTokenAnnotations(val2, normalizingReader, val3, (IUpdateableTextualField)(object)textualField, val, ref offset, ref tokenCount);
								}
								finally
								{
									((IDisposable)val3)?.Dispose();
								}
							}
							finally
							{
								((IDisposable)normalizingReader)?.Dispose();
							}
						}
					}
					if (op.MaxTokenCount > 0 && tokenCount > op.MaxTokenCount)
					{
						break;
					}
					if (((RecordProducerBase<TermExtractorOperator>)(object)this).Aborted)
					{
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
						{
							ULS.SendTraceTag(2218197u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": Processing timeout or {0} seconds exceeded: Surface form data for content aligned spellchecking is truncated for the current document.", new object[1] { op.TimeoutSeconds });
						}
						break;
					}
				}
				val.Checkpoint(Range.MaxRange);
				((IAnnotationStoreReader)val).Close();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			textualField.Seal();
			if (buffer.Length > 10000)
			{
				Array.Resize(ref buffer, 1000);
			}
			((IUpdateableField)outputField).UpdateFrom((IField)(object)textualField);
			base.SetNextRecord((IRecord)(object)holder);
		}

		private void CreateTokenAnnotations(ITextualField inputField, TransformingSeekableTextReader transformedText, IAnnotationStoreReader reader, IUpdateableTextualField tf, IAnnotationStoreReadWriter rw, ref int offset, ref int tokenCount)
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			string text = inputField.GetProperty(TextualFieldPropertyCatalog.WordBreaker.TokenAnnotationName) ?? WordBreakerUtils.DefaultTokenAnnotationName;
			string altTokenName = inputField.GetProperty(TextualFieldPropertyCatalog.WordBreaker.AltTokenAnnotationName) ?? WordBreakerUtils.DefaultAltTokenAnnotationName;
			tf.SetProperty(TextualFieldPropertyCatalog.WordBreaker.TokenAnnotationName, text, true);
			long num = -1L;
			long num2 = -1L;
			IEnumerator<IAnnotation> enumerator = reader.QueryByType((StructuralTypes)0, (SortOrder)1).GetEnumerator();
			IEnumerator<IAnnotation> enumerator2 = AnnotationStoreReaderConvenience.Query(reader, (Func<IAnnotation, bool>)((IAnnotation x) => x.Name == "noindex" || x.Name == "globalNavBox" || x.Name == "sideNavBox" || x.Name == "hidden"), false).GetEnumerator();
			using FilteredAnnotationEnumerator filteredAnnotationEnumerator = new FilteredAnnotationEnumerator(enumerator, enumerator2);
			while (filteredAnnotationEnumerator.MoveNext())
			{
				IAnnotation current = filteredAnnotationEnumerator.Current;
				Range range = current.Range;
				long start = ((Range)(ref range)).Start;
				Range range2 = current.Range;
				long end = ((Range)(ref range2)).End;
				if (start <= num || end <= num2)
				{
					continue;
				}
				num = start;
				num2 = end;
				if (FilterNonWordTokens(current, text, altTokenName))
				{
					continue;
				}
				int num3 = (int)(end - start);
				if (num3 < op.MinTokenLength || (op.MaxTokenLength > 0 && num3 > op.MaxTokenLength))
				{
					continue;
				}
				if (buffer.Length < num3)
				{
					Array.Resize(ref buffer, num3 + 100);
				}
				string text2 = transformedText.Normalize(start, end);
				if (filterRegex == null || !filterRegex.IsMatch(text2))
				{
					if (offset > 0)
					{
						tf.Append(" ");
					}
					tf.Append(text2);
					tokenCount++;
					int num4 = (int)(((ITextualField)tf).ContentSize - offset);
					IUpdatableAnnotation val = rw.Create(text, Range.Create((long)offset, ((ITextualField)tf).ContentSize), (StructuralTypes)0);
					rw.Add(val);
					offset += num4 + 1;
					if ((op.MaxTokenCount > 0 && tokenCount >= op.MaxTokenCount) || ((RecordProducerBase<TermExtractorOperator>)(object)this).Aborted)
					{
						break;
					}
				}
			}
		}

		private static bool FilterNonWordTokens(IAnnotation annotation, string tokenName, string altTokenName)
		{
			string tokenType = WordBreakerUtils.GetTokenType(annotation, tokenName, altTokenName);
			if (tokenType != null && tokenType.Length == 3)
			{
				switch (tokenType[2])
				{
				case 'D':
				case 'E':
				case 'N':
				case 'R':
				case 'T':
				case 'U':
					return true;
				}
			}
			return false;
		}
	}

	private static readonly string ComponentName = typeof(TermExtractorEvaluator).FullName;

	protected override IRecordProducer GetProducer(TermExtractorOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new TermExtractorProducer(op, type, context);
	}
}

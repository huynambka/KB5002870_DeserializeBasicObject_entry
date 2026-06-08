using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations.Structural;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public class WordBreakerOutputConsumer<TOperator> : IWordBreakerConsumer where TOperator : OperatorBase
{
	private const string TypeKey = "type";

	private const string NormalizationKey = "normalization";

	private static readonly string ComponentName = typeof(WordBreakerOutputConsumer<>).FullName;

	private readonly IEvaluationContext context;

	private readonly RecordProducerBase<TOperator> producer;

	private readonly string tokenAnnotationName;

	private readonly string altTokenAnnotationName;

	private readonly bool doNotAnnotatePhrasesAndSegments;

	private readonly int? maxAnnotations;

	private readonly int? maxTokenEnd;

	private readonly List<KeyValuePair<string, string>> singleAttribute = new List<KeyValuePair<string, string>>(1);

	private readonly List<KeyValuePair<string, string>> pairOfAttributes = new List<KeyValuePair<string, string>>(2);

	private int annotationCounter;

	private IAnnotationStoreReadWriter writer;

	private IRecord record;

	private WordBreakerContext wordBreakerContext;

	[Obsolete("Use the alternative constructor with the two nullable limits instead (mail lingdevs for help)")]
	public WordBreakerOutputConsumer(IEvaluationContext context, RecordProducerBase<TOperator> producer, string tokenAnnotationName, string altTokenAnnotationName, bool doNotAnnotatePhrasesAndSegments, int maxTokens)
		: this(context, producer, tokenAnnotationName, altTokenAnnotationName, doNotAnnotatePhrasesAndSegments, (maxTokens == 0) ? ((int?)null) : new int?(maxTokens), (int?)null)
	{
	}

	public WordBreakerOutputConsumer(IEvaluationContext context, RecordProducerBase<TOperator> producer, string tokenAnnotationName, string altTokenAnnotationName, bool doNotAnnotatePhrasesAndSegments, int? maxTokens, int? maxTokenEnd)
	{
		this.context = context;
		this.producer = producer;
		this.tokenAnnotationName = tokenAnnotationName;
		this.altTokenAnnotationName = altTokenAnnotationName;
		this.doNotAnnotatePhrasesAndSegments = doNotAnnotatePhrasesAndSegments;
		maxAnnotations = maxTokens;
		this.maxTokenEnd = maxTokenEnd;
		singleAttribute.Add(new KeyValuePair<string, string>("type", string.Empty));
		pairOfAttributes.Add(new KeyValuePair<string, string>("type", string.Empty));
		pairOfAttributes.Add(new KeyValuePair<string, string>("normalization", string.Empty));
	}

	public void ResetCounter()
	{
		annotationCounter = 0;
	}

	public void Reset(IAnnotationStoreReadWriter writer, IRecord record)
	{
		Reset(null, writer, record);
	}

	public void Reset(WordBreakerContext wordBreakerContext, IAnnotationStoreReadWriter writer, IRecord record)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		this.wordBreakerContext = wordBreakerContext;
		this.writer = writer;
		this.record = record;
	}

	public bool OnToken(WordBreakerOutput token)
	{
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		if (maxAnnotations.HasValue && annotationCounter > maxAnnotations)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Tokenizer will not produce any more tokens{0}, max annotations {1} was reached.", new object[2]
			{
				(record == null) ? string.Empty : (" for seq #" + record.Metadata.SequenceId),
				maxAnnotations
			});
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(2220127u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": " + text);
			}
			if (wordBreakerContext != null)
			{
				wordBreakerContext.LastErrorMessage = text;
				wordBreakerContext.LastStatus = WordBreakerProcessingStatus.AnnotationLimitExceeded;
			}
			return false;
		}
		if (maxTokenEnd.HasValue && token.End > maxTokenEnd)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "Tokenizer will not produce any more tokens{0}, max input {1} was reached.", new object[2]
			{
				(record == null) ? string.Empty : (" for seq #" + record.Metadata.SequenceId),
				maxTokenEnd
			});
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(2220128u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": " + text2);
			}
			if (wordBreakerContext != null)
			{
				wordBreakerContext.LastErrorMessage = text2;
				wordBreakerContext.LastStatus = WordBreakerProcessingStatus.InputLimitExceeded;
			}
			return false;
		}
		if (producer.Aborted)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "Tokenizer will not produce any more tokens{0}, processing timeout was reached.", new object[1] { (record == null) ? string.Empty : (" for seq #" + record.Metadata.SequenceId) });
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(2220129u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": " + text3);
			}
			if (wordBreakerContext != null)
			{
				wordBreakerContext.LastErrorMessage = text3;
				wordBreakerContext.LastStatus = WordBreakerProcessingStatus.ConsumerAbort;
			}
			return false;
		}
		annotationCounter++;
		if (!doNotAnnotatePhrasesAndSegments || WordBreakerUtils.GetTokenType(token.TypeMask) != WordBreakerUtils.TokenType.Segment)
		{
			IUpdatableAnnotation val = writer.Create((WordBreakerOutputType.AlternativeWord == token.WordBreakerOutputType) ? altTokenAnnotationName : tokenAnnotationName, Range.Create((long)token.Start, (long)token.End), (StructuralTypes)0);
			if (!string.IsNullOrEmpty(token.OutputForm))
			{
				((IUpdatableAnnotationAttributes)val).SetAttribute("normalization", token.OutputForm);
			}
			((IUpdatableAnnotationAttributes)val).SetAttribute("type", WordBreakerUtils.TranslateTypeCode(token.TypeMask));
			writer.Add(val);
		}
		return true;
	}

	public bool Flush()
	{
		return true;
	}
}

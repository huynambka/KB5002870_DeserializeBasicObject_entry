using System;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils.SeekableTextReader;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.WordBreaker;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal sealed class StemmerProducer : AbstractExtractingProducer<StemmerOperator>
{
	private const string AnnotationName = "lemma";

	private static readonly string ComponentName = typeof(StemmerProducer).FullName;

	private static readonly StemmerService stemmerService = StemmerService.Instance;

	private int languageFieldPos;

	private StemmerContext stemmerContext;

	private readonly string weightAsString;

	internal StemmerProducer(StemmerOperator op, IEvaluationContext context)
		: base(context, RequiredContext.FullRecord, (AbstractExtractingOperator<StemmerOperator>)op, (UpdateMode?)(UpdateMode)0, "lemma")
	{
		weightAsString = "1.0";
	}

	protected override void Initialize()
	{
		base.Initialize();
		languageFieldPos = ((RecordProducerBase<StemmerOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<StemmerOperator>)(object)this).Operator.LanguageField);
		stemmerContext = stemmerService.CreateStemmerContext(base.Context);
	}

	public override IEnumerable<IRecord> Process(IRecord inputRecord, IField field, IUpdateableRecord holder, IAnnotationStoreReader reader, IAnnotation scopeAnnotation)
	{
		string language = (string)((IFieldTuple)inputRecord)[languageFieldPos].Value;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2218188u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": Language for stemming: {0}", new object[1] { language });
		}
		if (string.IsNullOrEmpty(language))
		{
			language = "en";
			ULS.SendTraceTag(2218189u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, ComponentName + ": Could not detect the query language. Using the fallback language 'en' for stemming.");
		}
		Range window = ((scopeAnnotation != null) ? scopeAnnotation.Range : Range.TotalRange);
		IUpdateableBucketField attributes = (IUpdateableBucketField)holder[Extracts.AttributesFieldNumber];
		long prevRangeStart = -1L;
		long prevRangeEnd = -1L;
		foreach (IAnnotation token in reader.Query((Func<IAnnotation, bool>)delegate(IAnnotation x)
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			if (x.Name == ((RecordProducerBase<StemmerOperator>)(object)this).Operator.AnnotationName)
			{
				Range range9 = x.Range;
				if (((Range)(ref range9)).Start >= ((Range)(ref window)).Start)
				{
					Range range10 = x.Range;
					return ((Range)(ref range10)).End <= ((Range)(ref window)).End;
				}
			}
			return false;
		}, (SortOrder)0, true))
		{
			Range range = token.Range;
			if (((Range)(ref range)).Start == prevRangeStart)
			{
				Range range2 = token.Range;
				if (((Range)(ref range2)).End == prevRangeEnd)
				{
					continue;
				}
			}
			Range range3 = token.Range;
			prevRangeStart = ((Range)(ref range3)).Start;
			Range range4 = token.Range;
			prevRangeEnd = ((Range)(ref range4)).End;
			ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QueryTokenCount, 1L);
			TextualField obj = (TextualField)(object)field;
			Range range5 = token.Range;
			long start = ((Range)(ref range5)).Start;
			Range range6 = token.Range;
			SeekableTextReader stringReader = obj.GetContentReader(start, ((Range)(ref range6)).End);
			int stemCount = 0;
			int expansions = 0;
			foreach (string stem in stemmerService.Stem(stemmerContext, stringReader, language, ((RecordProducerBase<StemmerOperator>)(object)this).Operator.StemmingMode))
			{
				stemCount++;
				if (((RecordProducerBase<StemmerOperator>)(object)this).Operator.MaxStemCount > 0 && stemCount > ((RecordProducerBase<StemmerOperator>)(object)this).Operator.MaxStemCount)
				{
					if (stemCount == ((RecordProducerBase<StemmerOperator>)(object)this).Operator.MaxStemCount + 1)
					{
						ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QueryStemmingLimitHits, 1L);
					}
					continue;
				}
				attributes.Clear();
				((IRecord)(object)holder).SetName("lemma");
				attributes.AddField("altword", (IField)(object)StandardFields.GetStandardStringField(stem), (ITypeDescriptor)(object)BuiltInTypes.StringType);
				((IRecord)(object)holder).SetText(stem);
				attributes.AddField("weight", (IField)(object)StandardFields.GetStandardStringField(weightAsString), (ITypeDescriptor)(object)BuiltInTypes.StringType);
				Range range7 = token.Range;
				((IRecord)(object)holder).SetStart(((Range)(ref range7)).Start);
				Range range8 = token.Range;
				((IRecord)(object)holder).SetEnd(((Range)(ref range8)).End);
				((IRecord)(object)holder).SetType("semantic");
				expansions++;
				yield return (IRecord)(object)holder;
			}
			if (expansions <= 0)
			{
				continue;
			}
			ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QueryStemmingExpandedTokens, 1L);
			ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QueryStemmingExpansions, (long)expansions);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2218192u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": ULS: incrementing StemmingExpansionsTokenBaseCount by 1, and StemmingExpansions by <name>{0}</name>", new object[1] { expansions });
				long num = 0L;
				long num2 = 0L;
				long num3 = 0L;
				long num4 = 0L;
				ULSPerfmonQuery val = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QueryStemmingExpansions, PerformanceCounters.PerfCounterInstance);
				if (val != null)
				{
					val.GetLongValue(ref num);
				}
				ULSPerfmonQuery val2 = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QueryStemmingExpandedTokens, PerformanceCounters.PerfCounterInstance);
				if (val2 != null)
				{
					val2.GetLongValue(ref num2);
				}
				ULSPerfmonQuery val3 = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QueryTokenCount, PerformanceCounters.PerfCounterInstance);
				if (val3 != null)
				{
					val3.GetLongValue(ref num3);
				}
				ULSPerfmonQuery val4 = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QueryCount, PerformanceCounters.PerfCounterInstance);
				if (val4 != null)
				{
					val4.GetLongValue(ref num4);
				}
				ULS.SendTraceTag(2218193u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": ULS: Current values: QueryStemmingExpansions = {0}, QueryStemmingExpandedTokens = {1}, QueryTokenCount = {2}, QueryCount = {3}", new object[4] { num, num2, num3, num4 });
			}
		}
	}

	protected override void ReleaseManagedResources()
	{
		base.ReleaseManagedResources();
		if (stemmerContext != null)
		{
			stemmerContext.Dispose();
			stemmerContext = null;
		}
	}
}

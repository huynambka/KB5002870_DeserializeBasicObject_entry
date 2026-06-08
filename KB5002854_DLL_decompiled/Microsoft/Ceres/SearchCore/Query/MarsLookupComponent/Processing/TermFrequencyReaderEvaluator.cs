using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class TermFrequencyReaderEvaluator : ProducerEvaluator<TermFrequencyReaderOperator>
{
	private sealed class TermFrequencyReaderProducer : BasicTermFrequencyProducer<TermFrequencyReaderOperator>
	{
		private int minimumFrequencyFieldPosition = -1;

		private readonly IEvaluationContext context;

		private readonly int lengthOfTenantIdMagicString;

		private static readonly LogContext log = new LogContext(typeof(TermFrequencyReaderProducer));

		private Guid correlationForUls = Guid.Empty;

		public TermFrequencyReaderProducer(IMarsLookupService lookupService, IEvaluationContext context)
			: base(lookupService)
		{
			this.context = context;
			lengthOfTenantIdMagicString = "00000000-0000-0000-0000-000000000000".Length;
		}

		protected override void Initialize()
		{
			base.Initialize();
			if (!string.IsNullOrWhiteSpace(((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.MinimumFrequencyFieldName))
			{
				minimumFrequencyFieldPosition = ((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.MinimumFrequencyFieldName);
			}
			if (!string.IsNullOrEmpty(((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.CorrelationId) && Guid.TryParse(((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.CorrelationId, out var result))
			{
				correlationForUls = result;
			}
		}

		public override void ProcessRecord(IRecord record)
		{
			if (correlationForUls != Guid.Empty)
			{
				ULS.CorrelationStart(correlationForUls);
			}
			try
			{
				((SingleOutputProducer<TermFrequencyReaderOperator>)this).SetNextRecords(GetTermFrequencyEnumeratorHandled(record));
			}
			finally
			{
				if (correlationForUls != Guid.Empty)
				{
					ULS.CorrelationEnd();
				}
			}
		}

		private IEnumerator<IRecord> GetTermFrequencyEnumeratorHandled(IRecord record)
		{
			if (correlationForUls != Guid.Empty)
			{
				ULS.CorrelationStart(correlationForUls);
			}
			try
			{
				IEnumerator<IRecord> outputRecords = GetTermFrequencyEnumerator(record);
				while (outputRecords.MoveNext())
				{
					yield return outputRecords.Current;
				}
			}
			finally
			{
				if (correlationForUls != Guid.Empty)
				{
					ULS.CorrelationEnd();
				}
			}
		}

		private IEnumerator<IRecord> GetTermFrequencyEnumerator(IRecord record)
		{
			Guid? guid = RequestTenantId(record);
			string text = RequestIndexSystem(record);
			SetOutputRequestFields(RequestTenantId(record), text);
			return EnumerateTerms(guid ?? Guid.Empty, text, GetMinimumFrequency(record));
		}

		private long GetMinimumFrequency(IRecord record)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			if (minimumFrequencyFieldPosition > -1)
			{
				return ((IInt64Field)((IFieldTuple)record)[minimumFrequencyFieldPosition]).Int64Value;
			}
			return 0L;
		}

		private IEnumerator<IRecord> EnumerateTerms(Guid tenantId, string indexSystemName, long minFrequency)
		{
			if (log.IsHighEnabled())
			{
				ULS.SendTraceTag(2401284u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("[{0}]: EnumerateTerms, maxSize={1}, tenantId={2}, minFrequency={3}", new object[4] { indexSystemName, 1000, tenantId, minFrequency }));
			}
			string expectedTenantString = ((tenantId == Guid.Empty) ? string.Empty : tenantId.ToString().ToUpperInvariant());
			TermFrequencies results = GetTermFrequencies(tenantId, ((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.FullTextIndexName, minFrequency, expectedTenantString, 1000, ((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.ReturnOccurrences, indexSystemName, TimeSpan.MaxValue);
			int totalTerms = 0;
			int totalTenants = 0;
			Guid savedTenantId = Guid.Empty;
			string lastTenant = string.Empty;
			int pageCount = 0;
			while (results != null)
			{
				int currentTerms = results.Terms.Count;
				totalTerms += currentTerms;
				if (log.IsHighEnabled())
				{
					ULS.SendTraceTag(2401285u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("[{0}]: Got back {1} terms ({2} total)", new object[3] { indexSystemName, currentTerms, totalTerms }));
				}
				for (int i = 0; i < currentTerms; i++)
				{
					int tenantStringLength = lengthOfTenantIdMagicString;
					int tenantStringStartOffset = 0;
					if (results.Terms[i].Length > 1 && results.Terms[i][0] == '{')
					{
						tenantStringStartOffset = 1;
						tenantStringLength += 2;
					}
					if (results.Terms[i].Length <= tenantStringLength)
					{
						if (log.IsVerboseEnabled())
						{
							ULS.SendTraceTag(2401286u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("[0]: Skipping malformed term.", new object[1] { indexSystemName }));
						}
						continue;
					}
					if (string.Compare(lastTenant, 0, results.Terms[i], tenantStringStartOffset, lengthOfTenantIdMagicString) != 0)
					{
						totalTenants++;
						lastTenant = results.Terms[i].Substring(tenantStringStartOffset, lengthOfTenantIdMagicString);
						savedTenantId = new Guid(lastTenant);
						if (log.IsHighEnabled())
						{
							ULS.SendTraceTag(2401287u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("[0]: New tenant {1}, {2})", new object[3] { indexSystemName, lastTenant, savedTenantId }));
						}
					}
					if (tenantId != Guid.Empty && string.Compare(lastTenant, expectedTenantString, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
					{
						totalTerms -= currentTerms - i;
						totalTenants--;
						break;
					}
					SetOutputRequestFields(savedTenantId, null);
					base.TermField.StringValue = results.Terms[i].Substring(tenantStringLength);
					base.FrequencyField.Int64Value = results.Frequencies[i];
					yield return (IRecord)(object)base.Holder;
				}
				if (totalTerms > 10000000)
				{
					ULS.SendTraceTag(17879040u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Reached the cutoff threshold of terms. Terms:{0}, Tenants:{1}.", new object[2] { totalTerms, totalTenants }));
				}
				if (currentTerms >= 1000 && totalTerms < 10000000 && (tenantId == Guid.Empty || string.Compare(lastTenant, expectedTenantString, ignoreCase: true, CultureInfo.InvariantCulture) == 0))
				{
					pageCount++;
					results = GetTermFrequencies(tenantId, ((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.FullTextIndexName, minFrequency, results.Terms.Last(), 1000, ((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.ReturnOccurrences, indexSystemName, TimeSpan.MaxValue);
				}
				else
				{
					results = null;
				}
			}
			ULSEvent.eventLinguisticsTermFrequencyReaderResultSummary.Send(ULS.LogSourceName, (long)totalTerms, (long)totalTenants, indexSystemName, ((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.CorrelationId);
			ULSEvent.eventLinguisticsTermFrequencyReaderResultSummaryMonitoring.Send(ULS.LogSourceName, (long)totalTerms, (long)totalTenants, indexSystemName, ((RecordProducerBase<TermFrequencyReaderOperator>)(object)this).Operator.CorrelationId);
			if (totalTerms == 0)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(3508425u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Creating error record!");
				}
				SetOutputRequestFields(Guid.Empty, null);
				base.TermField.StringValue = "termfrequencyreadererror";
				base.FrequencyField.Int64Value = 2147483647L;
				yield return (IRecord)(object)base.Holder;
			}
			long querySpellingDictionaryUpdates = 0L;
			long averageNumberOfTerms = 0L;
			try
			{
				ULSPerfmonQuery val = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QuerySpellingIndexTerms, PerformanceCounters.PerfCounterInstance);
				if (val != null)
				{
					val.GetLongValue(ref averageNumberOfTerms);
				}
				ULSPerfmonQuery val2 = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QuerySpellingDictionaryUpdates, PerformanceCounters.PerfCounterInstance);
				if (val2 != null)
				{
					val2.GetLongValue(ref querySpellingDictionaryUpdates);
				}
				long num = (averageNumberOfTerms * querySpellingDictionaryUpdates + totalTerms) / (querySpellingDictionaryUpdates + 1);
				ULS.SendTraceTag(2401289u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("[0]: Updating average number of terms: Old value = {1}, current terms = {2}, new value = {3}, page count = {4}", new object[5] { indexSystemName, averageNumberOfTerms, totalTerms, num, pageCount }));
				ULS.PerfmonInstanceSet(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingIndexTerms, num);
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(17151515u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, "Uncaught exception while opening perfmon query", new object[1] { ex3 });
			}
		}

		private TermFrequencies GetTermFrequencies(Guid tenantId, string fullTextIndexName, long minFrequency, string expectedTenantString, int termFrequencyPageSize, bool returnOccurrences, string indexSystemName, TimeSpan maxValue)
		{
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			ExtendedPropertyBagHelpers.LogExtendedPropertyBagInfo(log, dictionary, tenantId);
			return base.LookupService.ReadTermFrequenciesWithPropertyBag(tenantId, fullTextIndexName, minFrequency, expectedTenantString, termFrequencyPageSize, returnOccurrences, indexSystemName, maxValue, dictionary);
		}
	}

	private readonly IMarsLookupService lookupService;

	public TermFrequencyReaderEvaluator(IMarsLookupService lookupService)
	{
		this.lookupService = lookupService;
	}

	protected override IRecordProducer GetProducer(TermFrequencyReaderOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (op == null)
		{
			throw new EvaluationException("Cannot get producer for null operator.");
		}
		return (IRecordProducer)(object)new TermFrequencyReaderProducer(lookupService, context);
	}
}

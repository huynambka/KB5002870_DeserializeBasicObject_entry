using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.RecordSets;
using Microsoft.Ceres.NlpBase.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class ContentAlignmentFilterEvaluator : AbstractPullEvaluator
{
	private sealed class TermRecordSet : RecordSet
	{
		private readonly ContentAlignmentFilterOperator op;

		private IRecordSet wrapped;

		private readonly IRecordImplDescriptor recordImplDescriptor;

		private readonly IUpdateableRecord outputRecordHolder;

		private long maxTermsPerTenant;

		private long totalTerms;

		private long totalTenantsWithTerms;

		private long currentTermsPerTenant;

		private long skippedTermsPerTenant;

		private long trimmedTermsPerTenant;

		private long maxFreq;

		private long freqThreshold;

		private int scoreThreshold;

		private Guid? prevTenant;

		private readonly Guid correlationId = Guid.Empty;

		internal TermRecordSet(IRecordSet wrapped, ContentAlignmentFilterOperator op)
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			IRecordTypeDescriptor recordType = op.SingleOutput.RecordSetType.RecordType;
			recordImplDescriptor = RecordImplDescriptors.StandardImplementation(recordType);
			outputRecordHolder = RecordImplDescriptors.StandardImplementation(recordType).CreateUpdatableRecord();
			((RecordSet)this).Properties = new RecordSetProperties(op.SingleOutput.RecordSetType, (IRecord)(object)outputRecordHolder, recordImplDescriptor);
			this.wrapped = wrapped;
			this.op = op;
			if (!string.IsNullOrEmpty(op.CorrelationId))
			{
				Guid.TryParse(op.CorrelationId, out correlationId);
			}
		}

		protected override bool DoMoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			while (wrapped.MoveNext())
			{
				if (wrapped.Current.Metadata.FlushRecord)
				{
					outputRecordHolder.UpdateFrom(wrapped.Current);
					((RecordSet)this).Current = (IRecord)(object)outputRecordHolder;
					return true;
				}
				if (!prevTenant.HasValue)
				{
					freqThreshold = ((IInt64Field)wrapped.Current[op.FrequencyThresholdField]).Int64Value;
					scoreThreshold = ((IInt32Field)wrapped.Current[op.ScoreThresholdField]).Int32Value;
					maxTermsPerTenant = ((IInt64Field)wrapped.Current[op.TermsPerTenantField]).Int64Value;
				}
				Guid? guidValue = ((IGuidField)wrapped.Current[op.TenantIdField]).GuidValue;
				if (guidValue != prevTenant)
				{
					ResetTenantInfo(wrapped.Current);
					prevTenant = guidValue;
				}
				int score = 0;
				if (OutputRecord(wrapped.Current, ref score))
				{
					currentTermsPerTenant++;
					outputRecordHolder.UpdateFrom(wrapped.Current);
					outputRecordHolder[op.FrequencyField].Value = score;
					((RecordSet)this).Current = (IRecord)(object)outputRecordHolder;
					return true;
				}
			}
			return false;
		}

		private bool OutputRecord(IRecord rec, ref int score)
		{
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			if (maxFreq < freqThreshold)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2218124u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "TermRecordSet: OutputRecord: maxFreq {0} < threshold {1}, returning false", new object[2] { maxFreq, freqThreshold });
				}
				skippedTermsPerTenant++;
				return false;
			}
			if (currentTermsPerTenant >= maxTermsPerTenant)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2218125u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "TermRecordSet: OutputRecord: terms {0} >= maxTermsPerTenant {1}, returning false", new object[2] { currentTermsPerTenant, maxTermsPerTenant });
				}
				skippedTermsPerTenant++;
				return false;
			}
			score = GetScore(rec);
			if (score > scoreThreshold)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2218126u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "TermRecordSet: OutputRecord: score {0} > {1}, returning false", new object[2] { score, scoreThreshold });
				}
				skippedTermsPerTenant++;
				return false;
			}
			int length = ((IStringField)rec[op.TermField]).StringValue.Length;
			int candidateScore = GetCandidateScore(score, length, op.QuerySpellingCorrectionDictionaryCoefficient);
			if (candidateScore < op.QuerySpellingCorrectionSuggestionThreshold)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2218127u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "TermRecordSet: OutputRecord: candidateScore {0} is below threshold {1}, returning false", new object[2] { candidateScore, op.QuerySpellingCorrectionSuggestionThreshold });
				}
				trimmedTermsPerTenant++;
				return false;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2218128u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "TermRecordSet: OutputRecord: candidateScore {0} NOT below threshold {1}, returning true!", new object[2] { candidateScore, op.QuerySpellingCorrectionSuggestionThreshold });
			}
			return true;
		}

		protected override void DoClose()
		{
			try
			{
				if (correlationId != Guid.Empty)
				{
					ULS.CorrelationStart(correlationId);
				}
				if (wrapped != null)
				{
					wrapped.Close();
					wrapped = null;
				}
				ReportTenantStatus();
				if (totalTerms > 0)
				{
					ULSEvent.eventLinguisticsSpellingDictionaryUpdateTermsProvisioned.Send(ULS.LogSourceName, totalTerms, totalTenantsWithTerms, op.CorrelationId);
					ULSEvent.eventLinguisticsSpellingDictionaryUpdateTermsProvisionedMonitoring.Send(ULS.LogSourceName, totalTerms, totalTenantsWithTerms, op.CorrelationId);
				}
				else
				{
					ULSEvent.eventLinguisticsSpellingDictionaryUpdateNoFilteredTerms.Send(ULS.LogSourceName, op.CorrelationId);
				}
				long num = 0L;
				long num2 = 0L;
				ULSPerfmonQuery val = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QuerySpellingDictionaryTerms, PerformanceCounters.PerfCounterInstance);
				if (val != null)
				{
					val.GetLongValue(ref num2);
				}
				ULSPerfmonQuery val2 = ULSPerfmonQuery.OpenQuery((PCIDBase)(object)PCID.QuerySpellingDictionaryUpdates, PerformanceCounters.PerfCounterInstance);
				if (val2 != null)
				{
					val2.GetLongValue(ref num);
				}
				long num3 = (num2 * num + totalTerms) / (num + 1);
				ULS.SendTraceTag(2218129u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "TermRecordSet: Updating average number of terms: Old value = {0}, current terms = {1}, new value = {2}, number of updates: {3}", new object[4] { num2, totalTerms, num3, num });
				ULS.PerfmonInstanceSet(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingDictionaryTerms, num3);
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingDictionaryUpdates, 1L);
			}
			finally
			{
				if (correlationId != Guid.Empty)
				{
					ULS.CorrelationEnd();
				}
			}
		}

		private static int GetCandidateScore(int score, int termLength, double querySpellingCorrectionDictionaryCoefficient)
		{
			return Convert.ToInt32(Math.Round(255.0 * (double)termLength / (double)(termLength + 1) - querySpellingCorrectionDictionaryCoefficient * (double)score, MidpointRounding.AwayFromZero));
		}

		private void ResetTenantInfo(IRecord rec)
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			ReportTenantStatus();
			currentTermsPerTenant = 0L;
			trimmedTermsPerTenant = 0L;
			maxFreq = ((IInt64Field)rec[op.FrequencyField]).Int64Value;
		}

		private void ReportTenantStatus()
		{
			if (prevTenant.HasValue)
			{
				ULS.SendTraceTag(2218131u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "TermRecordSet: Tenant {0}: Included {1} term(s) (maximum term frequency: {2}, skipped: {3}, trimmed: {4})", new object[5] { prevTenant, currentTermsPerTenant, maxFreq, skippedTermsPerTenant, trimmedTermsPerTenant });
				if (currentTermsPerTenant > 0)
				{
					totalTenantsWithTerms++;
				}
				totalTerms += currentTermsPerTenant;
			}
		}

		private int GetScore(IRecord rec)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			long int64Value = ((IInt64Field)rec[op.FrequencyField]).Int64Value;
			if (int64Value > maxFreq)
			{
				throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Input data not properly sorted: Current frequency {0} is larger than first item {1}", new object[2] { int64Value, maxFreq }));
			}
			return Convert.ToInt32(Math.Round(1.0 - Math.Log(Convert.ToDouble(int64Value) / Convert.ToDouble(maxFreq))));
		}
	}

	private const string ComponentName = "TermRecordSet";

	protected override IRecordSet SetupOutput(Edge outputEdge, IList<IRecordSet> inputs)
	{
		if (inputs == null)
		{
			throw new ArgumentException("Inputs must not be null!");
		}
		return (IRecordSet)(object)new TermRecordSet(inputs[0], (ContentAlignmentFilterOperator)((Evaluator)this).Op);
	}
}

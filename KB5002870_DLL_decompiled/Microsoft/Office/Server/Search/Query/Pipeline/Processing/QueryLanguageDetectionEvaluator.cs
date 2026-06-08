using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class QueryLanguageDetectionEvaluator : QueryPipelineEvaluatorBase<QueryLanguageDetectionOperator>
{
	private sealed class QueryLanguageDetectionProducer : QueryPipelineProducerBase<QueryLanguageDetectionOperator>
	{
		private const string WordBreakerLanguageName = "WordBreakerLanguage";

		private const string EnforceDefaultQueryLanguageName = "EnforceDefaultQueryLanguage";

		private const string CulturePatten = "(\\w+)-(\\w+)";

		private static Regex regex = new Regex("(\\w+)-(\\w+)", RegexOptions.IgnoreCase);

		private int languageFieldPosition;

		private IUpdateableStringField languageHolder;

		private int queryTextFieldPosition;

		private int propertyBagFieldPosition;

		private int originalQueryTextFieldPosition;

		private int searchTermsFieldPosition;

		public QueryLanguageDetectionProducer(IQueryPipelineService queryPipelineService)
			: base(queryPipelineService)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			languageFieldPosition = ((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.LanguageField);
			ref IUpdateableStringField reference = ref languageHolder;
			IUpdateableField holderFor = handler.GetHolderFor(((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.LanguageField);
			reference = (IUpdateableStringField)(object)((holderFor is IUpdateableStringField) ? holderFor : null);
			queryTextFieldPosition = ((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.QueryTextField);
			propertyBagFieldPosition = ((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.PropertyBagField);
			originalQueryTextFieldPosition = ((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.OriginalQueryTextField);
			searchTermsFieldPosition = ((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<QueryLanguageDetectionOperator>)(object)this).Operator.SearchTermsField);
		}

		private static bool IsCultureFormat(string text)
		{
			return regex.IsMatch(text);
		}

		private string DetectLanguage(string text, string prevLanguage)
		{
			int numLanguages = 2;
			int numMaybeLanguages = 2;
			string text2 = prevLanguage;
			Stopwatch stopwatch = Stopwatch.StartNew();
			bool flag = true;
			List<KeyValuePair<string, double>> list = null;
			List<KeyValuePair<string, double>> list2 = null;
			try
			{
				if (IsCultureFormat(prevLanguage))
				{
					CultureInfo cultureInfo = new CultureInfo(prevLanguage);
					RegionInfo regionInfo = new RegionInfo(cultureInfo.LCID);
					prevLanguage = regionInfo.TwoLetterISORegionName;
				}
				Tuple<IList<KeyValuePair<string, double>>, IList<KeyValuePair<string, double>>> tuple = BlingLanguageDetector.IdentifyLanguageAndScore(text, prevLanguage, numLanguages, numMaybeLanguages);
				list = tuple.Item1 as List<KeyValuePair<string, double>>;
				list2 = tuple.Item2 as List<KeyValuePair<string, double>>;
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
				ULS.SendTraceTag(20202846u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, "Bling detection failed --Exception: {0}", new object[1] { Logs.ExceptionInfo(ex3) });
			}
			stopwatch.Stop();
			bool flag2 = false;
			if (list2 != null && list2.Count > 0)
			{
				foreach (KeyValuePair<string, double> item in list2)
				{
					if (prevLanguage.Equals(item.Key, StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
						text2 = prevLanguage;
						break;
					}
				}
			}
			if (!flag2 && list != null && list.Count > 0)
			{
				foreach (KeyValuePair<string, double> item2 in list)
				{
					if (prevLanguage.Equals(item2.Key, StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
						text2 = prevLanguage;
						break;
					}
				}
			}
			if (!flag2 && list != null && list.Count > 0)
			{
				flag = string.IsNullOrEmpty(list[0].Key);
				if (!flag)
				{
					text2 = list[0].Key;
				}
			}
			string text3 = string.Empty;
			foreach (KeyValuePair<string, double> item3 in list)
			{
				object obj = text3;
				text3 = string.Concat(obj, "[definitiveLang=", item3.Key, ", score=", item3.Value, "]");
			}
			foreach (KeyValuePair<string, double> item4 in list2)
			{
				object obj2 = text3;
				text3 = string.Concat(obj2, "[maybeLang:=", item4.Key, ", score=", item4.Value, "]");
			}
			ULS.SendTraceTag(20202847u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "PreviousQueryLanguage: {0}, newQueryLanguage: {1}, hasChanged: {2}, isBlingDetectedLanguageNullOrEmpty: {3}, elapsedTime: {4}, Bling output:({5})", new object[6]
			{
				prevLanguage,
				text2,
				!string.Equals(prevLanguage, text2, StringComparison.OrdinalIgnoreCase),
				flag,
				stopwatch.ElapsedMilliseconds,
				text3
			});
			return text2;
		}

		private string GetSearchTermsWithFallback(IRecord record)
		{
			IStringField val = null;
			if (searchTermsFieldPosition > 0)
			{
				IField obj = ((IFieldTuple)record)[searchTermsFieldPosition];
				val = (IStringField)(object)((obj is IStringField) ? obj : null);
			}
			if (val != null && !string.IsNullOrEmpty(val.StringValue))
			{
				return val.StringValue;
			}
			if (originalQueryTextFieldPosition > 0)
			{
				IField obj2 = ((IFieldTuple)record)[originalQueryTextFieldPosition];
				val = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
			}
			if (val != null && !string.IsNullOrEmpty(val.StringValue))
			{
				return val.StringValue;
			}
			if (queryTextFieldPosition > 0)
			{
				IField obj3 = ((IFieldTuple)record)[queryTextFieldPosition];
				val = (IStringField)(object)((obj3 is IStringField) ? obj3 : null);
			}
			if (val != null && !string.IsNullOrEmpty(val.StringValue))
			{
				return val.StringValue;
			}
			ULS.SendTraceTag(22131806u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, "GetSearchTermsWithFallback: no search terms has been retrieved.");
			return string.Empty;
		}

		public override void ProcessRecordCore(IRecord record)
		{
			IField obj = ((IFieldTuple)record)[propertyBagFieldPosition];
			IUpdateableBucketField val = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
			IField obj2 = ((IFieldTuple)record)[languageFieldPosition];
			IStringField val2 = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
			languageHolder.StringValue = val2.StringValue;
			if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-284632349)))
			{
				bool flag = false;
				if (val != null)
				{
					IField obj3 = ((IBucketField)val)["EnforceDefaultQueryLanguage"];
					IStringField val3 = (IStringField)(object)((obj3 is IStringField) ? obj3 : null);
					if (val3 != null && (string.Equals(val3.StringValue, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(val3.StringValue, "1", StringComparison.OrdinalIgnoreCase)))
					{
						flag = true;
						ULS.SendTraceTag(20321412u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "EnforceDefaultQueryLanguage is set to {1}, skipping Bling detection", new object[1] { val3.StringValue });
					}
				}
				if (!flag)
				{
					string searchTermsWithFallback = GetSearchTermsWithFallback(record);
					languageHolder.StringValue = DetectLanguage(searchTermsWithFallback, val2.StringValue);
				}
			}
			if (val != null)
			{
				IField obj4 = ((IBucketField)val)["WordBreakerLanguage"];
				IUpdateableStringField val4 = (IUpdateableStringField)(object)((obj4 is IUpdateableStringField) ? obj4 : null);
				if (val4 == null)
				{
					val.AddField("WordBreakerLanguage", (IField)(object)StandardFields.GetStandardStringField(languageHolder.StringValue), (ITypeDescriptor)(object)BuiltInTypes.StringType);
				}
				else
				{
					val4.StringValue = languageHolder.StringValue;
				}
			}
			((TransformationBasedProducer<QueryLanguageDetectionOperator>)this).SetNextRecord();
		}
	}

	public QueryLanguageDetectionEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(QueryLanguageDetectionOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryLanguageDetectionProducer(base.QueryPipelineService);
	}
}

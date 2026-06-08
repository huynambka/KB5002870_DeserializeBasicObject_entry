using System;
using System.Collections.Generic;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

internal class DLPQuerySensitiveResultTranslationProducer : TransformationBasedProducer<DLPQuerySensitiveResultTranslationOperator>
{
	private int otherPosition = -1;

	private int partitionIdPosition = -1;

	private int cultureIdPosition = -1;

	private Guid siteSubscriptionId = Guid.Empty;

	protected override void Initialize(TransformationHandler handler)
	{
		cultureIdPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPQuerySensitiveResultTranslationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPQuerySensitiveResultTranslationOperator>)(object)this).Operator.CultureFieldName, true);
		otherPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPQuerySensitiveResultTranslationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPQuerySensitiveResultTranslationOperator>)(object)this).Operator.OtherFieldName, true);
		partitionIdPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPQuerySensitiveResultTranslationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPQuerySensitiveResultTranslationOperator>)(object)this).Operator.PartitionIdFieldName, true);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		siteSubscriptionId = DLPUtilities.GetTenantIdFromRecord(record, partitionIdPosition, true);
		if (siteSubscriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(18748641u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "DLPQuerySensitiveResultTranslationProducer.ProcessRecordCore :: siteSubscriptionId is empty Guid, unexpected and give up!");
			base.SetNextRecord();
			return;
		}
		IField val = ((IFieldTuple)record)[cultureIdPosition];
		string culture;
		if (val == null || !(val.Value is string) || string.IsNullOrEmpty(val.Value as string))
		{
			ULS.SendTraceTag(18409044u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPQuerySensitiveResultTranslationProducer.ProcessRecordCore :: siteSubscriptionId={0}; The Culture field was not in the record or had a null or empty value, or the value is an unexpected type (expected a string).  Resorting to the default culture.", new object[1] { siteSubscriptionId });
			culture = "default";
		}
		else
		{
			culture = val.Value as string;
		}
		IField obj = ((IFieldTuple)record)[otherPosition];
		IUpdateableBucketField val2 = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
		if (val2 != null)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < ((IBucketField)val2).FieldCount; i++)
			{
				string text = ((IBucketField)val2).Name(i);
				if (string.Equals(text, "SensitiveType", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text);
				}
				else if (string.Equals(text, "SensitiveMatchCount", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "SensitiveMatchConfidence", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text);
				}
			}
			if (list.Count > 0)
			{
				PerformTranslation(val2, list, culture, siteSubscriptionId);
			}
		}
		else
		{
			ULS.SendTraceTag(18409045u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPQuerySensitiveResultTranslationProducer.ProcessRecordCore :: siteSubscriptionId={0}; The 'Other' field in the record was null, so we cannot do any data-loss-prevention result-set translation.", new object[1] { siteSubscriptionId });
		}
		base.SetNextRecord();
	}

	private static void PerformTranslation(IUpdateableBucketField bucket, List<string> fieldsToTranslate, string culture, Guid customRuleSetId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["CustomRuleSetId"] = customRuleSetId;
		dictionary["Culture"] = culture;
		foreach (string item in fieldsToTranslate)
		{
			try
			{
				dictionary["FieldName"] = item;
				if (string.Equals(item, "SensitiveType", StringComparison.OrdinalIgnoreCase))
				{
					if (!(((IBucketField)bucket)[item] is IUpdateableListField<string> val))
					{
						ULS.SendTraceTag(18409046u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPQuerySensitiveResultTranslationProducer.ProcessRecordCore :: Found a result entry for the field name (expected to represent the sensitive type list), but its type was not IUpdateableListField<string> or its value was null.  Cannot do any data-loss-prevention result-set translation. [{0}]", new object[1] { DLPUtilities.SerializeLogData(dictionary) });
						continue;
					}
					for (int i = 0; i < ((IListField)val).Count; i++)
					{
						dictionary["Index"] = i;
						if (val[i] == null)
						{
							ULS.SendTraceTag(18409047u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "Rule ID value is null. [{0}] ", new object[1] { DLPUtilities.SerializeLogData(dictionary) });
							continue;
						}
						dictionary["IndexValue"] = val[i];
						ULS.SendTraceTag(18407428u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Start translating field {0} index {1} value {2}", new object[3]
						{
							item,
							i,
							val[i]
						});
						string text = DLPQuerySensitiveResultTranslationOperator.Store.RuleIdToRuleName((customRuleSetId == Guid.Empty) ? ClassificationConstants.OobPackageId : customRuleSetId, val[i], culture);
						if (text == null)
						{
							ULS.SendTraceTag(18409048u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPQuerySensitiveResultTranslationProducer.ProcessRecordCore :: Found a result entry for the field name (expected to represent the sensitive type list), but the value at this index was either null or an invalid rule ID.  Cannot translate this value. [{0}]", new object[1] { DLPUtilities.SerializeLogData(dictionary) });
							continue;
						}
						val[i] = text;
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(18359897u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPQuerySensitiveResultTranslationProducer.ProcessRecordCore :: tenantId={0}, ruleName={1}, culture={2}; Translated the rule name using this locale.", new object[3] { customRuleSetId, text, culture });
						}
					}
				}
				else if (string.Equals(item, "SensitiveMatchCount", StringComparison.OrdinalIgnoreCase) || string.Equals(item, "SensitiveMatchConfidence", StringComparison.OrdinalIgnoreCase))
				{
					IUpdateableListField<long?> val2 = ((IBucketField)bucket)[item] as IUpdateableListField<long?>;
					if (!(((IBucketField)bucket)[item].Value is long?[] array) || val2 == null)
					{
						ULS.SendTraceTag(18409049u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPQuerySensitiveResultTranslationProducer.ProcessRecordCore :: tenantId={0}, fieldName={1}; Found a result entry for the field name, but its value was null or not of type long?[] or the field was not of type IUpdateableListField<long?>.  Cannot do any data-loss-prevention result-set translation. [{2}]", new object[3]
						{
							customRuleSetId,
							item,
							DLPUtilities.SerializeLogData(dictionary)
						});
						continue;
					}
					for (int j = 0; j < array.Length; j++)
					{
						ULS.SendTraceTag(18407431u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Start translating field {0} index {1} value {2}", new object[3]
						{
							item,
							j,
							val2[j]
						});
						ref long? reference = ref array[j];
						reference = array[j] & 0xFFFFFFFFu;
					}
					((IUpdateableField)val2).Value = array;
				}
				else
				{
					ULS.SendTraceTag(18409050u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "Unknown field should not reach here. [{0}]", new object[1] { DLPUtilities.SerializeLogData(dictionary) });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18748643u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "DLPQuerySensitiveResultTranslationProducer.PerformTranslation throw exception. [LogData:{0}, Exception:{1}]", new object[2]
				{
					DLPUtilities.SerializeLogData(dictionary),
					ex
				});
				throw;
			}
		}
	}
}

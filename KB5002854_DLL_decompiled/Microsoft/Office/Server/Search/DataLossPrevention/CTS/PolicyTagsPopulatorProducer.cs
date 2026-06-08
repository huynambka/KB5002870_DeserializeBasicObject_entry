using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

internal class PolicyTagsPopulatorProducer : TransformationBasedProducer<PolicyTagsPopulatorOperator>
{
	private const int listFieldNameMaxLength = 73;

	private const string recordSiteCollectionIdFieldName = "sitecollectionid";

	private const string recordWebIdFieldName = "WebId";

	private int contentBucketPosition = -1;

	private int managedPropertiesPosition = -1;

	private int tenantIdPosition = -1;

	private int docIdPosition = -1;

	internal PolicyTagsPopulatorProducer()
	{
	}

	protected override void Initialize(TransformationHandler handler)
	{
		contentBucketPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).Operator.ContentBucketField, throwOnFailure: true);
		managedPropertiesPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).Operator.ManagedPropertiesField, throwOnFailure: true);
		tenantIdPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).Operator.TenantIdField, throwOnFailure: false);
		docIdPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).Operator.IdField, throwOnFailure: false);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		Guid guid = Guid.Empty;
		if (tenantIdPosition > -1)
		{
			IField val = ((IFieldTuple)record)[tenantIdPosition];
			if (val != null && val.Value is Guid)
			{
				guid = (Guid)val.Value;
			}
		}
		string docId = GetDocId(record);
		IField obj = ((IFieldTuple)record)[contentBucketPosition];
		IBucketField val2 = (IBucketField)(object)((obj is IBucketField) ? obj : null);
		if (val2 == null)
		{
			ULS.SendTraceTag(18409043u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "PolicyTagsPopulatorProducer.ProcessRecordCore :: tenantId={0} docId={1}; No content field in the record or the content was not an IBucketField.", new object[2] { guid, docId });
			base.SetNextRecord();
			return;
		}
		Guid? bucketFieldValue = DLPUtilities.GetBucketFieldValue<Guid?>(val2, ((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).Operator.UniqueIdField);
		if (!bucketFieldValue.HasValue)
		{
			base.SetNextRecord();
			return;
		}
		IField obj2 = val2[((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).Operator.PolicyPropertiesField];
		IStringField val3 = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
		if (val3 == null || string.IsNullOrWhiteSpace(val3.StringValue))
		{
			if (((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).Operator.PolicyPropertiesField.Length > 73)
			{
				IField obj3 = val2[((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).Operator.PolicyPropertiesField.Substring(0, 73)];
				val3 = (IStringField)(object)((obj3 is IStringField) ? obj3 : null);
			}
			if (val3 == null || string.IsNullOrWhiteSpace(val3.StringValue))
			{
				base.SetNextRecord();
				return;
			}
		}
		string scenarioName = string.Format(CultureInfo.InvariantCulture, "DLP.Operator.CTS.PopulatePolicyTags [Correlation:{0}]", new object[1] { ULS.CorrelationGet() });
		uint startTag = TaggingUtilities.ReserveTag(18405594u);
		uint successTag = TaggingUtilities.ReserveTag(18405595u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(18405596u);
		Guid siteSubscriptionID = guid;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, string.Empty, siteSubscriptionID, null, null, (SPLogType)1);
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		dictionary["SiteSubscriptionId"] = guid;
		dictionary["UniqueId"] = bucketFieldValue.Value;
		dictionary["DocId"] = docId;
		Guid? recordFieldValue = DLPUtilities.GetRecordFieldValue<Guid?>(record, ((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).InputProperties.RecordSetType.RecordType, "sitecollectionid");
		if (recordFieldValue.HasValue)
		{
			dictionary["SiteId"] = recordFieldValue.Value;
		}
		Guid? recordFieldValue2 = DLPUtilities.GetRecordFieldValue<Guid?>(record, ((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).InputProperties.RecordSetType.RecordType, "WebId");
		if (recordFieldValue2.HasValue)
		{
			dictionary["WebId"] = recordFieldValue2.Value;
		}
		dictionary["BaseField"] = val3.StringValue;
		ComplianceItemProperties complianceItemProperties = null;
		try
		{
			complianceItemProperties = ComplianceItemProperties.Deserialize(val3.StringValue);
			if (complianceItemProperties.Rules == null || complianceItemProperties.Rules.Count == 0)
			{
				base.SetNextRecord();
				DLPUtilities.LogExpectedFailure(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18405598u), "No operation.", dictionary);
				return;
			}
		}
		catch (SerializationException ex)
		{
			ULS.SendTraceTag(20067200u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "PolicyTagsPopulatorProducer: [{0}] got exception: {1}", new object[2]
			{
				DLPUtilities.SerializeLogData(dictionary),
				ex
			});
			base.SetNextRecord();
			DLPUtilities.LogUnexpectedFailure(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18405599u), "Unable to deserialize the policy properties field.", dictionary);
			return;
		}
		dictionary["ComplianceItemId"] = complianceItemProperties.UniqueId;
		if (!Guid.TryParse(complianceItemProperties.UniqueId, out var result))
		{
			base.SetNextRecord();
			DLPUtilities.LogUnexpectedFailure(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18405600u), "The value of the uniqueId field of the policy properties is invalid.", dictionary);
			return;
		}
		if (bucketFieldValue.Value != result)
		{
			base.SetNextRecord();
			DLPUtilities.LogUnexpectedFailure(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18405601u), "Mismatch between the item being crawled and the policy properties uniqueId.", dictionary);
			return;
		}
		IField obj4 = ((IFieldTuple)record)[managedPropertiesPosition];
		IUpdateableBucketField val4 = (IUpdateableBucketField)(object)((obj4 is IUpdateableBucketField) ? obj4 : null);
		if (val4 == null)
		{
			base.SetNextRecord();
			DLPUtilities.LogUnexpectedFailure(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18405602u), "Cannot find managed properties field.", dictionary);
			return;
		}
		IUpdateableListField<long?> val5 = (IUpdateableListField<long?>)(object)((FieldImplDescriptorBase<ListType>)(object)StandardFields.ListDescriptor<long?>((ITypeDescriptor)(object)BuiltInTypes.Int64Type)).CreateField();
		foreach (ComplianceItemRuleInfo value in complianceItemProperties.Rules.Values)
		{
			long? num = RuleHashUtility.ComputeHashFromPolicyTag(value, RuleHashType.Rule);
			val5.Add(num);
			long? num2 = RuleHashUtility.ComputeHashFromPolicyTag(value, RuleHashType.AllActions);
			val5.Add(num2);
			long? num3 = null;
			if (value.Properties != null && value.Properties.ContainsKey("override"))
			{
				num3 = RuleHashUtility.ComputeHashFromPolicyTag(value, RuleHashType.Override);
				val5.Add(num3);
			}
			ULS.SendTraceTag(18720032u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "PolicyTagsPopulatorProducer: generated policy tags for document {0} rule {1}. [TagForRule:{2}, TagForAllActions:{3}, TagForOverride:{4}]", new object[5]
			{
				bucketFieldValue.Value,
				value.RuleId.ToString("D"),
				num.HasValue ? num.Value.ToString(CultureInfo.InvariantCulture) : "NoValue",
				num2.HasValue ? num2.Value.ToString(CultureInfo.InvariantCulture) : "NoValue",
				num3.HasValue ? num3.Value.ToString(CultureInfo.InvariantCulture) : "NoValue"
			});
		}
		val4.SetImmutableField(((RecordProducerBase<PolicyTagsPopulatorOperator>)(object)this).Operator.PolicyTagsProperty, (IField)(object)val5, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type));
		base.SetNextRecord();
		sPReliabilityMonitor.Success();
	}

	private string GetDocId(IRecord record)
	{
		string text = null;
		if (docIdPosition > -1)
		{
			IField val = ((IFieldTuple)record)[docIdPosition];
			if (val != null && val.Value != null)
			{
				text = val.Value.ToString();
			}
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return "unknown";
	}
}

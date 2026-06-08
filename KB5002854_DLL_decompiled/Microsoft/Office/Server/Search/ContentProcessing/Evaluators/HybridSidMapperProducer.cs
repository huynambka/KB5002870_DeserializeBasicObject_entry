using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.ContentProcessing.Hybrid;
using Microsoft.Office.Server.Search.ContentProcessing.Operators;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators;

internal class HybridSidMapperProducer : SingleOutputProducer<HybridSidMapperOperator>
{
	private IUpdateableRecord holder;

	private int bucketFieldPosition;

	private int tenantIdFieldPosition;

	private int isExternalContentFieldPosition;

	private readonly ISidLookupService lookupService;

	private ISidMapper sidMapper;

	public HybridSidMapperProducer(ISidLookupService lookupService)
	{
		this.lookupService = lookupService;
	}

	protected override void Initialize()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		sidMapper = new OnPremSidMapper(((OperatorBase)(object)((RecordProducerBase<HybridSidMapperOperator>)(object)this).Operator).Label, lookupService);
		bucketFieldPosition = ((RecordProducerBase<HybridSidMapperOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<HybridSidMapperOperator>)(object)this).Operator.ContentBucketFieldName);
		tenantIdFieldPosition = ((RecordProducerBase<HybridSidMapperOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<HybridSidMapperOperator>)(object)this).Operator.TenantIdFieldName);
		isExternalContentFieldPosition = ((RecordProducerBase<HybridSidMapperOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<HybridSidMapperOperator>)(object)this).Operator.IsExternalContentFieldName);
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<HybridSidMapperOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<HybridSidMapperOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<HybridSidMapperOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
		ULS.SendTraceTag(17159552u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, (isExternalContentFieldPosition >= 0) ? "{0}: Enabled per document, based on the \"{1}\" field" : "{0}: Disabled for all documents, as input record schema lacks the field \"{1}\"", new object[2]
		{
			((OperatorBase)(object)((RecordProducerBase<HybridSidMapperOperator>)(object)this).Operator).FullLabel,
			((RecordProducerBase<HybridSidMapperOperator>)(object)this).Operator.IsExternalContentFieldName
		});
	}

	public override void ProcessRecord(IRecord record)
	{
		holder.UpdateFrom(record);
		if (IsHybrid(record))
		{
			Guid tenantId = GetTenantId((IRecord)(object)holder);
			IUpdateableField obj = holder[bucketFieldPosition];
			IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			if (tenantId != Guid.Empty && val != null && val.BucketValue != null)
			{
				KeyValuePair<FieldOccurrence, IField> keyValuePair = val.BucketValue.FirstOrDefault((KeyValuePair<FieldOccurrence, IField> field) => field.Key.Name == ((RecordProducerBase<HybridSidMapperOperator>)(object)this).Operator.InputOnPremSidFieldName);
				KeyValuePair<FieldOccurrence, IField> keyValuePair2 = val.BucketValue.FirstOrDefault((KeyValuePair<FieldOccurrence, IField> field) => field.Key.Name == ((RecordProducerBase<HybridSidMapperOperator>)(object)this).Operator.OutputPeopleFieldName);
				if (keyValuePair.Key != null && keyValuePair2.Key != null)
				{
					MapField(tenantId, val, keyValuePair.Key.Position, keyValuePair2.Key.Position);
				}
			}
		}
		holder.Metadata.UpdateFrom(record.Metadata);
		base.SetNextRecord((IRecord)(object)holder);
	}

	private bool IsHybrid(IRecord r)
	{
		if (isExternalContentFieldPosition >= 0 && ((IFieldTuple)r)[isExternalContentFieldPosition] != null)
		{
			IField obj = ((IFieldTuple)r)[isExternalContentFieldPosition];
			IBooleanField val = (IBooleanField)(object)((obj is IBooleanField) ? obj : null);
			if (val != null)
			{
				return val.BooleanValue;
			}
			return false;
		}
		return false;
	}

	private Guid GetTenantId(IRecord r)
	{
		if (tenantIdFieldPosition >= 0 && ((IFieldTuple)r)[tenantIdFieldPosition] != null)
		{
			IField obj = ((IFieldTuple)r)[tenantIdFieldPosition];
			IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
			if (val != null && !((IField)val).IsNull() && val.GuidValue.HasValue)
			{
				return val.GuidValue.Value;
			}
		}
		return Guid.Empty;
	}

	private void MapField(Guid tenantId, IBucketField content, int inputPos, int outputPos)
	{
		IField obj = content[inputPos];
		IBlobField val = (IBlobField)(object)((obj is IBlobField) ? obj : null);
		IField obj2 = content[outputPos];
		IUpdateableStringField val2 = (IUpdateableStringField)(object)((obj2 is IUpdateableStringField) ? obj2 : null);
		if (val != null && val2 != null)
		{
			string text = sidMapper.Map(val.BlobValue, tenantId);
			if (!string.IsNullOrEmpty(text))
			{
				val2.StringValue = text;
			}
		}
	}
}

using System;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping.Location;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.TenantMapping;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

public class TenantIndexSystemMappingQueryProducer : SingleOutputProducer<TenantIndexSystemMappingQueryOperator>
{
	private TenantIndexSystemMapper mapper;

	private readonly TenantIndexSystemMappingQueryOperator op;

	private readonly IRecordSetTypeDescriptor typeDescriptor;

	private readonly ITenantLocationLookup locationLookup;

	private IndexSystemIndexType GetIndexSystemType => op.IndexSystemType;

	internal TenantIndexSystemMappingQueryProducer(TenantIndexSystemMappingQueryOperator op, IRecordSetTypeDescriptor typeDescriptor, ITenantLocationLookup locationLookup)
	{
		this.op = op;
		this.typeDescriptor = typeDescriptor;
		this.locationLookup = locationLookup;
	}

	protected override void Initialize()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		((RecordProducerBase<TenantIndexSystemMappingQueryOperator>)(object)this).Initialize();
		mapper = new TenantIndexSystemMapper(locationLookup, typeDescriptor, ((RecordProducerBase<TenantIndexSystemMappingQueryOperator>)(object)this).OutputType, op.TenantIdField, op.IndexSystemField, (string)null, ((RecordProducerBase<TenantIndexSystemMappingQueryOperator>)(object)this).InputProperties.RecordSetType.RecordType.Count, (int)GetIndexSystemType == 2);
		((RecordProducerBase<TenantIndexSystemMappingQueryOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<TenantIndexSystemMappingQueryOperator>)(object)this).OutputType, (IRecord)(object)mapper.PrimaryRecord);
	}

	private Guid GetCorrelationId(IRecord record)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid result = Guid.Empty;
		if (Fields.IsFieldNameSet(((RecordProducerBase<TenantIndexSystemMappingQueryOperator>)(object)this).Operator.CorrelationIdFieldName))
		{
			Guid? guidValue = ((IGuidField)record[op.CorrelationIdFieldName]).GuidValue;
			if (guidValue.HasValue)
			{
				result = guidValue.Value;
			}
		}
		return result;
	}

	private bool LogCorrelationId(Guid correlationIdToSet)
	{
		bool result = false;
		if (ULS.CorrelationGet() != correlationIdToSet && correlationIdToSet != Guid.Empty)
		{
			ULS.CorrelationStart(correlationIdToSet);
			result = true;
		}
		return result;
	}

	public override void ProcessRecord(IRecord record)
	{
		IRecord nextRecord = mapper.ProcessRecord(record);
		bool flag = LogCorrelationId(GetCorrelationId(record));
		try
		{
			base.SetNextRecord(nextRecord);
		}
		finally
		{
			if (flag)
			{
				ULS.CorrelationEnd();
			}
		}
	}
}

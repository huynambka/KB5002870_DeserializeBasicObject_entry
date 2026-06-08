using System;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal abstract class BasicTermFrequencyProducer<TOperator> : SingleOutputProducer<TOperator> where TOperator : AbstractTermFrequencyOperator<TOperator>
{
	private int inputTenantIdPosition;

	private int inputIndexSystemPosition;

	public IMarsLookupService LookupService { get; private set; }

	public IUpdateableRecord Holder { get; private set; }

	public IUpdateableStringField TermField { get; private set; }

	public IUpdateableInt64Field FrequencyField { get; private set; }

	private IUpdateableGuidField ResultTenantIdField { get; set; }

	private IUpdateableStringField ResultIndexSystemField { get; set; }

	public BasicTermFrequencyProducer(IMarsLookupService lookupService)
	{
		LookupService = lookupService;
	}

	protected override void Initialize()
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		((RecordProducerBase<TOperator>)(object)this).Initialize();
		TOperator val = ((RecordProducerBase<TOperator>)(object)this).Operator;
		IRecordSetTypeDescriptor recordSetType = val.SingleOutput.RecordSetType;
		IRecordTypeDescriptor recordType = ((RecordProducerBase<TOperator>)(object)this).InputProperties.RecordSetType.RecordType;
		Holder = RecordImplDescriptors.StandardImplementation(recordSetType.RecordType).CreateUpdatableRecord();
		IUpdateableRecord holder = Holder;
		TOperator val2 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		IUpdateableField obj = holder[val2.TermFieldName];
		TermField = (IUpdateableStringField)(object)((obj is IUpdateableStringField) ? obj : null);
		IUpdateableRecord holder2 = Holder;
		TOperator val3 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		IUpdateableField obj2 = holder2[val3.FrequencyFieldName];
		FrequencyField = (IUpdateableInt64Field)(object)((obj2 is IUpdateableInt64Field) ? obj2 : null);
		TOperator val4 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		inputTenantIdPosition = recordType.Position(val4.TenantIdFieldName);
		TOperator val5 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		inputIndexSystemPosition = recordType.Position(val5.IndexSystemNameFieldName);
		IRecordTypeDescriptor recordType2 = recordSetType.RecordType;
		TOperator val6 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		int num = recordType2.Position(val6.TenantIdFieldName);
		if (num > -1)
		{
			IUpdateableField obj3 = Holder[num];
			ResultTenantIdField = (IUpdateableGuidField)(object)((obj3 is IUpdateableGuidField) ? obj3 : null);
		}
		IRecordTypeDescriptor recordType3 = recordSetType.RecordType;
		TOperator val7 = ((RecordProducerBase<TOperator>)(object)this).Operator;
		int num2 = recordType3.Position(val7.IndexSystemNameFieldName);
		if (num2 > -1)
		{
			IUpdateableField obj4 = Holder[num2];
			ResultIndexSystemField = (IUpdateableStringField)(object)((obj4 is IUpdateableStringField) ? obj4 : null);
		}
		((RecordProducerBase<TOperator>)(object)this).OutputProperties = new RecordSetProperties(recordSetType, (IRecord)(object)Holder);
	}

	protected void SetOutputRequestFields(Guid? requestTenantId, string requestIndexSystem)
	{
		if (ResultTenantIdField != null)
		{
			ResultTenantIdField.GuidValue = requestTenantId;
		}
		if (ResultIndexSystemField != null)
		{
			ResultIndexSystemField.StringValue = requestIndexSystem;
		}
	}

	protected Guid? RequestTenantId(IRecord source)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (inputTenantIdPosition <= -1)
		{
			return null;
		}
		return ((IGuidField)((IFieldTuple)source)[inputTenantIdPosition]).GuidValue;
	}

	protected string RequestIndexSystem(IRecord source)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return ((IStringField)((IFieldTuple)source)[inputIndexSystemPosition]).StringValue;
	}
}

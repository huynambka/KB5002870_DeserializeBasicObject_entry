using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class ResultTypeFieldsEvaluator : QueryPipelineEvaluatorBase<ResultTypeFieldsOperator>
{
	private sealed class ResultTypeFieldsProducer : QueryPipelineProducerBase<ResultTypeFieldsOperator>
	{
		private int _correlationIdInputFieldPosition;

		private int _parentCorrelationIdInputFieldPosition;

		private int _SourceIdFieldPosition;

		private int _DisableResultTypesFieldPosition;

		private int _selectPropertiesFieldPosition;

		internal ResultTypeFieldsProducer(IQueryPipelineService service)
			: base(service)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200149u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Constructor");
			}
		}

		protected override void Initialize(TransformationHandler handler)
		{
			_selectPropertiesFieldPosition = ((RecordProducerBase<ResultTypeFieldsOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position("SelectProperties");
			_correlationIdInputFieldPosition = ((RecordProducerBase<ResultTypeFieldsOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ResultTypeFieldsOperator>)(object)this).Operator.CorrelationIdFieldName);
			_parentCorrelationIdInputFieldPosition = ((RecordProducerBase<ResultTypeFieldsOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position("ParentCorrelationId");
			_SourceIdFieldPosition = ((RecordProducerBase<ResultTypeFieldsOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ResultTypeFieldsOperator>)(object)this).Operator.SourceIdFieldName);
			_DisableResultTypesFieldPosition = ((RecordProducerBase<ResultTypeFieldsOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ResultTypeFieldsOperator>)(object)this).Operator.BypassResultTypesFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			AddExtraFields(record);
			((TransformationBasedProducer<ResultTypeFieldsOperator>)this).SetNextRecord();
		}

		private void AddExtraFields(IRecord record)
		{
			IField obj = ((IFieldTuple)record)[_correlationIdInputFieldPosition];
			IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
			IField obj2 = ((IFieldTuple)record)[_parentCorrelationIdInputFieldPosition];
			IGuidField val2 = (IGuidField)(object)((obj2 is IGuidField) ? obj2 : null);
			IField obj3 = ((IFieldTuple)record)[_SourceIdFieldPosition];
			IGuidField val3 = (IGuidField)(object)((obj3 is IGuidField) ? obj3 : null);
			Guid empty = Guid.Empty;
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			if (_DisableResultTypesFieldPosition >= 0)
			{
				IField obj4 = ((IFieldTuple)record)[_DisableResultTypesFieldPosition];
				IBooleanField val4 = (IBooleanField)(object)((obj4 is IBooleanField) ? obj4 : null);
				if (val4 != null && !((IField)val4).IsNull() && val4.BooleanValue)
				{
					return;
				}
			}
			if (val2 != null)
			{
				guid = val2.GuidValue ?? Guid.Empty;
			}
			if (val != null && !((IField)val).IsNull())
			{
				guid2 = val.GuidValue ?? Guid.Empty;
			}
			empty = ((!(Guid.Empty != guid)) ? guid2 : guid);
			QueryConfiguration queryConfiguration = base.QueryPipelineService.GetQueryConfiguration(empty);
			if (queryConfiguration == null)
			{
				ULS.SendTraceTag(2200151u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Failed to retrieve Query Configuration using Correlation Id = " + empty.ToString() + " (Parent CorrelationId = " + guid.ToString() + ", Correlation Id = " + guid2.ToString() + ")");
				return;
			}
			IList<ResultTypeCalculator> resultTypeCalculators = queryConfiguration.GetResultTypeCalculators(val3.GuidValue ?? Guid.Empty);
			if (resultTypeCalculators == null)
			{
				return;
			}
			if (!(((IFieldTuple)record)[_selectPropertiesFieldPosition] is IUpdateableListField<string> val5) || val5.List == null)
			{
				ULS.SendTraceTag(2368213u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : SelectProperties field is null");
				return;
			}
			HashSet<string> knownFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (ResultTypeCalculator item in resultTypeCalculators)
			{
				IRecordTypeDescriptor compatibleRecDescr = ((ExpressionBaseCompatibleRec<int>)(object)item).CompatibleRecDescr;
				foreach (FieldOccurrence item2 in (IEnumerable<FieldOccurrence>)compatibleRecDescr)
				{
					AddToSelectProperties(val5, knownFields, item2.Name, hashSet);
				}
				if (item.AlwaysSelectFields == null)
				{
					continue;
				}
				foreach (string alwaysSelectField in item.AlwaysSelectFields)
				{
					AddToSelectProperties(val5, knownFields, alwaysSelectField, hashSet);
				}
			}
			if (hashSet.Count > 0)
			{
				queryConfiguration.AlwaysSelectFieldsFromResultTypes = hashSet.ToList();
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2402202u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : SelectProperties with DisplayFields added for optimization");
			}
		}

		private static void AddToSelectProperties(IUpdateableListField<string> selectPropertiesField, HashSet<string> knownFields, string fieldName, HashSet<string> alwaysSelectFieldsFromResultTypes)
		{
			if (knownFields.Contains(fieldName))
			{
				return;
			}
			knownFields.Add(fieldName);
			bool flag = false;
			foreach (string item in selectPropertiesField.List)
			{
				if (string.Compare(item, fieldName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				selectPropertiesField.Add(fieldName);
				alwaysSelectFieldsFromResultTypes?.Add(fieldName);
			}
		}
	}

	private static string componentName = typeof(ResultTypeFieldsEvaluator).FullName;

	internal ResultTypeFieldsEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(ResultTypeFieldsOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ResultTypeFieldsProducer(base.QueryPipelineService);
	}
}

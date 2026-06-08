using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class AcronymDefinitionQueryModifierEvaluator : QueryPipelineEvaluatorBase<AcronymDefinitionQueryModifierOperator>
{
	private sealed class AcronymDefinitionQueryModifierProducer : QueryPipelineProducerBase<AcronymDefinitionQueryModifierOperator>
	{
		internal const int CandidateRowsCount = 50;

		private IUpdateableRecord holder;

		private int[] fieldMap;

		private int queryFieldPosition;

		private int rowLimitFieldPosition;

		private int selectPropertiesFieldPosition;

		internal AcronymDefinitionQueryModifierProducer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).OutputType.RecordType);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			fieldMap = new int[((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).InputProperties.RecordSetType.RecordType.Count];
			for (int i = 0; i < fieldMap.Length; i++)
			{
				fieldMap[i] = ((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).InputProperties.RecordSetType.RecordType.Name(i));
			}
			queryFieldPosition = ((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.QueryFieldName);
			rowLimitFieldPosition = ((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.RowLimitFieldName);
			selectPropertiesFieldPosition = ((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).OutputType.RecordType.Position(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.SelectPropertiesFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			Records.UpdateFrom(holder, record, fieldMap);
			ModifyQuery(holder);
			((SingleOutputProducer<AcronymDefinitionQueryModifierOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
		}

		private void ModifyQuery(IUpdateableRecord record)
		{
			if (record == null || queryFieldPosition == -1 || rowLimitFieldPosition == -1 || selectPropertiesFieldPosition == -1)
			{
				return;
			}
			IUpdateableField obj = holder[queryFieldPosition];
			IUpdateableStringField val = (IUpdateableStringField)(object)((obj is IUpdateableStringField) ? obj : null);
			IUpdateableField obj2 = holder[rowLimitFieldPosition];
			IUpdateableInt32Field val2 = (IUpdateableInt32Field)(object)((obj2 is IUpdateableInt32Field) ? obj2 : null);
			IUpdateableListField<string> val3 = holder[selectPropertiesFieldPosition] as IUpdateableListField<string>;
			if (val == null || string.IsNullOrEmpty(val.StringValue))
			{
				return;
			}
			string text = val.StringValue.Trim().Trim('"');
			if (text.Contains('"'))
			{
				val.StringValue = "";
				return;
			}
			if (!string.IsNullOrEmpty(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymPropertyName) && !string.IsNullOrEmpty(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionPropertyName))
			{
				text = string.Format("{1}:\"{0}\" OR {2}:\"{0}\"", text, ((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymPropertyName, ((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionPropertyName);
			}
			else if (!string.IsNullOrEmpty(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymPropertyName))
			{
				text = string.Format("{1}:\"{0}\"", text, ((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymPropertyName);
			}
			else
			{
				if (string.IsNullOrEmpty(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionPropertyName))
				{
					val.StringValue = "";
					return;
				}
				text = string.Format("{1}:\"{0}\"", text, ((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionPropertyName);
			}
			val.StringValue = text;
			if (val2 == null)
			{
				return;
			}
			val2.Int32Value = 50;
			IList<string> list = val3.List;
			if (list != null)
			{
				if (!string.IsNullOrEmpty(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymPropertyName) && !list.Contains(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymPropertyName, StringComparer.InvariantCultureIgnoreCase))
				{
					list.Add(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymPropertyName);
				}
				if (!string.IsNullOrEmpty(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymExpansionPropertyName) && !list.Contains(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymExpansionPropertyName, StringComparer.InvariantCultureIgnoreCase))
				{
					list.Add(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.AcronymExpansionPropertyName);
				}
				if (!string.IsNullOrEmpty(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionPropertyName) && !list.Contains(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionPropertyName, StringComparer.InvariantCultureIgnoreCase))
				{
					list.Add(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionPropertyName);
				}
				if (!string.IsNullOrEmpty(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionContentPropertyName) && !list.Contains(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionContentPropertyName, StringComparer.InvariantCultureIgnoreCase))
				{
					list.Add(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.DefinitionContentPropertyName);
				}
				if (!string.IsNullOrEmpty(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.PathPropertyName) && !list.Contains(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.PathPropertyName, StringComparer.InvariantCultureIgnoreCase))
				{
					list.Add(((RecordProducerBase<AcronymDefinitionQueryModifierOperator>)(object)this).Operator.PathPropertyName);
				}
				val3.List = list;
			}
		}
	}

	internal AcronymDefinitionQueryModifierEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(AcronymDefinitionQueryModifierOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new AcronymDefinitionQueryModifierProducer(base.QueryPipelineService);
	}
}

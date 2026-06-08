using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class QueryTreeModifierEvaluator : ProducerEvaluator<QueryTreeModifierOperator>
{
	private sealed class QueryTreeModifierProducer : SingleOutputProducer<QueryTreeModifierOperator>
	{
		private readonly IRecordSetTypeDescriptor type;

		private IUpdateableRecord holder;

		private readonly QueryTreeModifierOperator op;

		private IUpdateableTreeNodeField treeNodeField;

		private readonly IEvaluationContext context;

		public QueryTreeModifierProducer(QueryTreeModifierOperator op, IRecordSetTypeDescriptor inputType, IEvaluationContext context)
		{
			type = inputType;
			this.op = op;
			this.context = context;
		}

		protected override void Initialize()
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected O, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected O, but got Unknown
			((RecordProducerBase<QueryTreeModifierOperator>)(object)this).Initialize();
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<QueryTreeModifierOperator>)(object)this).OutputType.RecordType);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<QueryTreeModifierOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<QueryTreeModifierOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			int num = type.RecordType.Position(op.InputField);
			treeNodeField = (IUpdateableTreeNodeField)holder[num];
		}

		public override void ProcessRecord(IRecord r)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			holder.UpdateFrom(r, r.Descriptor.Count);
			if (treeNodeField != null)
			{
				treeNodeField.UpdateTreeNode(op.QueryModificationMode, op.AnnotationName, new string[1] { op.AttributeName });
			}
			base.SetNextRecord((IRecord)(object)holder);
		}
	}

	private static readonly string ComponentName = typeof(QueryTreeModifierEvaluator).FullName;

	protected override IRecordProducer GetProducer(QueryTreeModifierOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryTreeModifierProducer(op, type, context);
	}
}

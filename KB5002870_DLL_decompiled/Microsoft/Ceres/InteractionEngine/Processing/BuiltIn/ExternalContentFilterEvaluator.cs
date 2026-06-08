using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class ExternalContentFilterEvaluator : ProducerEvaluator<ExternalContentFilterOperator>
{
	private sealed class ExternalContentFilterProducer : TransformationBasedProducer<ExternalContentFilterOperator>
	{
		private int queryPosition = -1;

		private int propertiesPosition = -1;

		private int extenalContentPosition = -1;

		private IUpdateableTreeNodeField queryHolder;

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			queryPosition = ((RecordProducerBase<ExternalContentFilterOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ExternalContentFilterOperator>)(object)this).Operator.QueryTreeFieldName);
			queryHolder = (IUpdateableTreeNodeField)handler.GetHolderFor(((RecordProducerBase<ExternalContentFilterOperator>)(object)this).Operator.QueryTreeFieldName);
			if (((RecordProducerBase<ExternalContentFilterOperator>)(object)this).Operator.PropertiesFieldName != null)
			{
				propertiesPosition = ((RecordProducerBase<ExternalContentFilterOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<ExternalContentFilterOperator>)(object)this).Operator.PropertiesFieldName);
			}
			else
			{
				extenalContentPosition = ((RecordProducerBase<ExternalContentFilterOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position("IncludeExternalContent");
			}
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Expected O, but got Unknown
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Expected O, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected O, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Expected O, but got Unknown
			bool flag = true;
			if (propertiesPosition >= 0)
			{
				IBucketField val = (IBucketField)((IFieldTuple)record)[propertiesPosition];
				int num = val.Position("IncludeExternalContent");
				if (num >= 0)
				{
					IField obj = val[num];
					IBooleanField val2 = (IBooleanField)(object)((obj is IBooleanField) ? obj : null);
					if (val2 != null)
					{
						flag = !val2.BooleanValue;
					}
					else
					{
						IField obj2 = val[num];
						IStringField val3 = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
						if (val3 != null && bool.TryParse(val3.StringValue, out var result))
						{
							flag = !result;
						}
					}
				}
			}
			else
			{
				flag = !((IBooleanField)((IFieldTuple)record)[extenalContentPosition]).BooleanValue;
			}
			TreeNode treeNode = ((ITreeNodeField)((IFieldTuple)record)[queryPosition]).TreeNode;
			if (flag && treeNode != null)
			{
				AndNotNode val4 = new AndNotNode();
				((OrderedGroupNode)val4).PrimaryNode = treeNode;
				AndNotNode val5 = val4;
				FilterNode val6 = new FilterNode();
				ScopeNode val7 = new ScopeNode("contentclass");
				((UnaryNode)val7).Node = (TreeNode)new TokenNode("externallink");
				((UnaryNode)val6).Node = (TreeNode)(object)val7;
				((OrderedGroupNode)val5).AddSecondaryNode((TreeNode)(object)val6);
				queryHolder.TreeNode = (TreeNode)(object)val5;
			}
			else
			{
				queryHolder.TreeNode = treeNode;
			}
			base.SetNextRecord();
		}
	}

	protected override IRecordProducer GetProducer(ExternalContentFilterOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ExternalContentFilterProducer();
	}
}

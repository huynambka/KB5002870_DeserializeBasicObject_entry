using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class PrefixQueryRewriteProducer : TransformationBasedProducer<PrefixQueryRewriteOperator>
{
	private int queryTreePosition;

	private int sortSpecPosition;

	protected override void Initialize(TransformationHandler handler)
	{
		queryTreePosition = ((RecordProducerBase<PrefixQueryRewriteOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<PrefixQueryRewriteOperator>)(object)this).Operator.QueryTreeFieldName);
		sortSpecPosition = ((RecordProducerBase<PrefixQueryRewriteOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<PrefixQueryRewriteOperator>)(object)this).Operator.SortSpecFieldName);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)(-1385559069)))
		{
			string stringValue = ((IStringField)((IFieldTuple)record)[sortSpecPosition]).StringValue;
			if (!string.IsNullOrEmpty(stringValue) && stringValue.Contains("rank"))
			{
				ITreeNodeField val = (ITreeNodeField)((IFieldTuple)record)[queryTreePosition];
				if (val != null && val.TreeNode != null)
				{
					PrefixQueryRewriteHelper.Rewrite(val.TreeNode);
					ULS.SendTraceTag(8761692u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "PrefixQueryRewrite: Query after rewrite: <name>{0}</name>", new object[1] { val.TreeNode });
				}
			}
		}
		base.SetNextRecord();
	}
}

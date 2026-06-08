using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.IndexTokenizer;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.Tokenizer;

internal class QueryIndexTokenizerEvaluator : ProducerEvaluator<QueryIndexTokenizerOperator>
{
	private sealed class QueryIndexTokenizerProducer : ScopeIteratorProducerBase<QueryIndexTokenizerOperator>
	{
		private IndexTokenizer indexTokenizer;

		internal QueryIndexTokenizerProducer(IEvaluationContext context)
			: base(context, processScopesForFullTextIndexes: true)
		{
		}

		protected override void Initialize()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			base.Initialize();
			indexTokenizer = new IndexTokenizer();
		}

		protected override void ProcessRecordInStandaloneMode()
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			if (holder[queryTreeFieldPosition] is TreeNodeField { TreeNode: not null } treeNodeField)
			{
				indexTokenizer.TokenizeQuery(treeNodeField, ((RecordProducerBase<QueryIndexTokenizerOperator>)(object)this).Operator.NormalizationType, ((RecordProducerBase<QueryIndexTokenizerOperator>)(object)this).Operator.ProcessScopes);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2220034u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": ProcessRecordInStandaloneMode - NormalizationType: {0}, ProcessScopes: {1}", new object[2]
					{
						((RecordProducerBase<QueryIndexTokenizerOperator>)(object)this).Operator.NormalizationType,
						((RecordProducerBase<QueryIndexTokenizerOperator>)(object)this).Operator.ProcessScopes
					});
				}
			}
		}

		protected override void ProcessRecordInScopeIterationMode()
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			if (((RecordProducerBase<QueryIndexTokenizerOperator>)(object)this).Operator.ProcessScopes)
			{
				base.ProcessRecordInScopeIterationMode();
			}
			if (holder[queryTreeFieldPosition] is TreeNodeField { TreeNode: not null } treeNodeField)
			{
				indexTokenizer.TokenizeQuery(treeNodeField, ((RecordProducerBase<QueryIndexTokenizerOperator>)(object)this).Operator.NormalizationType, false);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2220036u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": ProcessRecordInScopeIterationMode - NormalizationType: {0}, ProcessScopes: {1}", new object[2]
					{
						((RecordProducerBase<QueryIndexTokenizerOperator>)(object)this).Operator.NormalizationType,
						false
					});
				}
			}
		}

		protected override TreeNode ProcessScopeSubQueryTree(TreeNode scopeSubQueryTree)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return indexTokenizer.TokenizeQuery(scopeSubQueryTree, ((RecordProducerBase<QueryIndexTokenizerOperator>)(object)this).Operator.NormalizationType, ((RecordProducerBase<QueryIndexTokenizerOperator>)(object)this).Operator.ProcessScopes);
		}
	}

	private static readonly string ComponentName = typeof(QueryIndexTokenizerEvaluator).FullName;

	protected override IRecordProducer GetProducer(QueryIndexTokenizerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryIndexTokenizerProducer(context);
	}
}

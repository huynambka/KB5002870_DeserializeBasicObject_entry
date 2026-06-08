using Microsoft.Ceres.ContentEngine.Services.FlowService;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Services.ProcessingEngine;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public class ContextTransformationEvaluatorBinder : AbstractEvaluatorBinder
{
	internal IFlowService FlowService { get; set; }

	internal IProcessingEngine ProcessingEngine { get; set; }

	public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
	{
		if (op is SecurityPreFilterOperator)
		{
			return (Evaluator)(object)new SecurityPreFilterEvaluator();
		}
		if (op is DrillDownOperator)
		{
			return (Evaluator)(object)new DrillDownEvaluator();
		}
		if (op is QueryRewriteOperator)
		{
			return (Evaluator)(object)new QueryRewriteEvaluator();
		}
		if (op is PrefixQueryRewriteOperator)
		{
			return (Evaluator)(object)new PrefixQueryRewriteEvaluator();
		}
		if (op is SearchTermExpansionOperator)
		{
			return (Evaluator)(object)new SearchTermExpansionEvaluator();
		}
		if (op is RefinementIntervalSplitOperator)
		{
			return (Evaluator)(object)new RefinementIntervalSplitEvaluator();
		}
		if (op is RefinementIntervalMergeOperator)
		{
			return (Evaluator)(object)new RefinementIntervalMergeEvaluator();
		}
		if (op is QueryScopeNormalizerOperator)
		{
			return (Evaluator)(object)new QueryScopeNormalizerEvaluator();
		}
		if (op is QueryParameterNormalizerOperator)
		{
			return (Evaluator)(object)new QueryParameterNormalizerEvaluator();
		}
		if (op is ExternalContentFilterOperator)
		{
			return (Evaluator)(object)new ExternalContentFilterEvaluator();
		}
		if (op is SearchResultCollectorOperator)
		{
			return (Evaluator)(object)new SearchResultCollectorEvaluator();
		}
		if (op is PropertyQueryTreeCreatorOperator)
		{
			return (Evaluator)(object)new PropertyQueryTreeCreatorEvaluator();
		}
		return null;
	}

	protected override void AddBoundOperators()
	{
		((AbstractEvaluatorBinder)this).Add(typeof(SecurityPreFilterOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DrillDownOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryRewriteOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PrefixQueryRewriteOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SearchTermExpansionOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryScopeNormalizerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(QueryParameterNormalizerOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(RefinementIntervalSplitOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(RefinementIntervalMergeOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ExternalContentFilterOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SearchResultCollectorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PropertyQueryTreeCreatorOperator));
	}
}

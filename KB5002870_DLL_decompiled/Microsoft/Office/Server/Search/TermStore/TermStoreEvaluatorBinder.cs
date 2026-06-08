using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Office.Server.Search.TermStore.Operators;
using Microsoft.Office.Server.Search.TermStore.Processing;

namespace Microsoft.Office.Server.Search.TermStore;

internal sealed class TermStoreEvaluatorBinder : AbstractEvaluatorBinder
{
	public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
	{
		if (op is TermStoreLookupOperator)
		{
			return (Evaluator)(object)new TermStoreLookupEvaluator();
		}
		if (op is TaxonomyDictionarySizeDBWriterOperator)
		{
			return (Evaluator)(object)new TaxonomyDictionarySizeDBWriterEvaluator();
		}
		return null;
	}

	protected override void AddBoundOperators()
	{
		((AbstractEvaluatorBinder)this).Add(typeof(TermStoreLookupOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(TaxonomyDictionarySizeDBWriterOperator));
	}
}

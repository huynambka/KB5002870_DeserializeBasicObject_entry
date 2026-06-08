using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Office.Server.Search.Query.Ims.Security;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

public class EvaluatorBinder : AbstractEvaluatorBinder
{
	public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
	{
		if (op is AlternateAccessMapperOperator)
		{
			return (Evaluator)(object)new AlternateAccessMapperEvaluator();
		}
		if (op is URLNormalizationOperator)
		{
			return (Evaluator)(object)new URLNormalizationEvaluator();
		}
		if (op is RecommendationQueryPropertyOperator)
		{
			return (Evaluator)(object)new RecommendationQueryPropertyEvaluator();
		}
		if (op is Operator)
		{
			return (Evaluator)(object)new Evaluator();
		}
		if (op is ResultTableCollectionGeneratorOperator)
		{
			return (Evaluator)(object)new ResultTableCollectionGeneratorEvaluator();
		}
		if (op is ScopeFilterAdderOperator)
		{
			return (Evaluator)(object)new ScopeFilterAdderEvaluator();
		}
		if (op is DomainPolicyPreFilterOperator)
		{
			return (Evaluator)(object)new DomainPolicyPreFilterEvaluator();
		}
		if (op is DenyGuestPolicyPreFilterOperator)
		{
			return (Evaluator)(object)new DenyGuestPolicyPreFilterEvaluator();
		}
		if (op is PeopleSearchPreFilterOperator)
		{
			return (Evaluator)(object)new PeopleSearchPreFilterEvaluator();
		}
		if (op is SecurityTrimmerPostOperator)
		{
			return (Evaluator)(object)new SecurityTrimmerPostEvaluator();
		}
		if (op is SecurityTrimmerPreOperator)
		{
			return (Evaluator)(object)new SecurityTrimmerPreEvaluator();
		}
		if (op is SecurityTrimmerReduceOperator)
		{
			return (Evaluator)(object)new SecurityTrimmerReduceEvaluator();
		}
		if (op is RefinerObfuscatorOperator)
		{
			return (Evaluator)(object)new RefinerObfuscatorEvaluator();
		}
		if (op is SecondLevelColleaguesQueryPropertyOperator)
		{
			return (Evaluator)(object)new SecondLevelColleaguesQueryPropertyEvaluator();
		}
		return null;
	}

	protected override void AddBoundOperators()
	{
		((AbstractEvaluatorBinder)this).Add(typeof(AlternateAccessMapperOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(URLNormalizationOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(RecommendationQueryPropertyOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(Operator));
		((AbstractEvaluatorBinder)this).Add(typeof(ResultTableCollectionGeneratorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(ScopeFilterAdderOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DomainPolicyPreFilterOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(DenyGuestPolicyPreFilterOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(PeopleSearchPreFilterOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SecurityTrimmerPostOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SecurityTrimmerPreOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SecurityTrimmerReduceOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(RefinerObfuscatorOperator));
		((AbstractEvaluatorBinder)this).Add(typeof(SecondLevelColleaguesQueryPropertyOperator));
	}
}

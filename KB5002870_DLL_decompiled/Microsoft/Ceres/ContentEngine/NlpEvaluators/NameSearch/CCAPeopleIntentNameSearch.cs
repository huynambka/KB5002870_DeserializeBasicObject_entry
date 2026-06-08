using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

public sealed class CCAPeopleIntentNameSearch : CCANameSearch
{
	public override CCANameSearchType CCANameSearchType => (CCANameSearchType)2;

	public override CCAPostProcessingType CCAPostProcessing => CCAPostProcessingType.Restrictive;

	public CCAPeopleIntentNameSearch(IEvaluationService service, IOperatorDecorator decorator)
		: base(service, decorator)
	{
	}
}

using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

public sealed class CCAPeopleCoreNameSearch : CCANameSearch
{
	public override CCANameSearchType CCANameSearchType => (CCANameSearchType)1;

	public override CCAPostProcessingType CCAPostProcessing => CCAPostProcessingType.Generic;

	public CCAPeopleCoreNameSearch(IEvaluationService service, IOperatorDecorator decorator)
		: base(service, decorator)
	{
	}
}

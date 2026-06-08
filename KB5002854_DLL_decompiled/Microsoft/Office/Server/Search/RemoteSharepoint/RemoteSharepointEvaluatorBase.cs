using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Office.Server.Search.RemoteSharepoint;

internal abstract class RemoteSharepointEvaluatorBase<TOperator> : ProducerEvaluator<TOperator> where TOperator : OperatorBase
{
	protected IRemoteSharepointService RemoteSharepointService { get; private set; }

	internal RemoteSharepointEvaluatorBase(IRemoteSharepointService service)
	{
		RemoteSharepointService = service;
	}
}

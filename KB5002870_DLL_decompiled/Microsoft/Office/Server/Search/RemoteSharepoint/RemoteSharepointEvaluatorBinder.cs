using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Services;

namespace Microsoft.Office.Server.Search.RemoteSharepoint;

public class RemoteSharepointEvaluatorBinder : AbstractEvaluatorBinder
{
	private readonly IRemoteSharepointService _remoteSharepointService;

	public IEvaluationService EvaluationService { get; set; }

	public RemoteSharepointEvaluatorBinder(IRemoteSharepointService service)
	{
		_remoteSharepointService = service;
	}

	public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
	{
		if (op is RemoteSharepointOperator)
		{
			return (Evaluator)(object)new RemoteSharepointEvaluator(_remoteSharepointService);
		}
		return null;
	}

	protected override void AddBoundOperators()
	{
		((AbstractEvaluatorBinder)this).Add(typeof(RemoteSharepointOperator));
	}
}

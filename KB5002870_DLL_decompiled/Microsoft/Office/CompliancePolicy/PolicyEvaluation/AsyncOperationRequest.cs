using System;
using System.Threading.Tasks;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal sealed class AsyncOperationRequest
{
	public Guid Identifier { get; private set; }

	public Func<PolicyEvaluationContext, Task<object>> GetTaskFunc { get; private set; }

	public AsyncOperationRequest(Guid identifer, Func<PolicyEvaluationContext, Task<object>> getTaskFn)
	{
		ArgumentValidator.ThrowIfNull("identifer", identifer);
		ArgumentValidator.ThrowIfNull("getTaskFn", getTaskFn);
		Identifier = identifer;
		GetTaskFunc = getTaskFn;
	}
}

using Microsoft.PerformancePoint.Common.Calculation;

namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

internal class ScorecardFunctionNodeFactory : IFunctionNodeFactory
{
	public FunctionNode GetFunctionNode(Function sourceFunction, Token sourceToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		return new FunctionNode(sourceFunction, sourceToken);
	}
}

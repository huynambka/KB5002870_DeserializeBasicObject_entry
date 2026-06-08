using Microsoft.PerformancePoint.Common.Calculation;

namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

internal class ScorecardFunction : Function
{
	private bool allowVariableParameters;

	public bool AllowVariableParameters => allowVariableParameters;

	public ScorecardFunction(string name, string regexPattern, int parameterCount, IFunctionNodeFactory nodeFactory, bool ignoreCase)
		: this(name, regexPattern, parameterCount, nodeFactory, ignoreCase, allowVariableParameters: false)
	{
	}

	public ScorecardFunction(string name, string regexPattern, int parameterCount, IFunctionNodeFactory nodeFactory, bool ignoreCase, bool allowVariableParameters)
		: base(name, regexPattern, parameterCount, nodeFactory, ignoreCase)
	{
		this.allowVariableParameters = allowVariableParameters;
	}
}

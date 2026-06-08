using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.StateFunctions;

internal static class MetadataFunctions
{
	[FunctionInfo("Gets the sequence id of the record being processed.")]
	public static long? SequenceId([EvaluatorContextVariable] IEvaluatorExpressionContext context)
	{
		return context?.SequenceId;
	}

	[FunctionInfo("Gets a flow property.")]
	public static string GetFlowProperty([EvaluatorContextVariable] IEvaluatorExpressionContext context, string name)
	{
		return context?.GetProperty(name);
	}

	[FunctionInfo("Gets a flow property.")]
	public static bool? IsFlowPropertySet([EvaluatorContextVariable] IEvaluatorExpressionContext context, string name)
	{
		if (context == null || name == null)
		{
			return null;
		}
		return !string.IsNullOrEmpty(context.GetProperty(name));
	}

	[FunctionInfo("Returns the flow name.")]
	public static string GetFlowName([EvaluatorContextVariable] IEvaluatorExpressionContext context)
	{
		return context?.FlowName;
	}
}

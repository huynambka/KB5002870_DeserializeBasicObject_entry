using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;
using Microsoft.Ceres.Flighting;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class FlightingFunctions
{
	[FunctionInfo("Check whether an experimental Search feature is enabled or not.")]
	public static bool IsFeatureEnabled(string featureId)
	{
		if (string.IsNullOrEmpty(featureId))
		{
			return false;
		}
		return VariantConfigurationCache.IsFeatureEnabled(featureId);
	}

	[FunctionInfo("Check whether an experimental Search feature is enabled or not.")]
	public static bool IsFeatureEnabled(string featureId, string userId)
	{
		if (featureId == null || userId == null)
		{
			return false;
		}
		return VariantConfiguration.IsFeatureEnabled(featureId, userId);
	}
}

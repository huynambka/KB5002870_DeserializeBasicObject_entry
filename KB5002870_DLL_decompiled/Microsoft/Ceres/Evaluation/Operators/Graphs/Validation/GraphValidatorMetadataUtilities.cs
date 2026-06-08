namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

public static class GraphValidatorMetadataUtilities
{
	public static void AttachMetadataToGraph<TMetadata>(this IGraphValidator validator, OperatorGraph graph, TMetadata metadata) where TMetadata : class
	{
		graph.ValidationData.GraphValidatorMetadata[validator.GetType()] = metadata;
	}

	public static bool TryGetMetadataFromGraph<TMetadata>(this IGraphValidator validator, OperatorGraph graph, out TMetadata metadata) where TMetadata : class
	{
		if (!graph.ValidationData.GraphValidatorMetadata.TryGetValue(validator.GetType(), out var value))
		{
			metadata = null;
			return false;
		}
		metadata = value as TMetadata;
		return metadata != null;
	}
}

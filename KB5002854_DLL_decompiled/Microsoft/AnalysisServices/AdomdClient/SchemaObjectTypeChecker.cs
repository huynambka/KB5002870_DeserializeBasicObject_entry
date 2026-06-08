namespace Microsoft.AnalysisServices.AdomdClient;

internal static class SchemaObjectTypeChecker
{
	internal static bool IsValidSchemaObjectType(SchemaObjectType type)
	{
		if (type < SchemaObjectType.ObjectTypeDimension || type > SchemaObjectType.ObjectTypeMiningServiceParameter)
		{
			return type == SchemaObjectType.ObjectTypeNamedSet;
		}
		return true;
	}
}

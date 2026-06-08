namespace Microsoft.AnalysisServices.AdomdClient;

internal enum InternalObjectType
{
	InternalTypeDimension = 1,
	InternalTypeHierarchy = 2,
	InternalTypeLevel = 3,
	InternalTypeMember = 4,
	InternalTypeMeasure = 6,
	InternalTypeKpi = 7,
	InternalTypeMiningModel = 9,
	InternalTypeMiningStructure = 8,
	InternalTypeMiningModelColumn = 10,
	InternalTypeMiningStructureColumn = 11,
	InternalTypeMiningContentNode = 12,
	InternalTypeMiningDistribution = 13,
	InternalTypeMiningService = 14,
	InternalTypeMiningServiceParameter = 15,
	InternalTypeNamedSet = 20,
	InternalTypeLevelProperty = 21,
	InternalTypeMemberProperty = 22,
	InternalTypeCube = 23,
	InternalMaxType = 22
}

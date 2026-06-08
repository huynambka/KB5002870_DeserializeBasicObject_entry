using System.Diagnostics.CodeAnalysis;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue")]
public enum SchemaObjectType
{
	ObjectTypeDimension = 1,
	ObjectTypeHierarchy = 2,
	ObjectTypeLevel = 3,
	ObjectTypeMember = 4,
	ObjectTypeMeasure = 6,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly")]
	ObjectTypeKpi = 7,
	ObjectTypeMiningStructure = 8,
	ObjectTypeMiningModel = 9,
	ObjectTypeMiningModelColumn = 10,
	ObjectTypeMiningStructureColumn = 11,
	ObjectTypeMiningContentNode = 12,
	ObjectTypeMiningDistribution = 13,
	ObjectTypeMiningService = 14,
	ObjectTypeMiningServiceParameter = 15,
	ObjectTypeNamedSet = 20
}

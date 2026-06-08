using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Planning;

internal interface IIndexCellSelector
{
	IndexSystem IndexSystem { get; }

	IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap);

	IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap, bool allowPartialResults, out bool isPartial);

	IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, RequestLoadMap loadMap, params int[] fragments);

	IIndexCellSelection Select(long queryGenerationId, out long selectedGenerationId, string routingId, bool allowPartialResults, out bool isPartial, RequestLoadMap loadMap, params int[] fragments);
}

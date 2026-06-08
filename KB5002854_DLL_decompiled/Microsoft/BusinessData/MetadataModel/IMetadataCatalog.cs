using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.MetadataModel;

public interface IMetadataCatalog
{
	IRuntimeHelper Helper { get; }

	IExecutionContext CurrentExecutionContext { get; }

	IEntity GetEntity(string @namespace, string name);

	ILobSystem GetLobSystem(string name);

	INamedLobSystemDictionary GetLobSystems(string wildcardedName);

	INamespacedEntityDictionaryDictionary GetEntities(string wildcardedName);

	INamedEntityDictionary GetEntities(string @namespace, string wildcardedName);

	IExecutionContext CreateExecutionContext();

	ILoadController GetLoadController();
}

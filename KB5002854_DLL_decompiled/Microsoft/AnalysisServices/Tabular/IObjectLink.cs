using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

internal interface IObjectLink
{
	MetadataObject Owner { get; }

	string PropertyName { get; }

	MetadataObject Object { get; set; }

	ObjectId ObjectId { get; set; }

	LinkType LinkType { get; }

	bool IsResolved { get; }

	ObjectPath Path { get; }

	void ResolveById(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve);

	bool TryResolveByPath();
}

using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;

namespace Microsoft.OData.JsonLight;

internal interface IODataJsonLightReaderResourceState
{
	ODataResource Resource { get; }

	IEdmStructuredType ResourceType { get; }

	IEdmStructuredType ResourceTypeFromMetadata { get; set; }

	IEdmNavigationSource NavigationSource { get; }

	ODataResourceMetadataBuilder MetadataBuilder { get; set; }

	bool AnyPropertyFound { get; set; }

	ODataJsonLightReaderNestedResourceInfo FirstNestedResourceInfo { get; set; }

	PropertyAndAnnotationCollector PropertyAndAnnotationCollector { get; }

	SelectedPropertiesNode SelectedProperties { get; }

	List<string> NavigationPropertiesRead { get; }

	bool ProcessingMissingProjectedNestedResourceInfos { get; set; }
}

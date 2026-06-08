using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.Evaluation;

internal interface IODataResourceMetadataContext
{
	ODataResource Resource { get; }

	IODataResourceTypeContext TypeContext { get; }

	string ActualResourceTypeName { get; }

	ICollection<KeyValuePair<string, object>> KeyProperties { get; }

	IEnumerable<KeyValuePair<string, object>> ETagProperties { get; }

	IEnumerable<IEdmNavigationProperty> SelectedNavigationProperties { get; }

	IDictionary<string, IEdmStructuralProperty> SelectedStreamProperties { get; }

	IEnumerable<IEdmOperation> SelectedBindableOperations { get; }
}

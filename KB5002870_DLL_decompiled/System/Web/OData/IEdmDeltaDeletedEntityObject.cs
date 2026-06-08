using Microsoft.OData;

namespace System.Web.OData;

public interface IEdmDeltaDeletedEntityObject : IEdmChangedObject, IEdmStructuredObject, IEdmObject
{
	string Id { get; set; }

	DeltaDeletedEntryReason Reason { get; set; }
}

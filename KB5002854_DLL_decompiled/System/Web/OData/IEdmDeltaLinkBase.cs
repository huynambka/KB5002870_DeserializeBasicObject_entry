namespace System.Web.OData;

public interface IEdmDeltaLinkBase : IEdmChangedObject, IEdmStructuredObject, IEdmObject
{
	Uri Source { get; set; }

	Uri Target { get; set; }

	string Relationship { get; set; }
}

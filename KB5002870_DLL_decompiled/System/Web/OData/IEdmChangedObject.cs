namespace System.Web.OData;

public interface IEdmChangedObject : IEdmStructuredObject, IEdmObject
{
	EdmDeltaEntityKind DeltaKind { get; }
}

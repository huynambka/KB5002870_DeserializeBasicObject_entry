namespace System.Web.OData;

public interface IEdmStructuredObject : IEdmObject
{
	bool TryGetPropertyValue(string propertyName, out object value);
}

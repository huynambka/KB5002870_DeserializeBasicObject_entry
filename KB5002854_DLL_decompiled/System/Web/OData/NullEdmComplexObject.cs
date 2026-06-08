using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData;

public class NullEdmComplexObject : IEdmComplexObject, IEdmStructuredObject, IEdmObject
{
	private IEdmComplexTypeReference _edmType;

	public NullEdmComplexObject(IEdmComplexTypeReference edmType)
	{
		if (edmType == null)
		{
			throw Error.ArgumentNull("edmType");
		}
		_edmType = edmType;
	}

	public bool TryGetPropertyValue(string propertyName, out object value)
	{
		throw Error.InvalidOperation(SRResources.EdmComplexObjectNullRef, propertyName, ToTraceStringExtensionMethods.ToTraceString((IEdmTypeReference)(object)_edmType));
	}

	public IEdmTypeReference GetEdmType()
	{
		return (IEdmTypeReference)(object)_edmType;
	}
}

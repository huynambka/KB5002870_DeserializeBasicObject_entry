using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmComplexObjectCollection : Collection<IEdmComplexObject>, IEdmObject
{
	private IEdmCollectionTypeReference _edmType;

	public EdmComplexObjectCollection(IEdmCollectionTypeReference edmType)
	{
		Initialize(edmType);
	}

	public EdmComplexObjectCollection(IEdmCollectionTypeReference edmType, IList<IEdmComplexObject> list)
		: base(list)
	{
		Initialize(edmType);
	}

	public IEdmTypeReference GetEdmType()
	{
		return (IEdmTypeReference)(object)_edmType;
	}

	private void Initialize(IEdmCollectionTypeReference edmType)
	{
		if (edmType == null)
		{
			throw Error.ArgumentNull("edmType");
		}
		if (!EdmTypeSemantics.IsComplex(ExtensionMethods.ElementType(edmType)))
		{
			throw Error.Argument("edmType", SRResources.UnexpectedElementType, ToTraceStringExtensionMethods.ToTraceString(ExtensionMethods.ElementType(edmType)), ToTraceStringExtensionMethods.ToTraceString((IEdmTypeReference)(object)edmType), typeof(IEdmComplexType).Name);
		}
		_edmType = edmType;
	}
}

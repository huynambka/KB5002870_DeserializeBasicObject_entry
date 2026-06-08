using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmEntityObjectCollection : Collection<IEdmEntityObject>, IEdmObject
{
	private IEdmCollectionTypeReference _edmType;

	public EdmEntityObjectCollection(IEdmCollectionTypeReference edmType)
	{
		Initialize(edmType);
	}

	public EdmEntityObjectCollection(IEdmCollectionTypeReference edmType, IList<IEdmEntityObject> list)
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
		if (!EdmTypeSemantics.IsEntity(ExtensionMethods.ElementType(edmType)))
		{
			throw Error.Argument("edmType", SRResources.UnexpectedElementType, ToTraceStringExtensionMethods.ToTraceString(ExtensionMethods.ElementType(edmType)), ToTraceStringExtensionMethods.ToTraceString((IEdmTypeReference)(object)edmType), typeof(IEdmEntityType).Name);
		}
		_edmType = edmType;
	}
}

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class EdmEnumObjectCollection : Collection<IEdmEnumObject>, IEdmObject
{
	private IEdmCollectionTypeReference _edmType;

	public EdmEnumObjectCollection(IEdmCollectionTypeReference edmType)
		: this(edmType, Enumerable.Empty<IEdmEnumObject>().ToList())
	{
	}

	public EdmEnumObjectCollection(IEdmCollectionTypeReference edmType, IList<IEdmEnumObject> list)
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
		if (!EdmTypeSemantics.IsEnum(ExtensionMethods.ElementType(edmType)))
		{
			throw Error.Argument("edmType", SRResources.UnexpectedElementType, ToTraceStringExtensionMethods.ToTraceString(ExtensionMethods.ElementType(edmType)), ToTraceStringExtensionMethods.ToTraceString((IEdmTypeReference)(object)edmType), typeof(IEdmEnumType).Name);
		}
		_edmType = edmType;
	}
}

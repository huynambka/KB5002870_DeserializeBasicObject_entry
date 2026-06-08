using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightReaderNestedResourceInfo
{
	private readonly ODataNestedResourceInfo nestedResourceInfo;

	private readonly IEdmProperty nestedProperty;

	private readonly bool hasValue;

	private ODataResourceSet resourceSet;

	private LinkedList<ODataEntityReferenceLink> entityReferenceLinks;

	private IEdmStructuredType nestedResourceType;

	internal ODataNestedResourceInfo NestedResourceInfo => nestedResourceInfo;

	internal IEdmNavigationProperty NavigationProperty
	{
		get
		{
			IEdmProperty obj = nestedProperty;
			return (IEdmNavigationProperty)(object)((obj is IEdmNavigationProperty) ? obj : null);
		}
	}

	internal IEdmStructuralProperty StructuralProperty
	{
		get
		{
			IEdmProperty obj = nestedProperty;
			return (IEdmStructuralProperty)(object)((obj is IEdmStructuralProperty) ? obj : null);
		}
	}

	internal IEdmProperty NestedProperty => nestedProperty;

	internal bool HasValue => hasValue;

	internal ODataResourceSet NestedResourceSet => resourceSet;

	internal IEdmStructuredType NestedResourceType
	{
		get
		{
			if (nestedResourceType == null && nestedProperty != null)
			{
				nestedResourceType = ExtensionMethods.ToStructuredType(nestedProperty.Type);
			}
			return nestedResourceType;
		}
	}

	internal bool HasEntityReferenceLink
	{
		get
		{
			if (entityReferenceLinks != null)
			{
				return entityReferenceLinks.First != null;
			}
			return false;
		}
	}

	private ODataJsonLightReaderNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmProperty nestedProperty, bool isExpanded)
	{
		this.nestedResourceInfo = nestedResourceInfo;
		this.nestedProperty = nestedProperty;
		hasValue = isExpanded;
	}

	private ODataJsonLightReaderNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmStructuredType nestedResourceType, bool isExpanded)
	{
		this.nestedResourceInfo = nestedResourceInfo;
		this.nestedResourceType = nestedResourceType;
		hasValue = isExpanded;
	}

	internal static ODataJsonLightReaderNestedResourceInfo CreateDeferredLinkInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmNavigationProperty navigationProperty)
	{
		return new ODataJsonLightReaderNestedResourceInfo(nestedResourceInfo, (IEdmProperty)(object)navigationProperty, isExpanded: false);
	}

	internal static ODataJsonLightReaderNestedResourceInfo CreateResourceReaderNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmProperty nestedProperty)
	{
		return new ODataJsonLightReaderNestedResourceInfo(nestedResourceInfo, nestedProperty, isExpanded: true);
	}

	internal static ODataJsonLightReaderNestedResourceInfo CreateResourceReaderNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmStructuredType nestedResourceType)
	{
		return new ODataJsonLightReaderNestedResourceInfo(nestedResourceInfo, nestedResourceType, isExpanded: true);
	}

	internal static ODataJsonLightReaderNestedResourceInfo CreateResourceSetReaderNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmProperty nestedProperty, ODataResourceSet resourceSet)
	{
		ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = new ODataJsonLightReaderNestedResourceInfo(nestedResourceInfo, nestedProperty, isExpanded: true);
		oDataJsonLightReaderNestedResourceInfo.resourceSet = resourceSet;
		return oDataJsonLightReaderNestedResourceInfo;
	}

	internal static ODataJsonLightReaderNestedResourceInfo CreateResourceSetReaderNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmStructuredType nestedResourceType, ODataResourceSet resourceSet)
	{
		ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = new ODataJsonLightReaderNestedResourceInfo(nestedResourceInfo, nestedResourceType, isExpanded: true);
		oDataJsonLightReaderNestedResourceInfo.resourceSet = resourceSet;
		return oDataJsonLightReaderNestedResourceInfo;
	}

	internal static ODataJsonLightReaderNestedResourceInfo CreateSingletonEntityReferenceLinkInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmNavigationProperty navigationProperty, ODataEntityReferenceLink entityReferenceLink, bool isExpanded)
	{
		ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = new ODataJsonLightReaderNestedResourceInfo(nestedResourceInfo, (IEdmProperty)(object)navigationProperty, isExpanded);
		if (entityReferenceLink != null)
		{
			oDataJsonLightReaderNestedResourceInfo.entityReferenceLinks = new LinkedList<ODataEntityReferenceLink>();
			oDataJsonLightReaderNestedResourceInfo.entityReferenceLinks.AddFirst(entityReferenceLink);
		}
		return oDataJsonLightReaderNestedResourceInfo;
	}

	internal static ODataJsonLightReaderNestedResourceInfo CreateCollectionEntityReferenceLinksInfo(ODataNestedResourceInfo nestedResourceInfo, IEdmNavigationProperty navigationProperty, LinkedList<ODataEntityReferenceLink> entityReferenceLinks, bool isExpanded)
	{
		ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = new ODataJsonLightReaderNestedResourceInfo(nestedResourceInfo, (IEdmProperty)(object)navigationProperty, isExpanded);
		oDataJsonLightReaderNestedResourceInfo.entityReferenceLinks = entityReferenceLinks;
		return oDataJsonLightReaderNestedResourceInfo;
	}

	internal static ODataJsonLightReaderNestedResourceInfo CreateProjectedNestedResourceInfo(IEdmNavigationProperty navigationProperty)
	{
		ODataNestedResourceInfo oDataNestedResourceInfo = new ODataNestedResourceInfo();
		oDataNestedResourceInfo.Name = ((IEdmNamedElement)navigationProperty).Name;
		oDataNestedResourceInfo.IsCollection = EdmTypeSemantics.IsCollection(((IEdmProperty)navigationProperty).Type);
		ODataNestedResourceInfo oDataNestedResourceInfo2 = oDataNestedResourceInfo;
		return new ODataJsonLightReaderNestedResourceInfo(oDataNestedResourceInfo2, (IEdmProperty)(object)navigationProperty, isExpanded: false);
	}

	internal ODataEntityReferenceLink ReportEntityReferenceLink()
	{
		if (entityReferenceLinks != null && entityReferenceLinks.First != null)
		{
			ODataEntityReferenceLink value = entityReferenceLinks.First.Value;
			entityReferenceLinks.RemoveFirst();
			return value;
		}
		return null;
	}
}

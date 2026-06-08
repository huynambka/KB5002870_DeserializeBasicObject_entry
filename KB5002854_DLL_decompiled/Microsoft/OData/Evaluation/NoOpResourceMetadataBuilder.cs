using System;
using System.Collections.Generic;

namespace Microsoft.OData.Evaluation;

internal sealed class NoOpResourceMetadataBuilder : ODataResourceMetadataBuilder
{
	private readonly ODataResource resource;

	internal NoOpResourceMetadataBuilder(ODataResource resource)
	{
		this.resource = resource;
	}

	internal override Uri GetEditLink()
	{
		return resource.NonComputedEditLink;
	}

	internal override Uri GetReadLink()
	{
		return resource.NonComputedReadLink;
	}

	internal override Uri GetId()
	{
		if (!resource.IsTransient)
		{
			return resource.NonComputedId;
		}
		return null;
	}

	internal override string GetETag()
	{
		return resource.NonComputedETag;
	}

	internal override ODataStreamReferenceValue GetMediaResource()
	{
		return resource.NonComputedMediaResource;
	}

	internal override IEnumerable<ODataProperty> GetProperties(IEnumerable<ODataProperty> nonComputedProperties)
	{
		return nonComputedProperties;
	}

	internal override IEnumerable<ODataAction> GetActions()
	{
		return resource.NonComputedActions;
	}

	internal override IEnumerable<ODataFunction> GetFunctions()
	{
		return resource.NonComputedFunctions;
	}

	internal override Uri GetNavigationLinkUri(string navigationPropertyName, Uri navigationLinkUrl, bool hasNestedResourceInfoUrl)
	{
		return navigationLinkUrl;
	}

	internal override Uri GetAssociationLinkUri(string navigationPropertyName, Uri associationLinkUrl, bool hasAssociationLinkUrl)
	{
		return associationLinkUrl;
	}

	internal override bool TryGetIdForSerialization(out Uri id)
	{
		if (resource.IsTransient)
		{
			id = null;
			return true;
		}
		id = GetId();
		return id != null;
	}
}

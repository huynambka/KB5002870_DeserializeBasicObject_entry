using System;
using System.Collections.Generic;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightEntityReferenceLinkSerializer : ODataJsonLightSerializer
{
	internal ODataJsonLightEntityReferenceLinkSerializer(ODataJsonLightOutputContext jsonLightOutputContext)
		: base(jsonLightOutputContext, initContextUriBuilder: true)
	{
	}

	internal void WriteEntityReferenceLink(ODataEntityReferenceLink link)
	{
		WriteTopLevelPayload(delegate
		{
			WriteEntityReferenceLinkImplementation(link, isTopLevel: true);
		});
	}

	internal void WriteEntityReferenceLinks(ODataEntityReferenceLinks entityReferenceLinks)
	{
		WriteTopLevelPayload(delegate
		{
			WriteEntityReferenceLinksImplementation(entityReferenceLinks);
		});
	}

	private void WriteEntityReferenceLinkImplementation(ODataEntityReferenceLink entityReferenceLink, bool isTopLevel)
	{
		WriterValidationUtils.ValidateEntityReferenceLink(entityReferenceLink);
		base.JsonWriter.StartObjectScope();
		if (isTopLevel)
		{
			WriteContextUriProperty(ODataPayloadKind.EntityReferenceLink);
		}
		base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.id");
		base.JsonWriter.WriteValue(UriToString(entityReferenceLink.Url));
		base.InstanceAnnotationWriter.WriteInstanceAnnotations(entityReferenceLink.InstanceAnnotations);
		base.JsonWriter.EndObjectScope();
	}

	private void WriteEntityReferenceLinksImplementation(ODataEntityReferenceLinks entityReferenceLinks)
	{
		bool flag = false;
		base.JsonWriter.StartObjectScope();
		WriteContextUriProperty(ODataPayloadKind.EntityReferenceLinks);
		if (entityReferenceLinks.Count.HasValue)
		{
			WriteCountAnnotation(entityReferenceLinks.Count.Value);
		}
		if (entityReferenceLinks.NextPageLink != null)
		{
			flag = true;
			WriteNextLinkAnnotation(entityReferenceLinks.NextPageLink);
		}
		base.InstanceAnnotationWriter.WriteInstanceAnnotations(entityReferenceLinks.InstanceAnnotations);
		base.JsonWriter.WriteValuePropertyName();
		base.JsonWriter.StartArrayScope();
		IEnumerable<ODataEntityReferenceLink> links = entityReferenceLinks.Links;
		if (links != null)
		{
			foreach (ODataEntityReferenceLink item in links)
			{
				WriterValidationUtils.ValidateEntityReferenceLinkNotNull(item);
				WriteEntityReferenceLinkImplementation(item, isTopLevel: false);
			}
		}
		base.JsonWriter.EndArrayScope();
		if (!flag && entityReferenceLinks.NextPageLink != null)
		{
			WriteNextLinkAnnotation(entityReferenceLinks.NextPageLink);
		}
		base.JsonWriter.EndObjectScope();
	}

	private void WriteNextLinkAnnotation(Uri nextPageLink)
	{
		base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.nextLink");
		base.JsonWriter.WriteValue(UriToString(nextPageLink));
	}

	private void WriteCountAnnotation(long countValue)
	{
		base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.count");
		base.JsonWriter.WriteValue(countValue);
	}
}

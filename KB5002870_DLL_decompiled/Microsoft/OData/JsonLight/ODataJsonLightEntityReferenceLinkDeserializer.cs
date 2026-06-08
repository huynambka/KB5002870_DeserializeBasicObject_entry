using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightEntityReferenceLinkDeserializer : ODataJsonLightPropertyAndValueDeserializer
{
	internal ODataJsonLightEntityReferenceLinkDeserializer(ODataJsonLightInputContext jsonLightInputContext)
		: base(jsonLightInputContext)
	{
	}

	internal ODataEntityReferenceLinks ReadEntityReferenceLinks()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		ReadPayloadStart(ODataPayloadKind.EntityReferenceLinks, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false);
		ODataEntityReferenceLinks result = ReadEntityReferenceLinksImplementation(propertyAndAnnotationCollector);
		ReadPayloadEnd(isReadingNestedPayload: false);
		return result;
	}

	internal Task<ODataEntityReferenceLinks> ReadEntityReferenceLinksAsync()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		return ReadPayloadStartAsync(ODataPayloadKind.EntityReferenceLinks, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false).FollowOnSuccessWith(delegate
		{
			ODataEntityReferenceLinks result = ReadEntityReferenceLinksImplementation(propertyAndAnnotationCollector);
			ReadPayloadEnd(isReadingNestedPayload: false);
			return result;
		});
	}

	internal ODataEntityReferenceLink ReadEntityReferenceLink()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		ReadPayloadStart(ODataPayloadKind.EntityReferenceLink, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false);
		ODataEntityReferenceLink result = ReadEntityReferenceLinkImplementation(propertyAndAnnotationCollector);
		ReadPayloadEnd(isReadingNestedPayload: false);
		return result;
	}

	internal Task<ODataEntityReferenceLink> ReadEntityReferenceLinkAsync()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = CreatePropertyAndAnnotationCollector();
		return ReadPayloadStartAsync(ODataPayloadKind.EntityReferenceLink, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false).FollowOnSuccessWith(delegate
		{
			ODataEntityReferenceLink result = ReadEntityReferenceLinkImplementation(propertyAndAnnotationCollector);
			ReadPayloadEnd(isReadingNestedPayload: false);
			return result;
		});
	}

	private ODataEntityReferenceLinks ReadEntityReferenceLinksImplementation(PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		ODataEntityReferenceLinks oDataEntityReferenceLinks = new ODataEntityReferenceLinks();
		ReadEntityReferenceLinksAnnotations(oDataEntityReferenceLinks, propertyAndAnnotationCollector, forLinksStart: true);
		base.JsonReader.ReadStartArray();
		List<ODataEntityReferenceLink> list = new List<ODataEntityReferenceLink>();
		PropertyAndAnnotationCollector propertyAndAnnotationCollector2 = base.JsonLightInputContext.CreatePropertyAndAnnotationCollector();
		while (base.JsonReader.NodeType != JsonNodeType.EndArray)
		{
			ODataEntityReferenceLink item = ReadSingleEntityReferenceLink(propertyAndAnnotationCollector2, topLevel: false);
			list.Add(item);
			propertyAndAnnotationCollector2.Reset();
		}
		base.JsonReader.ReadEndArray();
		ReadEntityReferenceLinksAnnotations(oDataEntityReferenceLinks, propertyAndAnnotationCollector, forLinksStart: false);
		base.JsonReader.ReadEndObject();
		oDataEntityReferenceLinks.Links = new ReadOnlyEnumerable<ODataEntityReferenceLink>(list);
		return oDataEntityReferenceLinks;
	}

	private ODataEntityReferenceLink ReadEntityReferenceLinkImplementation(PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		return ReadSingleEntityReferenceLink(propertyAndAnnotationCollector, topLevel: true);
	}

	private void ReadEntityReferenceLinksAnnotations(ODataEntityReferenceLinks links, PropertyAndAnnotationCollector propertyAndAnnotationCollector, bool forLinksStart)
	{
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			Func<string, object> readPropertyAnnotationValue = delegate
			{
				throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_PropertyAnnotationForEntityReferenceLinks);
			};
			bool foundValueProperty = false;
			ProcessProperty(propertyAndAnnotationCollector, readPropertyAnnotationValue, delegate(PropertyParsingResult propertyParseResult, string propertyName)
			{
				switch (propertyParseResult)
				{
				case PropertyParsingResult.ODataInstanceAnnotation:
					if (string.CompareOrdinal("odata.nextLink", propertyName) == 0)
					{
						ReadEntityReferenceLinksNextLinkAnnotationValue(links);
					}
					else
					{
						if (string.CompareOrdinal("odata.count", propertyName) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyName));
						}
						ReadEntityReferenceCountAnnotationValue(links);
					}
					break;
				case PropertyParsingResult.CustomInstanceAnnotation:
				{
					ODataAnnotationNames.ValidateIsCustomAnnotationName(propertyName);
					object objectToConvert = ReadCustomInstanceAnnotationValue(propertyAndAnnotationCollector, propertyName);
					links.InstanceAnnotations.Add(new ODataInstanceAnnotation(propertyName, objectToConvert.ToODataValue()));
					break;
				}
				case PropertyParsingResult.PropertyWithValue:
					if (string.CompareOrdinal("value", propertyName) != 0)
					{
						throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_InvalidEntityReferenceLinksPropertyFound(propertyName, "value"));
					}
					foundValueProperty = true;
					break;
				case PropertyParsingResult.PropertyWithoutValue:
					throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_InvalidPropertyAnnotationInEntityReferenceLinks(propertyName));
				case PropertyParsingResult.MetadataReferenceProperty:
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightEntityReferenceLinkDeserializer_ReadEntityReferenceLinksAnnotations));
				case PropertyParsingResult.EndOfObject:
					break;
				}
			});
			if (foundValueProperty)
			{
				return;
			}
		}
		if (forLinksStart)
		{
			throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_ExpectedEntityReferenceLinksPropertyNotFound("value"));
		}
	}

	private void ReadEntityReferenceLinksNextLinkAnnotationValue(ODataEntityReferenceLinks links)
	{
		Uri nextPageLink = ReadAndValidateAnnotationStringValueAsUri("odata.nextLink");
		links.NextPageLink = nextPageLink;
	}

	private void ReadEntityReferenceCountAnnotationValue(ODataEntityReferenceLinks links)
	{
		links.Count = ReadAndValidateAnnotationAsLongForIeee754Compatible("odata.count");
	}

	private ODataEntityReferenceLink ReadSingleEntityReferenceLink(PropertyAndAnnotationCollector propertyAndAnnotationCollector, bool topLevel)
	{
		if (!topLevel)
		{
			if (base.JsonReader.NodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_EntityReferenceLinkMustBeObjectValue(base.JsonReader.NodeType));
			}
			base.JsonReader.ReadStartObject();
		}
		ODataEntityReferenceLink[] array = new ODataEntityReferenceLink[1];
		ODataEntityReferenceLink[] entityReferenceLink = array;
		Func<string, object> readPropertyAnnotationValue = delegate(string annotationName)
		{
			throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_PropertyAnnotationForEntityReferenceLink(annotationName));
		};
		while (base.JsonReader.NodeType == JsonNodeType.Property)
		{
			ProcessProperty(propertyAndAnnotationCollector, readPropertyAnnotationValue, delegate(PropertyParsingResult propertyParsingResult, string propertyName)
			{
				switch (propertyParsingResult)
				{
				case PropertyParsingResult.ODataInstanceAnnotation:
				{
					if (string.CompareOrdinal("odata.id", propertyName) != 0)
					{
						throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_InvalidPropertyInEntityReferenceLink(propertyName, "odata.id"));
					}
					if (entityReferenceLink[0] != null)
					{
						throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_MultipleUriPropertiesInEntityReferenceLink("odata.id"));
					}
					string text = base.JsonReader.ReadStringValue("odata.id");
					if (text == null)
					{
						throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_EntityReferenceLinkUrlCannotBeNull("odata.id"));
					}
					entityReferenceLink[0] = new ODataEntityReferenceLink
					{
						Url = ProcessUriFromPayload(text)
					};
					ReaderValidationUtils.ValidateEntityReferenceLink(entityReferenceLink[0]);
					break;
				}
				case PropertyParsingResult.CustomInstanceAnnotation:
				{
					if (entityReferenceLink[0] == null)
					{
						throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_MissingEntityReferenceLinkProperty("odata.id"));
					}
					ODataAnnotationNames.ValidateIsCustomAnnotationName(propertyName);
					object objectToConvert = ReadCustomInstanceAnnotationValue(propertyAndAnnotationCollector, propertyName);
					entityReferenceLink[0].InstanceAnnotations.Add(new ODataInstanceAnnotation(propertyName, objectToConvert.ToODataValue()));
					break;
				}
				case PropertyParsingResult.PropertyWithValue:
				case PropertyParsingResult.PropertyWithoutValue:
					throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_InvalidAnnotationInEntityReferenceLink(propertyName));
				case PropertyParsingResult.MetadataReferenceProperty:
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
				default:
					throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightEntityReferenceLinkDeserializer_ReadSingleEntityReferenceLink));
				case PropertyParsingResult.EndOfObject:
					break;
				}
			});
		}
		if (entityReferenceLink[0] == null)
		{
			throw new ODataException(Strings.ODataJsonLightEntityReferenceLinkDeserializer_MissingEntityReferenceLinkProperty("odata.id"));
		}
		base.JsonReader.ReadEndObject();
		return entityReferenceLink[0];
	}
}

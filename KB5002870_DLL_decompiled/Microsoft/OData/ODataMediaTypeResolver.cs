using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData;

public class ODataMediaTypeResolver
{
	private static readonly ODataMediaType ApplicationXmlMediaType = new ODataMediaType("application", "xml");

	private static readonly ODataMediaType ApplicationJsonMediaType = new ODataMediaType("application", "json");

	private static readonly ODataMediaTypeFormat[][] defaultMediaTypes = new ODataMediaTypeFormat[16][]
	{
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[1]
		{
			new ODataMediaTypeFormat(new ODataMediaType("text", "plain"), ODataFormat.RawValue)
		},
		new ODataMediaTypeFormat[1]
		{
			new ODataMediaTypeFormat(new ODataMediaType("application", "octet-stream"), ODataFormat.RawValue)
		},
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[1]
		{
			new ODataMediaTypeFormat(ApplicationXmlMediaType, ODataFormat.Metadata)
		},
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[1]
		{
			new ODataMediaTypeFormat(new ODataMediaType("multipart", "mixed"), ODataFormat.Batch)
		},
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[0],
		new ODataMediaTypeFormat[1]
		{
			new ODataMediaTypeFormat(new ODataMediaType("application", "http"), ODataFormat.RawValue)
		}
	};

	private readonly List<ODataMediaTypeFormat>[] mediaTypesForPayloadKind;

	private static readonly ODataPayloadKind[] JsonPayloadKinds = new ODataPayloadKind[10]
	{
		ODataPayloadKind.ResourceSet,
		ODataPayloadKind.Resource,
		ODataPayloadKind.Property,
		ODataPayloadKind.EntityReferenceLink,
		ODataPayloadKind.EntityReferenceLinks,
		ODataPayloadKind.Collection,
		ODataPayloadKind.ServiceDocument,
		ODataPayloadKind.Error,
		ODataPayloadKind.Parameter,
		ODataPayloadKind.IndividualProperty
	};

	private static readonly ODataMediaTypeResolver MediaTypeResolver = new ODataMediaTypeResolver();

	public ODataMediaTypeResolver()
	{
		mediaTypesForPayloadKind = CloneDefaultMediaTypes();
		AddJsonLightMediaTypes();
	}

	public virtual IEnumerable<ODataMediaTypeFormat> GetMediaTypeFormats(ODataPayloadKind payloadKind)
	{
		return mediaTypesForPayloadKind[(int)payloadKind];
	}

	internal static ODataMediaTypeResolver GetMediaTypeResolver(IServiceProvider container)
	{
		if (container == null)
		{
			return MediaTypeResolver;
		}
		return container.GetRequiredService<ODataMediaTypeResolver>();
	}

	private static List<ODataMediaTypeFormat>[] CloneDefaultMediaTypes()
	{
		ODataMediaTypeFormat[][] array = defaultMediaTypes;
		List<ODataMediaTypeFormat>[] array2 = new List<ODataMediaTypeFormat>[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = new List<ODataMediaTypeFormat>(array[i]);
		}
		return array2;
	}

	private void AddJsonLightMediaTypes()
	{
		var array = new[]
		{
			new
			{
				ParameterName = "odata.metadata",
				Values = new string[3] { "minimal", "full", "none" }
			},
			new
			{
				ParameterName = "odata.streaming",
				Values = new string[2] { "true", "false" }
			},
			new
			{
				ParameterName = "IEEE754Compatible",
				Values = new string[2] { "false", "true" }
			}
		};
		LinkedList<ODataMediaType> linkedList = new LinkedList<ODataMediaType>();
		linkedList.AddFirst(ApplicationJsonMediaType);
		var array2 = array;
		foreach (var anon in array2)
		{
			for (LinkedListNode<ODataMediaType> linkedListNode = linkedList.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				ODataMediaType value = linkedListNode.Value;
				string[] values = anon.Values;
				foreach (string value2 in values)
				{
					List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>(value.Parameters ?? Enumerable.Empty<KeyValuePair<string, string>>());
					list.Add(new KeyValuePair<string, string>(anon.ParameterName, value2));
					List<KeyValuePair<string, string>> parameters = list;
					ODataMediaType value3 = new ODataMediaType(value.Type, value.SubType, parameters);
					linkedList.AddBefore(linkedListNode, value3);
				}
			}
		}
		List<ODataMediaTypeFormat> collection = linkedList.Select((ODataMediaType mediaType) => new ODataMediaTypeFormat(mediaType, ODataFormat.Json)).ToList();
		ODataPayloadKind[] jsonPayloadKinds = JsonPayloadKinds;
		foreach (ODataPayloadKind oDataPayloadKind in jsonPayloadKinds)
		{
			mediaTypesForPayloadKind[(int)oDataPayloadKind].InsertRange(0, collection);
		}
	}
}

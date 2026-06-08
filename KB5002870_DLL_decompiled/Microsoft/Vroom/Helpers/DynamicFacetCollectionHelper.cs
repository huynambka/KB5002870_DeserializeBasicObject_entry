using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Facets;
using Microsoft.Vroom.Models.Serialization;
using Microsoft.Vroom.Wrappers;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace Microsoft.Vroom.Helpers;

internal class DynamicFacetCollectionHelper
{
	private static readonly string PropertyName = "vti_vroom_CustomFacets";

	private static readonly JsonSerializerSettings jsonSerializerSettings;

	private static Dictionary<string, JsonSchema> schemas;

	public static void DeserializeDynamicFacetCollection(ISPListItem item, DynamicFacetCollection collection)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (item.Properties != null && item.Properties.Contains(PropertyName))
		{
			JsonSerializer val = JsonSerializer.Create(jsonSerializerSettings);
			string s = (string)item.Properties[PropertyName];
			using StringReader stringReader = new StringReader(s);
			DynamicFacetCollection val2 = (DynamicFacetCollection)val.Deserialize((TextReader)stringReader, typeof(DynamicFacetCollection));
			collection.AddAll(val2);
		}
	}

	public static void UpdateDynamicFacetCollectionProperty(ISPListItem listItemWrapper, Item item)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		DynamicFacetCollection val = new DynamicFacetCollection();
		DeserializeDynamicFacetCollection(listItemWrapper, val);
		IDictionary<string, object> dynamicProperties = ((VroomObject)item).DynamicProperties;
		MergeDynamicFacetCollections((DynamicFacetCollection)((dynamicProperties is DynamicFacetCollection) ? dynamicProperties : null), val);
		string text = JsonConvert.SerializeObject((object)val, (JsonConverter[])(object)new JsonConverter[1] { (JsonConverter)new DynamicFacetCollectionJsonConverter() });
		JObject val2 = JObject.Parse(text);
		foreach (JProperty item2 in val2.Properties())
		{
			string name = item2.Name;
			JToken value = item2.Value;
			ValidateCustomFacet(name, (JObject)(object)((value is JObject) ? value : null));
		}
		listItemWrapper.Properties[PropertyName] = text;
	}

	private static void MergeDynamicFacetCollections(DynamicFacetCollection source, DynamicFacetCollection destination)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, object> item in source)
		{
			_ = (CustomFacet)item.Value;
			if (!destination.ContainsKey(item.Key))
			{
				destination.Add(item);
			}
			else
			{
				destination[item.Key] = item.Value;
			}
		}
	}

	private static void ValidateCustomFacet(string name, JObject facetObject)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (!schemas.ContainsKey(name) || (((JContainer)facetObject).Count != 0 && !Extensions.IsValid((JToken)(object)facetObject, schemas[name])))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "CustomFacet does not match schema")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(23077859u));
		}
	}

	static DynamicFacetCollectionHelper()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		JsonSerializerSettings val = new JsonSerializerSettings();
		IList<JsonConverter> converters = val.Converters;
		IsoDateTimeConverter val2 = new IsoDateTimeConverter();
		val2.DateTimeFormat = "yyyy-MM-ddTHH:mm:ss.FFFZ";
		val2.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
		converters.Add((JsonConverter)(object)val2);
		IList<JsonConverter> converters2 = val.Converters;
		StringEnumConverter val3 = new StringEnumConverter();
		val3.CamelCaseText = true;
		converters2.Add((JsonConverter)(object)val3);
		val.Converters.Add((JsonConverter)new CustomFacetJsonConverter());
		val.Converters.Add((JsonConverter)new DynamicFacetCollectionJsonConverter());
		val.Formatting = (Formatting)0;
		val.MissingMemberHandling = (MissingMemberHandling)0;
		val.NullValueHandling = (NullValueHandling)1;
		val.TypeNameHandling = (TypeNameHandling)0;
		jsonSerializerSettings = val;
		schemas = new Dictionary<string, JsonSchema>
		{
			{
				"guidedTour_oneDrive",
				JsonSchema.Parse("\r\n                {\r\n                    'title': 'guidedTour_oneDrive',\r\n                    'description': 'Schema for Guided Tour persistence',\r\n                    'type': 'object',\r\n                    'properties': {\r\n                        'c': {\r\n                            'description': 'Whether the user has completed the guided tour or not',\r\n                            'type': 'boolean',\r\n                            'required': true\r\n                        },\r\n                        'v': {\r\n                            'description': 'The number of times the user has viewed the guided tour',\r\n                            'type': 'integer',\r\n                            'required': true\r\n                        },\r\n                        'u': {\r\n                            'description': 'Whether the user has completed the upload task or not',\r\n                            'type': 'boolean',\r\n                            'required': true\r\n                        },\r\n                        'm': {\r\n                            'description': 'Whether the user has completed the mobile task or not',\r\n                            'type': 'boolean',\r\n                            'required': true\r\n                        },\r\n                        's': {\r\n                            'description': 'Whether the user has completed the sync task or not',\r\n                            'type': 'boolean',\r\n                            'required': true\r\n                        },\r\n                        'sh': {\r\n                            'description': 'Whether the user has completed the share task or not',\r\n                            'type': 'boolean',\r\n                            'required': true\r\n                        },\r\n                        'f': {\r\n                            'description': 'Whether the user has completed the final task or not. On ODB this is creating an office file',\r\n                            'type': 'boolean',\r\n                            'required': true\r\n                        }\r\n                    },\r\n                    'additionalProperties': false,\r\n                    'required': true\r\n                }")
			},
			{
				"teachingBubbles_oneDrive",
				JsonSchema.Parse("\r\n                {\r\n                    'title': 'teachingBubbles_oneDrive',\r\n                    'description': 'Schema for teaching bubble persistence',\r\n                    'type': 'object',\r\n                    'patternProperties': {\r\n                        '^[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}$': {\r\n                            'type': 'object',\r\n                            'properties': {\r\n                                'd': {\r\n                                    'description': 'Whether the user has dismissed the teaching bubble or not',\r\n                                    'type': 'boolean',\r\n                                    'required': true\r\n                                },\r\n                                'v': {\r\n                                    'description': 'The number of times the user has viewed the teaching bubble',\r\n                                    'type': 'integer',\r\n                                    'required': true\r\n                                }\r\n                            },\r\n                            'additionalProperties': false\r\n                        }\r\n                    },\r\n                    'additionalProperties': false,\r\n                    'required': true\r\n                }")
			},
			{
				"upsells_oneDrive",
				JsonSchema.Parse("\r\n                {\r\n                    'title': 'upsells_oneDrive',\r\n                    'description': 'Schema for upsell persistence',\r\n                    'type': 'object',\r\n                    'patternProperties': {\r\n                        '^[0-9]+$': {\r\n                            'type': 'object',\r\n                            'properties': {\r\n                                'd': {\r\n                                    'description': 'Whether the user has dismissed the upsell or not',\r\n                                    'type': 'boolean',\r\n                                    'required': true\r\n                                },\r\n                                'v': {\r\n                                    'description': 'The number of times the user has viewed the upsell',\r\n                                    'type': 'integer',\r\n                                    'required': true\r\n                                }\r\n                            },\r\n                            'additionalProperties': false\r\n                        }\r\n                    },\r\n                    'additionalProperties': false,\r\n                    'required': true\r\n                }")
			},
			{
				"hasUserUploadedFRE_oneDrive",
				JsonSchema.Parse("\r\n                {\r\n                    'title': 'hasUserUploadedFRE_oneDrive',\r\n                    'description': 'Schema for user upload metadata during the first run experience persistence',\r\n                    'type': 'object',\r\n                    'properties': {\r\n                        'u': {\r\n                            'description': 'Whether the user has uploaded a file during the FRE or not',\r\n                            'type': 'boolean',\r\n                            'required': true\r\n                        }\r\n                    },\r\n                    'additionalProperties': false,\r\n                    'required': true\r\n                }")
			},
			{
				"optimizelyExperimentMap_oneDrive",
				JsonSchema.Parse("\r\n                {\r\n                    'title': 'optimizelyExperimentMap_oneDrive',\r\n                    'description': 'Schema for the optimizely experiment map to persist which variations a user is in',\r\n                    'type': 'object',\r\n                    'patternProperties': {\r\n                        '^[0-9]+$': {\r\n                            'description': 'The variation ID for the user, where the key is the experiment ID',\r\n                            'type': 'integer'\r\n                        }\r\n                    },\r\n                    'additionalProperties': false,\r\n                    'required': true\r\n                }")
			}
		};
	}
}

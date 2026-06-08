using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.WebPartPages;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent;

internal static class SPClientWebPartPropertiesBuilder
{
	internal class SerializableProperty
	{
		public string name { get; set; }

		public string type { get; set; }

		public string requiresDesignerPermission { get; set; }

		public string defaultValue { get; set; }

		public string webCategory { get; set; }

		public string webDisplayName { get; set; }

		public List<EnumItem> enumItems { get; set; }

		internal SerializableProperty(ClientWebPartProperty property)
		{
			SPClientWebPartElement.ClientWebPartPropertyMetadata propertyMetadata = property.PropertyMetadata;
			name = propertyMetadata.Name;
			type = propertyMetadata.PropertyType.ToString();
			requiresDesignerPermission = propertyMetadata.RequiresDesignerPermission.ToString();
			defaultValue = propertyMetadata.DefaultValue;
			webCategory = propertyMetadata.WebCategory;
			webDisplayName = propertyMetadata.WebDisplayName;
			enumItems = (from entry in propertyMetadata.GetClientPropertyEnumItems()
				select new EnumItem(entry)).ToList();
			if (enumItems.Count == 0)
			{
				enumItems = null;
			}
		}

		internal SerializableProperty()
		{
		}
	}

	internal class EnumItem
	{
		public string webDisplayName { get; private set; }

		public string value { get; private set; }

		internal EnumItem(KeyValuePair<string, string> entry)
		{
			value = entry.Key;
			webDisplayName = entry.Value;
		}
	}

	private const string BooleanPropertyType = "Boolean";

	private const string EnumPropertyType = "Enum";

	private const string IntPropertyType = "Int";

	private const string StringPropertyType = "String";

	internal static string BuildJson(ClientWebPart clientWebPart)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		List<SerializableProperty> list = Build(clientWebPart);
		JsonSerializerSettings val = new JsonSerializerSettings();
		val.NullValueHandling = (NullValueHandling)1;
		return JsonConvert.SerializeObject((object)list, val);
	}

	internal static List<SerializableProperty> Build(ClientWebPart clientWebPart)
	{
		return clientWebPart.Properties.Select((ClientWebPartProperty prop) => new SerializableProperty(prop)).ToList();
	}

	internal static List<SerializableProperty> BuildCommonProperties(ClientWebPart clientWebPart)
	{
		List<SerializableProperty> list = new List<SerializableProperty>();
		list.Add(new SerializableProperty
		{
			name = "autofit",
			type = "Boolean",
			webCategory = SPResource.GetString("ClientWebPart_AppearancePropertiesGroup"),
			webDisplayName = SPResource.GetString("ClientWebPart_AutofitPropertyName")
		});
		list.Add(new SerializableProperty
		{
			name = "width",
			type = "Int",
			webCategory = SPResource.GetString("ClientWebPart_AppearancePropertiesGroup"),
			webDisplayName = SPResource.GetString("ClientWebPart_WidthPropertyName"),
			defaultValue = Convert.ToInt32(clientWebPart.ClientWebPartElement.DefaultWidth.Value).ToString()
		});
		list.Add(new SerializableProperty
		{
			name = "height",
			type = "Int",
			webCategory = SPResource.GetString("ClientWebPart_AppearancePropertiesGroup"),
			webDisplayName = SPResource.GetString("ClientWebPart_HeightPropertyName"),
			defaultValue = Convert.ToInt32(clientWebPart.ClientWebPartElement.DefaultHeight.Value).ToString()
		});
		return list;
	}
}

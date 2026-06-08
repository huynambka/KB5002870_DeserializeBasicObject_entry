using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.WebPartPages;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001095 RID: 4245
	internal static class SPClientWebPartPropertiesBuilder
	{
		// Token: 0x0600AB5B RID: 43867 RVA: 0x0044E8A8 File Offset: 0x0044CAA8
		internal static string BuildJson(ClientWebPart clientWebPart)
		{
			return JsonConvert.SerializeObject(SPClientWebPartPropertiesBuilder.Build(clientWebPart), new JsonSerializerSettings
			{
				NullValueHandling = NullValueHandling.Ignore
			});
		}

		// Token: 0x0600AB5C RID: 43868 RVA: 0x0044E8D6 File Offset: 0x0044CAD6
		internal static List<SPClientWebPartPropertiesBuilder.SerializableProperty> Build(ClientWebPart clientWebPart)
		{
			return clientWebPart.Properties.Select<ClientWebPartProperty, SPClientWebPartPropertiesBuilder.SerializableProperty>((ClientWebPartProperty prop) => new SPClientWebPartPropertiesBuilder.SerializableProperty(prop)).ToList<SPClientWebPartPropertiesBuilder.SerializableProperty>();
		}

		// Token: 0x0600AB5D RID: 43869 RVA: 0x0044E908 File Offset: 0x0044CB08
		internal static List<SPClientWebPartPropertiesBuilder.SerializableProperty> BuildCommonProperties(ClientWebPart clientWebPart)
		{
			return new List<SPClientWebPartPropertiesBuilder.SerializableProperty>
			{
				new SPClientWebPartPropertiesBuilder.SerializableProperty
				{
					name = "autofit",
					type = "Boolean",
					webCategory = SPResource.GetString("ClientWebPart_AppearancePropertiesGroup", new object[0]),
					webDisplayName = SPResource.GetString("ClientWebPart_AutofitPropertyName", new object[0])
				},
				new SPClientWebPartPropertiesBuilder.SerializableProperty
				{
					name = "width",
					type = "Int",
					webCategory = SPResource.GetString("ClientWebPart_AppearancePropertiesGroup", new object[0]),
					webDisplayName = SPResource.GetString("ClientWebPart_WidthPropertyName", new object[0]),
					defaultValue = Convert.ToInt32(clientWebPart.ClientWebPartElement.DefaultWidth.Value).ToString()
				},
				new SPClientWebPartPropertiesBuilder.SerializableProperty
				{
					name = "height",
					type = "Int",
					webCategory = SPResource.GetString("ClientWebPart_AppearancePropertiesGroup", new object[0]),
					webDisplayName = SPResource.GetString("ClientWebPart_HeightPropertyName", new object[0]),
					defaultValue = Convert.ToInt32(clientWebPart.ClientWebPartElement.DefaultHeight.Value).ToString()
				}
			};
		}

		// Token: 0x04006234 RID: 25140
		private const string BooleanPropertyType = "Boolean";

		// Token: 0x04006235 RID: 25141
		private const string EnumPropertyType = "Enum";

		// Token: 0x04006236 RID: 25142
		private const string IntPropertyType = "Int";

		// Token: 0x04006237 RID: 25143
		private const string StringPropertyType = "String";

		// Token: 0x02001096 RID: 4246
		internal class SerializableProperty
		{
			// Token: 0x170033F5 RID: 13301
			// (get) Token: 0x0600AB5F RID: 43871 RVA: 0x0044EA59 File Offset: 0x0044CC59
			// (set) Token: 0x0600AB60 RID: 43872 RVA: 0x0044EA61 File Offset: 0x0044CC61
			public string name { get; set; }

			// Token: 0x170033F6 RID: 13302
			// (get) Token: 0x0600AB61 RID: 43873 RVA: 0x0044EA6A File Offset: 0x0044CC6A
			// (set) Token: 0x0600AB62 RID: 43874 RVA: 0x0044EA72 File Offset: 0x0044CC72
			public string type { get; set; }

			// Token: 0x170033F7 RID: 13303
			// (get) Token: 0x0600AB63 RID: 43875 RVA: 0x0044EA7B File Offset: 0x0044CC7B
			// (set) Token: 0x0600AB64 RID: 43876 RVA: 0x0044EA83 File Offset: 0x0044CC83
			public string requiresDesignerPermission { get; set; }

			// Token: 0x170033F8 RID: 13304
			// (get) Token: 0x0600AB65 RID: 43877 RVA: 0x0044EA8C File Offset: 0x0044CC8C
			// (set) Token: 0x0600AB66 RID: 43878 RVA: 0x0044EA94 File Offset: 0x0044CC94
			public string defaultValue { get; set; }

			// Token: 0x170033F9 RID: 13305
			// (get) Token: 0x0600AB67 RID: 43879 RVA: 0x0044EA9D File Offset: 0x0044CC9D
			// (set) Token: 0x0600AB68 RID: 43880 RVA: 0x0044EAA5 File Offset: 0x0044CCA5
			public string webCategory { get; set; }

			// Token: 0x170033FA RID: 13306
			// (get) Token: 0x0600AB69 RID: 43881 RVA: 0x0044EAAE File Offset: 0x0044CCAE
			// (set) Token: 0x0600AB6A RID: 43882 RVA: 0x0044EAB6 File Offset: 0x0044CCB6
			public string webDisplayName { get; set; }

			// Token: 0x170033FB RID: 13307
			// (get) Token: 0x0600AB6B RID: 43883 RVA: 0x0044EABF File Offset: 0x0044CCBF
			// (set) Token: 0x0600AB6C RID: 43884 RVA: 0x0044EAC7 File Offset: 0x0044CCC7
			public List<SPClientWebPartPropertiesBuilder.EnumItem> enumItems { get; set; }

			// Token: 0x0600AB6D RID: 43885 RVA: 0x0044EAD8 File Offset: 0x0044CCD8
			internal SerializableProperty(ClientWebPartProperty property)
			{
				SPClientWebPartElement.ClientWebPartPropertyMetadata propertyMetadata = property.PropertyMetadata;
				this.name = propertyMetadata.Name;
				this.type = propertyMetadata.PropertyType.ToString();
				this.requiresDesignerPermission = propertyMetadata.RequiresDesignerPermission.ToString();
				this.defaultValue = propertyMetadata.DefaultValue;
				this.webCategory = propertyMetadata.WebCategory;
				this.webDisplayName = propertyMetadata.WebDisplayName;
				this.enumItems = (from entry in propertyMetadata.GetClientPropertyEnumItems()
					select new SPClientWebPartPropertiesBuilder.EnumItem(entry)).ToList<SPClientWebPartPropertiesBuilder.EnumItem>();
				if (this.enumItems.Count == 0)
				{
					this.enumItems = null;
				}
			}

			// Token: 0x0600AB6E RID: 43886 RVA: 0x0044EB93 File Offset: 0x0044CD93
			internal SerializableProperty()
			{
			}
		}

		// Token: 0x02001097 RID: 4247
		internal class EnumItem
		{
			// Token: 0x170033FC RID: 13308
			// (get) Token: 0x0600AB70 RID: 43888 RVA: 0x0044EB9B File Offset: 0x0044CD9B
			// (set) Token: 0x0600AB71 RID: 43889 RVA: 0x0044EBA3 File Offset: 0x0044CDA3
			public string webDisplayName { get; private set; }

			// Token: 0x170033FD RID: 13309
			// (get) Token: 0x0600AB72 RID: 43890 RVA: 0x0044EBAC File Offset: 0x0044CDAC
			// (set) Token: 0x0600AB73 RID: 43891 RVA: 0x0044EBB4 File Offset: 0x0044CDB4
			public string value { get; private set; }

			// Token: 0x0600AB74 RID: 43892 RVA: 0x0044EBBD File Offset: 0x0044CDBD
			internal EnumItem(KeyValuePair<string, string> entry)
			{
				this.value = entry.Key;
				this.webDisplayName = entry.Value;
			}
		}
	}
}

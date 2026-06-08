using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003007 RID: 12295
	internal class ClientWebPartSerializer : BinaryWebPartSerializer
	{
		// Token: 0x0601DC74 RID: 121972 RVA: 0x00A4A344 File Offset: 0x00A48544
		internal ClientWebPartSerializer(SPWebPartManager manager, WebPart webPart)
			: base(manager, webPart)
		{
			this.m_personalizableDictionaries = null;
			ClientWebPart clientWebPart = webPart as ClientWebPart;
			if (clientWebPart.Web == null && manager != null && manager.Web != null)
			{
				clientWebPart.Web = manager.Web;
			}
			if (clientWebPart.ClientWebPartElement == null)
			{
				throw new WebPartPageUserException(clientWebPart.GetClientWebPartElementStatusString());
			}
		}

		// Token: 0x0601DC75 RID: 121973 RVA: 0x00A4A39A File Offset: 0x00A4859A
		protected internal override Dictionary<string, SPPersonalizablePropertyEntry>[] GetPersonalizableProperties()
		{
			this.EnsurePropertyDictionariesCreated();
			return this.m_personalizableDictionaries;
		}

		// Token: 0x0601DC76 RID: 121974 RVA: 0x00A4A3A8 File Offset: 0x00A485A8
		private void EnsurePropertyDictionariesCreated()
		{
			if (this.m_personalizableDictionaries == null)
			{
				Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(typeof(ClientWebPart));
				Dictionary<string, SPPersonalizablePropertyEntry> dictionary = null;
				ClientWebPart clientWebPart = base.WebPart as ClientWebPart;
				if (clientWebPart != null)
				{
					dictionary = SPWebPartReflectionHelper.CreatePersonalizablePropertyDictionary();
					foreach (ClientWebPartProperty clientWebPartProperty in ((IEnumerable<ClientWebPartProperty>)clientWebPart.Properties))
					{
						this.AddItemToExtendedPersionalizablePropertiesDictionary(personalizableProperties, dictionary, clientWebPartProperty);
					}
				}
				this.m_personalizableDictionaries = new Dictionary<string, SPPersonalizablePropertyEntry>[] { personalizableProperties, dictionary };
			}
		}

		// Token: 0x0601DC77 RID: 121975 RVA: 0x00A4A448 File Offset: 0x00A48648
		protected override bool DoesPersonalizedPropertValueMatchDefaultValue(SPPersonalizablePropertyEntry spPersonalizablePropertyEntry, object value, Control defaultControl)
		{
			ClientWebPartPropertyEntry clientWebPartPropertyEntry = spPersonalizablePropertyEntry as ClientWebPartPropertyEntry;
			if (clientWebPartPropertyEntry != null)
			{
				return clientWebPartPropertyEntry.DoesPropertValueMatchDefaultValue;
			}
			return base.DoesPersonalizedPropertValueMatchDefaultValue(spPersonalizablePropertyEntry, value, defaultControl);
		}

		// Token: 0x0601DC78 RID: 121976 RVA: 0x00A4A470 File Offset: 0x00A48670
		private void AddItemToExtendedPersionalizablePropertiesDictionary(Dictionary<string, SPPersonalizablePropertyEntry> baseProperties, Dictionary<string, SPPersonalizablePropertyEntry> dictionary, ClientWebPartProperty clientWebPartProperty)
		{
			if (!baseProperties.ContainsKey(clientWebPartProperty.Name))
			{
				ClientWebPart clientWebPart = base.WebPart as ClientWebPart;
				SPClientWebPartElement.ClientWebPartPropertyMetadata clientWebPartPropertyMetadata;
				if (!clientWebPart.ClientWebPartElement.PropertiesMetadata.TryGetValue(clientWebPartProperty.Name, out clientWebPartPropertyMetadata))
				{
					clientWebPartPropertyMetadata = null;
				}
				clientWebPartProperty.SetPropertyMetadata(clientWebPart, clientWebPartPropertyMetadata);
				if (clientWebPartProperty.PropertyMetadata == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyDoesNotExist", new object[] { clientWebPartProperty.Name, clientWebPart.WebPartName }));
				}
				clientWebPartProperty.TestIfCurrentValueValid();
				ClientWebPartPropertyEntry clientWebPartPropertyEntry = new ClientWebPartPropertyEntry(clientWebPartProperty);
				dictionary[clientWebPartProperty.Name] = clientWebPartPropertyEntry;
			}
		}

		// Token: 0x04018F15 RID: 102165
		private Dictionary<string, SPPersonalizablePropertyEntry>[] m_personalizableDictionaries;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D86 RID: 11654
	[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class ClientWebPartPropertyCollection : ICollection<ClientWebPartProperty>, IEnumerable<ClientWebPartProperty>, ICollection, IEnumerable
	{
		// Token: 0x0601C3F1 RID: 115697 RVA: 0x0099FF68 File Offset: 0x0099E168
		internal ClientWebPartPropertyCollection(ClientWebPart ClientWebPart)
		{
			this.m_properties = new Dictionary<string, ClientWebPartProperty>(StringComparer.Ordinal);
			this.m_clientWebPart = ClientWebPart;
		}

		// Token: 0x1700930D RID: 37645
		// (get) Token: 0x0601C3F2 RID: 115698 RVA: 0x0099FF87 File Offset: 0x0099E187
		public int Count
		{
			get
			{
				return this.m_properties.Count;
			}
		}

		// Token: 0x1700930E RID: 37646
		public ClientWebPartProperty this[string propertyName]
		{
			get
			{
				return this.m_properties[propertyName];
			}
		}

		// Token: 0x0601C3F4 RID: 115700 RVA: 0x0099FFA2 File Offset: 0x0099E1A2
		public bool TryGetValue(string propertyName, out ClientWebPartProperty property)
		{
			return this.m_properties.TryGetValue(propertyName, out property);
		}

		// Token: 0x0601C3F5 RID: 115701 RVA: 0x0099FFB1 File Offset: 0x0099E1B1
		public void Add(ClientWebPartProperty item)
		{
			this.AddProperty(item);
		}

		// Token: 0x0601C3F6 RID: 115702 RVA: 0x0099FFBC File Offset: 0x0099E1BC
		internal void EnsurePropertiesValid()
		{
			if (this.m_clientWebPart.ClientWebPartElement != null)
			{
				List<ClientWebPartProperty> list = null;
				foreach (ClientWebPartProperty clientWebPartProperty in this.m_properties.Values)
				{
					clientWebPartProperty.SetPropertyMetadata(this.m_clientWebPart, null);
					SPClientWebPartElement.ClientWebPartPropertyMetadata clientWebPartPropertyMetadata;
					if (!this.m_clientWebPart.ClientWebPartElement.PropertiesMetadata.TryGetValue(clientWebPartProperty.Name, out clientWebPartPropertyMetadata))
					{
						if (this.m_clientWebPart.TrackingLoad)
						{
							if (list == null)
							{
								list = new List<ClientWebPartProperty>();
							}
							list.Add(clientWebPartProperty);
						}
					}
					else
					{
						clientWebPartProperty.SetPropertyMetadata(this.m_clientWebPart, clientWebPartPropertyMetadata);
					}
				}
				foreach (SPClientWebPartElement.ClientWebPartPropertyMetadata clientWebPartPropertyMetadata2 in this.m_clientWebPart.ClientWebPartElement.PropertiesMetadata.Values)
				{
					ClientWebPartProperty clientWebPartProperty2;
					if (!this.m_properties.TryGetValue(clientWebPartPropertyMetadata2.Name, out clientWebPartProperty2))
					{
						clientWebPartProperty2 = new ClientWebPartProperty();
						clientWebPartProperty2.Name = clientWebPartPropertyMetadata2.Name;
						clientWebPartProperty2.SetPropertyMetadata(this.m_clientWebPart, clientWebPartPropertyMetadata2);
						this.m_properties.Add(clientWebPartPropertyMetadata2.Name, clientWebPartProperty2);
					}
				}
				if (list != null)
				{
					foreach (ClientWebPartProperty clientWebPartProperty3 in list)
					{
						this.m_properties.Remove(clientWebPartProperty3.Name);
					}
				}
				foreach (ClientWebPartProperty clientWebPartProperty4 in this.m_properties.Values)
				{
					if (clientWebPartProperty4.PropertyMetadata == null)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyDoesNotExist", new object[]
						{
							clientWebPartProperty4.Name,
							this.m_clientWebPart.WebPartName
						}));
					}
					if (clientWebPartProperty4.PropertyMetadata != null)
					{
						clientWebPartProperty4.TestIfCurrentValueValid();
					}
				}
			}
		}

		// Token: 0x0601C3F7 RID: 115703 RVA: 0x009A01EC File Offset: 0x0099E3EC
		internal void AddOrUpdatePropertyInternal(ClientWebPart clientWebPart, string name, string value)
		{
			ClientWebPartProperty clientWebPartProperty;
			if (this.TryGetValue(name, out clientWebPartProperty))
			{
				clientWebPartProperty.Value = value;
				return;
			}
			clientWebPartProperty = new ClientWebPartProperty(clientWebPart, name, value);
			this.AddProperty(clientWebPartProperty);
		}

		// Token: 0x0601C3F8 RID: 115704 RVA: 0x009A021C File Offset: 0x0099E41C
		private void AddProperty(ClientWebPartProperty item)
		{
			item.SetPropertyMetadata(this.m_clientWebPart, null);
			if (this.m_clientWebPart.ClientWebPartElement != null)
			{
				SPClientWebPartElement.ClientWebPartPropertyMetadata clientWebPartPropertyMetadata = null;
				this.m_clientWebPart.ClientWebPartElement.PropertiesMetadata.TryGetValue(item.Name, out clientWebPartPropertyMetadata);
				if (clientWebPartPropertyMetadata == null)
				{
					if (!this.m_clientWebPart.TrackingLoad)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyDoesNotExist", new object[]
						{
							item.Name,
							this.m_clientWebPart.WebPartName
						}));
					}
					return;
				}
				else
				{
					item.SetPropertyMetadata(this.m_clientWebPart, clientWebPartPropertyMetadata);
					item.TestIfCurrentValueValid();
				}
			}
			this.m_properties[item.Name] = item;
		}

		// Token: 0x0601C3F9 RID: 115705 RVA: 0x009A02C9 File Offset: 0x0099E4C9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_properties.Values.GetEnumerator();
		}

		// Token: 0x0601C3FA RID: 115706 RVA: 0x009A02E0 File Offset: 0x0099E4E0
		void ICollection.CopyTo(Array array, int index)
		{
			ICollection values = this.m_properties.Values;
			values.CopyTo(array, index);
		}

		// Token: 0x1700930F RID: 37647
		// (get) Token: 0x0601C3FB RID: 115707 RVA: 0x009A0301 File Offset: 0x0099E501
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17009310 RID: 37648
		// (get) Token: 0x0601C3FC RID: 115708 RVA: 0x009A0309 File Offset: 0x0099E509
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009311 RID: 37649
		// (get) Token: 0x0601C3FD RID: 115709 RVA: 0x009A030C File Offset: 0x0099E50C
		object ICollection.SyncRoot
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601C3FE RID: 115710 RVA: 0x009A0314 File Offset: 0x0099E514
		void ICollection<ClientWebPartProperty>.Add(ClientWebPartProperty item)
		{
			this.AddProperty(item);
		}

		// Token: 0x0601C3FF RID: 115711 RVA: 0x009A031D File Offset: 0x0099E51D
		void ICollection<ClientWebPartProperty>.Clear()
		{
			this.m_properties.Clear();
		}

		// Token: 0x0601C400 RID: 115712 RVA: 0x009A032C File Offset: 0x0099E52C
		bool ICollection<ClientWebPartProperty>.Contains(ClientWebPartProperty item)
		{
			ClientWebPartProperty clientWebPartProperty;
			return this.m_properties.TryGetValue(item.Name, out clientWebPartProperty);
		}

		// Token: 0x0601C401 RID: 115713 RVA: 0x009A034C File Offset: 0x0099E54C
		void ICollection<ClientWebPartProperty>.CopyTo(ClientWebPartProperty[] array, int arrayIndex)
		{
			this.m_properties.Values.CopyTo(array, arrayIndex);
		}

		// Token: 0x0601C402 RID: 115714 RVA: 0x009A0360 File Offset: 0x0099E560
		bool ICollection<ClientWebPartProperty>.Remove(ClientWebPartProperty item)
		{
			return this.m_properties.Remove(item.Name);
		}

		// Token: 0x17009312 RID: 37650
		// (get) Token: 0x0601C403 RID: 115715 RVA: 0x009A0373 File Offset: 0x0099E573
		int ICollection<ClientWebPartProperty>.Count
		{
			get
			{
				return this.m_properties.Count;
			}
		}

		// Token: 0x17009313 RID: 37651
		// (get) Token: 0x0601C404 RID: 115716 RVA: 0x009A0380 File Offset: 0x0099E580
		bool ICollection<ClientWebPartProperty>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601C405 RID: 115717 RVA: 0x009A0383 File Offset: 0x0099E583
		IEnumerator<ClientWebPartProperty> IEnumerable<ClientWebPartProperty>.GetEnumerator()
		{
			return this.m_properties.Values.GetEnumerator();
		}

		// Token: 0x04017872 RID: 96370
		private Dictionary<string, ClientWebPartProperty> m_properties;

		// Token: 0x04017873 RID: 96371
		private ClientWebPart m_clientWebPart;
	}
}

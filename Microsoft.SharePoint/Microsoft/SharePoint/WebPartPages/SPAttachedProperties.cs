using System;
using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EE6 RID: 12006
	internal class SPAttachedProperties
	{
		// Token: 0x0601D087 RID: 118919 RVA: 0x009F2C04 File Offset: 0x009F0E04
		internal IDictionary GetProperties(object hostObject)
		{
			if (hostObject == null)
			{
				throw new ArgumentNullException();
			}
			IDictionary dictionary = null;
			WebPart webPart = hostObject as WebPart;
			if (webPart != null)
			{
				dictionary = webPart.GetAttachedProperties();
			}
			else if (this.m_attachedProperties != null)
			{
				dictionary = (IDictionary)this.m_attachedProperties[hostObject];
			}
			return dictionary;
		}

		// Token: 0x0601D088 RID: 118920 RVA: 0x009F2C4C File Offset: 0x009F0E4C
		internal void Set(object hostObject, string propertyName, SPAttachedProperty propertyData)
		{
			if (hostObject == null || propertyName == null)
			{
				throw new ArgumentNullException();
			}
			IDictionary dictionary = this.GetProperties(hostObject);
			if (dictionary == null)
			{
				dictionary = this.CreatePropertyDictionary(hostObject);
			}
			dictionary[propertyName] = propertyData;
		}

		// Token: 0x0601D089 RID: 118921 RVA: 0x009F2C80 File Offset: 0x009F0E80
		internal SPAttachedProperty Get(object hostObject, string propertyName)
		{
			SPAttachedProperty spattachedProperty = null;
			if (hostObject == null || propertyName == null)
			{
				throw new ArgumentNullException();
			}
			IDictionary properties = this.GetProperties(hostObject);
			if (properties != null)
			{
				spattachedProperty = (SPAttachedProperty)properties[propertyName];
			}
			return spattachedProperty;
		}

		// Token: 0x0601D08A RID: 118922 RVA: 0x009F2CB4 File Offset: 0x009F0EB4
		internal void Remove(object hostObject, string propertyName)
		{
			if (hostObject == null || propertyName == null)
			{
				throw new ArgumentNullException();
			}
			IDictionary properties = this.GetProperties(hostObject);
			if (properties != null)
			{
				properties.Remove(propertyName);
			}
		}

		// Token: 0x0601D08B RID: 118923 RVA: 0x009F2CE0 File Offset: 0x009F0EE0
		internal void DeleteProperties(object hostObject)
		{
			if (hostObject != null)
			{
				WebPart webPart = hostObject as WebPart;
				if (webPart != null)
				{
					webPart.DeleteAttachedPropertyDictionary();
					return;
				}
				if (this.m_attachedProperties != null)
				{
					this.m_attachedProperties.Remove(hostObject);
				}
			}
		}

		// Token: 0x0601D08C RID: 118924 RVA: 0x009F2D18 File Offset: 0x009F0F18
		private IDictionary CreatePropertyDictionary(object hostObject)
		{
			if (hostObject == null)
			{
				throw new ArgumentNullException();
			}
			WebPart webPart = hostObject as WebPart;
			IDictionary dictionary;
			if (webPart != null)
			{
				dictionary = webPart.CreateAttachedPropertyDictionary();
			}
			else
			{
				if (this.m_attachedProperties == null)
				{
					this.m_attachedProperties = new HybridDictionary();
				}
				dictionary = (IDictionary)this.m_attachedProperties[hostObject];
				if (dictionary == null)
				{
					dictionary = new HybridDictionary();
					this.m_attachedProperties[hostObject] = dictionary;
				}
			}
			return dictionary;
		}

		// Token: 0x04018709 RID: 100105
		private HybridDictionary m_attachedProperties;
	}
}

using System;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001771 RID: 6001
	internal class ContentTypeLookupField : DeploymentLookupField
	{
		// Token: 0x0600F8B0 RID: 63664 RVA: 0x00611658 File Offset: 0x0060F858
		internal ContentTypeLookupField(Guid webId, Guid listId, SPContentTypeId contentTypeId, Guid sourceLookupListId, string fieldInternalName, XmlNode fieldSchema)
			: base(webId, sourceLookupListId, fieldInternalName)
		{
			this.ListId = listId;
			this.FieldSchema = fieldSchema;
			this.ContentTypeId = contentTypeId;
		}

		// Token: 0x0600F8B1 RID: 63665 RVA: 0x0061167B File Offset: 0x0060F87B
		internal ContentTypeLookupField(Guid webId, Guid listId, SPContentTypeId contentTypeId)
			: base(webId, listId, contentTypeId.ToString())
		{
			this.ListId = listId;
			this.ContentTypeId = contentTypeId;
		}

		// Token: 0x17004CD8 RID: 19672
		// (get) Token: 0x0600F8B2 RID: 63666 RVA: 0x006116A0 File Offset: 0x0060F8A0
		// (set) Token: 0x0600F8B3 RID: 63667 RVA: 0x006116A8 File Offset: 0x0060F8A8
		internal Guid ListId
		{
			get
			{
				return this.m_listId;
			}
			set
			{
				this.m_listId = value;
			}
		}

		// Token: 0x17004CD9 RID: 19673
		// (get) Token: 0x0600F8B4 RID: 63668 RVA: 0x006116B1 File Offset: 0x0060F8B1
		// (set) Token: 0x0600F8B5 RID: 63669 RVA: 0x006116B9 File Offset: 0x0060F8B9
		internal XmlNode FieldSchema
		{
			get
			{
				return this.m_fieldSchema;
			}
			set
			{
				this.m_fieldSchema = value;
			}
		}

		// Token: 0x17004CDA RID: 19674
		// (get) Token: 0x0600F8B6 RID: 63670 RVA: 0x006116C2 File Offset: 0x0060F8C2
		// (set) Token: 0x0600F8B7 RID: 63671 RVA: 0x006116CA File Offset: 0x0060F8CA
		internal SPContentTypeId ContentTypeId
		{
			get
			{
				return this.m_contentTypeId;
			}
			set
			{
				this.m_contentTypeId = value;
			}
		}

		// Token: 0x04009A51 RID: 39505
		private Guid m_listId;

		// Token: 0x04009A52 RID: 39506
		private XmlNode m_fieldSchema;

		// Token: 0x04009A53 RID: 39507
		private SPContentTypeId m_contentTypeId;
	}
}

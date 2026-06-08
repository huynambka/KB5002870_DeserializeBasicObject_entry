using System;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200176F RID: 5999
	internal class ListLookupField : DeploymentLookupField
	{
		// Token: 0x0600F8A7 RID: 63655 RVA: 0x006115E2 File Offset: 0x0060F7E2
		internal ListLookupField(Guid webId, Guid listId, Guid sourceLookupListId, string fieldInternalName, XmlNode fieldSchema)
			: base(webId, sourceLookupListId, fieldInternalName)
		{
			this.ListId = listId;
			this.FieldSchema = fieldSchema;
		}

		// Token: 0x17004CD4 RID: 19668
		// (get) Token: 0x0600F8A8 RID: 63656 RVA: 0x006115FD File Offset: 0x0060F7FD
		// (set) Token: 0x0600F8A9 RID: 63657 RVA: 0x00611605 File Offset: 0x0060F805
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

		// Token: 0x17004CD5 RID: 19669
		// (get) Token: 0x0600F8AA RID: 63658 RVA: 0x0061160E File Offset: 0x0060F80E
		// (set) Token: 0x0600F8AB RID: 63659 RVA: 0x00611616 File Offset: 0x0060F816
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

		// Token: 0x04009A4D RID: 39501
		private Guid m_listId;

		// Token: 0x04009A4E RID: 39502
		private XmlNode m_fieldSchema;
	}
}

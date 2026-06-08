using System;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001772 RID: 6002
	internal class FieldTemplateLookup : DeploymentLookupField
	{
		// Token: 0x0600F8B8 RID: 63672 RVA: 0x006116D3 File Offset: 0x0060F8D3
		internal FieldTemplateLookup(Guid webId, Guid fieldId, Guid sourceLookupListId, string fieldInternalName, XmlNode fieldSchema)
			: base(webId, sourceLookupListId, fieldInternalName)
		{
			this.FieldId = fieldId;
			this.FieldSchema = fieldSchema;
		}

		// Token: 0x17004CDB RID: 19675
		// (get) Token: 0x0600F8B9 RID: 63673 RVA: 0x006116EE File Offset: 0x0060F8EE
		// (set) Token: 0x0600F8BA RID: 63674 RVA: 0x006116F6 File Offset: 0x0060F8F6
		internal Guid FieldId
		{
			get
			{
				return this.m_fieldId;
			}
			set
			{
				this.m_fieldId = value;
			}
		}

		// Token: 0x17004CDC RID: 19676
		// (get) Token: 0x0600F8BB RID: 63675 RVA: 0x006116FF File Offset: 0x0060F8FF
		// (set) Token: 0x0600F8BC RID: 63676 RVA: 0x00611707 File Offset: 0x0060F907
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

		// Token: 0x04009A54 RID: 39508
		private Guid m_fieldId;

		// Token: 0x04009A55 RID: 39509
		private XmlNode m_fieldSchema;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F7B RID: 3963
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProviderSchema
	{
		// Token: 0x0600A167 RID: 41319 RVA: 0x004169AC File Offset: 0x00414BAC
		public SPProviderSchema()
		{
			this.m_ProviderName = string.Empty;
			this.m_ProviderSchema = new List<SPSchemaElement>();
			this.m_SupportsHierarchy = false;
			this.m_DisplayName = string.Empty;
		}

		// Token: 0x17003140 RID: 12608
		// (get) Token: 0x0600A168 RID: 41320 RVA: 0x004169DC File Offset: 0x00414BDC
		// (set) Token: 0x0600A169 RID: 41321 RVA: 0x004169E4 File Offset: 0x00414BE4
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_DisplayName = value;
			}
		}

		// Token: 0x17003141 RID: 12609
		// (get) Token: 0x0600A16A RID: 41322 RVA: 0x004169FB File Offset: 0x00414BFB
		// (set) Token: 0x0600A16B RID: 41323 RVA: 0x00416A03 File Offset: 0x00414C03
		[DataMember]
		public string ProviderName
		{
			get
			{
				return this.m_ProviderName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_ProviderName = value;
			}
		}

		// Token: 0x17003142 RID: 12610
		// (get) Token: 0x0600A16C RID: 41324 RVA: 0x00416A1A File Offset: 0x00414C1A
		// (set) Token: 0x0600A16D RID: 41325 RVA: 0x00416A27 File Offset: 0x00414C27
		[DataMember]
		public SPSchemaElement[] ProviderSchema
		{
			get
			{
				return this.m_ProviderSchema.ToArray();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_ProviderSchema = new List<SPSchemaElement>(value);
			}
		}

		// Token: 0x17003143 RID: 12611
		// (get) Token: 0x0600A16E RID: 41326 RVA: 0x00416A43 File Offset: 0x00414C43
		// (set) Token: 0x0600A16F RID: 41327 RVA: 0x00416A4B File Offset: 0x00414C4B
		[DataMember]
		public bool SupportsHierarchy
		{
			get
			{
				return this.m_SupportsHierarchy;
			}
			set
			{
				this.m_SupportsHierarchy = value;
			}
		}

		// Token: 0x0600A170 RID: 41328 RVA: 0x00416A54 File Offset: 0x00414C54
		public void AddSchemaElement(SPSchemaElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.m_ProviderSchema.Add(element);
		}

		// Token: 0x04005CD8 RID: 23768
		private string m_DisplayName;

		// Token: 0x04005CD9 RID: 23769
		private string m_ProviderName;

		// Token: 0x04005CDA RID: 23770
		private List<SPSchemaElement> m_ProviderSchema;

		// Token: 0x04005CDB RID: 23771
		private bool m_SupportsHierarchy;
	}
}

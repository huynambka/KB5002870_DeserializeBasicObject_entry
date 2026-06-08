using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200176E RID: 5998
	internal abstract class DeploymentLookupField
	{
		// Token: 0x0600F89E RID: 63646 RVA: 0x00611581 File Offset: 0x0060F781
		internal DeploymentLookupField(Guid webId, Guid sourceLookupListId, string fieldInternalName)
		{
			this.WebId = webId;
			this.LookupListId = sourceLookupListId;
			this.FieldName = fieldInternalName;
		}

		// Token: 0x17004CD0 RID: 19664
		// (get) Token: 0x0600F89F RID: 63647 RVA: 0x0061159E File Offset: 0x0060F79E
		// (set) Token: 0x0600F8A0 RID: 63648 RVA: 0x006115A6 File Offset: 0x0060F7A6
		internal Guid WebId
		{
			get
			{
				return this.m_webId;
			}
			set
			{
				this.m_webId = value;
			}
		}

		// Token: 0x17004CD1 RID: 19665
		// (get) Token: 0x0600F8A1 RID: 63649 RVA: 0x006115AF File Offset: 0x0060F7AF
		// (set) Token: 0x0600F8A2 RID: 63650 RVA: 0x006115B7 File Offset: 0x0060F7B7
		internal Guid LookupListId
		{
			get
			{
				return this.m_sourceLookupListId;
			}
			set
			{
				this.m_sourceLookupListId = value;
			}
		}

		// Token: 0x17004CD2 RID: 19666
		// (get) Token: 0x0600F8A3 RID: 63651 RVA: 0x006115C0 File Offset: 0x0060F7C0
		// (set) Token: 0x0600F8A4 RID: 63652 RVA: 0x006115C8 File Offset: 0x0060F7C8
		internal string FieldName
		{
			get
			{
				return this.m_fieldInternalName;
			}
			set
			{
				this.m_fieldInternalName = value;
			}
		}

		// Token: 0x17004CD3 RID: 19667
		// (get) Token: 0x0600F8A5 RID: 63653 RVA: 0x006115D1 File Offset: 0x0060F7D1
		// (set) Token: 0x0600F8A6 RID: 63654 RVA: 0x006115D9 File Offset: 0x0060F7D9
		internal bool IsFixed
		{
			get
			{
				return this.m_isFixed;
			}
			set
			{
				this.m_isFixed = value;
			}
		}

		// Token: 0x04009A49 RID: 39497
		private Guid m_webId;

		// Token: 0x04009A4A RID: 39498
		private Guid m_sourceLookupListId;

		// Token: 0x04009A4B RID: 39499
		private string m_fieldInternalName;

		// Token: 0x04009A4C RID: 39500
		private bool m_isFixed;
	}
}

using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000949 RID: 2377
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMimeMapping
	{
		// Token: 0x060062A0 RID: 25248 RVA: 0x002E59FB File Offset: 0x002E3BFB
		internal SPMimeMapping(SPMimeMappingKey key, string mimeType)
		{
			this.m_key = key;
			this.m_mimeType = mimeType;
		}

		// Token: 0x17001BE0 RID: 7136
		// (get) Token: 0x060062A1 RID: 25249 RVA: 0x002E5A11 File Offset: 0x002E3C11
		public string Extension
		{
			get
			{
				return this.m_key.Extension;
			}
		}

		// Token: 0x17001BE1 RID: 7137
		// (get) Token: 0x060062A2 RID: 25250 RVA: 0x002E5A1E File Offset: 0x002E3C1E
		public string ProgId
		{
			get
			{
				return this.m_key.ProgId;
			}
		}

		// Token: 0x17001BE2 RID: 7138
		// (get) Token: 0x060062A3 RID: 25251 RVA: 0x002E5A2B File Offset: 0x002E3C2B
		public string MimeType
		{
			get
			{
				return this.m_mimeType;
			}
		}

		// Token: 0x04003AFE RID: 15102
		private SPMimeMappingKey m_key;

		// Token: 0x04003AFF RID: 15103
		private string m_mimeType;
	}
}

using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016E1 RID: 5857
	[ClientCallableType(ServerTypeId = "c5c3ae1a-63b6-4f25-a887-54b0b20a28e2", Name = "UserIdInfo", ValueObject = true)]
	public class SPUserIdInfo
	{
		// Token: 0x0600EE41 RID: 60993 RVA: 0x005D6084 File Offset: 0x005D4284
		internal SPUserIdInfo(string nameId, string nameIdIssuer)
		{
			this.m_nameId = nameId;
			this.m_nameIdIssuer = nameIdIssuer;
		}

		// Token: 0x170048D2 RID: 18642
		// (get) Token: 0x0600EE42 RID: 60994 RVA: 0x005D609A File Offset: 0x005D429A
		[ClientCallable]
		public string NameId
		{
			get
			{
				return this.m_nameId;
			}
		}

		// Token: 0x170048D3 RID: 18643
		// (get) Token: 0x0600EE43 RID: 60995 RVA: 0x005D60A2 File Offset: 0x005D42A2
		[ClientCallable]
		public string NameIdIssuer
		{
			get
			{
				return this.m_nameIdIssuer;
			}
		}

		// Token: 0x04009577 RID: 38263
		private string m_nameId;

		// Token: 0x04009578 RID: 38264
		private string m_nameIdIssuer;
	}
}

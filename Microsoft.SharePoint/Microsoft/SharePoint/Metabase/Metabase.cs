using System;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C2E RID: 11310
	internal sealed class Metabase
	{
		// Token: 0x0601B43C RID: 111676 RVA: 0x0095EC97 File Offset: 0x0095CE97
		private Metabase(string serverName)
		{
			if (serverName == null)
			{
				throw new ArgumentNullException("serverName");
			}
			this.m_RootServerName = serverName;
		}

		// Token: 0x17008A70 RID: 35440
		// (get) Token: 0x0601B43D RID: 111677 RVA: 0x0095ECB4 File Offset: 0x0095CEB4
		public static Metabase Local
		{
			get
			{
				return Metabase.m_Local;
			}
		}

		// Token: 0x17008A71 RID: 35441
		// (get) Token: 0x0601B43E RID: 111678 RVA: 0x0095ECBB File Offset: 0x0095CEBB
		public WebService WebService
		{
			get
			{
				return new WebService(this.m_RootServerName);
			}
		}

		// Token: 0x04011F3E RID: 73534
		private static Metabase m_Local = new Metabase("localhost");

		// Token: 0x04011F3F RID: 73535
		private string m_RootServerName;
	}
}

using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC0 RID: 4032
	internal class GuidMapToTypeEntry
	{
		// Token: 0x0600A3AB RID: 41899 RVA: 0x004215BB File Offset: 0x0041F7BB
		internal GuidMapToTypeEntry(Type type, bool SafeForAppWeb)
		{
			this.m_type = type;
			this.m_SafeForAppWeb = SafeForAppWeb;
		}

		// Token: 0x170031D9 RID: 12761
		// (get) Token: 0x0600A3AC RID: 41900 RVA: 0x004215D1 File Offset: 0x0041F7D1
		internal Type Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x170031DA RID: 12762
		// (get) Token: 0x0600A3AD RID: 41901 RVA: 0x004215D9 File Offset: 0x0041F7D9
		internal bool SafeForAppWeb
		{
			get
			{
				return this.m_SafeForAppWeb;
			}
		}

		// Token: 0x04005DF7 RID: 24055
		private Type m_type;

		// Token: 0x04005DF8 RID: 24056
		private bool m_SafeForAppWeb;
	}
}

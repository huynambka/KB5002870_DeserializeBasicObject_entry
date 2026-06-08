using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F69 RID: 8041
	[Serializable]
	internal sealed class SPUserCodeWebPartImportResponse : SPUserCodeWebPartWrapperContextResponse
	{
		// Token: 0x17005FC8 RID: 24520
		// (get) Token: 0x06013DC9 RID: 81353 RVA: 0x007B25E7 File Offset: 0x007B07E7
		internal string AssemblyFullName
		{
			get
			{
				return this.m_assemblyFullName;
			}
		}

		// Token: 0x17005FC9 RID: 24521
		// (get) Token: 0x06013DCA RID: 81354 RVA: 0x007B25EF File Offset: 0x007B07EF
		internal string TypeFullName
		{
			get
			{
				return this.m_typeFullName;
			}
		}

		// Token: 0x0400D00A RID: 53258
		internal string Subtitle;

		// Token: 0x0400D00B RID: 53259
		internal string m_assemblyFullName;

		// Token: 0x0400D00C RID: 53260
		internal string m_typeFullName;

		// Token: 0x0400D00D RID: 53261
		internal UpdatePropertiesWebPartDataSet _webPartDataSet;
	}
}

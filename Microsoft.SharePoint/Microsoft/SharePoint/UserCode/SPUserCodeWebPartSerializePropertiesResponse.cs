using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F6D RID: 8045
	[Serializable]
	internal sealed class SPUserCodeWebPartSerializePropertiesResponse : SPUserCodeWebPartWrapperContextResponse
	{
		// Token: 0x17005FCA RID: 24522
		// (get) Token: 0x06013DCF RID: 81359 RVA: 0x007B261B File Offset: 0x007B081B
		internal string AssemblyFullName
		{
			get
			{
				return this.m_assemblyFullName;
			}
		}

		// Token: 0x17005FCB RID: 24523
		// (get) Token: 0x06013DD0 RID: 81360 RVA: 0x007B2623 File Offset: 0x007B0823
		internal string TypeFullName
		{
			get
			{
				return this.m_typeFullName;
			}
		}

		// Token: 0x0400D011 RID: 53265
		internal string m_assemblyFullName;

		// Token: 0x0400D012 RID: 53266
		internal string m_typeFullName;

		// Token: 0x0400D013 RID: 53267
		internal UpdatePropertiesWebPartDataSet m_updatedPropertiesDataSet;
	}
}

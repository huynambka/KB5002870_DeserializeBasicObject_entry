using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F4C RID: 8012
	[Serializable]
	internal class SPUserCodeExtendTimeOut
	{
		// Token: 0x06013D1A RID: 81178 RVA: 0x007AF030 File Offset: 0x007AD230
		internal SPUserCodeExtendTimeOut(Guid executionId)
		{
			this.m_executionId = executionId;
			this.m_shouldExtendTimeOut = false;
		}

		// Token: 0x17005F99 RID: 24473
		// (get) Token: 0x06013D1B RID: 81179 RVA: 0x007AF051 File Offset: 0x007AD251
		internal Guid ExecutionId
		{
			get
			{
				return this.m_executionId;
			}
		}

		// Token: 0x17005F9A RID: 24474
		// (get) Token: 0x06013D1C RID: 81180 RVA: 0x007AF05C File Offset: 0x007AD25C
		// (set) Token: 0x06013D1D RID: 81181 RVA: 0x007AF0A0 File Offset: 0x007AD2A0
		internal bool ShouldExtendTimeOut
		{
			get
			{
				bool shouldExtendTimeOut;
				lock (this.m_synchronizer)
				{
					shouldExtendTimeOut = this.m_shouldExtendTimeOut;
				}
				return shouldExtendTimeOut;
			}
			set
			{
				lock (this.m_synchronizer)
				{
					this.m_shouldExtendTimeOut = value;
				}
			}
		}

		// Token: 0x0400CF6F RID: 53103
		private Guid m_executionId;

		// Token: 0x0400CF70 RID: 53104
		private bool m_shouldExtendTimeOut;

		// Token: 0x0400CF71 RID: 53105
		private object m_synchronizer = new object();
	}
}

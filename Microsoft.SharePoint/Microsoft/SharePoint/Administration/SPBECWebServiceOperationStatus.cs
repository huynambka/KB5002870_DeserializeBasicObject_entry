using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000621 RID: 1569
	internal sealed class SPBECWebServiceOperationStatus
	{
		// Token: 0x06003E39 RID: 15929 RVA: 0x001FCC5C File Offset: 0x001FAE5C
		internal SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType responseType)
		{
			this.m_ResponseType = responseType;
			this.m_RedirectionServiceEndpoints = new List<string>();
		}

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06003E3A RID: 15930 RVA: 0x001FCC76 File Offset: 0x001FAE76
		internal SPBECWebServiceOperationResponseType ResponseType
		{
			get
			{
				return this.m_ResponseType;
			}
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06003E3B RID: 15931 RVA: 0x001FCC7E File Offset: 0x001FAE7E
		// (set) Token: 0x06003E3C RID: 15932 RVA: 0x001FCC86 File Offset: 0x001FAE86
		internal List<string> RedirectionServiceEndpoints
		{
			get
			{
				return this.m_RedirectionServiceEndpoints;
			}
			set
			{
				this.m_RedirectionServiceEndpoints = value;
			}
		}

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06003E3D RID: 15933 RVA: 0x001FCC8F File Offset: 0x001FAE8F
		// (set) Token: 0x06003E3E RID: 15934 RVA: 0x001FCC97 File Offset: 0x001FAE97
		internal Exception Exception
		{
			get
			{
				return this.m_Exception;
			}
			set
			{
				this.m_Exception = value;
			}
		}

		// Token: 0x040026EF RID: 9967
		private SPBECWebServiceOperationResponseType m_ResponseType;

		// Token: 0x040026F0 RID: 9968
		private List<string> m_RedirectionServiceEndpoints;

		// Token: 0x040026F1 RID: 9969
		private Exception m_Exception;
	}
}

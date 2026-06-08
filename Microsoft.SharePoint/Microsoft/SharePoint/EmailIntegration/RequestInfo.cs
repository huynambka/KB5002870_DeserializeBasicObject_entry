using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A79 RID: 6777
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class RequestInfo
	{
		// Token: 0x17005396 RID: 21398
		// (get) Token: 0x06010F45 RID: 69445 RVA: 0x00691C22 File Offset: 0x0068FE22
		// (set) Token: 0x06010F46 RID: 69446 RVA: 0x00691C2A File Offset: 0x0068FE2A
		public string RequestorEmail
		{
			get
			{
				return this.mstrRequestingUserEmail;
			}
			set
			{
				this.mstrRequestingUserEmail = value;
			}
		}

		// Token: 0x17005397 RID: 21399
		// (get) Token: 0x06010F47 RID: 69447 RVA: 0x00691C33 File Offset: 0x0068FE33
		// (set) Token: 0x06010F48 RID: 69448 RVA: 0x00691C3B File Offset: 0x0068FE3B
		public string Justification
		{
			get
			{
				return this.mstrJustification;
			}
			set
			{
				this.mstrJustification = value;
			}
		}

		// Token: 0x17005398 RID: 21400
		// (get) Token: 0x06010F49 RID: 69449 RVA: 0x00691C44 File Offset: 0x0068FE44
		// (set) Token: 0x06010F4A RID: 69450 RVA: 0x00691C4C File Offset: 0x0068FE4C
		public Guid RequestId
		{
			get
			{
				return this.mRequestId;
			}
			set
			{
				this.mRequestId = value;
			}
		}

		// Token: 0x06010F4B RID: 69451 RVA: 0x00691C55 File Offset: 0x0068FE55
		public RequestInfo()
		{
		}

		// Token: 0x06010F4C RID: 69452 RVA: 0x00691C5D File Offset: 0x0068FE5D
		public RequestInfo(string RequestorEmail, string BJustification, Guid Id)
		{
			this.RequestorEmail = RequestorEmail;
			this.Justification = BJustification;
			this.RequestId = Id;
		}

		// Token: 0x0400ADFD RID: 44541
		private string mstrRequestingUserEmail;

		// Token: 0x0400ADFE RID: 44542
		private string mstrJustification;

		// Token: 0x0400ADFF RID: 44543
		private Guid mRequestId;
	}
}

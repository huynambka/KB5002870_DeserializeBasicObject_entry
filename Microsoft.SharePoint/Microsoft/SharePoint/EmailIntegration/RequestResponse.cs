using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A78 RID: 6776
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class RequestResponse
	{
		// Token: 0x06010F3B RID: 69435 RVA: 0x00691B90 File Offset: 0x0068FD90
		public RequestResponse()
		{
			this.JobID = 0;
			this.Comment = null;
			this.JobStatus = RequestStatus.InternalError;
			this._Alias = string.Empty;
		}

		// Token: 0x06010F3C RID: 69436 RVA: 0x00691BB9 File Offset: 0x0068FDB9
		public RequestResponse(int Id, string ModComment, RequestStatus CurrentStatus, string Alias)
		{
			this.JobID = Id;
			this.Comment = ModComment;
			this.JobStatus = CurrentStatus;
			this._Alias = Alias;
		}

		// Token: 0x17005392 RID: 21394
		// (get) Token: 0x06010F3D RID: 69437 RVA: 0x00691BDE File Offset: 0x0068FDDE
		// (set) Token: 0x06010F3E RID: 69438 RVA: 0x00691BE6 File Offset: 0x0068FDE6
		public int JobID
		{
			get
			{
				return this.RequestID;
			}
			set
			{
				this.RequestID = value;
			}
		}

		// Token: 0x17005393 RID: 21395
		// (get) Token: 0x06010F3F RID: 69439 RVA: 0x00691BEF File Offset: 0x0068FDEF
		// (set) Token: 0x06010F40 RID: 69440 RVA: 0x00691BF7 File Offset: 0x0068FDF7
		public string Comment
		{
			get
			{
				return this.CommentText;
			}
			set
			{
				this.CommentText = value;
			}
		}

		// Token: 0x17005394 RID: 21396
		// (get) Token: 0x06010F41 RID: 69441 RVA: 0x00691C00 File Offset: 0x0068FE00
		// (set) Token: 0x06010F42 RID: 69442 RVA: 0x00691C08 File Offset: 0x0068FE08
		public RequestStatus JobStatus
		{
			get
			{
				return this.Status;
			}
			set
			{
				this.Status = value;
			}
		}

		// Token: 0x17005395 RID: 21397
		// (get) Token: 0x06010F43 RID: 69443 RVA: 0x00691C11 File Offset: 0x0068FE11
		// (set) Token: 0x06010F44 RID: 69444 RVA: 0x00691C19 File Offset: 0x0068FE19
		public string Alias
		{
			get
			{
				return this._Alias;
			}
			set
			{
				this._Alias = value;
			}
		}

		// Token: 0x0400ADF9 RID: 44537
		private int RequestID;

		// Token: 0x0400ADFA RID: 44538
		private string CommentText;

		// Token: 0x0400ADFB RID: 44539
		private RequestStatus Status;

		// Token: 0x0400ADFC RID: 44540
		private string _Alias;
	}
}

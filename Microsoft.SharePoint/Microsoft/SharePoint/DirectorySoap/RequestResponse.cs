using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DirectorySoap
{
	// Token: 0x02001340 RID: 4928
	[GeneratedCode("wsdl", "2.0.50727.42")]
	[XmlType(Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class RequestResponse
	{
		// Token: 0x17003B6C RID: 15212
		// (get) Token: 0x0600C538 RID: 50488 RVA: 0x004F891A File Offset: 0x004F6B1A
		// (set) Token: 0x0600C539 RID: 50489 RVA: 0x004F8922 File Offset: 0x004F6B22
		public int JobID
		{
			get
			{
				return this.jobIDField;
			}
			set
			{
				this.jobIDField = value;
			}
		}

		// Token: 0x17003B6D RID: 15213
		// (get) Token: 0x0600C53A RID: 50490 RVA: 0x004F892B File Offset: 0x004F6B2B
		// (set) Token: 0x0600C53B RID: 50491 RVA: 0x004F8933 File Offset: 0x004F6B33
		public string Comment
		{
			get
			{
				return this.commentField;
			}
			set
			{
				this.commentField = value;
			}
		}

		// Token: 0x17003B6E RID: 15214
		// (get) Token: 0x0600C53C RID: 50492 RVA: 0x004F893C File Offset: 0x004F6B3C
		// (set) Token: 0x0600C53D RID: 50493 RVA: 0x004F8944 File Offset: 0x004F6B44
		public RequestStatus JobStatus
		{
			get
			{
				return this.jobStatusField;
			}
			set
			{
				this.jobStatusField = value;
			}
		}

		// Token: 0x17003B6F RID: 15215
		// (get) Token: 0x0600C53E RID: 50494 RVA: 0x004F894D File Offset: 0x004F6B4D
		// (set) Token: 0x0600C53F RID: 50495 RVA: 0x004F8955 File Offset: 0x004F6B55
		public string Alias
		{
			get
			{
				return this.aliasField;
			}
			set
			{
				this.aliasField = value;
			}
		}

		// Token: 0x04007420 RID: 29728
		private int jobIDField;

		// Token: 0x04007421 RID: 29729
		private string commentField;

		// Token: 0x04007422 RID: 29730
		private RequestStatus jobStatusField;

		// Token: 0x04007423 RID: 29731
		private string aliasField;
	}
}

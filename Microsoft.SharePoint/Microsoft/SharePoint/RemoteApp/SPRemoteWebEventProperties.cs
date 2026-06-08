using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x0200138A RID: 5002
	[DataContract(Name = "RemoteWebEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
	[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
	[DebuggerStepThrough]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPRemoteWebEventProperties
	{
		// Token: 0x17003CB3 RID: 15539
		// (get) Token: 0x0600C899 RID: 51353 RVA: 0x005062BA File Offset: 0x005044BA
		// (set) Token: 0x0600C89A RID: 51354 RVA: 0x005062C2 File Offset: 0x005044C2
		[DataMember]
		public string FullUrl
		{
			get
			{
				return this.fullUrlField;
			}
			internal set
			{
				this.fullUrlField = value;
			}
		}

		// Token: 0x17003CB4 RID: 15540
		// (get) Token: 0x0600C89B RID: 51355 RVA: 0x005062CB File Offset: 0x005044CB
		// (set) Token: 0x0600C89C RID: 51356 RVA: 0x005062D3 File Offset: 0x005044D3
		[DataMember]
		public string ServerRelativeUrl
		{
			get
			{
				return this.serverRelativeUrlField;
			}
			internal set
			{
				this.serverRelativeUrlField = value;
			}
		}

		// Token: 0x17003CB5 RID: 15541
		// (get) Token: 0x0600C89D RID: 51357 RVA: 0x005062DC File Offset: 0x005044DC
		// (set) Token: 0x0600C89E RID: 51358 RVA: 0x005062E4 File Offset: 0x005044E4
		[DataMember]
		public string NewServerRelativeUrl
		{
			get
			{
				return this.newServerRelativeUrlField;
			}
			internal set
			{
				this.newServerRelativeUrlField = value;
			}
		}

		// Token: 0x0400816B RID: 33131
		private string fullUrlField;

		// Token: 0x0400816C RID: 33132
		private string serverRelativeUrlField;

		// Token: 0x0400816D RID: 33133
		private string newServerRelativeUrlField;
	}
}

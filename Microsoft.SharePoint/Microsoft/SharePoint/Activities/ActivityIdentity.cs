using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200020B RID: 523
	[ClientCallableType(ServerTypeId = "AEC235B8-F25C-4A38-B493-FD9CF2819F72", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class ActivityIdentity
	{
		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001C6F RID: 7279 RVA: 0x001C5827 File Offset: 0x001C3A27
		// (set) Token: 0x06001C70 RID: 7280 RVA: 0x001C582F File Offset: 0x001C3A2F
		[DataMember]
		[ClientCallable(Name = "name")]
		public string Name { get; set; }

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001C71 RID: 7281 RVA: 0x001C5838 File Offset: 0x001C3A38
		// (set) Token: 0x06001C72 RID: 7282 RVA: 0x001C5840 File Offset: 0x001C3A40
		[ClientCallable(Name = "email")]
		[DataMember]
		public string Email { get; set; }

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001C73 RID: 7283 RVA: 0x001C5849 File Offset: 0x001C3A49
		// (set) Token: 0x06001C74 RID: 7284 RVA: 0x001C5851 File Offset: 0x001C3A51
		[DataMember]
		[ClientCallable(Name = "userPrincipalName")]
		public string UserPrincipalName { get; set; }

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001C75 RID: 7285 RVA: 0x001C585A File Offset: 0x001C3A5A
		// (set) Token: 0x06001C76 RID: 7286 RVA: 0x001C5862 File Offset: 0x001C3A62
		[DataMember]
		public string UserKey { get; set; }
	}
}

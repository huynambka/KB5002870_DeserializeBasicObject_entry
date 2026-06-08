using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200020A RID: 522
	[DataContract]
	[ClientCallableType(ServerTypeId = "36D4B4DD-0113-4ADB-B5D8-F949278A307F", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class GetCommentFacet
	{
		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001C68 RID: 7272 RVA: 0x001C57EC File Offset: 0x001C39EC
		// (set) Token: 0x06001C69 RID: 7273 RVA: 0x001C57F4 File Offset: 0x001C39F4
		[ClientCallable(Name = "isReply")]
		[DataMember]
		public bool IsReply { get; internal set; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001C6A RID: 7274 RVA: 0x001C57FD File Offset: 0x001C39FD
		// (set) Token: 0x06001C6B RID: 7275 RVA: 0x001C5805 File Offset: 0x001C3A05
		[ClientCallable(Name = "participants")]
		public List<ActivityIdentity> Participants { get; internal set; }

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x001C580E File Offset: 0x001C3A0E
		// (set) Token: 0x06001C6D RID: 7277 RVA: 0x001C5816 File Offset: 0x001C3A16
		[ClientCallable(Name = "parentAuthor")]
		public Microsoft.SharePoint.Sharing.Principal ParentAuthor { get; internal set; }
	}
}

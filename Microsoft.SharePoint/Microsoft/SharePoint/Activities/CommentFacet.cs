using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000200 RID: 512
	[DataContract]
	[ClientCallableType(ServerTypeId = "35CC064A-D3D3-4E79-BF4E-6EC85437AE70", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class CommentFacet
	{
		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001C3E RID: 7230 RVA: 0x001C568C File Offset: 0x001C388C
		// (set) Token: 0x06001C3F RID: 7231 RVA: 0x001C5694 File Offset: 0x001C3894
		[DataMember]
		[ClientCallableProperty(Name = "commentText")]
		public string CommentText { get; set; }

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001C40 RID: 7232 RVA: 0x001C569D File Offset: 0x001C389D
		// (set) Token: 0x06001C41 RID: 7233 RVA: 0x001C56A5 File Offset: 0x001C38A5
		[ClientCallableProperty(Name = "parentAuthor")]
		[DataMember]
		public ActivityClientIdentity ParentAuthor { get; set; }

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06001C42 RID: 7234 RVA: 0x001C56AE File Offset: 0x001C38AE
		// (set) Token: 0x06001C43 RID: 7235 RVA: 0x001C56B6 File Offset: 0x001C38B6
		[ClientCallableProperty(Name = "participants")]
		[DataMember]
		public ActivityClientIdentity[] Participants { get; set; }
	}
}

using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000201 RID: 513
	[ClientCallableType(ServerTypeId = "D4B454B0-FA53-4C71-A34B-E349EDA5ED1D", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[DataContract]
	internal sealed class MentionFacet
	{
		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x001C56C7 File Offset: 0x001C38C7
		// (set) Token: 0x06001C46 RID: 7238 RVA: 0x001C56CF File Offset: 0x001C38CF
		[DataMember]
		[ClientCallableProperty(Name = "mentionees")]
		public ActivityClientIdentity[] Mentionees { get; set; }

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x001C56D8 File Offset: 0x001C38D8
		// (set) Token: 0x06001C48 RID: 7240 RVA: 0x001C56E0 File Offset: 0x001C38E0
		[ClientCallableProperty(Name = "commentContentId")]
		[DataMember]
		public string CommentContentId { get; set; }
	}
}

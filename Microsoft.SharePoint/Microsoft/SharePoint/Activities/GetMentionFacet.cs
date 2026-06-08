using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200020C RID: 524
	[ClientCallableType(ServerTypeId = "0EB235B9-F25C-4A38-B403-FD9CF2819F72", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[DataContract]
	internal sealed class GetMentionFacet
	{
		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x001C5873 File Offset: 0x001C3A73
		// (set) Token: 0x06001C79 RID: 7289 RVA: 0x001C587B File Offset: 0x001C3A7B
		[DataMember]
		[ClientCallable(Name = "mentionees")]
		public List<ActivityIdentity> Mentionees { get; internal set; }
	}
}

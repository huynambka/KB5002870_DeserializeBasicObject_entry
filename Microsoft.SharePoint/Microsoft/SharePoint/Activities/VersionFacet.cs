using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000208 RID: 520
	[DataContract]
	[ClientCallableType(ServerTypeId = "7ED6FD4F-1320-4C2F-ABDE-DCBE1CD408B2", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class VersionFacet
	{
		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x001C57BA File Offset: 0x001C39BA
		// (set) Token: 0x06001C63 RID: 7267 RVA: 0x001C57C2 File Offset: 0x001C39C2
		[ClientCallable(Name = "newVersion")]
		public string NewVersion { get; internal set; }
	}
}

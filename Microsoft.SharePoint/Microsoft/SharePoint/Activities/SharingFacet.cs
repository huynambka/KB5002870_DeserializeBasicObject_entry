using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000204 RID: 516
	[DataContract]
	[ClientCallableType(ServerTypeId = "48C88AA0-072E-4D62-B53A-DD6AA09AB53B", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class SharingFacet
	{
		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x001C5734 File Offset: 0x001C3934
		// (set) Token: 0x06001C53 RID: 7251 RVA: 0x001C573C File Offset: 0x001C393C
		[DataMember]
		[ClientCallableProperty(Name = "recipients")]
		public List<ActivityIdentity> Recipients { get; internal set; }

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06001C54 RID: 7252 RVA: 0x001C5745 File Offset: 0x001C3945
		// (set) Token: 0x06001C55 RID: 7253 RVA: 0x001C574D File Offset: 0x001C394D
		[ClientCallableProperty(Name = "sharingType")]
		[DataMember]
		public string SharingType { get; internal set; }
	}
}

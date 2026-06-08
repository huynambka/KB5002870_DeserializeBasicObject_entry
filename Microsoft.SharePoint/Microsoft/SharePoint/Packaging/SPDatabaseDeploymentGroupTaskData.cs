using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration.DatabaseProvider;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D97 RID: 7575
	[DataContract]
	internal class SPDatabaseDeploymentGroupTaskData : SPAppDeploymentGroupTaskData
	{
		// Token: 0x17005AB2 RID: 23218
		// (get) Token: 0x06012B73 RID: 76659 RVA: 0x0072AED5 File Offset: 0x007290D5
		// (set) Token: 0x06012B74 RID: 76660 RVA: 0x0072AEDD File Offset: 0x007290DD
		[DataMember]
		internal SqlAuthenticationMode RequiredSqlAuthMode { get; set; }

		// Token: 0x17005AB3 RID: 23219
		// (get) Token: 0x06012B75 RID: 76661 RVA: 0x0072AEE6 File Offset: 0x007290E6
		// (set) Token: 0x06012B76 RID: 76662 RVA: 0x0072AEEE File Offset: 0x007290EE
		[DataMember]
		internal string PackageType { get; set; }

		// Token: 0x17005AB4 RID: 23220
		// (get) Token: 0x06012B77 RID: 76663 RVA: 0x0072AEF7 File Offset: 0x007290F7
		// (set) Token: 0x06012B78 RID: 76664 RVA: 0x0072AEFF File Offset: 0x007290FF
		[DataMember]
		internal string Collation { get; set; }
	}
}

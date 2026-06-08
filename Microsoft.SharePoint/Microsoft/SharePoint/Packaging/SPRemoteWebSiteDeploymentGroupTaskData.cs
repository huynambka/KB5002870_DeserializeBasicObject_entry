using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DA8 RID: 7592
	[DataContract]
	internal class SPRemoteWebSiteDeploymentGroupTaskData : SPAppDeploymentGroupTaskData
	{
		// Token: 0x17005ACE RID: 23246
		// (get) Token: 0x06012C3D RID: 76861 RVA: 0x00730609 File Offset: 0x0072E809
		// (set) Token: 0x06012C3E RID: 76862 RVA: 0x00730611 File Offset: 0x0072E811
		[DataMember]
		public Version PackageVersion { get; set; }

		// Token: 0x17005ACF RID: 23247
		// (get) Token: 0x06012C3F RID: 76863 RVA: 0x0073061A File Offset: 0x0072E81A
		// (set) Token: 0x06012C40 RID: 76864 RVA: 0x00730622 File Offset: 0x0072E822
		[DataMember]
		public bool IsAutoDeployedPrincipal { get; set; }
	}
}

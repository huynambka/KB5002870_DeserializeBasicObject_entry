using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DAE RID: 7598
	[DataContract]
	internal class SPTargetWebAppDeploymentGroupTaskData : SPAppDeploymentGroupTaskData
	{
		// Token: 0x17005AD8 RID: 23256
		// (get) Token: 0x06012C71 RID: 76913 RVA: 0x007313E2 File Offset: 0x0072F5E2
		// (set) Token: 0x06012C72 RID: 76914 RVA: 0x007313EA File Offset: 0x0072F5EA
		internal bool IsClientSideSolution
		{
			get
			{
				return this.isClientSideSolution;
			}
			set
			{
				this.isClientSideSolution = value;
			}
		}

		// Token: 0x0400C578 RID: 50552
		[DataMember]
		private bool isClientSideSolution;
	}
}

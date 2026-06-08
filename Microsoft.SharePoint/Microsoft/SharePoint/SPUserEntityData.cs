using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016EA RID: 5866
	[ClientCallableType(Name = "UserEntityData", ServerTypeId = "{a8f3dda1-bc41-46fa-a5e5-683853a83d5a}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal class SPUserEntityData
	{
		// Token: 0x17004917 RID: 18711
		// (get) Token: 0x0600EEDF RID: 61151 RVA: 0x005D999D File Offset: 0x005D7B9D
		// (set) Token: 0x0600EEE0 RID: 61152 RVA: 0x005D99A5 File Offset: 0x005D7BA5
		[ClientCallable(Name = "Title")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public string Name { get; set; }

		// Token: 0x17004918 RID: 18712
		// (get) Token: 0x0600EEE1 RID: 61153 RVA: 0x005D99AE File Offset: 0x005D7BAE
		// (set) Token: 0x0600EEE2 RID: 61154 RVA: 0x005D99B6 File Offset: 0x005D7BB6
		[ClientCallable]
		public string Email { get; set; }

		// Token: 0x17004919 RID: 18713
		// (get) Token: 0x0600EEE3 RID: 61155 RVA: 0x005D99BF File Offset: 0x005D7BBF
		// (set) Token: 0x0600EEE4 RID: 61156 RVA: 0x005D99C7 File Offset: 0x005D7BC7
		[ClientCallable]
		public string LoginName { get; set; }
	}
}

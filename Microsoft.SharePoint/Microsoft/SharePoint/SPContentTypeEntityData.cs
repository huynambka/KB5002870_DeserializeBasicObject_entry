using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001309 RID: 4873
	[ClientCallableType(Name = "ContentTypeEntityData", ServerTypeId = "30e94405-dfd3-472e-b5d7-637ce8e9586c", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal class SPContentTypeEntityData
	{
		// Token: 0x170039FD RID: 14845
		// (get) Token: 0x0600C1CA RID: 49610 RVA: 0x004E5F9B File Offset: 0x004E419B
		// (set) Token: 0x0600C1CB RID: 49611 RVA: 0x004E5FA3 File Offset: 0x004E41A3
		[ClientCallable]
		public string ParentContentTypeId { get; set; }

		// Token: 0x170039FE RID: 14846
		// (get) Token: 0x0600C1CC RID: 49612 RVA: 0x004E5FAC File Offset: 0x004E41AC
		// (set) Token: 0x0600C1CD RID: 49613 RVA: 0x004E5FB4 File Offset: 0x004E41B4
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string Name { get; set; }

		// Token: 0x170039FF RID: 14847
		// (get) Token: 0x0600C1CE RID: 49614 RVA: 0x004E5FBD File Offset: 0x004E41BD
		// (set) Token: 0x0600C1CF RID: 49615 RVA: 0x004E5FC5 File Offset: 0x004E41C5
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinLength, Value = 1)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
		[ClientCallable]
		public string Group { get; set; }

		// Token: 0x17003A00 RID: 14848
		// (get) Token: 0x0600C1D0 RID: 49616 RVA: 0x004E5FCE File Offset: 0x004E41CE
		// (set) Token: 0x0600C1D1 RID: 49617 RVA: 0x004E5FD6 File Offset: 0x004E41D6
		[ClientCallable]
		public string Description { get; set; }
	}
}

using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001718 RID: 5912
	[ClientCallableType(Name = "WebInfoCreationInformation", ServerTypeId = "{5143cf01-79b3-425c-96b2-6e8b34a45d03}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true)]
	internal class SPWebInfoCreationInformation
	{
		// Token: 0x17004B57 RID: 19287
		// (get) Token: 0x0600F483 RID: 62595 RVA: 0x005FB123 File Offset: 0x005F9323
		// (set) Token: 0x0600F484 RID: 62596 RVA: 0x005FB12B File Offset: 0x005F932B
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string Url { get; set; }

		// Token: 0x17004B58 RID: 19288
		// (get) Token: 0x0600F485 RID: 62597 RVA: 0x005FB134 File Offset: 0x005F9334
		// (set) Token: 0x0600F486 RID: 62598 RVA: 0x005FB13C File Offset: 0x005F933C
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x17004B59 RID: 19289
		// (get) Token: 0x0600F487 RID: 62599 RVA: 0x005FB145 File Offset: 0x005F9345
		// (set) Token: 0x0600F488 RID: 62600 RVA: 0x005FB14D File Offset: 0x005F934D
		[ClientCallable]
		public string Description { get; set; }

		// Token: 0x17004B5A RID: 19290
		// (get) Token: 0x0600F489 RID: 62601 RVA: 0x005FB156 File Offset: 0x005F9356
		// (set) Token: 0x0600F48A RID: 62602 RVA: 0x005FB15E File Offset: 0x005F935E
		[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
		public uint Language { get; set; }

		// Token: 0x17004B5B RID: 19291
		// (get) Token: 0x0600F48B RID: 62603 RVA: 0x005FB167 File Offset: 0x005F9367
		// (set) Token: 0x0600F48C RID: 62604 RVA: 0x005FB16F File Offset: 0x005F936F
		[ClientCallable]
		public string WebTemplate { get; set; }

		// Token: 0x17004B5C RID: 19292
		// (get) Token: 0x0600F48D RID: 62605 RVA: 0x005FB178 File Offset: 0x005F9378
		// (set) Token: 0x0600F48E RID: 62606 RVA: 0x005FB180 File Offset: 0x005F9380
		[ClientCallable]
		public bool UseUniquePermissions { get; set; }
	}
}

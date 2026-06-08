using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001308 RID: 4872
	[ClientCallableType(Name = "ContentTypeCreationInformation", ServerTypeId = "168f3091-4554-4f14-8866-b20d48e45b54", ValueObject = true)]
	internal class SPContentTypeCreationInformation
	{
		// Token: 0x170039F8 RID: 14840
		// (get) Token: 0x0600C1BF RID: 49599 RVA: 0x004E5F3E File Offset: 0x004E413E
		// (set) Token: 0x0600C1C0 RID: 49600 RVA: 0x004E5F46 File Offset: 0x004E4146
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "listNotNull", Type = ClientCallableConstraintType.Custom, Value = "The list the parent content type belongs to MUST be null.")]
		public SPContentType ParentContentType { get; set; }

		// Token: 0x170039F9 RID: 14841
		// (get) Token: 0x0600C1C1 RID: 49601 RVA: 0x004E5F4F File Offset: 0x004E414F
		// (set) Token: 0x0600C1C2 RID: 49602 RVA: 0x004E5F57 File Offset: 0x004E4157
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public string Name { get; set; }

		// Token: 0x170039FA RID: 14842
		// (get) Token: 0x0600C1C3 RID: 49603 RVA: 0x004E5F60 File Offset: 0x004E4160
		// (set) Token: 0x0600C1C4 RID: 49604 RVA: 0x004E5F68 File Offset: 0x004E4168
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinLength, Value = 1)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
		[ClientCallable]
		public string Group { get; set; }

		// Token: 0x170039FB RID: 14843
		// (get) Token: 0x0600C1C5 RID: 49605 RVA: 0x004E5F71 File Offset: 0x004E4171
		// (set) Token: 0x0600C1C6 RID: 49606 RVA: 0x004E5F79 File Offset: 0x004E4179
		[ClientCallable]
		public string Description { get; set; }

		// Token: 0x170039FC RID: 14844
		// (get) Token: 0x0600C1C7 RID: 49607 RVA: 0x004E5F82 File Offset: 0x004E4182
		// (set) Token: 0x0600C1C8 RID: 49608 RVA: 0x004E5F8A File Offset: 0x004E418A
		[ClientCallable]
		public string Id { get; set; }
	}
}

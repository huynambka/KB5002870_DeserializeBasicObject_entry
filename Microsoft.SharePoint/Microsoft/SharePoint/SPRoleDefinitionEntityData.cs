using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200160E RID: 5646
	[ClientCallableType(Name = "RoleDefinitionEntityData", ServerTypeId = "{0fe30e07-e34c-4e7f-b268-181000618a50}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
	internal class SPRoleDefinitionEntityData
	{
		// Token: 0x17004650 RID: 18000
		// (get) Token: 0x0600E628 RID: 58920 RVA: 0x005A67AF File Offset: 0x005A49AF
		// (set) Token: 0x0600E629 RID: 58921 RVA: 0x005A67B7 File Offset: 0x005A49B7
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
		[ClientCallableConstraint(FixedId = "InvalidChars", Type = ClientCallableConstraintType.Custom, Value = "MUST not contain any of the following characters: /\\[]:|<>+=;,?*'\"@", Sequence = 3)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 1)]
		[ClientCallable]
		public string Name { get; set; }

		// Token: 0x17004651 RID: 18001
		// (get) Token: 0x0600E62A RID: 58922 RVA: 0x005A67C0 File Offset: 0x005A49C0
		// (set) Token: 0x0600E62B RID: 58923 RVA: 0x005A67C8 File Offset: 0x005A49C8
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 512)]
		[ClientCallable]
		public string Description { get; set; }

		// Token: 0x17004652 RID: 18002
		// (get) Token: 0x0600E62C RID: 58924 RVA: 0x005A67D1 File Offset: 0x005A49D1
		// (set) Token: 0x0600E62D RID: 58925 RVA: 0x005A67D9 File Offset: 0x005A49D9
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable(Name = "BasePermissions")]
		public SPBasePermissions_Client BasePermissions { get; set; }
	}
}

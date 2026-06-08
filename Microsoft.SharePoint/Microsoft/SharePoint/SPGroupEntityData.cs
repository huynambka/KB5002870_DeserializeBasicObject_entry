using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014AB RID: 5291
	[ClientCallableType(Name = "GroupEntityData", ServerTypeId = "{0a72c1d0-013f-4659-bb0f-af08f1ead17a}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal class SPGroupEntityData
	{
		// Token: 0x1700419D RID: 16797
		// (get) Token: 0x0600D684 RID: 54916 RVA: 0x0054C7B2 File Offset: 0x0054A9B2
		// (set) Token: 0x0600D685 RID: 54917 RVA: 0x0054C7BA File Offset: 0x0054A9BA
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "reqex1", Type = ClientCallableConstraintType.RegularExpression, Value = "[^\\s\"/\\\\\\[\\]:|<>+=;,?*'@]+[^\"/\\\\\\[\\]:|<>+=;,?*'@]*", Sequence = 1)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 3)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
		public string LoginName { get; set; }

		// Token: 0x1700419E RID: 16798
		// (get) Token: 0x0600D686 RID: 54918 RVA: 0x0054C7C3 File Offset: 0x0054A9C3
		// (set) Token: 0x0600D687 RID: 54919 RVA: 0x0054C7CB File Offset: 0x0054A9CB
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 3)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
		[ClientCallableConstraint(FixedId = "reqex1", Type = ClientCallableConstraintType.RegularExpression, Value = "[^\\s\"/\\\\\\[\\]:|<>+=;,?*'@]+[^\"/\\\\\\[\\]:|<>+=;,?*'@]*", Sequence = 1)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x1700419F RID: 16799
		// (get) Token: 0x0600D688 RID: 54920 RVA: 0x0054C7D4 File Offset: 0x0054A9D4
		// (set) Token: 0x0600D689 RID: 54921 RVA: 0x0054C7DC File Offset: 0x0054A9DC
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 512)]
		public string Description { get; set; }
	}
}

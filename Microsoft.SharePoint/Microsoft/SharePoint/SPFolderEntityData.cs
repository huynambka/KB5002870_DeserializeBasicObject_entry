using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x02001494 RID: 5268
	[ClientCallableType(Name = "FolderEntityData", ServerTypeId = "{0ffbd1db-e28a-42aa-a6ba-ccf4f2626a6b}", ClientLibraryTargets = ClientLibraryTargets.JavaScript | ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
	internal class SPFolderEntityData
	{
		// Token: 0x17004146 RID: 16710
		// (get) Token: 0x0600D5A2 RID: 54690 RVA: 0x0054908B File Offset: 0x0054728B
		// (set) Token: 0x0600D5A3 RID: 54691 RVA: 0x00549093 File Offset: 0x00547293
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[PoundPercentUnsafe(ID = "a81cecf6-6c7c-4f8f-a264-382ff21c03ef")]
		public string ServerRelativeUrl { get; set; }

		// Token: 0x17004147 RID: 16711
		// (get) Token: 0x0600D5A4 RID: 54692 RVA: 0x0054909C File Offset: 0x0054729C
		// (set) Token: 0x0600D5A5 RID: 54693 RVA: 0x005490A4 File Offset: 0x005472A4
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public bool Overwrite { get; set; }
	}
}

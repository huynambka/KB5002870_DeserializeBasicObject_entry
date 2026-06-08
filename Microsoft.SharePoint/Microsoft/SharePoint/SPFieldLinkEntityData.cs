using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200130D RID: 4877
	[ClientCallableType(Name = "FieldLinkEntityData", ServerTypeId = "60ef85b1-1d32-49a1-8d99-c6f66f84fb0a", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
	internal class SPFieldLinkEntityData
	{
		// Token: 0x17003A27 RID: 14887
		// (get) Token: 0x0600C24D RID: 49741 RVA: 0x004E9CC0 File Offset: 0x004E7EC0
		// (set) Token: 0x0600C24E RID: 49742 RVA: 0x004E9CC8 File Offset: 0x004E7EC8
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public string FieldInternalName { get; set; }

		// Token: 0x17003A28 RID: 14888
		// (get) Token: 0x0600C24F RID: 49743 RVA: 0x004E9CD1 File Offset: 0x004E7ED1
		// (set) Token: 0x0600C250 RID: 49744 RVA: 0x004E9CD9 File Offset: 0x004E7ED9
		[ClientCallable]
		public bool Hidden { get; set; }

		// Token: 0x17003A29 RID: 14889
		// (get) Token: 0x0600C251 RID: 49745 RVA: 0x004E9CE2 File Offset: 0x004E7EE2
		// (set) Token: 0x0600C252 RID: 49746 RVA: 0x004E9CEA File Offset: 0x004E7EEA
		[ClientCallable]
		public bool Required { get; set; }
	}
}

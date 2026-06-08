using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200130C RID: 4876
	[ClientCallableType(Name = "FieldLinkCreationInformation", ServerTypeId = "63fb2c92-8f65-4bbb-a658-b6cd294403f4", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ValueObject = true)]
	internal class SPFieldLinkCreationInformation
	{
		// Token: 0x17003A26 RID: 14886
		// (get) Token: 0x0600C24A RID: 49738 RVA: 0x004E9CA7 File Offset: 0x004E7EA7
		// (set) Token: 0x0600C24B RID: 49739 RVA: 0x004E9CAF File Offset: 0x004E7EAF
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPField Field { get; set; }
	}
}

using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D25 RID: 7461
	[ClientCallableType(Name = "MenuNodeType", ValueObject = false, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{B85A901B-328E-4378-922F-4F9AE35B36E2}")]
	public enum EditableAspMenuNodeType
	{
		// Token: 0x0400C2B9 RID: 49849
		SimpleLink,
		// Token: 0x0400C2BA RID: 49850
		FriendlyUrl
	}
}

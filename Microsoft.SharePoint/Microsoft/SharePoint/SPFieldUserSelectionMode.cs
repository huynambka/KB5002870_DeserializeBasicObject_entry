using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020013F9 RID: 5113
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldUserSelectionMode", ServerTypeId = "{8A8096E8-E1D2-46f7-9851-6C47C5DA92BB}")]
	public enum SPFieldUserSelectionMode
	{
		// Token: 0x04008376 RID: 33654
		PeopleOnly,
		// Token: 0x04008377 RID: 33655
		PeopleAndGroups
	}
}

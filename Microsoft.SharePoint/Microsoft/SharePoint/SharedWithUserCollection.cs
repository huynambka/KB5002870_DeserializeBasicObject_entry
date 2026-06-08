using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020012C3 RID: 4803
	[ClientCallableType(ServerTypeId = "{C60FA59C-1DE9-4B4F-A6ED-2B4B625FF300}", CollectionChildItemType = typeof(SharedWithUser), ValueObject = true)]
	internal sealed class SharedWithUserCollection : List<SharedWithUser>
	{
	}
}

using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200132E RID: 4910
	[ClientCallableType(ServerTypeId = "{8085C8A0-AC08-44C8-AC9F-8A35540B34D1}", Name = "CustomActionElementCollection", CollectionChildItemType = typeof(SPCustomActionElement), ValueObject = true)]
	internal sealed class SPCustomActionElementCollection : List<SPCustomActionElement>
	{
	}
}

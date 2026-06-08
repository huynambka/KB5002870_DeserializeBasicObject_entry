using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x02003680 RID: 13952
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface IParseContextMetadataObject
	{
		// Token: 0x1700A578 RID: 42360
		// (get) Token: 0x0602052F RID: 132399
		uint InternalId { get; }

		// Token: 0x1700A579 RID: 42361
		// (get) Token: 0x06020530 RID: 132400
		string Name { get; }
	}
}

using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003668 RID: 13928
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class IdentifierConstants
	{
		// Token: 0x0401A666 RID: 108134
		internal const string SpGetIdentifierById = "proc_ar_GetIdentifierById";

		// Token: 0x0401A667 RID: 108135
		internal const string SpCreateIdentifier = "proc_ar_CreateIdentifier";

		// Token: 0x0401A668 RID: 108136
		internal const string SpUpdateIdentifierById = "proc_ar_UpdateIdentifierById";

		// Token: 0x0401A669 RID: 108137
		internal const string SpDeleteIdentifierById = "proc_ar_DeleteIdentifierById";

		// Token: 0x0401A66A RID: 108138
		internal const string SpGetIdentifiersForEntityId = "proc_ar_GetIdentifiersForEntityWithCount";

		// Token: 0x0401A66B RID: 108139
		internal const string ColNameTypeName = "TypeName";

		// Token: 0x0401A66C RID: 108140
		internal const string ColNameEntityId = "EntityId";

		// Token: 0x0401A66D RID: 108141
		internal const string ColNameOrdinalNumber = "OrdinalNumber";

		// Token: 0x0401A66E RID: 108142
		internal const string ParamNameTypeName = "@TypeName";

		// Token: 0x0401A66F RID: 108143
		internal const string ParamNameEntityId = "@EntityId";

		// Token: 0x0401A670 RID: 108144
		internal const string ParamNameOrdinalNumber = "@OrdinalNumber";

		// Token: 0x0401A671 RID: 108145
		internal const string ParamNameDeleteActiveReferences = "@DeleteActiveReferences";

		// Token: 0x0401A672 RID: 108146
		internal const int MaxIdentifierCount = 5000;

		// Token: 0x0401A673 RID: 108147
		internal const int MaxIdentifiersPerEntity = 20;

		// Token: 0x0401A674 RID: 108148
		internal const int CannotAlterIdentifierSetOnAnActiveEntity = -700;
	}
}

using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003673 RID: 13939
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class ModelConstants
	{
		// Token: 0x0401A7C0 RID: 108480
		internal const string SpGetModelById = "proc_ar_GetModelById";

		// Token: 0x0401A7C1 RID: 108481
		internal const string SpGetModelsByEntityId = "proc_ar_GetModelsByEntityId";

		// Token: 0x0401A7C2 RID: 108482
		internal const string SpCreateModel = "proc_ar_CreateModel";

		// Token: 0x0401A7C3 RID: 108483
		internal const string SpDeleteModelById = "proc_ar_DeleteModelById";

		// Token: 0x0401A7C4 RID: 108484
		internal const string SpUpdateModelById = "proc_ar_UpdateModelById";

		// Token: 0x0401A7C5 RID: 108485
		internal const string SpAddEntity = "proc_ar_AddEntity";

		// Token: 0x0401A7C6 RID: 108486
		internal const string SpRemoveEntity = "proc_ar_RemoveEntity";

		// Token: 0x0401A7C7 RID: 108487
		internal const string SpGetModelsByName = "proc_ar_GetModelsByName";

		// Token: 0x0401A7C8 RID: 108488
		internal const string ParamNameUseWildcard = "@UseWildcard";

		// Token: 0x0401A7C9 RID: 108489
		internal const string ParamNameModelName = "@ModelName";

		// Token: 0x0401A7CA RID: 108490
		internal const string ParamNameModelId = "@ModelId";

		// Token: 0x0401A7CB RID: 108491
		internal const string ParamNameClassId = "@ClassId";

		// Token: 0x0401A7CC RID: 108492
		internal const string ParamNameAllowOrphanedEntities = "@AllowOrphanedEntities";
	}
}

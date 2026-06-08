using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x0200365F RID: 13919
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class ActionConstants
	{
		// Token: 0x0401A58D RID: 107917
		internal const string SpGetActionById = "proc_ar_GetActionById";

		// Token: 0x0401A58E RID: 107918
		internal const string SpUpdateActionById = "proc_ar_UpdateActionById";

		// Token: 0x0401A58F RID: 107919
		internal const string SpCreateAction = "proc_ar_CreateAction";

		// Token: 0x0401A590 RID: 107920
		internal const string SpDeleteActionById = "proc_ar_DeleteActionById";

		// Token: 0x0401A591 RID: 107921
		internal const string SpGetActionParametersForActionId = "proc_ar_GetActionParametersForActionWithCount";

		// Token: 0x0401A592 RID: 107922
		internal const string SpGetActionsForEntityId = "proc_ar_GetActionsForEntityWithCount";

		// Token: 0x0401A593 RID: 107923
		internal const string ColNamePosition = "Position";

		// Token: 0x0401A594 RID: 107924
		internal const string ColNameIsDisplayed = "IsDisplayed";

		// Token: 0x0401A595 RID: 107925
		internal const string ColNameIsOpenedInNewWindow = "IsOpenedInNewWindow";

		// Token: 0x0401A596 RID: 107926
		internal const string ColNameUrl = "Url";

		// Token: 0x0401A597 RID: 107927
		internal const string ColNameImageUrl = "Icon";

		// Token: 0x0401A598 RID: 107928
		internal const string ColNameEntityId = "EntityId";

		// Token: 0x0401A599 RID: 107929
		internal const string ColNameActionId = "ActionId";

		// Token: 0x0401A59A RID: 107930
		internal const string ParamNameEntityId = "@EntityId";

		// Token: 0x0401A59B RID: 107931
		internal const string ParamNameActionName = "@ActionName";

		// Token: 0x0401A59C RID: 107932
		internal const string ParamNamePosition = "@Position";

		// Token: 0x0401A59D RID: 107933
		internal const string ParamNameIsDisplayed = "@IsDisplayed";

		// Token: 0x0401A59E RID: 107934
		internal const string ParamNameIsOpenedInNewWindow = "@IsOpenedInNewWindow";

		// Token: 0x0401A59F RID: 107935
		internal const string ParamNameIcon = "@Icon";

		// Token: 0x0401A5A0 RID: 107936
		internal const string ParamNameUrl = "@Url";

		// Token: 0x0401A5A1 RID: 107937
		internal const int MaxActionsPerEntity = 20;

		// Token: 0x0401A5A2 RID: 107938
		internal const int MaxActionCount = 5000;
	}
}

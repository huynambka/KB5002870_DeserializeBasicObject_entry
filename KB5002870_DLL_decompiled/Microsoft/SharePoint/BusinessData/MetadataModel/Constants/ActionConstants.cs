using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ActionConstants
{
	internal const string SpGetActionById = "proc_ar_GetActionById";

	internal const string SpUpdateActionById = "proc_ar_UpdateActionById";

	internal const string SpCreateAction = "proc_ar_CreateAction";

	internal const string SpDeleteActionById = "proc_ar_DeleteActionById";

	internal const string SpGetActionParametersForActionId = "proc_ar_GetActionParametersForActionWithCount";

	internal const string SpGetActionsForEntityId = "proc_ar_GetActionsForEntityWithCount";

	internal const string ColNamePosition = "Position";

	internal const string ColNameIsDisplayed = "IsDisplayed";

	internal const string ColNameIsOpenedInNewWindow = "IsOpenedInNewWindow";

	internal const string ColNameUrl = "Url";

	internal const string ColNameImageUrl = "Icon";

	internal const string ColNameEntityId = "EntityId";

	internal const string ColNameActionId = "ActionId";

	internal const string ParamNameEntityId = "@EntityId";

	internal const string ParamNameActionName = "@ActionName";

	internal const string ParamNamePosition = "@Position";

	internal const string ParamNameIsDisplayed = "@IsDisplayed";

	internal const string ParamNameIsOpenedInNewWindow = "@IsOpenedInNewWindow";

	internal const string ParamNameIcon = "@Icon";

	internal const string ParamNameUrl = "@Url";

	internal const int MaxActionsPerEntity = 20;

	internal const int MaxActionCount = 5000;
}

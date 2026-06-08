using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ActionParameterConstants
{
	public const string IdOrdinalPropertyName = "IdOrdinal";

	internal const string SpGetActionParameterById = "proc_ar_GetActionParameterById";

	internal const string SpUpdateActionParameterById = "proc_ar_UpdateActionParameterById";

	internal const string SpCreateActionParameter = "proc_ar_CreateActionParameter";

	internal const string SpDeleteActionParameterById = "proc_ar_DeleteActionParameterById";

	internal const string SpGetActionParametersForActionId = "proc_ar_GetActionParametersForActionWithCount";

	internal const string ColNameIndex = "Index";

	internal const string ColNameActionId = "ActionId";

	internal const string ParamNameActionId = "@ActionId";

	internal const string ParamNameIndex = "@Index";

	internal const int MaxActionParametersPerAction = 20;

	internal const int MaxActionParameterCount = 20000;
}

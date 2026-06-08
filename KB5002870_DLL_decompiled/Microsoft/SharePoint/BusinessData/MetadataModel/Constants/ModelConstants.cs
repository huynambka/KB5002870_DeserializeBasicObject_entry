using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ModelConstants
{
	internal const string SpGetModelById = "proc_ar_GetModelById";

	internal const string SpGetModelsByEntityId = "proc_ar_GetModelsByEntityId";

	internal const string SpCreateModel = "proc_ar_CreateModel";

	internal const string SpDeleteModelById = "proc_ar_DeleteModelById";

	internal const string SpUpdateModelById = "proc_ar_UpdateModelById";

	internal const string SpAddEntity = "proc_ar_AddEntity";

	internal const string SpRemoveEntity = "proc_ar_RemoveEntity";

	internal const string SpGetModelsByName = "proc_ar_GetModelsByName";

	internal const string ParamNameUseWildcard = "@UseWildcard";

	internal const string ParamNameModelName = "@ModelName";

	internal const string ParamNameModelId = "@ModelId";

	internal const string ParamNameClassId = "@ClassId";

	internal const string ParamNameAllowOrphanedEntities = "@AllowOrphanedEntities";
}

using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class AssociationGroupConstants
{
	internal const string SpGetAssociationGroupById = "proc_ar_GetAssociationGroupById";

	internal const string SpGetAssociationGroupsForEntityId = "proc_ar_GetAssociationGroupsForEntityWithCount";

	internal const string SpCreateAssociationGroup = "proc_ar_CreateAssociationGroup";

	internal const string SpUpdateAssociationGroupById = "proc_ar_UpdateAssociationGroupById";

	internal const string SpDeleteAssociationGroupById = "proc_ar_DeleteAssociationGroupById";

	internal const string SpGetAssociationReferencesForAssociationGroupWithCount = "proc_ar_GetAssociationReferencesForAssociationGroupWithCount";

	internal const string SpCreateAssociationReference = "proc_ar_CreateAssociationReference";

	internal const string SpDeleteAssociationReferenceById = "proc_ar_DeleteAssociationReferenceById";

	internal const string ColNameEntityId = "EntityId";

	internal const string ColNameIsReverse = "IsReverse";

	internal const string ColNameAssociationGroupId = "AssociationGroupId";

	internal const string ColNameAssociationId = "AssociationId";

	internal const string ColName_AssociationName = "_AssociationName";

	internal const string ColName_AssociationEntityName = "_AssociationEntityName";

	internal const string ColName_AssociationEntityNamespace = "_AssociationEntityNamespace";

	internal const string ParamNameEntityId = "@EntityId";

	internal const string ParamNameAssociationGroupId = "@AssociationGroupId";

	internal const string ParamName_AssociationName = "@_AssociationName";

	internal const string ParamName_AssociationEntityName = "@_AssociationEntityName";

	internal const string ParamName_AssociationEntityNamespace = "@_AssociationEntityNamespace";

	internal const string ParamNameIsReverse = "@IsReverse";

	internal const int MaxAssociationGroupCount = 15000;

	internal const int MaxAssociationGroupsPerEntity = 100;

	internal const int MaxAssociationReferencesPerAssociationGroup = 20;
}

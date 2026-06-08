using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class AssociationConstants
{
	public const byte EntityRoleDestination = 1;

	public const byte EntityRoleSource = 0;

	internal const string SpGetAssociationById = "proc_ar_GetAssociationById";

	internal const string SpGetAssociationMembersInRoleWithCount = "proc_ar_GetAssociationMembersInRoleWithCount";

	internal const string SpGetAssociationsForEntityAndRoleWithCount = "proc_ar_GetAssociationsForEntityAndRoleWithCount";

	internal const string SpGetAssociationsForDataClassWithCount = "proc_ar_GetAssociationsForDataClassWithCount";

	internal const string SpGetAssociationsForMethodWithCount = "proc_ar_GetAssociationsForMethodWithCount";

	internal const string SpCreateAssociation = "proc_ar_CreateAssociation";

	internal const string SpUpdateAssociationById = "proc_ar_UpdateAssociationById";

	internal const string SpDeleteAssociationById = "proc_ar_DeleteAssociationById";

	internal const string ColNameEntityId = "EntityId";

	internal const string ColName_EntityName = "_EntityName";

	internal const string ColName_EntityNamespace = "_EntityNamespace";

	internal const string ColNameId = "Id";

	internal const string ColNameName = "Name";

	internal const string ColNameIsCached = "IsCached";

	internal const string ColNameMethodId = "MethodId";

	internal const string ColNameMethodInstanceType = "Type";

	internal const string ColNameReturnParameterId = "ReturnParameterId";

	internal const string ColNameAssociationGroupId = "AssociationGroupId";

	internal const string ParamNameAssociationId = "@AssociationId";

	internal const string ParamNameEntityRole = "@EntityRole";

	internal const string ParamNameSourceEntities = "@SourceEntities";

	internal const string ParamNameDestinationEntity = "@DestinationEntity";

	internal const string ParamNameDataClassId = "@ClassId";

	internal const string ParamNameEntityId = "@EntityId";

	internal const string ParamNameMethodId = "@MethodId";

	internal const string ParamNameActiveOnly = "@ActiveOnly";

	internal const int DuplicateSource = -300;

	internal const int MaxAssociationCount = 30000;
}

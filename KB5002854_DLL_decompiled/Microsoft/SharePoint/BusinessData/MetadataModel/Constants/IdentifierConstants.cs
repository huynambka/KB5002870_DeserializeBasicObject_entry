using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class IdentifierConstants
{
	internal const string SpGetIdentifierById = "proc_ar_GetIdentifierById";

	internal const string SpCreateIdentifier = "proc_ar_CreateIdentifier";

	internal const string SpUpdateIdentifierById = "proc_ar_UpdateIdentifierById";

	internal const string SpDeleteIdentifierById = "proc_ar_DeleteIdentifierById";

	internal const string SpGetIdentifiersForEntityId = "proc_ar_GetIdentifiersForEntityWithCount";

	internal const string ColNameTypeName = "TypeName";

	internal const string ColNameEntityId = "EntityId";

	internal const string ColNameOrdinalNumber = "OrdinalNumber";

	internal const string ParamNameTypeName = "@TypeName";

	internal const string ParamNameEntityId = "@EntityId";

	internal const string ParamNameOrdinalNumber = "@OrdinalNumber";

	internal const string ParamNameDeleteActiveReferences = "@DeleteActiveReferences";

	internal const int MaxIdentifierCount = 5000;

	internal const int MaxIdentifiersPerEntity = 20;

	internal const int CannotAlterIdentifierSetOnAnActiveEntity = -700;
}

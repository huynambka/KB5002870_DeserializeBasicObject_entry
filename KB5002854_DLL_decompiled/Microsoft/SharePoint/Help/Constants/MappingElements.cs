using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help.Constants;

[Obsolete("Use the HelpContextKey column of Help Content Types to store context keywords instead of using mapping files.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MappingElements
{
	public const string MapFilesThatRequireIBeIgnored = "filesThatRequireIBeIgnored";

	public const string MapFileThatRequiresIBeIgnored = "fileThatRequiresIBeIgnored";

	public const string MapKey = "key";

	public const string MapCollectionId = "collectionId";

	public const string MapContextId = "contextId";
}

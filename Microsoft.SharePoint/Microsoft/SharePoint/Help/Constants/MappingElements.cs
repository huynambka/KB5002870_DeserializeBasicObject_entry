using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help.Constants
{
	// Token: 0x02001AE6 RID: 6886
	[Obsolete("Use the HelpContextKey column of Help Content Types to store context keywords instead of using mapping files.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class MappingElements
	{
		// Token: 0x0400B63F RID: 46655
		public const string MapFilesThatRequireIBeIgnored = "filesThatRequireIBeIgnored";

		// Token: 0x0400B640 RID: 46656
		public const string MapFileThatRequiresIBeIgnored = "fileThatRequiresIBeIgnored";

		// Token: 0x0400B641 RID: 46657
		public const string MapKey = "key";

		// Token: 0x0400B642 RID: 46658
		public const string MapCollectionId = "collectionId";

		// Token: 0x0400B643 RID: 46659
		public const string MapContextId = "contextId";
	}
}

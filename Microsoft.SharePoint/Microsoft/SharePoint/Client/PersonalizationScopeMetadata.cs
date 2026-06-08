using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Client
{
	// Token: 0x02002FFF RID: 12287
	[ClientCallableMetadataType(Name = "PersonalizationScope", ServerTypeId = "{c59af889-5b65-47f1-bcbf-48616638c535}", ScriptClientNamespace = "SP.WebParts", ManagedClientNamespace = "Microsoft.SharePoint.Client.WebParts", MetadataTypeFor = typeof(PersonalizationScope))]
	internal enum PersonalizationScopeMetadata
	{
		// Token: 0x04018EDA RID: 102106
		User,
		// Token: 0x04018EDB RID: 102107
		Shared
	}
}

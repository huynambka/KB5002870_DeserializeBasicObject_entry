using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Client
{
	// Token: 0x02003000 RID: 12288
	[ClientCallableMetadataType(Name = "WebPartExportMode", ServerTypeId = "{a9a9f547-5ed6-43f0-9558-1cf210ba722f}", ScriptClientNamespace = "SP.WebParts", ManagedClientNamespace = "Microsoft.SharePoint.Client.WebParts", MetadataTypeFor = typeof(WebPartExportMode))]
	internal enum WebPartExportModeMetadata
	{
		// Token: 0x04018EDD RID: 102109
		None,
		// Token: 0x04018EDE RID: 102110
		All,
		// Token: 0x04018EDF RID: 102111
		NonSensitiveData
	}
}

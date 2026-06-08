using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Client;

[ClientCallableMetadataType(Name = "WebPartExportMode", ServerTypeId = "{a9a9f547-5ed6-43f0-9558-1cf210ba722f}", ScriptClientNamespace = "SP.WebParts", ManagedClientNamespace = "Microsoft.SharePoint.Client.WebParts", MetadataTypeFor = typeof(WebPartExportMode))]
internal enum WebPartExportModeMetadata
{
	None,
	All,
	NonSensitiveData
}

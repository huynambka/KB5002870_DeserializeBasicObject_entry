using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Client;

[ClientCallableMetadataType(Name = "PersonalizationScope", ServerTypeId = "{c59af889-5b65-47f1-bcbf-48616638c535}", ScriptClientNamespace = "SP.WebParts", ManagedClientNamespace = "Microsoft.SharePoint.Client.WebParts", MetadataTypeFor = typeof(PersonalizationScope))]
internal enum PersonalizationScopeMetadata
{
	User,
	Shared
}

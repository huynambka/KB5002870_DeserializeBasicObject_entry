using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[ClientCallableMetadataType(ServerTypeId = "48EAC671-7E97-4F4C-8CA9-EE36263151F0", MetadataTypeFor = typeof(AbstractEntityInstance))]
internal class AbstractEntityInstanceMetadata
{
	[ClientCallable]
	internal string ToXml()
	{
		return null;
	}
}

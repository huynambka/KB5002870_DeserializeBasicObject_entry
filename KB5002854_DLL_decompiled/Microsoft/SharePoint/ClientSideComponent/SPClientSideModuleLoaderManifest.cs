using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public class SPClientSideModuleLoaderManifest : SPClientSideComponentManifest
{
	internal override IEnumerable<string> ExternalUrlDomains => null;

	internal override SPClientSideComponentManifest DeepCopy()
	{
		SPClientSideComponentManifest sPClientSideComponentManifest = new SPClientSideModuleLoaderManifest();
		DeepCopyInternal(sPClientSideComponentManifest);
		return sPClientSideComponentManifest;
	}
}

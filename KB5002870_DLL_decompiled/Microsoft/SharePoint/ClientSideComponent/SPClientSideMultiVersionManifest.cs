using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

public abstract class SPClientSideMultiVersionManifest : SPClientSideManifestBase
{
}
[DataContract]
public class SPClientSideMultiVersionManifest<T> : SPClientSideMultiVersionManifest where T : SPClientSideComponentManifest
{
	[DataMember(Name = "versions")]
	public Dictionary<string, T> Versions { get; set; }
}

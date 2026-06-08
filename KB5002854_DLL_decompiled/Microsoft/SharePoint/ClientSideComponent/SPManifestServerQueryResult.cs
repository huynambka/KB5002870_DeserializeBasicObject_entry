using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent;

[DataContract]
public class SPManifestServerQueryResult
{
	internal const string ManifestMethodName = "Manifest";

	internal const string IdMethodName = "Id";

	internal const string CdnsMethodName = "cdns";

	internal const string KeyMethodName = "key";

	[DataMember(Name = "Id")]
	public virtual string Id { get; set; }

	[DataMember(Name = "Manifest")]
	public virtual string Manifest { get; set; }

	public virtual SPClientSideQueryStatus Status { get; set; }

	[DataMember(Name = "cdns")]
	internal IList<string> Cdns { get; set; }

	[DataMember(Name = "key")]
	internal string Key { get; set; }

	public SPManifestServerQueryResult()
	{
		Status = SPClientSideQueryStatus.Success;
	}
}

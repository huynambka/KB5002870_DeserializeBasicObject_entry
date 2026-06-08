using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

[DataContract]
internal class AADUserCollection
{
	[DataMember(Name = "value", IsRequired = true)]
	internal AADUser[] Users { get; set; }
}

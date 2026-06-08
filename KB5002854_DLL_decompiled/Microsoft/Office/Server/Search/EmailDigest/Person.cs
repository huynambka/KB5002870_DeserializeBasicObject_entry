using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.EmailDigest;

[DataContract]
internal class Person
{
	[DataMember]
	internal string Name { get; set; }

	[DataMember]
	internal string Email { get; set; }
}

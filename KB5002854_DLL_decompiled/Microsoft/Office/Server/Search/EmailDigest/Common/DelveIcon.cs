using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.EmailDigest.Common;

[DataContract]
internal class DelveIcon
{
	[DataMember]
	internal string Id { get; set; }

	internal Stream Data { get; set; }

	[DataMember]
	internal string MimeType { get; set; }

	[DataMember]
	internal string Link { get; set; }
}

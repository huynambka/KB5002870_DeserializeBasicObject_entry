using System;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.EmailDigest;

[DataContract]
internal class UserPicture
{
	[DataMember]
	internal Guid Id { get; set; }

	internal Stream Data { get; set; }

	[DataMember]
	internal string MimeType { get; set; }

	[DataMember]
	internal string Link { get; set; }
}

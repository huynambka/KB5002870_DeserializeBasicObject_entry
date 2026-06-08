using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
[Serializable]
internal sealed class StartAddressInternal
{
	[DataMember]
	public string uri;

	[DataMember]
	public string crawlTarget;

	[DataMember]
	public bool useSSLWithCT;

	[DataMember]
	public bool useCTForIntranet;
}

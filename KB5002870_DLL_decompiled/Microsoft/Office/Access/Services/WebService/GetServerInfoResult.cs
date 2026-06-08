using System;
using System.Linq;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetServerInfoResult : ServiceResult
{
	[DataMember]
	public ProtocolVersionList AcceptedProtocolVersions { get; set; }

	public GetServerInfoResult()
	{
		AcceptedProtocolVersions = new ProtocolVersionList(ProtocolVersionManager.ServerSupportedVersions.Select((Version version) => version.ToString()).ToList());
	}
}

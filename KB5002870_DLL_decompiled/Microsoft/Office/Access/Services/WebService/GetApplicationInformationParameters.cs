using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetApplicationInformationParameters : ServiceParameters
{
	[DataMember]
	public ProtocolVersionList ProtocolVersionOptions { get; set; }

	[DataMember]
	public ObjectIdentityList KnownObjects { get; set; }

	public GetApplicationInformationParameters()
	{
	}

	public GetApplicationInformationParameters(List<string> protocolVersionOptions, List<AccessObjectIdentity> knownObjects)
	{
		ProtocolVersionOptions = new ProtocolVersionList(protocolVersionOptions);
		KnownObjects = new ObjectIdentityList(knownObjects);
	}
}

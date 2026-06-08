using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ContentStateInternal
{
	[DataMember]
	public int retryLimit;

	[DataMember]
	public bool lotusNotesConfigured;

	[DataMember]
	public string defaultGatheringAccount;

	[DataMember]
	public string[] clientCertificateNames;

	[DataMember]
	public string[] activeDocuments;

	[DataMember]
	public string[] listKnownLotusNotesServers;
}

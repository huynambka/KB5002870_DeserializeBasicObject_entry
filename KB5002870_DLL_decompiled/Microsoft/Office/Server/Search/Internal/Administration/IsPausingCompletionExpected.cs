using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
public struct IsPausingCompletionExpected
{
	[DataMember]
	public bool isMaintainSnapshotsCompletionExpected;

	[DataMember]
	public bool isMaintainSnapshoting;

	[DataMember]
	public bool isPauseCompletionExpected;

	[DataMember]
	public bool isPausing;

	[DataMember]
	public int currentPauseReasons;
}

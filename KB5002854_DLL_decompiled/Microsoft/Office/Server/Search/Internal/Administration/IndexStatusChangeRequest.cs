using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
public struct IndexStatusChangeRequest
{
	[DataMember]
	public bool updatePause;

	[DataMember]
	public int pauseVal;

	[DataMember]
	public bool updateMaintainSnapshots;

	[DataMember]
	public int maintainSnapshotsVal;

	[DataMember]
	public bool resetIndex;
}

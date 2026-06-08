using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public class OutGetFileRevisionHistoryParams
{
	[DataMember]
	public byte[] XmlBytes;

	[DataMember]
	public int PerfTime;
}

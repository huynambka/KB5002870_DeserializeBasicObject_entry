using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public sealed class CloseStreamParams
{
	[DataMember]
	public string StreamName;
}

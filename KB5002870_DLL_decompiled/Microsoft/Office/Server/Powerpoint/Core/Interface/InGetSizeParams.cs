using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[DataContract]
public class InGetSizeParams
{
	[DataMember]
	public string StreamName;
}

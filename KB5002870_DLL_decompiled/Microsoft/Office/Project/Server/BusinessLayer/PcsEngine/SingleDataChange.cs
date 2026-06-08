using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(BaseValue))]
public class SingleDataChange : BaseChange
{
	[DataMember]
	public uint PID { get; internal set; }

	[DataMember]
	public BaseValue data { get; internal set; }
}

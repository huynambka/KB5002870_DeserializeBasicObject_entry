using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(ChangesData))]
public class ChangesResult
{
	[DataMember]
	public ChangesData changesData { get; internal set; }

	[DataMember]
	public uint currentChangeNumber { get; internal set; }
}

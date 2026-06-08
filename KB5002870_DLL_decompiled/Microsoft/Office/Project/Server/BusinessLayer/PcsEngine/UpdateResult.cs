using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(ChangesData))]
[KnownType(typeof(FormulaRecalcRequest))]
[KnownType(typeof(SchedulingError))]
[KnownType(typeof(SchedulingMessage))]
public class UpdateResult
{
	[DataMember]
	public ChangesData changesData { get; internal set; }

	[DataMember]
	public FormulaRecalcRequest formulaRequest { get; internal set; }

	[DataMember]
	public SchedulingError schedError { get; internal set; }

	[DataMember]
	public SchedulingMessage schedMessage { get; internal set; }

	[DataMember]
	public uint currentChangeNumber { get; internal set; }
}

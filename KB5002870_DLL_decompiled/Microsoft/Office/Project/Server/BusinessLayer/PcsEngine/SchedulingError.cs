using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class SchedulingError
{
	[DataMember]
	public SchedulingErrorId errorId { get; set; }

	[DataMember]
	public SchedulingErrorType errorType { get; set; }
}

using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class EditingFault
{
	[DataMember]
	public EditingErrorType error { get; internal set; }
}

using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class GetChangesFault
{
	[DataMember]
	public GetChangesErrorType error { get; internal set; }
}

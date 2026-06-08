using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[CLSCompliant(false)]
[DataContract]
public class GetRecordSourceInfoResult : ServiceResult
{
	[DataMember]
	public AccessObjectList SourceObjects { get; set; }
}

using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.CrossFarm;

[DataContract]
[Guid("ABB88AF8-857C-4452-A278-C705791B7A92")]
internal class AddCrossFarmMessageRequest
{
	[DataMember(EmitDefaultValue = false, Name = "messagePayloadBase64")]
	public string MessagePayloadBase64 { get; set; }
}

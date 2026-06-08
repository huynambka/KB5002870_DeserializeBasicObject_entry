using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint;

[DataContract]
[Guid("cc9ff245-4acd-4d6f-ba7b-df698d8d6327")]
internal class ValidateSameUserEmailsResponse
{
	[DataMember(Name = "value")]
	public bool Result { get; set; }
}

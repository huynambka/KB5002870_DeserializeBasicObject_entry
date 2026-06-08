using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiCheckUserAccessRequest
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiPerson[] Users { get; set; }

	public WopiCheckUserAccessRequest()
	{
		Users = new Microsoft.Office.OpenWebApplication.WopiPerson[0];
	}
}

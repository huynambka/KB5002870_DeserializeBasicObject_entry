using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiCheckUserAccessResponse
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponseItem[] CheckUserAccessResponses { get; set; }

	public WopiCheckUserAccessResponse()
	{
		CheckUserAccessResponses = new Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponseItem[0];
	}
}

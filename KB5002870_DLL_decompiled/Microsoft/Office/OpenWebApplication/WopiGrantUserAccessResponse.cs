using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGrantUserAccessResponse
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiGrantUserAccessResponseItem[] GrantUserAccessResponses { get; set; }

	public WopiGrantUserAccessResponse()
	{
		GrantUserAccessResponses = new Microsoft.Office.OpenWebApplication.WopiGrantUserAccessResponseItem[0];
	}
}

using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGrantUserAccessRequest
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiPerson[] Users { get; set; }

	[DataMember]
	public bool GrantReadAccess { get; set; }

	[DataMember]
	public bool GrantReviewAccess { get; set; }

	[DataMember]
	public bool GrantWriteAccess { get; set; }

	[DataMember]
	public string Scenario { get; set; }

	public WopiGrantUserAccessRequest()
	{
		Users = new Microsoft.Office.OpenWebApplication.WopiPerson[0];
		GrantReadAccess = false;
		GrantReviewAccess = false;
		GrantWriteAccess = false;
		Scenario = string.Empty;
	}
}

using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiAddActivitiesResponse
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiActivityResponse[] ActivityResponses { get; set; }

	public WopiAddActivitiesResponse()
	{
		ActivityResponses = new Microsoft.Office.OpenWebApplication.WopiActivityResponse[0];
	}
}

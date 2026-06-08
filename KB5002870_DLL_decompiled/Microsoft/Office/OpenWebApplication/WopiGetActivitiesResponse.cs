using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGetActivitiesResponse
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiActivity[] Activities { get; set; }

	[DataMember]
	public bool MoreResultsExist { get; set; }

	[DataMember]
	public string SkipToken { get; set; }

	[DataMember]
	public string HostActivityViewUrl { get; set; }

	public WopiGetActivitiesResponse()
	{
		Activities = new Microsoft.Office.OpenWebApplication.WopiActivity[0];
		MoreResultsExist = false;
		SkipToken = string.Empty;
		HostActivityViewUrl = string.Empty;
	}
}

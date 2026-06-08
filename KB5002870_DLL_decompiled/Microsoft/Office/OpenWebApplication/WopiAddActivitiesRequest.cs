using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiAddActivitiesRequest
{
	[DataMember]
	public Microsoft.Office.OpenWebApplication.WopiActivity[] Activities { get; set; }

	public WopiAddActivitiesRequest()
	{
		Activities = new Microsoft.Office.OpenWebApplication.WopiActivity[0];
	}
}

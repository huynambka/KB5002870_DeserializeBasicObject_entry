using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGetActivitiesRequest
{
	[DataMember]
	public string[] TypeFilter { get; set; }

	[DataMember]
	public int Top { get; set; }

	[DataMember]
	public string SkipToken { get; set; }

	[DataMember]
	public string OlderThan { get; set; }

	[DataMember]
	public string NewerThan { get; set; }

	public WopiGetActivitiesRequest()
	{
		TypeFilter = new string[0];
		Top = 0;
		SkipToken = string.Empty;
		OlderThan = string.Empty;
		NewerThan = string.Empty;
	}
}

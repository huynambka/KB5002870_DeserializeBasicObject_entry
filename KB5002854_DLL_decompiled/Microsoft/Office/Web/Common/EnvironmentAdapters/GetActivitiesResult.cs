using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Web.ActivityManagement;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[DataContract]
public class GetActivitiesResult
{
	[DataMember]
	public ICollection<Activity> Activities { get; set; }

	[DataMember]
	public bool MoreResultsExist { get; set; }

	[DataMember]
	public string SkipToken { get; set; }

	[DataMember]
	public string HostActivityViewUrl { get; set; }
}

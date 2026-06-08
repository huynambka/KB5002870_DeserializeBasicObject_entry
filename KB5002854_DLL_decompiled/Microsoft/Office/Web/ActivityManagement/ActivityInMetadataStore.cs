using System.Runtime.Serialization;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
public class ActivityInMetadataStore
{
	[DataMember]
	public Activity Activity;

	[DataMember]
	public string UserSessionId;

	public ActivityInMetadataStore(Activity activity, string userSessionId)
	{
		Activity = activity;
		UserSessionId = userSessionId;
	}
}

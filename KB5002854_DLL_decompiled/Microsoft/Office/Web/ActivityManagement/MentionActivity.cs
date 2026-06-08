using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
public class MentionActivity : ContentActivity
{
	[DataMember]
	public string ParentContentId { get; set; }

	[DataMember]
	public override ActivityType ActivityType { get; protected set; }

	public MentionActivity(BaseDocument baseDoc, DateTime timestamp, string contentId, ContentAction action, IEnumerable<Person> people = null, string navigationId = null, string parentContentId = null, Guid? activityId = null, DateTime hostTimestamp = default(DateTime), ContentOrigin contentOrigin = ContentOrigin.Unspecified)
		: base(baseDoc, timestamp, hostTimestamp, contentId, action, people, navigationId, contentOrigin, activityId)
	{
		ActivityType = ActivityType.Mention;
		ParentContentId = parentContentId ?? "";
		if (base.HostTimestamp == default(DateTime))
		{
			base.HostTimestamp = default(DateTime).ToUniversalTime();
		}
	}

	public override Dictionary<string, object> GetActivityData()
	{
		Dictionary<string, object> activityData = base.GetActivityData();
		activityData.Add("ParentContentId", ParentContentId);
		return activityData;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
public class RevisionSetActivity : Activity
{
	[DataMember]
	public List<string> Revisions;

	[DataMember]
	public override ActivityType ActivityType { get; protected set; }

	public RevisionSetActivity(BaseDocument baseDoc, DateTime timestamp, List<string> revisions = null, DateTime hostTimestamp = default(DateTime), IEnumerable<Person> people = null, Guid? activityId = null)
		: base(baseDoc, timestamp, hostTimestamp, people, activityId)
	{
		ActivityType = ActivityType.RevisionSet;
		if (revisions == null)
		{
			revisions = new List<string>();
		}
		Revisions = revisions;
	}

	public override Dictionary<string, object> GetActivityData()
	{
		Dictionary<string, object> activityData = base.GetActivityData();
		activityData.Add("Revisions", Revisions);
		return activityData;
	}
}

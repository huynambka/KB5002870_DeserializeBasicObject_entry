using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
public class CommentActivity : ContentActivity
{
	[DataMember]
	public string CommentText { get; protected set; }

	[DataMember]
	public bool IsReply { get; protected set; }

	[DataMember]
	public override ActivityType ActivityType { get; protected set; }

	public CommentActivity(BaseDocument baseDoc, DateTime timestamp, string contentId, ContentAction action, bool isReply, IEnumerable<Person> people = null, string navigationId = null, string commentText = null, Guid? activityId = null, DateTime hostTimestamp = default(DateTime), ContentOrigin contentOrigin = ContentOrigin.Unspecified)
		: base(baseDoc, timestamp, hostTimestamp, contentId, action, people, navigationId, contentOrigin, activityId)
	{
		ActivityType = ActivityType.Comment;
		CommentText = commentText ?? "";
		IsReply = isReply;
		if (base.HostTimestamp == default(DateTime))
		{
			base.HostTimestamp = default(DateTime).ToUniversalTime();
		}
	}

	public CommentActivity(BaseDocument baseDoc, DateTime timestamp, string contentId, ContentAction action, IEnumerable<Person> people = null, string navigationId = null, string commentText = null, Guid? activityId = null, DateTime hostTimestamp = default(DateTime), ContentOrigin contentOrigin = ContentOrigin.Unspecified)
		: this(baseDoc, timestamp, contentId, action, isReply: false, people, navigationId, commentText, activityId, hostTimestamp, contentOrigin)
	{
	}

	public override Dictionary<string, object> GetActivityData()
	{
		Dictionary<string, object> activityData = base.GetActivityData();
		activityData.Add("CommentText", CommentText);
		return activityData;
	}
}

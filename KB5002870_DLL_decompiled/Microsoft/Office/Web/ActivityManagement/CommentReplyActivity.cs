using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
public class CommentReplyActivity : CommentActivity
{
	[DataMember]
	public override ActivityType ActivityType { get; protected set; }

	public CommentReplyActivity(BaseDocument baseDoc, DateTime timestamp, string contentId, ContentAction action, IEnumerable<Person> people = null, string navigationId = null, string commentText = null, Guid? activityId = null, DateTime hostTimestamp = default(DateTime), ContentOrigin contentOrigin = ContentOrigin.Unspecified)
		: base(baseDoc, timestamp, contentId, action, isReply: true, people, navigationId, commentText, activityId, hostTimestamp, contentOrigin)
	{
		ActivityType = ActivityType.CommentReply;
	}
}

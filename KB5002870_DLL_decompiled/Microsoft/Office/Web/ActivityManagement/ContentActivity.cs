using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
public abstract class ContentActivity : Activity
{
	[DataMember]
	public string ContentId { get; set; }

	[DataMember]
	public string NavigationId { get; protected set; }

	[DataMember]
	public ContentAction Action { get; set; }

	[DataMember]
	public ContentOrigin ContentOrigin { get; set; }

	protected ContentActivity(BaseDocument baseDoc, DateTime timestamp, DateTime hostTimestamp, string contentId, ContentAction action, IEnumerable<Person> people = null, string navigationId = null, ContentOrigin contentOrigin = ContentOrigin.Unspecified, Guid? activityId = null)
		: base(baseDoc, timestamp, hostTimestamp, people, activityId)
	{
		if (contentId == null)
		{
			throw new ArgumentNullException("contentId");
		}
		ContentId = contentId;
		NavigationId = navigationId;
		Action = action;
		ContentOrigin = contentOrigin;
	}

	public override Dictionary<string, object> GetActivityData()
	{
		Dictionary<string, object> activityData = base.GetActivityData();
		activityData.Add("ContentId", ContentId);
		activityData.Add("NavigationId", NavigationId);
		string text = "";
		activityData.Add("ContentAction", Action switch
		{
			ContentAction.Add => "Create", 
			ContentAction.Update => "Update", 
			ContentAction.Delete => "Delete", 
			_ => throw new Exception("Unexpected action:" + Action), 
		});
		string text2 = "Unspecified";
		activityData.Add("ContentOrigin", ContentOrigin switch
		{
			ContentOrigin.EditSession => "EditSession", 
			ContentOrigin.PreExisting => "PreExisting", 
			ContentOrigin.Unspecified => "Unspecified", 
			_ => throw new Exception("Unexpected content origin:" + ContentOrigin), 
		});
		return activityData;
	}
}

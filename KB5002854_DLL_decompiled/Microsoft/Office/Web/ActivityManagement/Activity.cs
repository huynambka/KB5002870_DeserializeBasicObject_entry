using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.ActivityManagement;

[DataContract]
[KnownType(typeof(CommentActivity))]
[KnownType(typeof(CommentReplyActivity))]
[KnownType(typeof(ContentActivity))]
[KnownType(typeof(MentionActivity))]
[KnownType(typeof(RevisionSetActivity))]
public abstract class Activity
{
	[DataMember]
	public Guid Id { get; protected set; }

	public BaseDocument BaseDoc { get; set; }

	[DataMember]
	public DateTime Timestamp { get; protected set; }

	[DataMember]
	public IEnumerable<Person> People { get; protected set; }

	[DataMember]
	public abstract ActivityType ActivityType { get; protected set; }

	[DataMember]
	public DateTime HostTimestamp { get; set; }

	public int RetryableSaveFailureCount { get; set; }

	protected Activity(BaseDocument baseDoc, DateTime timestamp, DateTime hostTimestamp, IEnumerable<Person> people = null, Guid? activityId = null)
	{
		if (baseDoc == null)
		{
			throw new ArgumentNullException("baseDoc");
		}
		BaseDoc = baseDoc;
		Id = activityId ?? Guid.NewGuid();
		Timestamp = timestamp;
		HostTimestamp = hostTimestamp;
		People = people ?? Enumerable.Empty<Person>();
		EnsureCreatorIdAndProvider();
	}

	public virtual Dictionary<string, object> GetActivityData()
	{
		return new Dictionary<string, object>();
	}

	private void EnsureCreatorIdAndProvider()
	{
		Person creator = GetCreator();
		if (creator != null)
		{
			if (string.IsNullOrEmpty(creator.Id))
			{
				creator.Id = BaseDoc.HostActivityCreatorId;
			}
			if (string.IsNullOrEmpty(creator.Provider))
			{
				creator.Provider = BaseDoc.HostActivityIdProvider;
			}
		}
	}

	private Person GetCreator()
	{
		foreach (Person person in People)
		{
			if (person.HasRelationship(RelationshipType.Creator))
			{
				return person;
			}
		}
		return null;
	}
}

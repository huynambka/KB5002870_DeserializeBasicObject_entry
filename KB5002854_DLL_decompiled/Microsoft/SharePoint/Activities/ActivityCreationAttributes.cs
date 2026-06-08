using System;

namespace Microsoft.SharePoint.Activities;

internal class ActivityCreationAttributes
{
	internal ActivityCreationResult CreationResult { get; set; }

	internal string ActivityId { get; set; }

	internal DateTime ActivityTime { get; set; }

	internal ActivityCreationAttributes()
	{
	}

	internal ActivityCreationAttributes(DateTime activityTime, long activityIdSqlField)
	{
		SPActivityToken sPActivityToken = new SPActivityToken(activityTime, activityIdSqlField);
		ActivityId = sPActivityToken.ToString();
		ActivityTime = activityTime;
		CreationResult = ActivityCreationResult.Created;
	}

	internal ActivityCreationAttributes(DateTime activityTime, string activityId)
	{
		ClientActivityToken clientActivityToken = new ClientActivityToken(activityTime, activityId);
		ActivityId = clientActivityToken.ToString();
		ActivityTime = activityTime;
		CreationResult = ActivityCreationResult.Created;
	}
}

namespace Microsoft.Office.Server.ActivityFeed;

internal class ErrorMsg
{
	internal const string AdminOpOnly = "Must be User Profile Administrator to perform this operation.";

	internal const string AsSeenByNotSupported = "As seen by is only supported if querying published events for current user";

	internal const string EventTimeTooEarly = "minEventTime less than minimum allowed";

	internal const string NotAllowSchemaChanges = "Must invoke PrepareToAllowSchemaChanges() before performing this operation.";

	internal const string TitleFormattingError = "An error occurred in formatting the ActivityEvent according to its TitleDisplayFormat.";

	internal const string UnboundObject = "Object is either not bound to or has changed within the database.";
}

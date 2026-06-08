using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public enum RequestSignalType
{
	Unknown,
	FeedConsumed,
	Shown,
	Clicked,
	Elevated,
	Tag,
	Untag,
	Like,
	Unlike,
	ProfileViewed,
	Follow,
	UnFollow
}

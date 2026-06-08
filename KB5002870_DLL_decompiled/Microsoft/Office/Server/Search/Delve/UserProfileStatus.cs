using System.ComponentModel;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Delve;

[DataContract]
internal enum UserProfileStatus
{
	[Description("Success")]
	Success,
	[Description("Unexpected Failure")]
	UnexpectedFailure,
	[Description("User Not Found")]
	UserNotFound
}

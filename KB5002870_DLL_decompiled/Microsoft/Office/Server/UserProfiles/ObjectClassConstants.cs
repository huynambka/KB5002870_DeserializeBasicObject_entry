using System;

namespace Microsoft.Office.Server.UserProfiles;

internal class ObjectClassConstants
{
	public const string User = "user";

	[Obsolete("This field is no longer supported.")]
	public const string Organization = "organization";

	public const string Group = "group";

	public const string Contact = "contact";
}

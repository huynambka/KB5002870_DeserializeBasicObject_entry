using System;

namespace Microsoft.SharePoint.Dsp;

[Obsolete("Use the Lists web service instead.")]
internal class AuthMethod
{
	internal const string windows = "windows";

	internal const string basic = "basic";

	private AuthMethod()
	{
	}
}

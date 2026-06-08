using System;

namespace Microsoft.SharePoint.Dsp;

[Obsolete("Use the Lists web service instead.")]
internal class RootFormat
{
	internal const string UNC = "UNC";

	internal const string URL = "URL";

	internal const string Server = "Server";

	private RootFormat()
	{
	}
}

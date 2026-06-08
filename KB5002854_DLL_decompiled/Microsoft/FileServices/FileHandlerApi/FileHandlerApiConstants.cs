using System;

namespace Microsoft.FileServices.FileHandlerApi;

internal static class FileHandlerApiConstants
{
	public const string Property_FileHandlers = "vti_vroom_fileHandlers";

	public const string Property_LastCheckedDateTime = "vti_vroom_lastCheckedDateTime";

	public static readonly string[] Platforms = new string[1] { "web" };

	public static readonly TimeSpan CacheDuration = TimeSpan.FromDays(1.0);
}

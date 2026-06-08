using System;

namespace Cobalt;

[Flags]
public enum DownloadUploadScenarioFlags
{
	Nil = 0,
	Content = 1,
	NotPartial = 2,
	RequirePartial = 4,
	NotMrt = 8,
	RequireMrt = 0x10
}

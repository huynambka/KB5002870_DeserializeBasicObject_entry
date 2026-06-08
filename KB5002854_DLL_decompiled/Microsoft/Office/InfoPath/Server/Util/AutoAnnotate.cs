using System;

namespace Microsoft.Office.InfoPath.Server.Util;

[Flags]
internal enum AutoAnnotate
{
	None = 0,
	Sources = 1,
	Target = 2,
	TargetParent = 4
}

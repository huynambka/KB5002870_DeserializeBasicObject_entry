using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

[ComVisible(false)]
[Flags]
internal enum NodeConsistencyDataTypes : long
{
	Project = 1L,
	Task = 2L,
	Resource = 4L,
	Assignment = 8L,
	Calendar = 0x10L
}

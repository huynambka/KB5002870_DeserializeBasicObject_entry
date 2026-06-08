using System;

namespace Microsoft.Office.Visio.Server.Model;

[Flags]
internal enum ValueTreeFlags : byte
{
	Frozen = 1,
	DataGraphic = 2
}

using System;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[Flags]
internal enum DataMode
{
	Static = 0,
	DynamicSystem = 1,
	DynamicExternalTrusted = 2,
	DynamicExternalUnTrusted = 4,
	DynamicExternal = 6,
	Dynamic = 7,
	DynamicSafe = 3
}

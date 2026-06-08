using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct PSSecurityObjectType
{
	public static Guid Project = new Guid("1771B1C0-6E26-4FB3-A480-C798AB506E82");

	public static Guid Resource = new Guid("14BB576A-1A64-4393-A196-4414527DBBCA");

	public static Guid View = new Guid("DDEF8712-5824-4C1B-B74F-EAEBD0518A2C");
}

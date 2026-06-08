using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct tagFULLPROPSPEC
{
	public Guid guidPropSet;

	public tagPROPSPEC psProperty;
}

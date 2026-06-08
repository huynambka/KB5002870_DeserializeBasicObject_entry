using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class CellMarshal
{
	[MarshalAs(UnmanagedType.LPWStr)]
	private string name;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string val;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string formula;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string unit;

	internal CellMarshal(string cellName, string cellVal, string cellFormula, UnitCode cellUnit)
	{
		name = cellName;
		val = cellVal;
		formula = cellFormula;
		unit = cellUnit.ToString();
	}
}

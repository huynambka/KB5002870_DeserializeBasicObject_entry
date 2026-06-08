using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class RowMarshal : ObjectMarshalData
{
	[MarshalAs(UnmanagedType.LPWStr)]
	private string name;

	private int index;

	private CellsMarshal cellsMarshal;

	internal CellsMarshal CellsMarshal
	{
		set
		{
			cellsMarshal = value;
		}
	}

	internal RowMarshal(int rowIndex, string rowName)
	{
		name = rowName;
		index = rowIndex;
	}

	protected override void DisposeObject()
	{
		if (cellsMarshal != null)
		{
			cellsMarshal.Dispose();
		}
	}
}

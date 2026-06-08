using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class CellsMarshal : ObjectMarshalData
{
	private int numCells;

	private IntPtr cellsPtr;

	public CellsMarshal(List<CellMarshal> cellList)
	{
		numCells = cellList.Count;
		checked
		{
			if (numCells > 0)
			{
				int num = Marshal.SizeOf((object)cellList[0]);
				cellsPtr = Marshal.AllocHGlobal(num * numCells);
				for (int i = 0; i < numCells; i++)
				{
					Marshal.StructureToPtr((object)cellList[i], new IntPtr(cellsPtr.ToInt64() + i * num), fDeleteOld: false);
				}
			}
		}
	}

	protected override void DisposeObject()
	{
		if (cellsPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(cellsPtr);
			cellsPtr = IntPtr.Zero;
		}
	}
}

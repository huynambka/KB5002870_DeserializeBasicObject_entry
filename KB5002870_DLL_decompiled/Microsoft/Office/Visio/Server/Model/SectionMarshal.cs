using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class SectionMarshal : ObjectMarshalData
{
	[MarshalAs(UnmanagedType.LPWStr)]
	private string name;

	private int index;

	private CellsMarshal cellsMarshal;

	private int numRows;

	private IntPtr rowsPtr;

	internal SectionMarshal(int sectionIndex, string sectionName)
	{
		name = sectionName;
		index = sectionIndex;
	}

	internal void SetRowsCells(List<RowMarshaller> rowList, CellsMarshaller cellsMarshaller)
	{
		cellsMarshal = cellsMarshaller.MarshalData();
		numRows = rowList.Count;
		checked
		{
			if (numRows > 0)
			{
				int num = Marshal.SizeOf((object)rowList[0].RowMarshal);
				rowsPtr = Marshal.AllocHGlobal(num * numRows);
				for (int i = 0; i < numRows; i++)
				{
					rowList[i].MarshalData();
					Marshal.StructureToPtr((object)rowList[i].RowMarshal, new IntPtr(rowsPtr.ToInt64() + i * num), fDeleteOld: false);
				}
			}
		}
	}

	protected override void DisposeObject()
	{
		if (rowsPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(rowsPtr);
			rowsPtr = IntPtr.Zero;
		}
		if (cellsMarshal != null)
		{
			cellsMarshal.Dispose();
		}
	}
}

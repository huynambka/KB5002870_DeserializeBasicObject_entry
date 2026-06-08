using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class SheetMarshal : ObjectMarshalData
{
	private CellsMarshal cellsMarshal;

	private int numSections;

	private IntPtr sectionsPtr;

	internal SheetMarshal(List<SectionMarshaller> sectionList, CellsMarshaller cellsMarshaller)
	{
		cellsMarshal = cellsMarshaller.MarshalData();
		numSections = sectionList.Count;
		checked
		{
			if (numSections > 0)
			{
				int num = Marshal.SizeOf((object)sectionList[0].SectionMarshal);
				sectionsPtr = Marshal.AllocHGlobal(num * numSections);
				for (int i = 0; i < numSections; i++)
				{
					sectionList[i].MarshalData();
					Marshal.StructureToPtr((object)sectionList[i].SectionMarshal, new IntPtr(sectionsPtr.ToInt64() + i * num), fDeleteOld: false);
				}
			}
		}
	}

	protected override void DisposeObject()
	{
		if (sectionsPtr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(sectionsPtr);
			sectionsPtr = IntPtr.Zero;
		}
		cellsMarshal.Dispose();
	}
}

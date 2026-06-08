using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal class SheetMarshaller : ObjectMarshaller
{
	private List<SectionMarshaller> sectionList;

	private CellsMarshaller cellsMarshaller;

	internal SheetMarshaller()
	{
		sectionList = new List<SectionMarshaller>();
		cellsMarshaller = new CellsMarshaller();
	}

	internal override bool InsertSection(SectionMarshaller sectionMarshaller)
	{
		sectionList.Add(sectionMarshaller);
		return true;
	}

	internal override bool InsertCell(CellMarshal cellMarshal)
	{
		return cellsMarshaller.InsertCell(cellMarshal);
	}

	internal override bool IsEmpty()
	{
		if (sectionList.Count == 0)
		{
			return cellsMarshaller.IsEmpty();
		}
		return false;
	}

	internal SheetMarshal MarshalData()
	{
		return new SheetMarshal(sectionList, cellsMarshaller);
	}
}

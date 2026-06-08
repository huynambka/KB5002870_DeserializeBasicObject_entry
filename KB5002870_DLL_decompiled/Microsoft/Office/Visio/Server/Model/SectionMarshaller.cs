using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal class SectionMarshaller : ObjectMarshaller
{
	private SectionMarshal sectionMarshal;

	private List<RowMarshaller> rowList;

	private CellsMarshaller cellsMarshaller;

	internal SectionMarshal SectionMarshal => sectionMarshal;

	internal SectionMarshaller(int index, string sectionName)
	{
		sectionMarshal = new SectionMarshal(index, sectionName);
		rowList = new List<RowMarshaller>();
		cellsMarshaller = new CellsMarshaller();
	}

	internal override bool InsertCell(CellMarshal cellMarshal)
	{
		return cellsMarshaller.InsertCell(cellMarshal);
	}

	internal override bool InsertRow(RowMarshaller rowMarshaller)
	{
		rowList.Add(rowMarshaller);
		return true;
	}

	internal override bool IsEmpty()
	{
		if (rowList.Count == 0)
		{
			return cellsMarshaller.IsEmpty();
		}
		return false;
	}

	internal SectionMarshal MarshalData()
	{
		sectionMarshal.SetRowsCells(rowList, cellsMarshaller);
		return sectionMarshal;
	}
}

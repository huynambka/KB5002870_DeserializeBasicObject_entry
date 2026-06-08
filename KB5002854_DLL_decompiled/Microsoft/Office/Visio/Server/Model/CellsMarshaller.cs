using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal class CellsMarshaller : ObjectMarshaller
{
	private List<CellMarshal> cellList;

	internal CellsMarshaller()
	{
		cellList = new List<CellMarshal>();
	}

	internal override bool InsertCell(CellMarshal cellMarshal)
	{
		cellList.Add(cellMarshal);
		return true;
	}

	internal override bool IsEmpty()
	{
		return cellList.Count == 0;
	}

	internal CellsMarshal MarshalData()
	{
		return new CellsMarshal(cellList);
	}
}

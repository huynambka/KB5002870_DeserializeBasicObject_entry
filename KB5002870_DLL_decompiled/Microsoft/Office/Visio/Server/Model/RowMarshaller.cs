namespace Microsoft.Office.Visio.Server.Model;

internal class RowMarshaller : ObjectMarshaller
{
	private RowMarshal rowMarshal;

	private CellsMarshaller cellsMarshaller;

	internal RowMarshal RowMarshal => rowMarshal;

	internal RowMarshaller(int rowIndex, string rowName)
	{
		rowMarshal = new RowMarshal(rowIndex, rowName);
		cellsMarshaller = new CellsMarshaller();
	}

	internal override bool InsertCell(CellMarshal cellMarshal)
	{
		return cellsMarshaller.InsertCell(cellMarshal);
	}

	internal override bool IsEmpty()
	{
		return cellsMarshaller.IsEmpty();
	}

	internal RowMarshal MarshalData()
	{
		rowMarshal.CellsMarshal = cellsMarshaller.MarshalData();
		return rowMarshal;
	}
}

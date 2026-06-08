namespace Microsoft.Office.Visio.Server.Model;

internal abstract class ObjectMarshaller
{
	internal virtual bool InsertSection(SectionMarshaller section)
	{
		return false;
	}

	internal virtual bool InsertCell(CellMarshal cell)
	{
		return false;
	}

	internal virtual bool InsertRow(RowMarshaller row)
	{
		return false;
	}

	internal virtual bool IsEmpty()
	{
		return true;
	}
}

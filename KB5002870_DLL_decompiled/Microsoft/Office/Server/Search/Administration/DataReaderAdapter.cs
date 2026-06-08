using System.Data;
using System.Data.Common;

namespace Microsoft.Office.Server.Search.Administration;

internal class DataReaderAdapter : DbDataAdapter
{
	public int FillFromReader(DataTable dataTable, IDataReader dataReader)
	{
		return Fill(dataTable, dataReader);
	}
}

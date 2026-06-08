using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DataConnectionList : List<DataConnection>
{
	private readonly LookupTable<long, DataConnection> idTable;

	[Browsable(false)]
	public LookupTable<long, DataConnection> IdTable => idTable;

	internal DataConnectionList()
	{
		idTable = new LookupTable<long, DataConnection>();
	}

	internal new void Add(DataConnection connection)
	{
		base.Add(connection);
		((ILookupTable)idTable).Add((object)connection.ID, (object)connection);
	}
}
